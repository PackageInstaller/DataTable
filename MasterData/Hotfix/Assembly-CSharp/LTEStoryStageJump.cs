using System.Xml;

public class LTEStoryStageJump : LevelTriggerEventBase
{
	public int jump_id;

	public int AvgPlot_id;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 26.ToString());
		PLDPOFHAAMB.SetAttribute("jump_id", jump_id.ToString());
		PLDPOFHAAMB.SetAttribute("AvgPlot_id", AvgPlot_id.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eStoryStageJump;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		jump_id = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "jump_id");
		AvgPlot_id = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "AvgPlot_id");
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 19.ToString());
		string text = jump_id.ToString();
		text = text + "|" + AvgPlot_id;
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}
}
