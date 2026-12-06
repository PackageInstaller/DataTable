using System.Xml;

public class LTEExtraBonusView : LevelTriggerEventBase
{
	public long HintId;

	public float FoucusTime;

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int num = int.Parse(JJFCCPGGFEN.GetAttribute("type"));
		HintId = long.Parse(JJFCCPGGFEN.GetAttribute("HintId"));
		FoucusTime = float.Parse(JJFCCPGGFEN.GetAttribute("FoucusTime"));
		if (num == (int)GJPJBIGBCKM)
		{
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 48.ToString());
		JJFCCPGGFEN.SetAttribute("args", $"{HintId};{FoucusTime}");
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("HintId", HintId.ToString());
		PLDPOFHAAMB.SetAttribute("FoucusTime", FoucusTime.ToString());
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 56.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eExtraBonusView;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
