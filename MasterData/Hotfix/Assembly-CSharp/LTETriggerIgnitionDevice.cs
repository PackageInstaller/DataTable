using System;
using System.Xml;
using UnityEngine;

public class LTETriggerIgnitionDevice : LevelTriggerEventBase
{
	private const string ICDAAKFEAKO = "speical_cmd_id";

	private const string MEINPFMIBHG = "TriggerRoot";

	public LTBSpecialCmd SpecialCmd;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		if (SpecialCmd == null)
		{
			Debug.LogError("事件 - " + gameObject.name + " 存在空配置!");
			return false;
		}
		JJFCCPGGFEN.SetAttribute("func", 33.ToString());
		JJFCCPGGFEN.SetAttribute("args", SpecialCmd.triggerId.ToString());
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int iHCHOJFOAAJ = 0;
		if (JJFCCPGGFEN.HasAttribute("speical_cmd_id"))
		{
			iHCHOJFOAAJ = int.Parse(JJFCCPGGFEN.GetAttribute("speical_cmd_id"));
		}
		SpecialCmd = PKFOACDHBPC(iHCHOJFOAAJ);
		gameObject.name = "触发引火装置事件";
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	private LTBSpecialCmd PKFOACDHBPC(int IHCHOJFOAAJ)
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

	public unsafe override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)4;
		/*Error near IL_0004: Invalid field token*/;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 40.ToString());
		if (SpecialCmd != null)
		{
			PLDPOFHAAMB.SetAttribute("speical_cmd_id", SpecialCmd.triggerId.ToString());
		}
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
