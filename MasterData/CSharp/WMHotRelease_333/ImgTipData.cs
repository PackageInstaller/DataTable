public class ImgTipData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private ImgTipType _type;

	public void Init(BaseUnitCtrl unit, ImgTipType type)
	{
		PerformNeedWaitFinish = true;
		_unit = unit;
		_type = type;
	}

	public override void OnPerform()
	{
		_unit.tipCtrl.Show(_type);
		WMTimer.Delay(1f, () =>
		{
			PerformNeedWaitFinish = false;
			if (CallBackWaitFinish != null)
			{
				CallBackWaitFinish();
			}
		});
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_type = ImgTipType.None;
	}
}
