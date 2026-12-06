using System.Collections.Generic;

public class Skill45280 : PassiveSkillCtrl
{
	private int _range;

	private int _subPercent;

	private SkillEventListener _skillEventListener;

	private List<int> _sisterIds = new List<int> { 60032, 60033, 60034, 60039, 60040, 60041 };

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_range = int.Parse(_skill.skBase.SkillParameter[0]);
		_subPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 10);
		_skillEventListener.RawAddListener(performData, 43);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 10);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn != _unit.model.unitForce)
		{
			return;
		}
		BaseUnitCtrl baseUnitCtrl = null;
		BaseUnitCtrl baseUnitCtrl2 = null;
		BaseUnitCtrl baseUnitCtrl3 = null;
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(_unit, _range);
		surroundingUnits.Add(_unit);
		foreach (BaseUnitCtrl item in surroundingUnits)
		{
			if ((item.model.cardId == 60032 || item.model.cardId == 60039) && !item.model.IsDead)
			{
				baseUnitCtrl = item;
			}
			else if ((item.model.cardId == 60033 || item.model.cardId == 60040) && !item.model.IsDead)
			{
				baseUnitCtrl2 = item;
			}
			else if ((item.model.cardId == 60034 || item.model.cardId == 60041) && !item.model.IsDead)
			{
				baseUnitCtrl3 = item;
			}
		}
		if (baseUnitCtrl != null && baseUnitCtrl2 != null && baseUnitCtrl3 != null)
		{
			RawAddBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, baseUnitCtrl, _skill.skBase.BuffData.get_Item(0));
			RawAddBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, baseUnitCtrl2, _skill.skBase.BuffData.get_Item(0));
			RawAddBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, baseUnitCtrl3, _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (!_sisterIds.Contains(beforeDamageParam.Target.model.cardId) || !DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (unitCtrl == null)
		{
			return;
		}
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		float num = previewUnit.AttributeDic.get_Item(AttributeType.Destroy);
		if (!(num <= (float)(int)beforeDamageParam.Target.model.Defense))
		{
			List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(_unit, _range);
			surroundingUnits.Add(_unit);
			if (surroundingUnits.Contains(beforeDamageParam.Target))
			{
				previewUnit.DamageChangePercent -= _subPercent;
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
