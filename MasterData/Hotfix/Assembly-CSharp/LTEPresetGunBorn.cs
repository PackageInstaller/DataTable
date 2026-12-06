using System.Xml;

public class LTEPresetGunBorn : LevelTriggerEventBase
{
	public enum LOBFGKOFHJG
	{
		Front,
		Back,
		Left,
		Right
	}

	public uint BornGridPoint;

	public uint PresetGunId;

	public LOBFGKOFHJG GunDirection;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 48.ToString());
		PLDPOFHAAMB.SetAttribute("BornGridPoint", BornGridPoint.ToString());
		PLDPOFHAAMB.SetAttribute("PresetGunId", PresetGunId.ToString());
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int gunDirection = (int)GunDirection;
		pLDPOFHAAMB.SetAttribute("GunDirection", gunDirection.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		BornGridPoint = BKMHGHJGIKD.ANLAFJGPLMP(JJFCCPGGFEN, "BornGridPoint");
		PresetGunId = BKMHGHJGIKD.ANLAFJGPLMP(JJFCCPGGFEN, "PresetGunId");
		GunDirection = (LOBFGKOFHJG)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "GunDirection");
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 40.ToString());
		string text = BornGridPoint.ToString();
		text = text + "|" + PresetGunId;
		text = text + "|" + (int)GunDirection;
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.ePresetGunBorn;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
