public class CameraFocusData : BattlePerformData
{
	public GridVector focusPos;

	public CameraFocusData()
	{
		HadDuration = true;
	}

	public override void OnPerformByEvent(string param)
	{
		GameCamera.inst.StopFollow();
		GameCamera.inst.LookAtSmooth(focusPos);
	}

	public override void OnPerform()
	{
		GameCamera.inst.StopFollow();
		GameCamera.inst.LookAtSmooth(MapGridLayout.inst.ToWorldPos(focusPos), () =>
		{
			WMTimer.Delay(0.2f, () =>
			{
				HadDuration = false;
			});
		});
	}

	public override void Clear()
	{
		base.Clear();
		focusPos = null;
		HadDuration = true;
	}
}
