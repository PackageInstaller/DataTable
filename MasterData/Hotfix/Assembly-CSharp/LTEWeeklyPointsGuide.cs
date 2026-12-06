using System.Xml;

public class LTEWeeklyPointsGuide : LevelTriggerEventBase
{
	public int mSwitchType;

	public int mStepId;

	public bool mRepeatLimit;

	public int mTextType;

	public int mCounterId;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 64.ToString());
		PLDPOFHAAMB.SetAttribute("switch_type", mSwitchType.ToString());
		PLDPOFHAAMB.SetAttribute("step_id", mStepId.ToString());
		PLDPOFHAAMB.SetAttribute("repeat_limit", mRepeatLimit.ToString());
		PLDPOFHAAMB.SetAttribute("text_type", mTextType.ToString());
		PLDPOFHAAMB.SetAttribute("counter_id", mCounterId.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		int num = 58;
		string text = $"{mSwitchType}|{mStepId}|{mTextType}|{mCounterId}";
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
			mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eWeeklyPointsGuide;
			mSwitchType = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "switch_type");
			mStepId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "step_id");
			mTextType = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "text_type");
			mCounterId = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "counter_id");
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eWeeklyPointsGuide;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
