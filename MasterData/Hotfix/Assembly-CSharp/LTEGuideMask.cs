using System.Xml;

public class LTEGuideMask : LevelTriggerEventBase
{
	public int groupId;

	public bool PlayerControl;

	public bool Iswithdraw;

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) == (int)GJPJBIGBCKM)
		{
			if (JJFCCPGGFEN.HasAttribute("group_id"))
			{
				groupId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "group_id");
			}
			if (JJFCCPGGFEN.HasAttribute("player_control"))
			{
				PlayerControl = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "player_control");
			}
			if (JJFCCPGGFEN.HasAttribute("Iswithdraw"))
			{
				Iswithdraw = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "Iswithdraw");
			}
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eGuideMask;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 22.ToString());
		PLDPOFHAAMB.SetAttribute("group_id", groupId.ToString());
		PLDPOFHAAMB.SetAttribute("player_control", PlayerControl.ToString());
		PLDPOFHAAMB.SetAttribute("Iswithdraw", Iswithdraw.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 12.ToString());
		JJFCCPGGFEN.SetAttribute("args", groupId + "|" + PlayerControl + "|" + Iswithdraw);
		return true;
	}
}
