using System.Xml;

public class LTECameraControl : LevelTriggerEventBase
{
	public bool IsImmediately;

	public bool IgnoreIfStageCleared;

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int num = int.Parse(JJFCCPGGFEN.GetAttribute("type"));
		IsImmediately = bool.Parse(JJFCCPGGFEN.GetAttribute("IsImmediately"));
		string attribute = JJFCCPGGFEN.GetAttribute("IgnoreIfStageCleared");
		if (!string.IsNullOrWhiteSpace(attribute))
		{
			IgnoreIfStageCleared = bool.Parse(attribute);
		}
		if (num == (int)GJPJBIGBCKM)
		{
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eCameraControl;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 62.ToString());
		PLDPOFHAAMB.SetAttribute("IsImmediately", IsImmediately.ToString());
		PLDPOFHAAMB.SetAttribute("IgnoreIfStageCleared", IgnoreIfStageCleared.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 56.ToString());
		JJFCCPGGFEN.SetAttribute("args", IsImmediately + "," + IgnoreIfStageCleared);
		return true;
	}
}
