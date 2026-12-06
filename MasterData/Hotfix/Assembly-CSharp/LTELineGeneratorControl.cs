using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTELineGeneratorControl : LevelTriggerEventBase
{
	[SerializeField]
	public bool IsOn = true;

	[SerializeField]
	public GameObject[] triggerEvnetObjs = new GameObject[0];

	[SerializeField]
	public int numOfTrigger = 1;

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) != (int)GJPJBIGBCKM)
		{
			return;
		}
		IsOn = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "is_trigger_on");
		mEventData = new ABGBPOFKNJA();
		mEventData.GJPJBIGBCKM = FNPCDMBDLHL.eLineGeneratorControl;
		bool flag = false;
		XmlElement xmlElement = JJFCCPGGFEN.GetElementsByTagName("EventRoot").get_ItemOf(0) as XmlElement;
		if (xmlElement.ChildNodes.Count > 0)
		{
			triggerEvnetObjs = new GameObject[xmlElement.ChildNodes.Count];
		}
		else
		{
			flag = true;
			triggerEvnetObjs = new GameObject[1];
		}
		numOfTrigger = triggerEvnetObjs.Length;
		List<int> list = new List<int>();
		if (flag)
		{
			triggerEvnetObjs[0] = null;
		}
		else
		{
			for (int i = 0; i < triggerEvnetObjs.Length; i++)
			{
				int num = BKMHGHJGIKD.MPLIAOHHMHE(xmlElement.ChildNodes.get_ItemOf(i) as XmlElement, "event_id");
				triggerEvnetObjs[i] = LLDKCAAJPLP.GMJODPBBEPF(num);
				list.Add(num);
			}
		}
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 52.ToString());
		if (triggerEvnetObjs == null || triggerEvnetObjs.Length == 0 || triggerEvnetObjs[0] == null)
		{
			Debug.LogError("事件 - " + gameObject.name + " 错误，没有绑定相关触发事件!");
			return false;
		}
		string empty = string.Empty;
		empty += $"{IsOn}|";
		for (int i = 0; i < triggerEvnetObjs.Length; i++)
		{
			if (!(triggerEvnetObjs[i] == null))
			{
				empty += LLDKCAAJPLP.NLBGLJCOHMO(triggerEvnetObjs[i]);
				if (i < triggerEvnetObjs.Length - 1)
				{
					empty += ";";
				}
			}
		}
		JJFCCPGGFEN.SetAttribute("args", empty);
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 60.ToString());
		PLDPOFHAAMB.SetAttribute("is_trigger_on", IsOn.ToString());
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("EventRoot");
		for (int i = 0; i < triggerEvnetObjs.Length; i++)
		{
			if (!(triggerEvnetObjs[i] == null))
			{
				MIDLAFFNPON(triggerEvnetObjs[i], xmlElement, JLAKIDBEJPC);
			}
		}
		PLDPOFHAAMB.AppendChild(xmlElement);
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	private bool MIDLAFFNPON(GameObject BAPMMLCJDCC, XmlElement FEGENBAFJIK, XmlDocument JLAKIDBEJPC)
	{
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("EventSwitch");
		xmlElement.SetAttribute("event_id", LLDKCAAJPLP.NLBGLJCOHMO(BAPMMLCJDCC).ToString());
		FEGENBAFJIK.AppendChild(xmlElement);
		return true;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eLineGeneratorControl;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}
}
