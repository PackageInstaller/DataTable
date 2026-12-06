using System.Xml;

public class LTEChangeStep : LevelTriggerEventBase
{
	public int mStepId;

	public int mChangeType;

	public int mCounterId;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 55.ToString());
		PLDPOFHAAMB.SetAttribute("step_id", mStepId.ToString());
		PLDPOFHAAMB.SetAttribute("change_type", mChangeType.ToString());
		PLDPOFHAAMB.SetAttribute("counter_id", mCounterId.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		int num = 47;
		string text = $"{mStepId}|{mChangeType}|{mCounterId}";
		text = text.TrimEnd(',');
		JJFCCPGGFEN.SetAttribute("func", num.ToString());
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) == (int)GJPJBIGBCKM)
		{
			mEventData = new ABGBPOFKNJA();
			mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eChangeStep;
			mStepId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "step_id");
			mChangeType = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "change_type");
			mCounterId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "counter_id");
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eChangeStep;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
