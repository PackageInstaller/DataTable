using System.Xml;

public class LTEStoryStageAutoFight : LevelTriggerEventBase
{
	public bool AutoFight;

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eStoryStageAutoFight;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 20.ToString());
		string value = $"{AutoFight}";
		JJFCCPGGFEN.SetAttribute("args", value);
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) == 27)
		{
			AutoFight = bool.Parse(JJFCCPGGFEN.GetAttribute("is_auto"));
			mEventData = new ABGBPOFKNJA();
			mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eStoryStageAutoFight;
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 27.ToString());
		PLDPOFHAAMB.SetAttribute("is_auto", AutoFight.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
