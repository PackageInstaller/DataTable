namespace AzurEngine.Streamix.Debug;

public struct PipelineTraceResult
{
	public StreamixPipelinePhase Phase;

	public DiagnosticStatus Status;

	public string Detail;

	public bool IsHealthy
	{
		get
		{
			if (Status != DiagnosticStatus.Ok && Status != DiagnosticStatus.Info)
			{
				return Status == DiagnosticStatus.Warn;
			}
			return true;
		}
	}
}
