using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTETriggerControl : LevelTriggerEventBase
{
	[SerializeField]
	public int controlType;

	[SerializeField]
	public List<GameObject> triggerObjs;

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) == (int)GJPJBIGBCKM)
		{
			controlType = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "control_type");
			triggerTime = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "trigger_time");
			string text = BKMHGHJGIKD.FEGBNMBHLLI(JJFCCPGGFEN, "trigger_id");
			triggerObjs = new List<GameObject>();
			string[] array = text.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				GameObject item = LLDKCAAJPLP.LBIGEKCFEOM(int.Parse(array[i]));
				triggerObjs.Add(item);
			}
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eTriggerControl;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	private string HIGNKLBHPGO()
	{
		List<int> list = new List<int>();
		foreach (GameObject triggerObj in triggerObjs)
		{
			int item = LLDKCAAJPLP.MKCPEADJKDP(triggerObj);
			list.Add(item);
		}
		return string.Join("|", list);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		if (triggerObjs == null || (bool)triggerObjs.Find((GameObject gameObject) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}))
		{
			Debug.LogError("仅提示：事件 - " + gameObject.name + " 存在空配置!");
			return false;
		}
		int num = 0;
		JJFCCPGGFEN.SetAttribute("func", (controlType switch
		{
			0 => 14, 
			1 => 15, 
			2 => 16, 
			3 => 53, 
			4 => 54, 
			_ => 14, 
		}).ToString());
		string text = HIGNKLBHPGO();
		if (controlType == 0)
		{
			text = text + "," + triggerTime;
		}
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		if (triggerObjs == null || (bool)triggerObjs.Find((GameObject gameObject) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}))
		{
			Debug.LogError("仅提示：事件 - " + gameObject.name + " 存在空配置!");
			return false;
		}
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 13.ToString());
		PLDPOFHAAMB.SetAttribute("trigger_id", HIGNKLBHPGO());
		PLDPOFHAAMB.SetAttribute("control_type", controlType.ToString());
		PLDPOFHAAMB.SetAttribute("trigger_time", triggerTime.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	private void OnValidate()
	{
		if (triggerObjs == null || triggerObjs.Count == 0)
		{
			triggerObjs = new List<GameObject> { null };
		}
	}
}
