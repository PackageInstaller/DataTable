using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI.MainCity;

public class MainMenuStore : BaseStore
{
	public const int BackgroundSlotCount = 5;

	private const string SlotPrefsKeyPrefix = "MainMenuBg_Slot_";

	private const string PlayModePrefsKeyPrefix = "MainMenuBg_PlayMode_";

	private static readonly EMainMenuBgTabType[] s_allBgTabTypes = new EMainMenuBgTabType[3]
	{
		EMainMenuBgTabType.Default,
		EMainMenuBgTabType.HeroSoul,
		EMainMenuBgTabType.StoryCg
	};

	private static readonly Dictionary<EMainMenuBgTabType, int[]> s_initialBackgroundSlotTableIdsByTab = new Dictionary<EMainMenuBgTabType, int[]>();

	private static readonly Dictionary<EMainMenuBgTabType, int> s_initialBackgroundPlayModeByTab = new Dictionary<EMainMenuBgTabType, int>();

	private static readonly Dictionary<EMainMenuBgTabType, int[]> s_modifiedBackgroundSlotTableIdsByTab = new Dictionary<EMainMenuBgTabType, int[]>();

	private static readonly Dictionary<EMainMenuBgTabType, int> s_modifiedBackgroundPlayModeByTab = new Dictionary<EMainMenuBgTabType, int>();

	private static bool s_mainMenuBgChangePageSessionActive;

	private static readonly Dictionary<EMainMenuBgTabType, int[]> s_committedSlotCacheByTab = new Dictionary<EMainMenuBgTabType, int[]>();

	private static readonly Dictionary<EMainMenuBgTabType, int> s_committedPlayModeCacheByTab = new Dictionary<EMainMenuBgTabType, int>();

	public static bool IsMainMenuBgChangePageSessionActive => s_mainMenuBgChangePageSessionActive;

	public static event Action<EMainMenuBgTabType> EscBackgroundSyncedFromServer;

	private static string BuildBackgroundSlotPrefsKey(EMainMenuBgTabType tabType, int slotIndex)
	{
		return string.Format("{0}_{1}{2}_{3}", AzurWorld.playerMgr.myPlayerId, "MainMenuBg_Slot_", (int)tabType, slotIndex);
	}

	private static string BuildBackgroundPlayModePrefsKey(EMainMenuBgTabType tabType)
	{
		return string.Format("{0}_{1}{2}", AzurWorld.playerMgr.myPlayerId, "MainMenuBg_PlayMode_", (int)tabType);
	}

	private static int[] ReadBackgroundSlotTableIdsFromPrefs(EMainMenuBgTabType tabType)
	{
		int[] array = new int[5];
		for (int i = 0; i < 5; i++)
		{
			array[i] = PlayerPrefsUtility.GetInt(BuildBackgroundSlotPrefsKey(tabType, i), 0, forceNoEncrypt: true);
		}
		SanitizeSlotTableIds(array);
		return array;
	}

	private static void SanitizeSlotTableIds(int[] ids)
	{
		double time = TimeUtility.NowServer;
		for (int i = 0; i < ids.Length; i++)
		{
			int num = ids[i];
			if (num <= 0)
			{
				ids[i] = 0;
				continue;
			}
			TDEscBackground data = TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetData(num, showErrorTips: false);
			if (data.id != num || (data.timelimit > 0 && !AzurWorld.CommonTimeManager.IsTimeLimitOnline(data.timelimit, time)))
			{
				ids[i] = 0;
			}
		}
	}

	private static int ReadBackgroundPlayModeFromPrefs(EMainMenuBgTabType tabType)
	{
		return NormalizePlayMode(PlayerPrefsUtility.GetInt(BuildBackgroundPlayModePrefsKey(tabType), 1, forceNoEncrypt: true));
	}

	private static int NormalizePlayMode(int raw)
	{
		if (!Enum.IsDefined(typeof(EMainMenuBgPlayMode), raw))
		{
			return 1;
		}
		return raw;
	}

	private static int[] NormalizeSlotTableIdsToArray(IReadOnlyList<int> tableIds)
	{
		int[] array = new int[5];
		for (int i = 0; i < 5; i++)
		{
			int num = ((tableIds != null && i < tableIds.Count) ? tableIds.get_Item(i) : 0);
			if (num < 0)
			{
				num = 0;
			}
			array[i] = num;
		}
		return array;
	}

	private static int[] CopySlotArray(int[] source)
	{
		if (source == null || source.Length != 5)
		{
			return null;
		}
		int[] array = new int[5];
		Array.Copy(source, array, 5);
		return array;
	}

	private static bool SlotArraysEqual(int[] a, int[] b)
	{
		if (a == null || b == null || a.Length != 5 || b.Length != 5)
		{
			return false;
		}
		for (int i = 0; i < 5; i++)
		{
			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	public static int[] GetBackgroundSlotTableIds(EMainMenuBgTabType tabType)
	{
		if (s_committedSlotCacheByTab.TryGetValue(tabType, out var value) && value != null && value.Length == 5)
		{
			return CopySlotArray(value);
		}
		int[] array = ReadBackgroundSlotTableIdsFromPrefs(tabType);
		s_committedSlotCacheByTab.set_Item(tabType, array);
		return CopySlotArray(array);
	}

	public static int GetBackgroundPlayMode(EMainMenuBgTabType tabType)
	{
		if (s_committedPlayModeCacheByTab.TryGetValue(tabType, out var value))
		{
			return value;
		}
		int num = ReadBackgroundPlayModeFromPrefs(tabType);
		s_committedPlayModeCacheByTab.set_Item(tabType, num);
		return num;
	}

	public static void SetBackgroundSlotTableIds(EMainMenuBgTabType tabType, IReadOnlyList<int> tableIds)
	{
		int[] array = NormalizeSlotTableIdsToArray(tableIds);
		for (int i = 0; i < 5; i++)
		{
			PlayerPrefsUtility.SetInt(BuildBackgroundSlotPrefsKey(tabType, i), array[i], forceNoEncrypt: true);
		}
		s_committedSlotCacheByTab.set_Item(tabType, array);
		PlayerPrefsUtility.Save();
	}

	public static void SetBackgroundPlayMode(EMainMenuBgTabType tabType, int playMode)
	{
		PlayerPrefsUtility.SetInt(BuildBackgroundPlayModePrefsKey(tabType), playMode, forceNoEncrypt: true);
		s_committedPlayModeCacheByTab.set_Item(tabType, playMode);
		PlayerPrefsUtility.Save();
	}

	public static void InvalidateBackgroundSlotCache(EMainMenuBgTabType? tabType = null)
	{
		if (tabType.HasValue)
		{
			s_committedSlotCacheByTab.Remove(tabType.Value);
		}
		else
		{
			s_committedSlotCacheByTab.Clear();
		}
	}

	public static void InvalidateBackgroundPlayModeCache(EMainMenuBgTabType? tabType = null)
	{
		if (tabType.HasValue)
		{
			s_committedPlayModeCacheByTab.Remove(tabType.Value);
		}
		else
		{
			s_committedPlayModeCacheByTab.Clear();
		}
	}

	public static void BeginMainMenuBgChangePageSession()
	{
		s_mainMenuBgChangePageSessionActive = true;
		s_initialBackgroundSlotTableIdsByTab.Clear();
		s_initialBackgroundPlayModeByTab.Clear();
		s_modifiedBackgroundSlotTableIdsByTab.Clear();
		s_modifiedBackgroundPlayModeByTab.Clear();
		for (int i = 0; i < s_allBgTabTypes.Length; i++)
		{
			EMainMenuBgTabType eMainMenuBgTabType = s_allBgTabTypes[i];
			int[] array = ReadBackgroundSlotTableIdsFromPrefs(eMainMenuBgTabType);
			s_initialBackgroundSlotTableIdsByTab.set_Item(eMainMenuBgTabType, (int[])array.Clone());
			s_modifiedBackgroundSlotTableIdsByTab.set_Item(eMainMenuBgTabType, (int[])array.Clone());
			int value = ReadBackgroundPlayModeFromPrefs(eMainMenuBgTabType);
			s_initialBackgroundPlayModeByTab.set_Item(eMainMenuBgTabType, value);
			s_modifiedBackgroundPlayModeByTab.set_Item(eMainMenuBgTabType, value);
		}
	}

	public static void EndMainMenuBgChangePageSession()
	{
		s_mainMenuBgChangePageSessionActive = false;
		s_initialBackgroundSlotTableIdsByTab.Clear();
		s_modifiedBackgroundSlotTableIdsByTab.Clear();
		s_initialBackgroundPlayModeByTab.Clear();
		s_modifiedBackgroundPlayModeByTab.Clear();
	}

	public static int[] GetModifiedBackgroundSlotTableIds(EMainMenuBgTabType tabType)
	{
		if (!s_mainMenuBgChangePageSessionActive)
		{
			return GetBackgroundSlotTableIds(tabType);
		}
		if (s_modifiedBackgroundSlotTableIdsByTab.TryGetValue(tabType, out var value) && value != null && value.Length == 5)
		{
			return CopySlotArray(value);
		}
		return GetBackgroundSlotTableIds(tabType);
	}

	public static void SetModifiedBackgroundSlotTableIds(EMainMenuBgTabType tabType, IReadOnlyList<int> tableIds)
	{
		if (!s_mainMenuBgChangePageSessionActive)
		{
			SetBackgroundSlotTableIds(tabType, tableIds);
		}
		else
		{
			s_modifiedBackgroundSlotTableIdsByTab.set_Item(tabType, NormalizeSlotTableIdsToArray(tableIds));
		}
	}

	public static bool HasBackgroundSlotDraftDiffForTab(EMainMenuBgTabType tabType)
	{
		if (!s_mainMenuBgChangePageSessionActive)
		{
			return false;
		}
		if (!s_initialBackgroundSlotTableIdsByTab.TryGetValue(tabType, out var value) || !s_modifiedBackgroundSlotTableIdsByTab.TryGetValue(tabType, out var value2) || value == null || value2 == null)
		{
			return false;
		}
		return !SlotArraysEqual(value, value2);
	}

	public static void CommitModifiedBackgroundSlotsToInitialAndPrefs(EMainMenuBgTabType tabType)
	{
		if (s_mainMenuBgChangePageSessionActive && s_modifiedBackgroundSlotTableIdsByTab.TryGetValue(tabType, out var value) && value != null)
		{
			SetBackgroundSlotTableIds(tabType, value);
			int[] array = (int[])value.Clone();
			s_initialBackgroundSlotTableIdsByTab.set_Item(tabType, array);
			s_modifiedBackgroundSlotTableIdsByTab.set_Item(tabType, (int[])array.Clone());
		}
	}

	public static int GetModifiedBackgroundPlayMode(EMainMenuBgTabType tabType)
	{
		if (!s_mainMenuBgChangePageSessionActive)
		{
			return GetBackgroundPlayMode(tabType);
		}
		if (s_modifiedBackgroundPlayModeByTab.TryGetValue(tabType, out var value))
		{
			return value;
		}
		return GetBackgroundPlayMode(tabType);
	}

	public static void SetModifiedBackgroundPlayMode(EMainMenuBgTabType tabType, EMainMenuBgPlayMode playMode)
	{
		if (!s_mainMenuBgChangePageSessionActive)
		{
			SetBackgroundPlayMode(tabType, (int)playMode);
		}
		else
		{
			s_modifiedBackgroundPlayModeByTab.set_Item(tabType, (int)playMode);
		}
	}

	public static bool HasBackgroundPlayModeDraftDiffForTab(EMainMenuBgTabType tabType)
	{
		if (!s_mainMenuBgChangePageSessionActive)
		{
			return false;
		}
		if (!s_initialBackgroundPlayModeByTab.TryGetValue(tabType, out var value) || !s_modifiedBackgroundPlayModeByTab.TryGetValue(tabType, out var value2))
		{
			return false;
		}
		return value != value2;
	}

	public static void CommitModifiedBackgroundPlayModeToInitialAndPrefs(EMainMenuBgTabType tabType)
	{
		if (s_mainMenuBgChangePageSessionActive && s_modifiedBackgroundPlayModeByTab.TryGetValue(tabType, out var value))
		{
			SetBackgroundPlayMode(tabType, value);
			s_initialBackgroundPlayModeByTab.set_Item(tabType, value);
		}
	}

	public static void FillOrderedNonZeroEscBackgroundSlotIds(EMainMenuBgTabType tabType, List<int> outIds)
	{
		if (outIds == null)
		{
			throw new ArgumentNullException("outIds");
		}
		outIds.Clear();
		int[] backgroundSlotTableIds = GetBackgroundSlotTableIds(tabType);
		for (int i = 0; i < 5; i++)
		{
			int num = backgroundSlotTableIds[i];
			if (num > 0)
			{
				outIds.Add(num);
			}
		}
	}

	public static List<int> GetOrderedNonZeroEscBackgroundSlotIds(EMainMenuBgTabType tabType)
	{
		List<int> list = new List<int>(5);
		FillOrderedNonZeroEscBackgroundSlotIds(tabType, list);
		return list;
	}

	public override void Initialize()
	{
		InvalidateBackgroundSlotCache();
	}

	public override void Clear()
	{
		InvalidateBackgroundSlotCache();
		MainMenuState.ClearServerEscBackgroundUnlockCache();
	}

	public static bool TryMapEscBgTabTypeToClient(EscBgTabType serverTab, out EMainMenuBgTabType clientTab)
	{
		switch (serverTab)
		{
		case EscBgTabType.EscBgTabTypeDefault:
			clientTab = EMainMenuBgTabType.Default;
			return true;
		case EscBgTabType.EscBgTabTypeRole:
			clientTab = EMainMenuBgTabType.HeroSoul;
			return true;
		case EscBgTabType.EscBgTabTypePlot:
			clientTab = EMainMenuBgTabType.StoryCg;
			return true;
		default:
			clientTab = EMainMenuBgTabType.Default;
			return false;
		}
	}

	public static EscBgTabType MapClientTabToEscBgTabType(EMainMenuBgTabType tab)
	{
		return tab switch
		{
			EMainMenuBgTabType.Default => EscBgTabType.EscBgTabTypeDefault, 
			EMainMenuBgTabType.HeroSoul => EscBgTabType.EscBgTabTypeRole, 
			EMainMenuBgTabType.StoryCg => EscBgTabType.EscBgTabTypePlot, 
			_ => EscBgTabType.EscBgTabTypeInvalid, 
		};
	}

	private static int MapServerPlayTypeToClientInt(EscBgPlayType playType)
	{
		return playType switch
		{
			EscBgPlayType.EscBgPlayTypeRandom => 2, 
			EscBgPlayType.EscBgPlayTypeCycle => 1, 
			_ => 1, 
		};
	}

	private static EscBgPlayType MapClientPlayModeToServer(EMainMenuBgPlayMode mode)
	{
		if (mode != EMainMenuBgPlayMode.Random)
		{
			return EscBgPlayType.EscBgPlayTypeCycle;
		}
		return EscBgPlayType.EscBgPlayTypeRandom;
	}

	public static void ApplyServerEscBackgroundInfo(EscBackgrounInfo info)
	{
		if (info == null || !TryMapEscBgTabTypeToClient(info.tabType, out var clientTab))
		{
			return;
		}
		int[] array = new int[5];
		if (info.slots != null)
		{
			foreach (EscBackgroundSlotInfo slot in info.slots)
			{
				if (slot != null)
				{
					uint slotId = slot.slotId;
					if (slotId >= 1 && slotId <= 5)
					{
						int num = (int)(slotId - 1);
						uint backgroundId = slot.backgroundId;
						array[num] = (int)((backgroundId <= int.MaxValue) ? backgroundId : 0);
					}
				}
			}
		}
		SanitizeSlotTableIds(array);
		int num2 = NormalizePlayMode(MapServerPlayTypeToClientInt(info.playType));
		SetBackgroundSlotTableIds(clientTab, array);
		SetBackgroundPlayMode(clientTab, num2);
		MainMenuBgChangeState.CurrentTab = clientTab;
		if (s_mainMenuBgChangePageSessionActive)
		{
			int[] array2 = (int[])array.Clone();
			s_initialBackgroundSlotTableIdsByTab.set_Item(clientTab, (int[])array2.Clone());
			s_modifiedBackgroundSlotTableIdsByTab.set_Item(clientTab, array2);
			s_initialBackgroundPlayModeByTab.set_Item(clientTab, num2);
			s_modifiedBackgroundPlayModeByTab.set_Item(clientTab, num2);
		}
		EscBackgroundSyncedFromServer?.Invoke(clientTab);
	}

	public void OnSocketEscBackgroundInfo(int _, EscBackgrounInfo info)
	{
		if (info != null)
		{
			ApplyServerEscBackgroundInfo(info);
		}
	}

	public void OnSocketEscBackgroundUnlockBgs(int _, EscBackgroundUnlockInfo info)
	{
		MainMenuState.ApplyEscBackgroundUnlockFromServer(info);
	}

	private static string FormatCsvInts(int[] values)
	{
		if (values == null)
		{
			return "null";
		}
		return string.Join(",", Array.ConvertAll(values, (int x) => x.ToString()));
	}

	private static string FormatCsvUints(uint[] values)
	{
		if (values == null)
		{
			return "null";
		}
		return string.Join(",", Array.ConvertAll(values, (uint x) => x.ToString()));
	}

	private static void PersistEscBackgroundDraftToPrefsAfterSaveAck(EMainMenuBgTabType tabType)
	{
		if (s_mainMenuBgChangePageSessionActive)
		{
			CommitModifiedBackgroundSlotsToInitialAndPrefs(tabType);
			CommitModifiedBackgroundPlayModeToInitialAndPrefs(tabType);
		}
		else
		{
			int[] modifiedBackgroundSlotTableIds = GetModifiedBackgroundSlotTableIds(tabType);
			SetBackgroundSlotTableIds(tabType, modifiedBackgroundSlotTableIds);
			SetBackgroundPlayMode(tabType, GetModifiedBackgroundPlayMode(tabType));
		}
	}

	public static void RequestSaveEscBackgroundDraft(EMainMenuBgTabType tabType, Action<bool> onComplete = null)
	{
		EscBgTabType escBgTabType = MapClientTabToEscBgTabType(tabType);
		if (escBgTabType == EscBgTabType.EscBgTabTypeInvalid)
		{
			onComplete?.Invoke(obj: false);
			return;
		}
		int[] modifiedBackgroundSlotTableIds = GetModifiedBackgroundSlotTableIds(tabType);
		int modifiedBackgroundPlayMode = GetModifiedBackgroundPlayMode(tabType);
		EMainMenuBgPlayMode mode = ((!Enum.IsDefined(typeof(EMainMenuBgPlayMode), modifiedBackgroundPlayMode)) ? EMainMenuBgPlayMode.Sequential : ((EMainMenuBgPlayMode)modifiedBackgroundPlayMode));
		CSSaveEscBackground cSSaveEscBackground = ProtoFactory.Get<CSSaveEscBackground>();
		cSSaveEscBackground.SetTabType(escBgTabType);
		cSSaveEscBackground.SetPlayType(MapClientPlayModeToServer(mode));
		cSSaveEscBackground.slots.Clear();
		for (int i = 0; i < 5; i++)
		{
			EscBackgroundSlotInfo escBackgroundSlotInfo = ProtoFactory.Get<EscBackgroundSlotInfo>();
			escBackgroundSlotInfo.SetSlotId((uint)(i + 1));
			escBackgroundSlotInfo.SetBackgroundId((modifiedBackgroundSlotTableIds[i] >= 0) ? ((uint)modifiedBackgroundSlotTableIds[i]) : 0u);
			cSSaveEscBackground.slots.Add(escBackgroundSlotInfo);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoSaveEscBackgroundInfo, cSSaveEscBackground, (int errCode, object _) =>
		{
			bool flag = errCode == 0;
			if (flag)
			{
				PersistEscBackgroundDraftToPrefsAfterSaveAck(tabType);
				MainMenuBgChangeState.CurrentTab = tabType;
				EscBackgroundSyncedFromServer?.Invoke(tabType);
			}
			onComplete?.Invoke(flag);
		}, isMask: false);
	}
}
