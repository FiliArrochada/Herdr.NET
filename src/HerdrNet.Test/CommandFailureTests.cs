using HerdrNet.Transport;

namespace HerdrNet.Test;

/// <summary>
/// A command that fails before the core answers hands its own words and exit code to the caller,
/// apart from the message: what tells a refused key from an unknown host or a missing hc.
/// </summary>
public class CommandFailureTests
{
    static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    [Fact]
    public async Task A_command_that_ends_gives_its_last_words_and_exit_code()
    {
        var (program, arguments) = OperatingSystem.IsWindows()
            ? ("cmd.exe", new[] { "/d", "/c", "echo Warning: Permanently added 'box.example'.>&2 & echo Permission denied (publickey).>&2 & exit 255" })
            : ("/bin/sh", new[] { "-c", "echo \"Warning: Permanently added 'box.example'.\" >&2; echo 'Permission denied (publickey).' >&2; exit 255" });

        var failure = await Assert.ThrowsAsync<HerdrCommandException>(() =>
            HerdrConnection.ConnectAsync(new HcConnectTransport(program, arguments), cancellationToken: TestContext.Current.CancellationToken)
                .WaitAsync(Timeout, TestContext.Current.CancellationToken));

        Assert.Equal(255, failure.ExitCode);
        Assert.Equal(["Warning: Permanently added 'box.example'.", "Permission denied (publickey)."],
            failure.Output.Split(Environment.NewLine).Select(l => l.Trim()));
        // The message still says it, for callers that only show messages; it names the program, not its arguments.
        Assert.Contains("Permission denied (publickey).", failure.Message);
        Assert.DoesNotContain("/c", failure.Message);
    }

    [Fact]
    public async Task A_command_that_says_nothing_still_gives_its_exit_code()
    {
        var (program, arguments) = OperatingSystem.IsWindows()
            ? ("cmd.exe", new[] { "/d", "/c", "exit 127" })
            : ("/bin/sh", new[] { "-c", "exit 127" });

        var failure = await Assert.ThrowsAsync<HerdrCommandException>(() =>
            HerdrConnection.ConnectAsync(new HcConnectTransport(program, arguments), cancellationToken: TestContext.Current.CancellationToken)
                .WaitAsync(Timeout, TestContext.Current.CancellationToken));

        Assert.Equal(127, failure.ExitCode);
        Assert.Equal("", failure.Output);
    }

    [Fact]
    public async Task A_command_still_running_when_hello_times_out_has_no_exit_code()
    {
        // One process that writes and then waits (a shell's child would outlive the kill).
        var (program, arguments) = OperatingSystem.IsWindows()
            ? ("powershell.exe", new[] { "-NoProfile", "-NonInteractive", "-Command", "[Console]::Error.WriteLine('Enter passphrase'); Start-Sleep 30" })
            : ("/bin/sh", new[] { "-c", "echo 'Enter passphrase' >&2; exec sleep 30" });
        var options = new HerdrConnectionOptions { HandshakeTimeout = TimeSpan.FromSeconds(3) };

        var failure = await Assert.ThrowsAsync<HerdrCommandException>(() =>
            HerdrConnection.ConnectAsync(new HcConnectTransport(program, arguments), options, cancellationToken: TestContext.Current.CancellationToken)
                .WaitAsync(Timeout, TestContext.Current.CancellationToken));

        Assert.Null(failure.ExitCode);
        Assert.Equal("Enter passphrase", failure.Output.Trim());
    }
}
