using System.Xml;

public class LTECommunicationRelay : LevelTriggerEventBase
{
	public StageSide ChangeToStageSide;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		//IL_0012: Invalid comparison between Unknown and F8
		if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
		{
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0017: Stack underflow*/ < 8.546654594557464E-47)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0017: Unknown opcode: 0xBF*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ < /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0017: Unknown opcode: 0xBF*/;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		gameObject.name = "通信中继点事件";
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eCommunicationRelay;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 39.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
