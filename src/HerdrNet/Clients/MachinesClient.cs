using HerdrNet.Model;
using HerdrNet.Serialization;

namespace HerdrNet;

/// <summary>Machines: other cores this core reaches; their terminals are addressed <c>machine/t7</c>.</summary>
public sealed class MachinesClient
{
    readonly HerdrConnection _connection;

    internal MachinesClient(HerdrConnection connection) => _connection = connection;

    /// <summary>The machines this core has added, and their state.</summary>
    public Task<MachineListResult> ListAsync(CancellationToken cancellationToken = default) =>
        _connection.CallAsync(HerdrMethods.MachineList, new EmptyParams(), HerdrJsonContext.Default.EmptyParams, HerdrJsonContext.Default.MachineListResult, cancellationToken);

    /// <summary>
    /// Asks this core to dial an added machine again now, and returns its line as it stands after the
    /// attempt (the core's own retry policy and what dialling does on the other side are not documented).
    /// </summary>
    public Task<MachineView> ConnectAsync(string machine, CancellationToken cancellationToken = default) =>
        _connection.CallAsync(HerdrMethods.MachineConnect, new MachineParams(machine), HerdrJsonContext.Default.MachineParams, HerdrJsonContext.Default.MachineView, cancellationToken);

    /// <summary>
    /// Adds another machine: the core dials it, checks that hc answers there and keeps it under a name.
    /// Refused as <c>name_taken</c>, <c>already_added</c>, <c>unreachable</c>, <c>hc_missing</c> or
    /// <c>incompatible</c> (<see cref="HerdrErrorKinds"/>), with nothing kept.
    /// </summary>
    public Task<AddedMachine> AddAsync(MachineAddOptions options, CancellationToken cancellationToken = default) =>
        _connection.CallAsync(HerdrMethods.MachineAdd,
            new MachineAddParams(options.Target, options.Via, options.Name, options.Session, options.Temporary ? true : null),
            HerdrJsonContext.Default.MachineAddParams, HerdrJsonContext.Default.AddedMachine, cancellationToken);

    /// <summary>Forgets an added machine; its terminals keep running there. Refused as <c>machine_unknown</c>.</summary>
    public Task<RemoveResult> RemoveAsync(string machine, CancellationToken cancellationToken = default) =>
        _connection.CallAsync(HerdrMethods.MachineRm, new MachineParams(machine), HerdrJsonContext.Default.MachineParams, HerdrJsonContext.Default.RemoveResult, cancellationToken);

    /// <summary>
    /// Runs one program without a terminal, on the core's computer or on <see cref="ExecOptions.On"/>, and
    /// returns its exit code and exactly what it wrote. A nonzero exit or a timeout is a result, not an error.
    /// </summary>
    public Task<ExecResult> ExecAsync(ExecOptions options, CancellationToken cancellationToken = default) =>
        _connection.CallAsync(HerdrMethods.MachineExec,
            new ExecParams(options.Argv, options.Line, options.Cwd, options.Env, options.Input, options.On, options.Timeout?.TotalSeconds),
            HerdrJsonContext.Default.ExecParams, HerdrJsonContext.Default.ExecResult, cancellationToken);
}
