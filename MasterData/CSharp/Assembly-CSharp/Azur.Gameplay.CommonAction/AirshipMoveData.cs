namespace Azur.Gameplay.CommonAction;

public class AirshipMoveData : CommonActionDataBase
{
	public EAirshipMoveType moveType = EAirshipMoveType.NormalMove;

	public float acceleration;

	public float targetSpeed;

	public float rotationSpeed;

	public float approachDistanceThreshold;

	public bool shouldDecelerate;

	public float translateAcceleration;

	public float translateSpeed;

	public bool isDeploy;

	public float wingsStateChangeTime;

	protected override void OnSaveAsset()
	{
	}

	protected override bool OnGetEditorDirty()
	{
		return true;
	}
}
