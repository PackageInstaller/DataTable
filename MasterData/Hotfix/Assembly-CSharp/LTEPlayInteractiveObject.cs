using System.Xml;
using UnityEngine;

public class LTEPlayInteractiveObject : LevelTriggerEventBase
{
	private const string ICDAAKFEAKO = "specialcmd_id";

	private const string MEINPFMIBHG = "TriggerRoot";

	public LTBSpecialCmd SpecialCmdTrigger;

	public bool isPlay = true;

	public bool isWatchSpecialCmd = true;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 53.ToString());
		if (SpecialCmdTrigger != null)
		{
			PLDPOFHAAMB.SetAttribute("specialcmd_id", SpecialCmdTrigger.triggerId.ToString());
		}
		PLDPOFHAAMB.SetAttribute("isPlay", isPlay.ToString());
		PLDPOFHAAMB.SetAttribute("isWatchSpecialCmd", isWatchSpecialCmd.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	private LTBSpecialCmd FPBPCHLCBPC(int IHCHOJFOAAJ)
	{
		GameObject gameObject = GameObject.Find("TriggerRoot");
		if (gameObject != null)
		{
			LTBSpecialCmd[] componentsInChildren = gameObject.GetComponentsInChildren<LTBSpecialCmd>();
			foreach (LTBSpecialCmd lTBSpecialCmd in componentsInChildren)
			{
				if (lTBSpecialCmd.triggerId == IHCHOJFOAAJ)
				{
					return lTBSpecialCmd;
				}
			}
		}
		return null;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int iHCHOJFOAAJ = 0;
		if (JJFCCPGGFEN.HasAttribute("specialcmd_id"))
		{
			iHCHOJFOAAJ = int.Parse(JJFCCPGGFEN.GetAttribute("specialcmd_id"));
		}
		SpecialCmdTrigger = FPBPCHLCBPC(iHCHOJFOAAJ);
		if (JJFCCPGGFEN.HasAttribute("isPlay"))
		{
			isPlay = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "isPlay");
		}
		if (JJFCCPGGFEN.HasAttribute("isWatchSpecialCmd"))
		{
			isWatchSpecialCmd = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "isWatchSpecialCmd");
		}
		gameObject.name = "交互物动作播放事件";
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 45.ToString());
		int num = 1;
		if (!isPlay)
		{
			num = 0;
		}
		int num2 = 1;
		if (!isWatchSpecialCmd)
		{
			num2 = 0;
		}
		if (!SpecialCmdTrigger)
		{
			Debug.LogError("事件 - " + gameObject.name + " 存在空配置!");
			return false;
		}
		JJFCCPGGFEN.SetAttribute("args", $"{SpecialCmdTrigger.triggerId}|{num}|{num2}");
		return true;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.ePlayInteractiveObject;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
