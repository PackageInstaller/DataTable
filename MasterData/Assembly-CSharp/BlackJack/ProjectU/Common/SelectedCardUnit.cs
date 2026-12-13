using System.Collections.Generic;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class SelectedCardUnit
{
	public int m_cardPoolId;

	public int m_times;

	public bool m_isSingle;

	public bool m_isTenGuarantee;

	public int m_selectedGroupId;

	public Dictionary<int, int> m_groupId2Rates = new Dictionary<int, int>();

	public int m_selectedCardItemsId;

	public Dictionary<int, int> m_cardItemsId2Rates = new Dictionary<int, int>();

	public const float GroupTotalRate = 1000f;

	public SelectedCardUnit()
	{
	}

	public SelectedCardUnit(int _1)
	{
		m_cardPoolId = _1;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("卡池id：");
		stringBuilder.Append(m_cardPoolId);
		stringBuilder.Append(" 抽卡次数：");
		stringBuilder.Append(m_times);
		stringBuilder.Append("是否十连保底：");
		stringBuilder.Append(m_isTenGuarantee);
		stringBuilder.AppendLine();
		stringBuilder.Append("抽到的组id：");
		stringBuilder.Append(m_selectedGroupId);
		stringBuilder.Append("\t");
		foreach (KeyValuePair<int, int> groupId2Rate in m_groupId2Rates)
		{
			stringBuilder.Append(" GroupId:");
			stringBuilder.Append(groupId2Rate.Key);
			stringBuilder.Append("-Rate:");
			stringBuilder.Append((float)groupId2Rate.Value / 1000f);
			stringBuilder.Append("%");
			stringBuilder.Append("\t");
		}
		stringBuilder.AppendLine();
		stringBuilder.Append("抽到的卡组id：");
		stringBuilder.Append(m_selectedCardItemsId);
		stringBuilder.Append("\t");
		float num = 0f;
		foreach (KeyValuePair<int, int> cardItemsId2Rate in m_cardItemsId2Rates)
		{
			num += (float)cardItemsId2Rate.Value;
		}
		foreach (KeyValuePair<int, int> cardItemsId2Rate2 in m_cardItemsId2Rates)
		{
			stringBuilder.Append(" CardItemsId:");
			stringBuilder.Append(cardItemsId2Rate2.Key);
			stringBuilder.Append("-Rate:");
			stringBuilder.Append((float)cardItemsId2Rate2.Value / num * 100f);
			stringBuilder.Append("%");
			stringBuilder.Append("\t");
		}
		stringBuilder.AppendLine();
		return stringBuilder.ToString();
	}

	public void _0024vKb()
	{
		m_cardPoolId = 0;
		m_times = 0;
		m_isTenGuarantee = false;
		m_selectedGroupId = 0;
		m_groupId2Rates.Clear();
		m_selectedCardItemsId = 0;
		m_cardItemsId2Rates.Clear();
	}
}
