using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI.MainCity;

public static class MainMenuState
{
	private static readonly Dictionary<int, byte> s_serverUnlockedEscBackgroundTableIds = new Dictionary<int, byte>();

	public static event Action EscBackgroundServerUnlockChanged;

	public static void ClearServerEscBackgroundUnlockCache()
	{
		if (s_serverUnlockedEscBackgroundTableIds.Count != 0)
		{
			s_serverUnlockedEscBackgroundTableIds.Clear();
			EscBackgroundServerUnlockChanged?.Invoke();
		}
	}

	public static void ApplyEscBackgroundUnlockFromServer(EscBackgroundUnlockInfo info)
	{
		if (info == null)
		{
			return;
		}
		bool flag = false;
		uint[] unlockBgs = info.unlockBgs;
		if (unlockBgs != null)
		{
			uint[] array = unlockBgs;
			foreach (uint num in array)
			{
				if (num != 0)
				{
					int key = (int)((num > int.MaxValue) ? int.MaxValue : num);
					if (!s_serverUnlockedEscBackgroundTableIds.ContainsKey(key))
					{
						s_serverUnlockedEscBackgroundTableIds.set_Item(key, (byte)0);
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			EscBackgroundServerUnlockChanged?.Invoke();
		}
	}

	public static bool IsEscBackgroundTableIdUnlockedByServer(int escBackgroundTableId)
	{
		if (escBackgroundTableId > 0)
		{
			return s_serverUnlockedEscBackgroundTableIds.ContainsKey(escBackgroundTableId);
		}
		return false;
	}

	public static bool IsEscBackgroundRowUnlocked(TDEscBackground row)
	{
		if (row == null)
		{
			return false;
		}
		return IsEscBackgroundTableIdUnlockedByServer(row.id);
	}

	public static bool IsEscBackgroundTableUnlocked(int escBackgroundTableId)
	{
		return IsEscBackgroundTableIdUnlockedByServer(escBackgroundTableId);
	}

	public static List<int> GetSortedEscBackgroundTableIds(EMainMenuBgResType resType)
	{
		return GetSortedEscBackgroundTableIds(resType, IsEscBackgroundRowUnlocked);
	}

	public static List<int> GetSortedEscBackgroundTableIds(EMainMenuBgResType resType, Func<TDEscBackground, bool> isUnlocked)
	{
		if (isUnlocked == null)
		{
			throw new ArgumentNullException("isUnlocked");
		}
		if (resType != EMainMenuBgResType.Hero && resType != EMainMenuBgResType.Soul && resType != EMainMenuBgResType.HeroStoryCg && resType != EMainMenuBgResType.PetStoryCg)
		{
			return new List<int>();
		}
		List<TDEscBackground> allDataByType = TDEscBackgroundTable.GetAllDataByType((int)resType);
		double now = TimeUtility.NowServer;
		allDataByType.RemoveAll((TDEscBackground row) => row.timelimit > 0 && !AzurWorld.CommonTimeManager.IsTimeLimitOnline(row.timelimit, now));
		switch (resType)
		{
		case EMainMenuBgResType.Soul:
			allDataByType.Sort(CompareSoulRows);
			break;
		case EMainMenuBgResType.HeroStoryCg:
		case EMainMenuBgResType.PetStoryCg:
			allDataByType.Sort(CompareStoryCgRows);
			break;
		default:
			allDataByType.Sort(CompareHeroRows);
			break;
		}
		List<int> list = new List<int>(allDataByType.Count);
		bool flag = false;
		for (int num = 0; num < allDataByType.Count; num++)
		{
			TDEscBackground arg = allDataByType.get_Item(num);
			if (isUnlocked(arg))
			{
				list.Add(arg.id);
			}
			else if (!flag)
			{
				list.Add(arg.id);
				flag = true;
			}
		}
		return list;
		int CompareHeroRows(TDEscBackground a, TDEscBackground b)
		{
			bool flag2 = isUnlocked(a);
			bool flag3 = isUnlocked(b);
			if (flag2 != flag3)
			{
				if (!flag2)
				{
					return 1;
				}
				return -1;
			}
			int num2 = b.quality.CompareTo(a.quality);
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = a.heroId.CompareTo(b.heroId);
			if (num3 != 0)
			{
				return num3;
			}
			bool flag4 = a.skinId > 0;
			bool flag5 = b.skinId > 0;
			if (flag4 != flag5)
			{
				if (!flag4)
				{
					return 1;
				}
				return -1;
			}
			return b.id.CompareTo(a.id);
		}
		int CompareSoulRows(TDEscBackground a, TDEscBackground b)
		{
			bool flag2 = isUnlocked(a);
			bool flag3 = isUnlocked(b);
			if (flag2 != flag3)
			{
				if (!flag2)
				{
					return 1;
				}
				return -1;
			}
			int num2 = b.quality.CompareTo(a.quality);
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = a.soulEssenceId.CompareTo(b.soulEssenceId);
			if (num3 != 0)
			{
				return num3;
			}
			return b.id.CompareTo(a.id);
		}
		int CompareStoryCgRows(TDEscBackground a, TDEscBackground b)
		{
			bool flag2 = isUnlocked(a);
			bool flag3 = isUnlocked(b);
			if (flag2 != flag3)
			{
				if (!flag2)
				{
					return 1;
				}
				return -1;
			}
			return b.id.CompareTo(a.id);
		}
	}
}
