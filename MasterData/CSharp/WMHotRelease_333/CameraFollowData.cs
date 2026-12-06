public class CameraFollowData : BattlePerformData
{
	public BaseUnitCtrl Target;

	public CameraFollowData()
	{
		HadDuration = true;
	}

	public override void OnPerform()
	{
		GameCamera.inst.LookAtSmooth(Target.transform.position, () =>
		{
			WMTimer.Delay(0.5f, () =>
			{
				HadDuration = false;
			});
		});
	}

	public override void Clear()
	{
		base.Clear();
		Target = null;
		HadDuration = true;
	}
}
