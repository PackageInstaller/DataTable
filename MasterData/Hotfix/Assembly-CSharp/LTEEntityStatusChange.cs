using System.Xml;

public class LTEEntityStatusChange : LevelTriggerEventBase
{
	public enum HIGEOHFAMNJ
	{
		Stay,
		Die,
		TransPort
	}

	public enum MHNFPKHKDNI
	{
		Normal,
		Front,
		Back,
		Left,
		Right
	}

	public uint SelectGridPoint;

	public uint TargetGridPoint;

	public HIGEOHFAMNJ m_ChangeType;

	public MHNFPKHKDNI m_FaceType;

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eEntityStatusChange;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 39.ToString());
		string text = SelectGridPoint.ToString();
		text = text + "|" + (int)m_ChangeType;
		text = text + "|" + TargetGridPoint;
		text += $"|{(int)m_FaceType}";
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		SelectGridPoint = BKMHGHJGIKD.ANLAFJGPLMP(JJFCCPGGFEN, "BornGridPoint");
		TargetGridPoint = BKMHGHJGIKD.ANLAFJGPLMP(JJFCCPGGFEN, "PresetGunId");
		m_ChangeType = (HIGEOHFAMNJ)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "m_ChangeType");
		m_FaceType = (MHNFPKHKDNI)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "m_FaceType");
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 47.ToString());
		PLDPOFHAAMB.SetAttribute("BornGridPoint", SelectGridPoint.ToString());
		PLDPOFHAAMB.SetAttribute("PresetGunId", TargetGridPoint.ToString());
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int changeType = (int)m_ChangeType;
		pLDPOFHAAMB.SetAttribute("m_ChangeType", changeType.ToString());
		XmlElement pLDPOFHAAMB2 = PLDPOFHAAMB;
		changeType = (int)m_FaceType;
		pLDPOFHAAMB2.SetAttribute("m_FaceType", changeType.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
