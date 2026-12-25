using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class BotGameBattleResultContext
{
	private const int FormationCount = 8;

	private const int TreeSceneSlotIndex = 7;

	private static readonly int[] DamageRankSceneSlotIndexes = new int[7] { 4, 3, 1, 6, 0, 2, 5 };

	private readonly List<BotGameBattleResultRow> m_sortedRows = new List<BotGameBattleResultRow>();

	private readonly List<CharSimplestInfo> m_undeployedCharInfos = new List<CharSimplestInfo>();

	private readonly List<CharSimplestInfo> m_sceneFormationInfos = new List<CharSimplestInfo>();

	private readonly List<BotGameBattleResultRow> m_sceneRows = new List<BotGameBattleResultRow>();

	private readonly List<int> m_sceneShowSlotIndexes = new List<int>();

	public bool IsValid
	{
		get
		{
			if (EntryId > 0 && UserSummary != null && FormationInfos != null && FormationInfos.Count == 8 && BattleDisplayInfo != null && m_sortedRows.Count == BattleDisplayInfo.CharInfos.Count && m_sortedRows.Count + m_undeployedCharInfos.Count == 8 && m_sceneFormationInfos.Count == 8 && m_sceneRows.Count == 8)
			{
				return m_sceneShowSlotIndexes.Count == 8;
			}
			return false;
		}
	}

	public int EntryId { get; private set; }

	public UserSummary UserSummary { get; private set; }

	public List<CharSimplestInfo> FormationInfos { get; private set; }

	public BotGameBattleDisplayInfo BattleDisplayInfo { get; private set; }

	public List<BotGameBattleResultRow> SortedRows => m_sortedRows;

	public List<CharSimplestInfo> UndeployedCharInfos => m_undeployedCharInfos;

	public bool HasBattleResult { get; private set; }

	public bool IsWin { get; private set; }

	public static BotGameBattleResultContext CreateSnapshot(int p1, UserSummary p2, List<CharSimplestInfo> p3, bool? p4)
	{
		if (p1 <= 0 || p2 == null || p3 == null || p3.Count != 8)
		{
			return null;
		}
		HashSet<int> hashSet = new HashSet<int>();
		List<CharSimplestInfo> list = new List<CharSimplestInfo>(8);
		foreach (CharSimplestInfo item in p3)
		{
			if (item == null || item.CharId <= 0 || !hashSet.Add(item.CharId))
			{
				return null;
			}
			list.Add(item._0024IGb());
		}
		return new BotGameBattleResultContext
		{
			EntryId = p1,
			UserSummary = p2,
			FormationInfos = list,
			HasBattleResult = p4.HasValue,
			IsWin = (p4 == true)
		};
	}

	public static BotGameBattleResultContext Create(int p1, UserSummary p2, List<CharSimplestInfo> p3, BotGameBattleDisplayInfo p4, bool? p5)
	{
		BotGameBattleResultContext botGameBattleResultContext = CreateSnapshot(p1, p2, p3, p5);
		if (botGameBattleResultContext == null || !botGameBattleResultContext.SetBattleDisplayInfo(p4))
		{
			return null;
		}
		return botGameBattleResultContext;
	}

	public bool SetBattleDisplayInfo(BotGameBattleDisplayInfo p1)
	{
		m_sortedRows.Clear();
		m_undeployedCharInfos.Clear();
		m_sceneFormationInfos.Clear();
		m_sceneRows.Clear();
		m_sceneShowSlotIndexes.Clear();
		BattleDisplayInfo = null;
		if (p1 == null || !p1._0024xFb())
		{
			return false;
		}
		Dictionary<int, CharSimplestInfo> dictionary = new Dictionary<int, CharSimplestInfo>(FormationInfos.Count);
		foreach (CharSimplestInfo formationInfo in FormationInfos)
		{
			dictionary.Add(formationInfo.CharId, formationInfo);
		}
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < p1.CharInfos.Count; i++)
		{
			BotGameBattleDisplayCharInfo botGameBattleDisplayCharInfo = p1.CharInfos.get_Item(i);
			if (botGameBattleDisplayCharInfo == null || !hashSet.Add(botGameBattleDisplayCharInfo.CharId) || !dictionary.TryGetValue(botGameBattleDisplayCharInfo.CharId, out var value))
			{
				m_sortedRows.Clear();
				return false;
			}
			m_sortedRows.Add(new BotGameBattleResultRow
			{
				CharInfo = value,
				DisplayInfo = botGameBattleDisplayCharInfo._0024wFb(),
				OriginalIndex = i
			});
		}
		foreach (CharSimplestInfo formationInfo2 in FormationInfos)
		{
			if (!hashSet.Contains(formationInfo2.CharId))
			{
				m_undeployedCharInfos.Add(formationInfo2);
			}
		}
		m_sortedRows.Sort((BotGameBattleResultRow botGameBattleResultRow2, BotGameBattleResultRow botGameBattleResultRow) =>
		{
			int num2 = botGameBattleResultRow.DisplayInfo.Damage.CompareTo(botGameBattleResultRow2.DisplayInfo.Damage);
			return (num2 == 0) ? botGameBattleResultRow2.OriginalIndex.CompareTo(botGameBattleResultRow.OriginalIndex) : num2;
		});
		for (int num = 0; num < m_sortedRows.Count; num++)
		{
			m_sortedRows.get_Item(num).DamageRank = num;
		}
		BuildSceneFormationInfos();
		BattleDisplayInfo = p1._0024XFb();
		return true;
	}

	public List<CharSimplestInfo> GetSceneFormationInfos()
	{
		return m_sceneFormationInfos;
	}

	public List<int> GetSceneShowSlotIndexes()
	{
		return m_sceneShowSlotIndexes;
	}

	public BotGameBattleResultRow GetSceneRow(int p1)
	{
		if (p1 < 0 || p1 >= m_sceneRows.Count)
		{
			return null;
		}
		return m_sceneRows.get_Item(p1);
	}

	private void BuildSceneFormationInfos()
	{
		for (int i = 0; i < 8; i++)
		{
			m_sceneFormationInfos.Add(null);
			m_sceneRows.Add(null);
		}
		int num = ((m_sortedRows.Count < DamageRankSceneSlotIndexes.Length) ? m_sortedRows.Count : DamageRankSceneSlotIndexes.Length);
		for (int j = 0; j < num; j++)
		{
			SetSceneSlot(DamageRankSceneSlotIndexes[j], m_sortedRows.get_Item(j).CharInfo, m_sortedRows.get_Item(j));
		}
		if (m_sortedRows.Count > num)
		{
			BotGameBattleResultRow botGameBattleResultRow = m_sortedRows.get_Item(num);
			SetSceneSlot(7, botGameBattleResultRow.CharInfo, botGameBattleResultRow);
		}
		int num2 = 0;
		if (num2 < m_undeployedCharInfos.Count && m_sceneFormationInfos.get_Item(7) == null)
		{
			SetSceneSlot(7, m_undeployedCharInfos.get_Item(num2++), null);
		}
		for (int k = num; k < DamageRankSceneSlotIndexes.Length; k++)
		{
			if (num2 >= m_undeployedCharInfos.Count)
			{
				break;
			}
			SetSceneSlot(DamageRankSceneSlotIndexes[k], m_undeployedCharInfos.get_Item(num2++), null);
		}
	}

	private void SetSceneSlot(int p1, CharSimplestInfo p2, BotGameBattleResultRow p3)
	{
		m_sceneFormationInfos.set_Item(p1, p2);
		m_sceneRows.set_Item(p1, p3);
		m_sceneShowSlotIndexes.Add(p1);
	}
}
