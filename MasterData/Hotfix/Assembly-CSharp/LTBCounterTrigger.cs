using System.Xml;
using LogEngine;

public class LTBCounterTrigger : LevelTriggerBase
{
	public int achieve_num;

	public bool isAllNeeded;

	public bool checkTreasureGet;

	public int[] counterIds = new int[0];

	public string[] counterParams = new string[0];

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		bool result = true;
		if (counterIds.Length == 0)
		{
			LoggerHelper.Error(gameObject.name + "个数不能为0");
			return false;
		}
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 10.ToString());
		JJFCCPGGFEN.SetAttribute("achieve_num", achieve_num.ToString());
		FBLHALDEMCG(JLAKIDBEJPC, JJFCCPGGFEN);
		if (!base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN))
		{
			result = false;
		}
		return result;
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		if (counterIds.Length == 0)
		{
			LoggerHelper.Error(gameObject.name + "个数不能为0");
			return false;
		}
		string empty = string.Empty;
		empty += (isAllNeeded ? "1" : "0");
		empty += "|";
		empty += achieve_num;
		for (int i = 0; i < counterIds.Length; i++)
		{
			empty = empty + "|" + counterIds[i] + ":" + counterParams[i];
		}
		JJFCCPGGFEN.SetAttribute("func", 7.ToString());
		JJFCCPGGFEN.SetAttribute("args", empty);
		JJFCCPGGFEN.SetAttribute("check_treasure_get", checkTreasureGet ? "1" : "0");
		return true;
	}

	private bool FBLHALDEMCG(XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		bool result = true;
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("Counters");
		for (int i = 0; i < counterIds.Length; i++)
		{
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("Counter");
			xmlElement2.SetAttribute("counter_id", counterIds[i].ToString());
			xmlElement2.SetAttribute("counter_param", counterParams[i]);
			xmlElement.AppendChild(xmlElement2);
		}
		JJFCCPGGFEN.AppendChild(xmlElement);
		return result;
	}

	public override void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		achieve_num = DMLAAAJAFLL.OKBAKFMJEPG;
		if (achieve_num == 0)
		{
			isAllNeeded = true;
		}
		else
		{
			isAllNeeded = false;
		}
		counterIds = DMLAAAJAFLL.DDPBPKJDCFN.ToArray();
		counterParams = DMLAAAJAFLL.OBKHLCKMGIC.ToArray();
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		numOfRole = DMLAAAJAFLL.DDPBPKJDCFN.Count;
	}
}
