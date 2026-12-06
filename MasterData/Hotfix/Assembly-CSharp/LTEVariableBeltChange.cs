using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTEVariableBeltChange : LevelTriggerEventBase
{
	private const string JCDEFMMGLNB = "machine_id";

	private const string EOBJPAAEOJN = "change_grid_id";

	private const string NGFACLCFNNL = "counter_clock_rotate";

	private const string MEINPFMIBHG = "TriggerRoot";

	public LTBMachine MachineTrigger;

	public List<uint> MachineChangeGrids = new List<uint>();

	public int numOfGrid;

	public bool CounterClockwise;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 63.ToString());
		if (MachineTrigger != null)
		{
			PLDPOFHAAMB.SetAttribute("machine_id", MachineTrigger.triggerId.ToString());
		}
		if (MachineChangeGrids != null)
		{
			PLDPOFHAAMB.SetAttribute("change_grid_id", string.Join(", ", MachineChangeGrids));
		}
		PLDPOFHAAMB.SetAttribute("counter_clock_rotate", CounterClockwise.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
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
		if (JJFCCPGGFEN.HasAttribute("change_grid_id"))
		{
			string attribute = JJFCCPGGFEN.GetAttribute("change_grid_id");
			MachineChangeGrids = COJDJBFHGBA(attribute, ',');
		}
		if (JJFCCPGGFEN.HasAttribute("counter_clock_rotate"))
		{
			string attribute2 = JJFCCPGGFEN.GetAttribute("counter_clock_rotate");
			CounterClockwise = bool.Parse(attribute2);
		}
		gameObject.name = "传送带变线控制事件";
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

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eVariableBeltChange;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		if (MachineTrigger == null)
		{
			Debug.LogError("仅提示：事件 - " + gameObject.name + " 存在空配置!");
			return false;
		}
		JJFCCPGGFEN.SetAttribute("func", 57.ToString());
		JJFCCPGGFEN.SetAttribute("args", MachineTrigger.MachineGroupID + "|" + string.Join(", ", MachineChangeGrids) + "|" + CounterClockwise);
		return true;
	}

	private List<uint> COJDJBFHGBA(string EFBNCCHMFCE, char EPCMFJADIGC)
	{
		List<uint> list = new List<uint>();
		string[] array = EFBNCCHMFCE.Split(EPCMFJADIGC);
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i], out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}
}
