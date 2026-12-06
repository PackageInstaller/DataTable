using System.Xml;
using UnityEngine;

public class LTE_S2M_CastDelayAbility : LevelTriggerEventBase
{
	public int SkillId;

	public int SelectTargetMethod;

	public int HintId;

	public bool GodStage;

	public int BindEnemyGroupId;

	[HideInInspector]
	public int Init_GroupId;

	[HideInInspector]
	public EnemyGroup BindGroup;

	public int CastCount;

	public uint TimelineShow;

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eTriggerBattleSkillWarningGuildwar;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 72.ToString());
		PLDPOFHAAMB.SetAttribute("skill_id", SkillId.ToString());
		PLDPOFHAAMB.SetAttribute("select_target_method", SelectTargetMethod.ToString());
		PLDPOFHAAMB.SetAttribute("hint_Id", HintId.ToString());
		PLDPOFHAAMB.SetAttribute("bind_enemy_group_id", FENPOMFHJHH().ToString());
		PLDPOFHAAMB.SetAttribute("cast_count", CastCount.ToString());
		PLDPOFHAAMB.SetAttribute("timeline_show", TimelineShow.ToString());
		PLDPOFHAAMB.SetAttribute("god_stage", GodStage.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		SkillId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "skill_id");
		SelectTargetMethod = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "select_target_method");
		HintId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "hint_Id");
		BindEnemyGroupId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "bind_enemy_group_id");
		CastCount = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "cast_count");
		TimelineShow = BKMHGHJGIKD.ANLAFJGPLMP(JJFCCPGGFEN, "timeline_show");
		GodStage = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "god_stage");
		Init_GroupId = BindEnemyGroupId;
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 69.ToString());
		string text = SkillId.ToString();
		text = text + "|" + SelectTargetMethod;
		text = text + "|" + HintId;
		text = text + "|" + FENPOMFHJHH();
		text = text + "|" + CastCount;
		text = text + "|" + TimelineShow;
		text = text + "|" + (GodStage ? "1" : "0");
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	private int FENPOMFHJHH()
	{
		int num = ((BindGroup != null) ? BindGroup.GroupID : (BindEnemyGroupId % 1000));
		if (num != 0)
		{
			return (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + num;
		}
		return 0;
	}
}
