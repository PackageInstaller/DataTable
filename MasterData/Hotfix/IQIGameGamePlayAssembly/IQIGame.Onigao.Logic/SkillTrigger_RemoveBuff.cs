using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_RemoveBuff : SkillTrigger
{
	private int _buffID;

	private int _tag;

	private ETargetRelation _makerRelation;

	private ETargetRelation _targetRelation;

	private bool _selectMaker;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.RemoveBuff;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_RemoveBuff_ConfigData skillTrigger_RemoveBuff_ConfigData)
		{
			_buffID = skillTrigger_RemoveBuff_ConfigData.buffID;
			_tag = skillTrigger_RemoveBuff_ConfigData.tag;
			_makerRelation = skillTrigger_RemoveBuff_ConfigData.makerRelation;
			_targetRelation = skillTrigger_RemoveBuff_ConfigData.targetRelation;
			_selectMaker = skillTrigger_RemoveBuff_ConfigData.selectMaker;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<BuffHandler, int>(EBattleTriggerType.Battle_RemoveBuff, OnRemove);
		AddListener<int, int, int>(EBattleTriggerType.Battle_DestroyBuff, OnDestroy);
	}

	private void OnDestroy(int buffId, int maker, int target)
	{
		OnEvent(buffId, maker, target);
	}

	private void OnRemove(BuffHandler buff, int expectedGuid)
	{
		if (buff != null && expectedGuid != 0 && buff.guid == expectedGuid)
		{
			OnEvent(buff.buffID, buff.maker?.unit.guid ?? 0, buff.target?.unit.guid ?? 0);
		}
	}

	private void OnEvent(int buffId, int maker, int target)
	{
		if (buffId <= 0)
		{
			return;
		}
		BattleUnitController unitCtrl = executor.battle.playCtrl.unitCtrl;
		Unit unit = unitCtrl.GetUnit(maker);
		Unit unit2 = unitCtrl.GetUnit(target);
		if (_buffID > 0 && _buffID != buffId)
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
			if (unit2 == null)
			{
				return;
			}
			ETargetRelation eTargetRelation2 = BattleUtil.CheckRelation(executor, unit2);
			if ((_targetRelation & eTargetRelation2) == 0)
			{
				return;
			}
		}
		SelectParam selectParam = ClassPool.Get<SelectParam>();
		selectParam.unit = (_selectMaker ? unit : unit2);
		selectParam.pos = selectParam.unit?.pos ?? ((LVector2)LVector3.zero);
		OnTrigger(selectParam);
		ClassPool.Put(selectParam);
	}

	public override void OnReset()
	{
		base.OnReset();
		_buffID = 0;
		_tag = 0;
		_makerRelation = ETargetRelation.None;
		_targetRelation = ETargetRelation.None;
		_selectMaker = false;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
