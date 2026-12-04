using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_AddBuff : SkillTrigger
{
	private int _buffID;

	private int _tag;

	private bool _selfAdd;

	private bool _selfTarget;

	private ETargetRelation _makerRelation;

	private ETargetRelation _targetRelation;

	private bool _selectMaker;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.AddBuff;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_AddBuff_ConfigData skillTrigger_AddBuff_ConfigData)
		{
			_buffID = skillTrigger_AddBuff_ConfigData.buffID;
			_tag = skillTrigger_AddBuff_ConfigData.tag;
			_selfAdd = skillTrigger_AddBuff_ConfigData.selfAdd;
			_selfTarget = skillTrigger_AddBuff_ConfigData.selfTarget;
			_makerRelation = skillTrigger_AddBuff_ConfigData.makerRelation;
			_targetRelation = skillTrigger_AddBuff_ConfigData.targetRelation;
			_selectMaker = skillTrigger_AddBuff_ConfigData.selectMaker;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<BuffHandler, int>(EBattleTriggerType.Battle_AddBuff, OnEvent);
	}

	private void OnEvent(BuffHandler buff, int expectedGuid)
	{
		if (buff == null || expectedGuid == 0 || buff.guid != expectedGuid || buff.target == null)
		{
			return;
		}
		BuffComponent maker = buff.maker;
		BuffComponent target = buff.target;
		int buffID = buff.buffID;
		if ((_selectMaker && maker == null) || (_buffID > 0 && _buffID != buffID))
		{
			return;
		}
		CfgBuff cfgBuff = TableCenter.buff.Get(buff.buffID);
		if (cfgBuff == null || (_tag > 0 && !cfgBuff.Tag.Contains(_tag)))
		{
			return;
		}
		if (_makerRelation != ETargetRelation.None)
		{
			if (maker == null)
			{
				return;
			}
			ETargetRelation eTargetRelation = BattleUtil.CheckRelation(executor, maker.unit);
			if ((_makerRelation & eTargetRelation) == 0)
			{
				return;
			}
		}
		if (_targetRelation != ETargetRelation.None)
		{
			ETargetRelation eTargetRelation2 = BattleUtil.CheckRelation(executor, target.unit);
			if ((_targetRelation & eTargetRelation2) == 0)
			{
				return;
			}
		}
		if ((!_selfAdd || (maker != null && maker.unit == skill.executor)) && (!_selfTarget || (target != null && target.unit == skill.executor)))
		{
			SelectParam selectParam = ClassPool.Get<SelectParam>();
			selectParam.unit = (_selectMaker ? maker.unit : target.unit);
			selectParam.pos = selectParam.unit.pos;
			OnTrigger(selectParam, (target.unit.guid, expectedGuid));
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
