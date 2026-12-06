using System.Collections.Generic;
using System.Text;
using System.Xml;
using Sirenix.Serialization;

public class LTECounter : LevelTriggerEventBase
{
	[OdinSerialize]
	public List<CounterEvent> m_CounterEvnetList;

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		m_CounterEvnetList.Clear();
		if (JJFCCPGGFEN.ChildNodes.Count > 0)
		{
			for (int i = 0; i < JJFCCPGGFEN.ChildNodes.Count; i++)
			{
				CounterEvent item = default;
				XmlElement dMLAAAJAFLL = (XmlElement)JJFCCPGGFEN.ChildNodes.get_ItemOf(i);
				item.counter_id = BKMHGHJGIKD.MPLIAOHHMHE(dMLAAAJAFLL, "counter_id");
				item.calcu_type = (calcutype)BKMHGHJGIKD.MPLIAOHHMHE(dMLAAAJAFLL, "calcu_type");
				item.calcu_value = BKMHGHJGIKD.MPLIAOHHMHE(dMLAAAJAFLL, "calcu_value");
				item.m_RoundCountLimit = BKMHGHJGIKD.FHFMMCHILHP(dMLAAAJAFLL, "round_count_limit");
				m_CounterEvnetList.Add(item);
			}
		}
		else
		{
			CounterEvent item2 = new CounterEvent
			{
				counter_id = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "counter_id"),
				calcu_type = (calcutype)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "calcu_type"),
				calcu_value = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "calcu_value"),
				m_RoundCountLimit = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "round_count_limit")
			};
			m_CounterEvnetList.Add(item2);
		}
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 23.ToString());
		for (int i = 0; i < m_CounterEvnetList.Count; i++)
		{
			XmlElement xmlElement = JLAKIDBEJPC.CreateElement($"Counter{i}");
			xmlElement.SetAttribute("counter_id", m_CounterEvnetList.get_Item(i).counter_id.ToString());
			xmlElement.SetAttribute("calcu_type", ((int)m_CounterEvnetList.get_Item(i).calcu_type).ToString());
			xmlElement.SetAttribute("calcu_value", m_CounterEvnetList.get_Item(i).calcu_value.ToString());
			xmlElement.SetAttribute("round_count_limit", m_CounterEvnetList.get_Item(i).m_RoundCountLimit.ToString());
			PLDPOFHAAMB.AppendChild(xmlElement);
		}
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eCounter;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 13.ToString());
		StringBuilder stringBuilder = new StringBuilder();
		foreach (CounterEvent counterEvnet in m_CounterEvnetList)
		{
			stringBuilder.Append($"{counterEvnet.counter_id}:{(int)counterEvnet.calcu_type}:{counterEvnet.calcu_value}:{counterEvnet.m_RoundCountLimit}|");
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		string value = stringBuilder.ToString();
		JJFCCPGGFEN.SetAttribute("args", value);
		return true;
	}
}
