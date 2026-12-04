using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_AddBuffAfter : SkillTrigger
{
	private int _buffID;

	private int _tag;

	private bool _selfAdd;

	private bool _selfTarget;

	private ETargetRelation _makerRelation;

	private ETargetRelation _targetRelation;

	private bool _selectMaker;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.AddBuffAfter;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_AddBuffAfter_ConfigData skillTrigger_AddBuffAfter_ConfigData)
		{
			_buffID = skillTrigger_AddBuffAfter_ConfigData.buffID;
			_tag = skillTrigger_AddBuffAfter_ConfigData.tag;
			_selfAdd = skillTrigger_AddBuffAfter_ConfigData.selfAdd;
			_selfTarget = skillTrigger_AddBuffAfter_ConfigData.selfTarget;
			_makerRelation = skillTrigger_AddBuffAfter_ConfigData.makerRelation;
			_targetRelation = skillTrigger_AddBuffAfter_ConfigData.targetRelation;
			_selectMaker = skillTrigger_AddBuffAfter_ConfigData.selectMaker;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<int, int, int, int>(EBattleTriggerType.Battle_AddBuffAfter, OnEvent);
	}

	private void OnEvent(int buffId, int maker, int target, int buffGuid)
	{
		if (buffId <= 0 || target == 0 || buffGuid == 0)
		{
			return;
		}
		BattleUnitController unitCtrl = executor.battle.playCtrl.unitCtrl;
		Unit unit = unitCtrl.GetUnit(maker);
		Unit unit2 = unitCtrl.GetUnit(target);
		if (unit2 == null || (_selectMaker && unit == null) || (_buffID > 0 && _buffID != buffId))
		{
			return;
		}
		CfgBuff cfgBuff = TableCenter.buff.Get(buffId);
		if (cfgBuff == null || (_tag > 0 && !cfgBuff.Tag.Contains(_tag)))
		{
			return;
		}
		if (_makerRelation != ETargetRelation.None)
		{
			if (unit == null)
			{
				return;
			}
			ETargetRelation eTargetRelation = BattleUtil.CheckRelation(executor, unit);
			if ((_makerRelation & eTargetRelation) == 0)
			{
				return;
			}
		}
		if (_targetRelation != ETargetRelation.None)
		{
			ETargetRelation eTargetRelation2 = BattleUtil.CheckRelation(executor, unit2);
			if ((_targetRelation & eTargetRelation2) == 0)
			{
				return;
			}
		}
		if ((!_selfAdd || unit == skill.executor) && (!_selfTarget || unit2 == skill.executor))
		{
			SelectParam selectParam = ClassPool.Get<SelectParam>();
			selectParam.unit = (_selectMaker ? unit : unit2);
			selectParam.pos = selectParam.unit.pos;
			OnTrigger(selectParam, (target, buffGuid));
			ClassPool.Put(selectParam);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_buffID = 0;
		_tag = 0;
		_selfAdd = false;
		_selfTarget = false;
		_makerRelation = ETargetRelation.None;
		_targetRelation = ETargetRelation.None;
		_selectMaker = false;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
