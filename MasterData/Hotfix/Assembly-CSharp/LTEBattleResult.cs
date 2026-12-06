using System.Xml;

public class LTEBattleResult : LevelTriggerEventBase
{
	public DEOKFJNJEMK stageResult;

	public uint stageResultInfo;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 7.ToString());
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int num = (int)stageResult;
		pLDPOFHAAMB.SetAttribute("stage_result", num.ToString());
		PLDPOFHAAMB.SetAttribute("stage_result_info", stageResultInfo.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eBattleResult;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		int num = 0;
		if (stageResult == DEOKFJNJEMK.eStageWin)
		{
			num = 3;
		}
		if (stageResult == DEOKFJNJEMK.eStageFailed)
		{
			num = 4;
		}
		if (stageResult == DEOKFJNJEMK.eStageOver)
		{
			num = 5;
		}
		JJFCCPGGFEN.SetAttribute("func", num.ToString());
		string value = stageResultInfo.ToString() ?? "";
		JJFCCPGGFEN.SetAttribute("args", value);
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) == (int)GJPJBIGBCKM)
		{
			if (JJFCCPGGFEN.HasAttribute("is_win"))
			{
				bool flag = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "is_win");
				stageResult = ((!flag) ? DEOKFJNJEMK.eStageFailed : DEOKFJNJEMK.eStageWin);
			}
			else
			{
				stageResult = (DEOKFJNJEMK)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "stage_result");
			}
			if (JJFCCPGGFEN.HasAttribute("stage_result_info"))
			{
				stageResultInfo = BKMHGHJGIKD.ANLAFJGPLMP(JJFCCPGGFEN, "stage_result_info");
			}
			mEventData = new ABGBPOFKNJA();
			mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eBattleResult;
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}
}
