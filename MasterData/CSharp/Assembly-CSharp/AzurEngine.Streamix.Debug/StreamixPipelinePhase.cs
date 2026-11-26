namespace AzurEngine.Streamix.Debug;

public enum StreamixPipelinePhase : byte
{
	TransformUpdate,
	CullingSync,
	CullingUpdate,
	LodEvaluate,
	VisResolve,
	VisApply,
	PropFlush,
	Draw
}
