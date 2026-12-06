using System.Xml;

public class LTBTimeScaleChange : LevelTriggerEventBase
{
	public JNNDBFGGBAM TimeScaleChangeType;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 65.ToString());
		JJFCCPGGFEN.SetAttribute("args", $"{(int)TimeScaleChangeType}");
		return true;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eChangeTimeScale;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int num = int.Parse(JJFCCPGGFEN.GetAttribute("type"));
		TimeScaleChangeType = (JNNDBFGGBAM)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "TimeScaleChangeType");
		if (num == (int)GJPJBIGBCKM)
		{
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int timeScaleChangeType = (int)TimeScaleChangeType;
		pLDPOFHAAMB.SetAttribute("TimeScaleChangeType", timeScaleChangeType.ToString());
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 68.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
