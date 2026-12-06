using System.Xml;
using LogEngine;

public class LTBFactionMemberCounterTrigger : LevelTriggerBase
{
	public int achieve_num;

	public bool isAllNeeded;

	public StageSide[] StageSidescounters = new StageSide[0];

	public string[] counterParams = new string[0];

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		bool result = true;
		if (StageSidescounters.Length == 0)
		{
			LoggerHelper.Error(gameObject.name + "个数不能为0");
			return false;
		}
		JJFCCPGGFEN.SetAttribute("id", IHCHOJFOAAJ.ToString());
		JJFCCPGGFEN.SetAttribute("type", 16.ToString());
		JJFCCPGGFEN.SetAttribute("achieve_num", achieve_num.ToString());
		FBLHALDEMCG(JLAKIDBEJPC, JJFCCPGGFEN);
		if (!base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN))
		{
			result = false;
		}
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
		StageSidescounters = DMLAAAJAFLL.BDKJFNFEKJL.ToArray();
		counterParams = DMLAAAJAFLL.OBKHLCKMGIC.ToArray();
		base.FAGHHFMMNLH(DMLAAAJAFLL);
		numOfRole = DMLAAAJAFLL.BDKJFNFEKJL.Count;
	}

	private bool FBLHALDEMCG(XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		bool result = true;
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("Counters");
		for (int i = 0; i < StageSidescounters.Length; i++)
		{
			uint num = (uint)StageSidescounters[i];
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("Counter");
			xmlElement2.SetAttribute("counter_stageside", num.ToString());
			xmlElement2.SetAttribute("counter_param", counterParams[i]);
			xmlElement.AppendChild(xmlElement2);
		}
		JJFCCPGGFEN.AppendChild(xmlElement);
		return result;
	}

	public override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		if (StageSidescounters.Length == 0)
		{
			LoggerHelper.Error(gameObject.name + "个数不能为0");
			return false;
		}
		string empty = string.Empty;
		empty += (isAllNeeded ? "1" : "0");
		empty += "|";
		empty += achieve_num;
		for (int i = 0; i < StageSidescounters.Length; i++)
		{
			empty = empty + "|" + (uint)StageSidescounters[i] + ":" + counterParams[i];
		}
		JJFCCPGGFEN.SetAttribute("func", 16.ToString());
		JJFCCPGGFEN.SetAttribute("args", empty);
		return true;
	}
}
