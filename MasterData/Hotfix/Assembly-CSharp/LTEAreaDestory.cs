using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTEAreaDestory : LevelTriggerEventBase
{
	private const string EICGMGPBOKI = "area_ids";

	private const string MEINPFMIBHG = "TriggerRoot";

	public LTEAreaGenerate[] AreaTriggers;

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 66.ToString());
		if (AreaTriggers != null)
		{
			PLDPOFHAAMB.SetAttribute("area_ids", MDBBIFJNGCO());
		}
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 60.ToString());
		JJFCCPGGFEN.SetAttribute("args", MDBBIFJNGCO());
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		string cJNGNFKPNBF = "";
		if (JJFCCPGGFEN.HasAttribute("area_ids"))
		{
			cJNGNFKPNBF = JJFCCPGGFEN.GetAttribute("area_ids");
		}
		AreaTriggers = PAOCCDICFKF(cJNGNFKPNBF);
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	protected string MDBBIFJNGCO()
	{
		if (AreaTriggers == null)
		{
			return "";
		}
		string text = "";
		for (int i = 0; i < AreaTriggers.Length; i++)
		{
			text = ((i != AreaTriggers.Length - 1) ? (text + AreaTriggers[i].triggerId + ",") : (text + AreaTriggers[i].triggerId));
		}
		return text;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eSmokeAreaDestroy;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	private LTEAreaGenerate[] PAOCCDICFKF(string CJNGNFKPNBF)
	{
		GameObject gameObject = GameObject.Find("TriggerRoot");
		string[] array = CJNGNFKPNBF.Split(',');
		List<int> list = new List<int>();
		string[] array2 = array;
		foreach (string s in array2)
		{
			list.Add(int.Parse(s));
		}
		List<LTEAreaGenerate> list2 = new List<LTEAreaGenerate>();
		if (gameObject != null)
		{
			LTEAreaGenerate[] componentsInChildren = gameObject.GetComponentsInChildren<LTEAreaGenerate>();
			foreach (LTEAreaGenerate lTEAreaGenerate in componentsInChildren)
			{
				if (list.Contains(lTEAreaGenerate.NGLEMGIDJMF))
				{
					list2.Add(lTEAreaGenerate);
				}
			}
		}
		return list2.ToArray();
	}
}
