using AzurEngine.Streamix.Archetype;

namespace AzurEngine.Streamix.Debug;

public struct LodDiagnostic
{
	public float DistanceToCamera;

	public float ObjectSize;

	public float CameraRatio;

	public float CameraAngleTan;

	public float LodBias;

	public int CurrentLod;

	public int RequiredLod;

	public float[] DistanceThresholds;

	public LodLoadState[] LodLoadStates;

	public string TransitionBlockedReason;
}
