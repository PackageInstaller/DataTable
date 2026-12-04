namespace IQIGame.Rendering.InstancedObjects;

internal struct InstanceCutoutRecord
{
	public InstanceHandle Handle;

	public int DefinitionIndex;

	public InstancePose Pose;

	public float CutoutNormalRange;

	public byte Visible;
}
