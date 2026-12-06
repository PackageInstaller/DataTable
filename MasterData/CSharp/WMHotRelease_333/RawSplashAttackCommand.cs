public class RawSplashAttackCommand : RawPerformCommand
{
	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _target;

	private int _forcePercent = 100;

	private bool _needTimelineEvent;

	private bool _donotRefresAttacker;

	private string _splashHitEffect = string.Empty;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, int forcePercent, bool needTimelineEvent, string splashHitEffect)
	{
		RawSplashAttackCommand battleData = BattleDataPool.Inst.GetBattleData<RawSplashAttackCommand>();
		battleData.Init(attacker, target, forcePercent, needTimelineEvent, splashHitEffect);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, bool needTimelineEvent, string splashHitEffect)
	{
		RawSplashAttackCommand battleData = BattleDataPool.Inst.GetBattleData<RawSplashAttackCommand>();
		battleData.Init(attacker, target, 100, needTimelineEvent, splashHitEffect);
		battleData._donotRefresAttacker = true;
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, int forcePercent, bool needTimelineEvent, string splashHitEffect)
	{
		_attacker = attacker;
		_target = target;
		_forcePercent = forcePercent;
		_needTimelineEvent = needTimelineEvent;
		_splashHitEffect = splashHitEffect;
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_target = null;
		_forcePercent = 100;
		_needTimelineEvent = false;
		_donotRefresAttacker = false;
	}

	public override void PreExcute(PerformData performData)
	{
		if (!_donotRefresAttacker)
		{
			PreviewUnit previewUnit = performData.PreviewUnits.get_Item(_attacker.model.dynamicId);
			previewUnit.RefreshAttribute(_attacker);
			previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)_forcePercent);
		}
		if (!string.IsNullOrEmpty(_splashHitEffect))
		{
			string timelineEvent = string.Empty;
			if (_needTimelineEvent)
			{
				timelineEvent = "hitSplash";
			}
			RawShowEffectCommand.CreateAndExcute(performData, _attacker, _target, _splashHitEffect, timelineEvent);
		}
		string timelineEvent2 = string.Empty;
		if (_needTimelineEvent)
		{
			timelineEvent2 = "damageSplash";
		}
		DamageCheck.DamageDataWithoutPreviewUnit(performData, _attacker, _target, DamageType.Splash, timelineEvent2);
	}
}
