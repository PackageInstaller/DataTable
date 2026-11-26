namespace AzurEngine.Streamix.Debug;

public struct InstanceDiagnosticReport
{
	public HandleDiagnostic Handle;

	public PipelineTraceResult[] Phases;

	public LodDiagnostic Lod;

	public PropertyDiagnostic Property;

	public CullingSnapshot Culling;

	public int EntryId;

	public int ArchetypeId;

	public string Name;

	public bool ShouldDraw;
}
