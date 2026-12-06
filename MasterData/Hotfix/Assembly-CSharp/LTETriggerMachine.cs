using System.Xml;
using UnityEngine;

public class LTETriggerMachine : LevelTriggerEventBase
{
	private const string JCDEFMMGLNB = "machine_id";

	private const string MEINPFMIBHG = "TriggerRoot";

	public LTBMachine MachineTrigger;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 36.ToString());
		if (MachineTrigger != null)
		{
			JJFCCPGGFEN.SetAttribute("args", MachineTrigger.MachineGroupID.ToString());
		}
		else
		{
			Debug.LogError(transform.BFFGAPIMEGG() + " 上的LTETriggerMachine里的MachineTrigger为空！", gameObject);
		}
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		int iHCHOJFOAAJ = 0;
		if (JJFCCPGGFEN.HasAttribute("machine_id"))
		{
			iHCHOJFOAAJ = int.Parse(JJFCCPGGFEN.GetAttribute("machine_id"));
		}
		MachineTrigger = BONKOEKJIPO(iHCHOJFOAAJ);
		gameObject.name = "动态地形触发事件";
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	private LTBMachine BONKOEKJIPO(int IHCHOJFOAAJ)
	{
		//IL_0008: Invalid comparison between I4 and Unknown
		//IL_0031: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (8 < (int)/*Error near IL_0006: ldloca 48 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
		{
			/*Error near IL_000e: Unknown opcode: 0xCC*/;
		}
		if (/*Error near IL_0029: Stack underflow*/ > /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_002e: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0030: Stack underflow*/ > /*Error near IL_0030: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0033: Stack underflow*/ >= (int)(uint)/*Error near IL_0031: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0038: Stack underflow*/ < /*Error near IL_0038: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_003a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 44.ToString());
		if (MachineTrigger != null)
		{
			PLDPOFHAAMB.SetAttribute("machine_id", MachineTrigger.triggerId.ToString());
		}
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eTriggerMachine;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
