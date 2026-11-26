namespace Azur.Gameplay.WorldPlayable.FleeRun;

public struct FleeRunInitData
{
	public FleeRunTagData tagData;

	public FleeRunCameraAnimData cameraAnimData;

	public FleeRunCameraShakeData cameraShakeData;

	public PlayableIndicatorData indicatorData;

	public string defaultTimelineName;

	public string doorTimelineName;

	public string gateOpenState;

	public string gateClosingState;

	public string gateOpeningState;

	public string rockRingIdleState;

	public string rockRingRotateState;

	public string waterUpState;

	public string waterResetIdleState;

	public int elementIdRockFallHit;

	public FleeRunSFXData sfxData;
}
