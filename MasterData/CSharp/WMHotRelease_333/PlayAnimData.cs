public class PlayAnimData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private AnimState _animState;

	private float _duration;

	public void Init(BaseUnitCtrl unit, AnimState animState)
	{
		_unit = unit;
		_animState = animState;
	}

	public void InitDuration(float duration)
	{
		_duration = duration;
		HadDuration = true;
	}

	public override void OnPerform()
	{
		if (_duration > 0.001f)
		{
			if (_animState != AnimState.none)
			{
				_unit.view.PlayAnim(_animState);
				WMTimer.Delay(_duration, () =>
				{
					HadDuration = false;
				});
			}
			else
			{
				HadDuration = false;
			}
		}
		else
		{
			_unit.view.PlayAnim(_animState);
			HadDuration = false;
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_animState = AnimState.none;
		_duration = 0f;
		HadDuration = false;
	}

	public static void RawPlayUnitAnim(PerformData data, BaseUnitCtrl unit, AnimState animState, bool setDefultAnim = true)
	{
		PlayAnimData battleData = BattleDataPool.Inst.GetBattleData<PlayAnimData>();
		battleData.Init(unit, animState);
		if (setDefultAnim)
		{
			unit.view.SetDefaultAnim(animState);
		}
		data.AppendPerform(battleData);
	}

	public static void RawPlayUnitAnimWithDuration(PerformData data, BaseUnitCtrl unit, AnimState animState, float duration, int insertIndex)
	{
		PlayAnimData battleData = BattleDataPool.Inst.GetBattleData<PlayAnimData>();
		battleData.Init(unit, animState);
		battleData.InitDuration(duration);
		data.InsertPerform(battleData, insertIndex);
	}
}
