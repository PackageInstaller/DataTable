using System.Xml;

public class LTECinemaShow : LevelTriggerEventBase
{
	public string TimelineName = "";

	public bool IscanSkip;

	public bool IsPlayAfterStageFinsh;

	public bool DontHideModel;

	public bool SendGodCameraMsg;

	public bool EndWithOutMask;

	public bool StartWithOutMask;

	public float EndingMaskTime = 1.5f;

	public bool OngoingAutoCamera;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 35.ToString());
		JJFCCPGGFEN.SetAttribute("args", $"{TimelineName};{IscanSkip};{IsPlayAfterStageFinsh};{DontHideModel};{SendGodCameraMsg};" + $"{EndWithOutMask};{EndingMaskTime};{StartWithOutMask};{OngoingAutoCamera}");
		return true;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eCinemaShow;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("timelineName", TimelineName);
		PLDPOFHAAMB.SetAttribute("iscanSkip", IscanSkip.ToString());
		PLDPOFHAAMB.SetAttribute("IsPlayAfterStageFinsh", IsPlayAfterStageFinsh.ToString());
		PLDPOFHAAMB.SetAttribute("DontHideModel", DontHideModel.ToString());
		PLDPOFHAAMB.SetAttribute("SendGodCameraMsg", SendGodCameraMsg.ToString());
		PLDPOFHAAMB.SetAttribute("EndWithOutMask", EndWithOutMask.ToString());
		PLDPOFHAAMB.SetAttribute("StartWithOutMask", StartWithOutMask.ToString());
		PLDPOFHAAMB.SetAttribute("EndingMaskTime", EndingMaskTime.ToString());
		PLDPOFHAAMB.SetAttribute("OngoingAutoCamera", OngoingAutoCamera.ToString());
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 42.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int num = int.Parse(JJFCCPGGFEN.GetAttribute("type"));
		TimelineName = JJFCCPGGFEN.GetAttribute("timelineName");
		IscanSkip = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "iscanSkip");
		IsPlayAfterStageFinsh = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "IsPlayAfterStageFinsh");
		DontHideModel = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "DontHideModel");
		SendGodCameraMsg = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "SendGodCameraMsg");
		EndWithOutMask = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "EndWithOutMask");
		StartWithOutMask = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "StartWithOutMask");
		EndingMaskTime = BKMHGHJGIKD.EJGKDHBPJHO(JJFCCPGGFEN, "EndingMaskTime");
		OngoingAutoCamera = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "OngoingAutoCamera");
		if (num == (int)GJPJBIGBCKM)
		{
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}
}
