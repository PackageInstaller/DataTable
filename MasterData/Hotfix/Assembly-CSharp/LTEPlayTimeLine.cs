using System;
using System.Xml;

public class LTEPlayTimeLine : LevelTriggerEventBase
{
	public int EnemyGroupID;

	public int EnemyElementID;

	public string TimelineNodeName;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 29.ToString());
		long num = LLDKCAAJPLP.OPALACLJDIA * 1000 + EnemyGroupID;
		JJFCCPGGFEN.SetAttribute("args", $"{num}|{EnemyElementID}|{TimelineNodeName}");
		if (EnemyGroupID == 0 || EnemyElementID == 0 || string.IsNullOrEmpty(TimelineNodeName))
		{
			throw new Exception("[触发事件的名称]有参数为空，请检查");
		}
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 36.ToString());
		PLDPOFHAAMB.SetAttribute("enemy_gourp_id", EnemyGroupID.ToString());
		PLDPOFHAAMB.SetAttribute("enemy_element_id", EnemyElementID.ToString());
		PLDPOFHAAMB.SetAttribute("timeline_node_name", TimelineNodeName);
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eEnemyTimelineShow;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) == (int)GJPJBIGBCKM)
		{
			EnemyGroupID = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "enemy_gourp_id");
			EnemyElementID = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "enemy_element_id");
			TimelineNodeName = BKMHGHJGIKD.FEGBNMBHLLI(JJFCCPGGFEN, "timeline_node_name");
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}
}
