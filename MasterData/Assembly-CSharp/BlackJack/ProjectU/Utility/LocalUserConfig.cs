using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Misc;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Utility;

public class LocalUserConfig
{
	private string m_userId;

	private static LocalUserConfig s_instance;

	private LocalUserConfigData m_data;

	private string m_savePathFormat;

	public bool IsShowBattleDangerRange
	{
		get
		{
			return Data.IsShowBattleDangerRange;
		}
		set
		{
			Data.IsShowBattleDangerRange = value;
			Save();
		}
	}

	public LocalUserConfigData Data => m_data;

	public static LocalUserConfig Instance
	{
		get
		{
			return s_instance;
		}
		set
		{
			s_instance = value;
		}
	}

	public LocalUserConfig()
	{
		m_data = new LocalUserConfigData();
	}

	public bool Save()
	{
		if (string.IsNullOrEmpty(m_savePathFormat))
		{
			return false;
		}
		string p = JsonConvert.SerializeObject(m_data);
		return FileUtility.WriteText(m_savePathFormat, p);
	}

	public static bool IsNeedShowCombatDamagePreview()
	{
		if (s_instance != null && s_instance.m_data != null)
		{
			return s_instance.m_data.CombatPredict == 1;
		}
		return false;
	}

	private void ResetLocalUserConfigData()
	{
		Data.CombatAniMode = 0;
		Data.CombatSpeed = 1;
		Data.m_isAscend = 1;
		Data.m_characterSortType = 0;
		Data.ComposeEnhantReceiptIds = null;
		Data.ComposeEnhantReceiptSelectIds = null;
		Data.ComposeWeaponGradeIds = null;
		Data.CaveRaidSppedUp = false;
		Data.ScreenRecordOn = false;
		Data.ChatSafetyWarningTime = new DateTime(1970, 1, 1);
		Data.NewYearEnterTime = new DateTime(1970, 1, 1);
		Data.IsShowBattleDangerRange = false;
		Data.TianDiZhanJiChallengeSelectedLevel = 0;
		Data.FaBaoFuMoNewOpenSlots = null;
		Data.SuHunFilterData = null;
		Data.SuHunData = null;
		Data.ChallengeNewHardFormationRecord.Clear();
	}

	public void SetFileName(string p1)
	{
		m_savePathFormat = p1 + "UserId_{0}.txt";
	}

	public bool Load()
	{
		if (string.IsNullOrEmpty(m_savePathFormat))
		{
			ResetLocalUserConfigData();
			return false;
		}
		if (!FileUtility.IsFileExist(m_savePathFormat))
		{
			ResetLocalUserConfigData();
			return false;
		}
		string value = FileUtility.ReadText(m_savePathFormat);
		if (string.IsNullOrEmpty(value))
		{
			ResetLocalUserConfigData();
			return false;
		}
		try
		{
			LocalUserConfigData localUserConfigData = JsonConvert.DeserializeObject<LocalUserConfigData>(value);
			if (localUserConfigData != null)
			{
				m_data = localUserConfigData;
			}
		}
		catch (Exception ex)
		{
			ResetLocalUserConfigData();
			Debug.LogError(ex.Message);
		}
		return true;
	}

	public void AddComposeReceiptId(int p1)
	{
		List<int> list = ((Data.ComposeEnhantReceiptIds == null) ? new List<int>() : new List<int>(Data.ComposeEnhantReceiptIds));
		if (!list.Contains(p1))
		{
			list.Add(p1);
		}
		Data.ComposeEnhantReceiptIds = list.ToArray();
		Save();
	}

	public void AddComposeReceiptSelectId(int p1)
	{
		List<int> list = ((Data.ComposeEnhantReceiptSelectIds == null) ? new List<int>() : new List<int>(Data.ComposeEnhantReceiptSelectIds));
		if (!list.Contains(p1))
		{
			list.Add(p1);
		}
		Data.ComposeEnhantReceiptSelectIds = list.ToArray();
		Save();
	}

	public void AddCharacterSearchKey(string p1)
	{
		if (Data.m_characterSearchKeyList == null)
		{
			Data.m_characterSearchKeyList = new List<string>();
		}
		Data.m_characterSearchKeyList.Remove(p1);
		Data.m_characterSearchKeyList.Add(p1);
		if (Data.m_characterSearchKeyList.Count > CommonUtility.GetConstValue(ConfigableConstId.ConfigableConstId_RecentContactsMaxCount))
		{
			Data.m_characterSearchKeyList.RemoveAt(0);
		}
		Save();
	}

	public void AddComposeWeaponGradeId(int p1)
	{
		List<int> list = ((Data.ComposeWeaponGradeIds == null) ? new List<int>() : new List<int>(Data.ComposeWeaponGradeIds));
		if (!list.Contains(p1))
		{
			list.Add(p1);
		}
		Data.ComposeWeaponGradeIds = list.ToArray();
		Save();
	}

	public void AddCharIdToRedLst(int p1, bool p2, ref string[] p3)
	{
		List<string> list = ((p3 == null) ? new List<string>() : new List<string>(p3));
		bool flag = false;
		string text = p1 + "|" + (p2 ? 1 : 0);
		for (int i = 0; i < list.Count; i++)
		{
			string[] array = list.get_Item(i).Split(new string[1] { "|" }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 2)
			{
				Debug.LogError("in CharacterUtil, id param is error!");
			}
			else if (string.Equals(array[0], p1.ToString()))
			{
				flag = true;
				list.set_Item(i, text);
			}
		}
		if (!flag)
		{
			list.Add(text);
		}
		p3 = list.ToArray();
		Save();
	}

	public int IsCharIdInLocalUserConf(int p1, string[] p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		for (int i = 0; i < p2.Length; i++)
		{
			string[] array = p2[i].Split(new string[1] { "|" }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 2)
			{
				Debug.LogError("in CharacterUtil, id param is error!");
				return -1;
			}
			if (string.Equals(array[0], p1.ToString()))
			{
				return int.Parse(array[1]);
			}
		}
		return -1;
	}

	public void SavePVPLobbyRoomForbidChars(List<int> p1)
	{
		if (Data.PVPLobbyRoomForbidChars == null)
		{
			Data.PVPLobbyRoomForbidChars = new List<int>();
		}
		Data.PVPLobbyRoomForbidChars.Clear();
		if (p1 != null)
		{
			Data.PVPLobbyRoomForbidChars.AddRange(p1);
		}
		Save();
	}

	public void ChangeCharacterRedPointAllBtnIgnoreId(int p1, bool p2)
	{
		if (Data.CharacterRedPointAllBtnIgnoreIds == null)
		{
			Data.CharacterRedPointAllBtnIgnoreIds = new List<int>();
		}
		if (p2 && !Data.CharacterRedPointAllBtnIgnoreIds.Contains(p1))
		{
			Data.CharacterRedPointAllBtnIgnoreIds.Add(p1);
			Save();
		}
		else if (!p2 && Data.CharacterRedPointAllBtnIgnoreIds.Contains(p1))
		{
			Data.CharacterRedPointAllBtnIgnoreIds.Remove(p1);
			Save();
		}
	}

	public void ChangeCharacterRedPointCollectNoRedId(int p1, bool p2)
	{
		if (Data.CharacterRedPointCollectNoRedIds == null)
		{
			Data.CharacterRedPointCollectNoRedIds = new List<int>();
		}
		if (p2 && !Data.CharacterRedPointCollectNoRedIds.Contains(p1))
		{
			Data.CharacterRedPointCollectNoRedIds.Add(p1);
			Save();
		}
		else if (!p2 && Data.CharacterRedPointCollectNoRedIds.Contains(p1))
		{
			Data.CharacterRedPointCollectNoRedIds.Remove(p1);
			Save();
		}
	}

	public void ChangeCharacterRedPointAllBtnClose(bool p1)
	{
		if (p1 != Data.CharacterRedPointAllBtnClose)
		{
			Data.CharacterRedPointAllBtnClose = p1;
			Save();
		}
	}

	public void AddDelegateMissionRecord(int p1, IList<int> p2)
	{
		if (Data == null)
		{
			return;
		}
		DelegateMissionRecordConfig delegateMissionRecordConfig = null;
		foreach (DelegateMissionRecordConfig delegateMissionRecord in Data.DelegateMissionRecordList)
		{
			if (delegateMissionRecord.missionId == p1)
			{
				delegateMissionRecordConfig = delegateMissionRecord;
				break;
			}
		}
		if (delegateMissionRecordConfig == null)
		{
			delegateMissionRecordConfig = new DelegateMissionRecordConfig();
			delegateMissionRecordConfig.missionId = p1;
			Data.DelegateMissionRecordList.Add(delegateMissionRecordConfig);
		}
		delegateMissionRecordConfig.actorIdList.Clear();
		if (p2 != null)
		{
			delegateMissionRecordConfig.actorIdList.AddRange(p2);
		}
		Save();
	}

	public List<int> GetDelegateMissionRecordActorList(int p1)
	{
		foreach (DelegateMissionRecordConfig delegateMissionRecord in Data.DelegateMissionRecordList)
		{
			if (delegateMissionRecord.missionId == p1)
			{
				return delegateMissionRecord.actorIdList;
			}
		}
		return null;
	}

	public void AddFishId(int p1)
	{
		List<int> list = ((Data.FishLevelIds == null) ? new List<int>() : new List<int>(Data.FishLevelIds));
		if (!list.Contains(p1))
		{
			list.Add(p1);
		}
		Data.FishLevelIds = list.ToArray();
		Save();
	}

	public void UpdateUserId()
	{
		m_userId = ((PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer)._0024qkD();
		m_savePathFormat = string.Format(m_savePathFormat, m_userId);
	}

	public void AddAppointLevel(AppointType p1, int p2)
	{
		List<int> list = ((Data.m_appointIdsList == null) ? new List<int>() : new List<int>(Data.m_appointIdsList));
		foreach (int item in list)
		{
			if (ConfigDataLoader.Instance.GetConfigDataAppointInfo(item).AppointType == p1)
			{
				list.Remove(item);
				break;
			}
		}
		list.Add(p2);
		Data.m_appointIdsList = list.ToArray();
		Save();
	}

	public int GetAppointLevel(AppointType p1)
	{
		List<int> list = new List<int>();
		if (Data.m_appointIdsList != null)
		{
			list = new List<int>(Data.m_appointIdsList);
		}
		foreach (int item in list)
		{
			if (ConfigDataLoader.Instance.GetConfigDataAppointInfo(item).AppointType == p1)
			{
				return item;
			}
		}
		return 0;
	}

	public void AddEnteredDunHuangMuralArea(int p1)
	{
		if (Data.DunHuangEnteredMuralAreaIds == null || !Data.DunHuangEnteredMuralAreaIds.Contains(p1))
		{
			int[] dunHuangEnteredMuralAreaIds;
			if (Data.DunHuangEnteredMuralAreaIds == null)
			{
				dunHuangEnteredMuralAreaIds = new int[1] { p1 };
			}
			else
			{
				List<int> list = Data.DunHuangEnteredMuralAreaIds.ToList();
				list.Add(p1);
				dunHuangEnteredMuralAreaIds = list.ToArray();
			}
			Data.DunHuangEnteredMuralAreaIds = dunHuangEnteredMuralAreaIds;
			Save();
		}
	}

	public void SaveSuHunData(SoulMergeSuHunPanelData p1, SoulFilterPlanUIData p2, List<int> p3)
	{
		bool flag = false;
		if (p1 != null)
		{
			Data.SuHunData = p1.CopyData();
			flag = true;
		}
		if (p2 != null)
		{
			Data.SuHunFilterData = new SoulFilterPlanUIData(p2.DicFilterValues, p3);
			flag = true;
		}
		if (flag)
		{
			Save();
		}
	}
}
