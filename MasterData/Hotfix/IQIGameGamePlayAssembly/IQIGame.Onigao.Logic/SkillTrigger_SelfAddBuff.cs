using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_SelfAddBuff : SkillTrigger
{
	public int buffID;

	public int tag;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.SelfAddBuff;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_SelfAddBuff_ConfigData skillTrigger_SelfAddBuff_ConfigData)
		{
			buffID = skillTrigger_SelfAddBuff_ConfigData.buffID;
			tag = skillTrigger_SelfAddBuff_ConfigData.tag;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<BuffHandler, int>(EBattleTriggerType.Battle_AddBuff, OnEvent);
	}

	private void OnEvent(BuffHandler rBuffHandler, int expectedGuid)
	{
		if (rBuffHandler == null || expectedGuid == 0 || rBuffHandler.guid != expectedGuid || rBuffHandler.target == null)
		{
			return;
		}
		BuffComponent target = rBuffHandler.target;
		int num = rBuffHandler.buffID;
		if (target.unit.guid == executor.guid && (buffID <= 0 || buffID == num))
		{
			CfgBuff cfgBuff = TableCenter.buff.Get(buffID);
			if (cfgBuff != null && (tag <= 0 || cfgBuff.Tag.Contains(tag)))
			{
				SelectParam selectParam = ClassPool.Get<SelectParam>();
				selectParam.unit = skill.executor;
				selectParam.pos = selectParam.unit.pos;
				OnTrigger(selectParam, (target.unit.guid, expectedGuid));
				ClassPool.Put(selectParam);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		buffID = 0;
		tag = 0;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
