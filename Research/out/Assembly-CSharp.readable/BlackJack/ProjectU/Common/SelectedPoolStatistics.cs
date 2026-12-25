using System.Collections.Generic;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class SelectedPoolStatistics
{
	public int m_poolId;

	public int m_times;

	public Dictionary<int, int> m_groupId2Times = new Dictionary<int, int>();

	public Dictionary<int, int> m_cardItemsId2Times = new Dictionary<int, int>();

	public SelectedPoolStatistics(int p1)
	{
		m_poolId = p1;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("卡池id：");
		stringBuilder.Append(m_poolId);
		stringBuilder.Append(" 抽卡总次数：");
		stringBuilder.Append(m_times);
		stringBuilder.AppendLine();
		foreach (KeyValuePair<int, int> groupId2Time in m_groupId2Times)
		{
			stringBuilder.Append(" GroupId:");
			stringBuilder.Append(groupId2Time.Key);
			stringBuilder.Append("-Times:");
			stringBuilder.Append(groupId2Time.Value);
			stringBuilder.Append("\t");
		}
		stringBuilder.AppendLine();
		foreach (KeyValuePair<int, int> cardItemsId2Time in m_cardItemsId2Times)
		{
			stringBuilder.Append(" CardItemsId:");
			stringBuilder.Append(cardItemsId2Time.Key);
			stringBuilder.Append("-Times:");
			stringBuilder.Append(cardItemsId2Time.Value);
			stringBuilder.Append("\t");
		}
		stringBuilder.AppendLine();
		return stringBuilder.ToString();
	}
}
