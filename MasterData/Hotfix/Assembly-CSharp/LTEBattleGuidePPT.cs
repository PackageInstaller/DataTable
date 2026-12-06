using System.Xml;

public class LTEBattleGuidePPT : LevelTriggerEventBase
{
	public bool Iswithdraw;

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int num = int.Parse(JJFCCPGGFEN.GetAttribute("type"));
		if (JJFCCPGGFEN.HasAttribute("Iswithdraw"))
		{
			Iswithdraw = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "Iswithdraw");
		}
		if (num == (int)GJPJBIGBCKM)
		{
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eBattleGuidePPT;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 23.ToString());
		JJFCCPGGFEN.SetAttribute("args", $"{Iswithdraw}");
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 30.ToString());
		PLDPOFHAAMB.SetAttribute("Iswithdraw", Iswithdraw.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
