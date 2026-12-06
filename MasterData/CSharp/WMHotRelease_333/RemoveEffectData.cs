public class RemoveEffectData : BattlePerformData
{
	private BaseUnitCtrl _target;

	private bool _coverEffect;

	public void Init(BaseUnitCtrl target, bool coverEffect)
	{
		_target = target;
		_coverEffect = coverEffect;
	}

	public override void OnPerform()
	{
		if (_coverEffect)
		{
			_target.view.HideCoverEff();
		}
	}

	public override void Clear()
	{
		base.Clear();
		_target = null;
		_coverEffect = false;
	}
}
