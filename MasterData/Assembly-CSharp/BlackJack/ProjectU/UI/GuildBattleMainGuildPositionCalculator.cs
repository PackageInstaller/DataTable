using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainGuildPositionCalculator
{
	private Transform m_pveGroup;

	private Transform m_pvpGroup;

	private Transform m_pvpGroupEnd;

	private List<GuildBattleScoreAndPostion> m_scores;

	private List<List<int>> m_overlapIds;

	private List<int> m_haveHandledList;

	private List<Vector2> m_pvpResults;

	private List<GuildBattleInserctContent> m_inserctContents;

	private Vector2 guildRectSize
	{
		get
		{
			if (!(null != m_pvpGroup) || m_pvpGroup.childCount <= 0)
			{
				return Vector2.zero;
			}
			return m_pvpGroup.GetChild(0).GetComponent<RectTransform>().rect.size;
		}
	}

	private int validGuildCount
	{
		get
		{
			if (!(null != m_pvpGroup))
			{
				return 0;
			}
			return m_pvpGroup.childCount;
		}
	}

	public void Init(Transform _1, Transform _1, Transform _1)
	{
		m_pveGroup = _1;
		m_pvpGroup = _1;
		m_pvpGroupEnd = _1;
		if (null != m_pvpGroup && m_pvpGroup.childCount > 0)
		{
			m_overlapIds = new List<List<int>>();
			m_pvpResults = new List<Vector2>();
			m_scores = new List<GuildBattleScoreAndPostion>();
			for (int i = 0; i < m_pvpGroup.childCount; i++)
			{
				m_overlapIds.Add(new List<int>());
				m_scores.Add(new GuildBattleScoreAndPostion());
			}
			m_haveHandledList = new List<int>();
		}
		m_inserctContents = new List<GuildBattleInserctContent>(3);
	}

	public void Calculate(List<int> _1, List<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < m_scores.Count; i++)
		{
			m_scores.get_Item(i).Reset();
		}
		for (int j = 0; j < _1.Count && j < m_scores.Count; j++)
		{
			m_scores.get_Item(j).SetScore(_1.get_Item(j), j, (_1 != null && _1.Count > j) ? _1.get_Item(j) : 0);
		}
		m_scores.Sort((GuildBattleScoreAndPostion guildBattleScoreAndPostion2, GuildBattleScoreAndPostion guildBattleScoreAndPostion3) =>
		{
			if (guildBattleScoreAndPostion2.m_score != guildBattleScoreAndPostion3.m_score)
			{
				return guildBattleScoreAndPostion3.m_score - guildBattleScoreAndPostion2.m_score;
			}
			if (guildBattleScoreAndPostion2.m_rank != guildBattleScoreAndPostion3.m_rank)
			{
				return guildBattleScoreAndPostion2.m_rank - guildBattleScoreAndPostion3.m_rank;
			}
			return (guildBattleScoreAndPostion2.m_initIdx != guildBattleScoreAndPostion3.m_initIdx) ? (guildBattleScoreAndPostion2.m_initIdx - guildBattleScoreAndPostion3.m_initIdx) : 0;
		});
		CalculateXPos();
		CalculatePos();
		m_pvpResults.Clear();
		int i2;
		for (i2 = 0; i2 < _1.Count; i2++)
		{
			GuildBattleScoreAndPostion guildBattleScoreAndPostion = m_scores.Find((GuildBattleScoreAndPostion guildBattleScoreAndPostion2) => guildBattleScoreAndPostion2.m_initIdx == i2);
			if (guildBattleScoreAndPostion != null)
			{
				m_pvpResults.Add(guildBattleScoreAndPostion.m_position);
			}
		}
	}

	public List<Vector2> GetPositionResults()
	{
		return m_pvpResults;
	}

	private void CalculateXPos()
	{
		int battleGroupLeftPosx = GuildBattleMainUIUtil.GetBattleGroupLeftPosx();
		float battlePosxPerScore = GuildBattleMainUIUtil.GetBattlePosxPerScore();
		int battleOverlapDistance = GuildBattleMainUIUtil.GetBattleOverlapDistance();
		for (int i = 0; i < validGuildCount; i++)
		{
			float x = (float)battleGroupLeftPosx + battlePosxPerScore * (float)m_scores.get_Item(i).m_score;
			m_overlapIds.get_Item(i).Clear();
			for (int j = 0; j < validGuildCount; j++)
			{
				if (Mathf.Abs(m_scores.get_Item(i).m_score - m_scores.get_Item(j).m_score) < battleOverlapDistance)
				{
					m_overlapIds.get_Item(i).Add(j);
				}
			}
			m_scores.get_Item(i).m_position = new Vector2(x, 0f);
		}
	}

	private void CalculatePos()
	{
		GuildBattleMainUIUtil.GetBattleGroupMaxScore();
		List<int> list = new List<int>(5);
		List<int> list2 = new List<int>(5);
		m_haveHandledList.Clear();
		m_inserctContents.Clear();
		for (int i = 0; i < validGuildCount; i++)
		{
			if (m_haveHandledList.Contains(i))
			{
				continue;
			}
			list.Clear();
			list2.Clear();
			for (int j = 0; j < m_overlapIds.get_Item(i).Count; j++)
			{
				if (!m_haveHandledList.Contains(m_overlapIds.get_Item(i).get_Item(j)))
				{
					list.Add(m_overlapIds.get_Item(i).get_Item(j));
				}
			}
			CalculateWithInsectList(list, list2);
		}
	}

	private void CalculateWithInsectList(List<int> _1, List<int> _1)
	{
		if (_1 == null || _1.Count < 1 || _1 == null)
		{
			return;
		}
		int battleRandomHalf = GuildBattleMainUIUtil.GetBattleRandomHalf();
		float battleGroupYSpace = GuildBattleMainUIUtil.GetBattleGroupYSpace();
		int battleGroupMaxScore = GuildBattleMainUIUtil.GetBattleGroupMaxScore();
		int battleOverlapDistance = GuildBattleMainUIUtil.GetBattleOverlapDistance();
		List<int> list = m_overlapIds.get_Item(_1.get_Item(0));
		GuildBattleInserctContent guildBattleInserctContent = new GuildBattleInserctContent();
		guildBattleInserctContent.m_inserctIdxs.AddRange(_1);
		guildBattleInserctContent.m_startFillPos = ((list.Count != _1.Count) ? 5 : 0);
		m_inserctContents.Add(guildBattleInserctContent);
		int num = 0;
		_1.Clear();
		for (int i = 0; i < m_inserctContents.Count; i++)
		{
			GuildBattleInserctContent guildBattleInserctContent2 = m_inserctContents.get_Item(i);
			if (guildBattleInserctContent2.m_startFillPos <= 0)
			{
				num = _1.Count - 1;
				_1.Clear();
			}
			for (int j = 0; j < guildBattleInserctContent2.m_inserctIdxs.Count; j++)
			{
				_1.Add(guildBattleInserctContent2.m_inserctIdxs.get_Item(j));
			}
		}
		guildBattleInserctContent.m_startFillPos = _1.IndexOf(_1.get_Item(0));
		int num2 = 0;
		int num3 = 0;
		float num4 = 0f;
		float num5 = 0f;
		float num6 = 0f;
		if (guildBattleInserctContent.m_startFillPos < 3)
		{
			GetYInserctInfo(_1, guildBattleInserctContent);
		}
		for (int k = 0; k < _1.Count; k++)
		{
			num3 = _1.get_Item(k);
			num2 = _1.IndexOf(num3);
			m_haveHandledList.Add(num3);
			switch (num2)
			{
			case 0:
			{
				Random.Range(-battleRandomHalf, battleRandomHalf);
				int num8 = Random.Range(-battleRandomHalf, battleRandomHalf);
				num6 = (guildBattleInserctContent.m_inserctWithTop ? (-guildBattleInserctContent.m_inserctTop) : (guildBattleInserctContent.m_inserctWithBottom ? guildBattleInserctContent.m_inserctBottom : 0));
				num4 = m_scores.get_Item(num3).m_position.x + (float)((list.Count == 1) ? num8 : 0);
				num5 = ((list.Count == 1) ? ((float)(((num3 & 1) == 0) ? 40 : (-40))) : num6);
				break;
			}
			case 1:
				num6 = m_scores.get_Item(_1.get_Item(0)).m_position.y;
				num4 = m_scores.get_Item(num3).m_position.x;
				num5 = battleGroupYSpace + num6;
				break;
			case 2:
				num6 = ((_1.Count <= 2) ? ((float)(guildBattleInserctContent.m_inserctWithBottom ? guildBattleInserctContent.m_inserctBottom : 0)) : m_scores.get_Item(_1.get_Item(0)).m_position.y);
				num4 = m_scores.get_Item(num3).m_position.x;
				num5 = 0f - battleGroupYSpace + num6;
				break;
			case 3:
			{
				int num9 = _1.get_Item(1);
				if (m_scores.get_Item(num9).m_score == battleGroupMaxScore)
				{
					num9 = 0;
				}
				bool flag2 = m_scores.get_Item(num9).m_score < m_scores.get_Item(num3).m_score + battleOverlapDistance;
				num5 = ((flag2 && num9 != 0) ? (m_scores.get_Item(num9).m_position.y - battleGroupYSpace / 2f) : (battleGroupYSpace / 2f));
				num4 = (flag2 ? (m_scores.get_Item(num9).m_position.x - guildRectSize.x) : m_scores.get_Item(num3).m_position.x);
				break;
			}
			case 4:
			{
				int num7 = _1.get_Item(2);
				if (m_scores.get_Item(num7).m_score == battleGroupMaxScore)
				{
					num7 = 0;
				}
				bool flag = m_scores.get_Item(num7).m_score < m_scores.get_Item(num3).m_score + battleOverlapDistance;
				num5 = ((flag && num7 != 0) ? (m_scores.get_Item(num7).m_position.y + battleGroupYSpace / 2f) : ((0f - battleGroupYSpace) / 2f));
				num4 = (flag ? (m_scores.get_Item(num7).m_position.x - guildRectSize.x) : m_scores.get_Item(num3).m_position.x);
				break;
			}
			}
			num4 = ((num > 2) ? (num4 - guildRectSize.x) : num4);
			UpdatePosition(num3, num4, num5);
		}
	}

	private void UpdatePosition(int _1, float _1, float _1)
	{
		if (_1 >= 0 && _1 < m_scores.Count)
		{
			int battleGroupMaxScore = GuildBattleMainUIUtil.GetBattleGroupMaxScore();
			if (m_scores.get_Item(_1).m_score == battleGroupMaxScore && _1 < m_pvpGroupEnd.childCount)
			{
				m_scores.get_Item(_1).m_position = m_pvpGroupEnd.GetChild(_1).GetComponent<RectTransform>().anchoredPosition;
			}
			else
			{
				m_scores.get_Item(_1).m_position = new Vector2(_1, _1);
			}
		}
	}

	private void GetYInserctInfo(List<int> _1, GuildBattleInserctContent _1)
	{
		if (_1 == null || _1 == null || _1.Count < 1)
		{
			return;
		}
		int index = _1.get_Item(0);
		Vector2 vector = new Vector2(m_scores.get_Item(index).m_position.x, 0f);
		float battlePosxPerScore = GuildBattleMainUIUtil.GetBattlePosxPerScore();
		int num = ((_1 != null && _1.Count > 0) ? (_1.Count - 1) : (-1));
		float num2 = (float)((num >= 0) ? (m_scores.get_Item(index).m_score - m_scores.get_Item(_1.get_Item(num)).m_score) : 0) * battlePosxPerScore;
		float num3 = GuildBattleMainUIUtil.GetBattleGroupYSpace() + guildRectSize.y / 2f;
		float num4 = vector.x - num2 - guildRectSize.x / 2f;
		float num5 = vector.x + guildRectSize.x / 2f;
		int num6 = ((null != m_pveGroup) ? m_pveGroup.childCount : 0);
		for (int i = 0; i < num6; i++)
		{
			RectTransform component = m_pveGroup.GetChild(i).gameObject.GetComponent<RectTransform>();
			float num7 = component.localPosition.x + component.rect.xMax;
			float num8 = component.localPosition.x + component.rect.xMin;
			float num9 = component.localPosition.y + component.rect.yMax;
			float num10 = component.localPosition.y + component.rect.yMin;
			if (num4 <= num7 && num5 >= num8)
			{
				if (vector.y + num3 > num10 && vector.y + num3 < num9)
				{
					_1.m_inserctWithTop = true;
					_1.m_inserctTop = (int)(vector.y + num3 - num10 + 1f);
				}
				if (vector.y - num3 < num9 && vector.y - num3 > num10)
				{
					_1.m_inserctWithBottom = true;
					_1.m_inserctBottom = (int)(num9 - (vector.y - num3) + 1f);
				}
			}
		}
	}
}
