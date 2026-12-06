using System.Collections.Generic;
using System.Xml;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class LTETriggerSwitch : LevelTriggerEventBase
{
	[SerializeField]
	public bool isTriggerOn = true;

	[SerializeField]
	public GameObject[] triggerObjs = new GameObject[0];

	[SerializeField]
	public int numOfTrigger = 1;

	private bool MIDLAFFNPON(GameObject BAPMMLCJDCC, XmlElement FEGENBAFJIK, XmlDocument JLAKIDBEJPC)
	{
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("TriggerSwitch");
		xmlElement.SetAttribute("trigger_id", LLDKCAAJPLP.MKCPEADJKDP(BAPMMLCJDCC).ToString());
		FEGENBAFJIK.AppendChild(xmlElement);
		return true;
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", (isTriggerOn ? 6 : 7).ToString());
		if (triggerObjs == null || triggerObjs.Length == 0 || triggerObjs[0] == null)
		{
			LoggerHelper.Error("错误，触发器激活事件没有绑触发器");
			return false;
		}
		string text = string.Empty;
		for (int i = 0; i < triggerObjs.Length; i++)
		{
			if (triggerObjs[i] == null)
			{
				continue;
			}
			text += LLDKCAAJPLP.MKCPEADJKDP(triggerObjs[i]);
			if (!isTriggerOn)
			{
				continue;
			}
			LevelTriggerBase component = triggerObjs[i].GetComponent<LevelTriggerBase>();
			if (component is LTBEnterArea)
			{
				AMOAOLHFPOP[] array = (component as LTBEnterArea).IALEPFBAIPI();
				if (array == null || array.Length == 0)
				{
					LoggerHelper.Error("位置触发器有效点位数为0！");
					return false;
				}
				text += ":";
				List<uint> list = new List<uint>();
				for (int j = 0; j < array.Length; j++)
				{
					uint num = OEOECJDKKGM.OOMJHFMKNCA((ushort)Mathf.FloorToInt(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, fix64.MEKONCAOKFG(array[j].HIBJHKBGELE.x)).AEGDKGKFIEC()), (ushort)Mathf.FloorToInt(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, fix64.MEKONCAOKFG(array[j].HIBJHKBGELE.z)).AEGDKGKFIEC()));
					if (!list.Contains(num))
					{
						list.Add(num);
						text += num;
						if (j < array.Length - 1)
						{
							text += ",";
						}
					}
				}
				if (text.LastIndexOf(',') == text.Length - 1)
				{
					text = text.Remove(text.LastIndexOf(','));
				}
				continue;
			}
			LoggerHelper.Error("错误的触发器类型，目前只针对位置(区域)触发器！");
			return false;
		}
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 8.ToString());
		PLDPOFHAAMB.SetAttribute("is_trigger_on", isTriggerOn.ToString());
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("TriggerSwitchRoot");
		for (int i = 0; i < triggerObjs.Length; i++)
		{
			if (!(triggerObjs[i] == null))
			{
				MIDLAFFNPON(triggerObjs[i], xmlElement, JLAKIDBEJPC);
			}
		}
		PLDPOFHAAMB.AppendChild(xmlElement);
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) != (int)GJPJBIGBCKM)
		{
			return;
		}
		isTriggerOn = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "is_trigger_on");
		mEventData = new ABGBPOFKNJA();
		mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eTriggerSwitch;
		bool flag = false;
		XmlElement xmlElement = JJFCCPGGFEN.GetElementsByTagName("TriggerSwitchRoot").get_ItemOf(0) as XmlElement;
		if (xmlElement.ChildNodes.Count > 0)
		{
			triggerObjs = new GameObject[xmlElement.ChildNodes.Count];
		}
		else
		{
			flag = true;
			triggerObjs = new GameObject[1];
		}
		numOfTrigger = triggerObjs.Length;
		List<int> list = new List<int>();
		if (flag)
		{
			triggerObjs[0] = null;
		}
		else
		{
			for (int i = 0; i < triggerObjs.Length; i++)
			{
				int num = BKMHGHJGIKD.MPLIAOHHMHE(xmlElement.ChildNodes.get_ItemOf(i) as XmlElement, "trigger_id");
				triggerObjs[i] = LLDKCAAJPLP.LBIGEKCFEOM(num);
				list.Add(num);
			}
		}
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eTriggerSwitch;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
