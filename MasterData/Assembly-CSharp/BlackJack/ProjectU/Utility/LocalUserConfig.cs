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
		string text = JsonConvert.SerializeObject(m_data);
		return FileUtility.WriteText(m_savePathFormat, text);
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

	public void SetFileName(string _1)
	{
		m_savePathFormat = _1 + "UserId_{0}.txt";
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

	public void AddComposeReceiptId(int _1)
	{
		List<int> list = ((Data.ComposeEnhantReceiptIds == null) ? new List<int>() : new List<int>(Data.ComposeEnhantReceiptIds));
		if (!list.Contains(_1))
		{
			list.Add(_1);
		}
		Data.ComposeEnhantReceiptIds = list.ToArray();
		Save();
	}

	public void AddComposeReceiptSelectId(int _1)
	{
		List<int> list = ((Data.ComposeEnhantReceiptSelectIds == null) ? new List<int>() : new List<int>(Data.ComposeEnhantReceiptSelectIds));
		if (!list.Contains(_1))
		{
			list.Add(_1);
		}
		Data.ComposeEnhantReceiptSelectIds = list.ToArray();
		Save();
	}

	public void AddCharacterSearchKey(string _1)
	{
		if (Data.m_characterSearchKeyList == null)
		{
			Data.m_characterSearchKeyList = new List<string>();
		}
		Data.m_characterSearchKeyList.Remove(_1);
		Data.m_characterSearchKeyList.Add(_1);
		if (Data.m_characterSearchKeyList.Count > CommonUtility.GetConstValue(ConfigableConstId.ConfigableConstId_RecentContactsMaxCount))
		{
			Data.m_characterSearchKeyList.RemoveAt(0);
		}
		Save();
	}

	public void AddComposeWeaponGradeId(int _1)
	{
		List<int> list = ((Data.ComposeWeaponGradeIds == null) ? new List<int>() : new List<int>(Data.ComposeWeaponGradeIds));
		if (!list.Contains(_1))
		{
			list.Add(_1);
		}
		Data.ComposeWeaponGradeIds = list.ToArray();
		Save();
	}

	public void AddCharIdToRedLst(int _1, bool _1, ref string[] _1)
	{
		List<string> list = ((_1 == null) ? new List<string>() : new List<string>(_1));
		bool flag = false;
		string text = _1 + "|" + (_1 ? 1 : 0);
		for (int i = 0; i < list.Count; i++)
		{
			string[] array = list.get_Item(i).Split(new string[1] { "|" }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 2)
			{
				Debug.LogError("in CharacterUtil, id param is error!");
			}
			else if (string.Equals(array[0], _1.ToString()))
			{
				flag = true;
				list.set_Item(i, text);
			}
		}
		if (!flag)
		{
			list.Add(text);
		}
		_1 = list.ToArray();
		Save();
	}

	public int IsCharIdInLocalUserConf(int _1, string[] _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		for (int i = 0; i < _1.Length; i++)
		{
			string[] array = _1[i].Split(new string[1] { "|" }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 2)
			{
				Debug.LogError("in CharacterUtil, id param is error!");
				return -1;
			}
			if (string.Equals(array[0], _1.ToString()))
			{
				return int.Parse(array[1]);
			}
		}
		return -1;
	}

	public void SavePVPLobbyRoomForbidChars(List<int> _1)
	{
		if (Data.PVPLobbyRoomForbidChars == null)
		{
			Data.PVPLobbyRoomForbidChars = new List<int>();
		}
		Data.PVPLobbyRoomForbidChars.Clear();
		if (_1 != null)
		{
			Data.PVPLobbyRoomForbidChars.AddRange(_1);
		}
		Save();
	}

	public void ChangeCharacterRedPointAllBtnIgnoreId(int _1, bool _1)
	{
		if (Data.CharacterRedPointAllBtnIgnoreIds == null)
		{
			Data.CharacterRedPointAllBtnIgnoreIds = new List<int>();
		}
		if (_1 && !Data.CharacterRedPointAllBtnIgnoreIds.Contains(_1))
		{
			Data.CharacterRedPointAllBtnIgnoreIds.Add(_1);
			Save();
		}
		else if (!_1 && Data.CharacterRedPointAllBtnIgnoreIds.Contains(_1))
		{
			Data.CharacterRedPointAllBtnIgnoreIds.Remove(_1);
			Save();
		}
	}

	public void ChangeCharacterRedPointCollectNoRedId(int _1, bool _1)
	{
		if (Data.CharacterRedPointCollectNoRedIds == null)
		{
			Data.CharacterRedPointCollectNoRedIds = new List<int>();
		}
		if (_1 && !Data.CharacterRedPointCollectNoRedIds.Contains(_1))
		{
			Data.CharacterRedPointCollectNoRedIds.Add(_1);
			Save();
		}
		else if (!_1 && Data.CharacterRedPointCollectNoRedIds.Contains(_1))
		{
			Data.CharacterRedPointCollectNoRedIds.Remove(_1);
			Save();
		}
	}

	public void ChangeCharacterRedPointAllBtnClose(bool _1)
	{
		if (_1 != Data.CharacterRedPointAllBtnClose)
		{
			Data.CharacterRedPointAllBtnClose = _1;
			Save();
		}
	}

	public void AddDelegateMissionRecord(int _1, IList<int> _1)
	{
		if (Data == null)
		{
			return;
		}
		DelegateMissionRecordConfig delegateMissionRecordConfig = null;
		foreach (DelegateMissionRecordConfig delegateMissionRecord in Data.DelegateMissionRecordList)
		{
			if (delegateMissionRecord.missionId == _1)
			{
				delegateMissionRecordConfig = delegateMissionRecord;
				break;
			}
		}
		if (delegateMissionRecordConfig == null)
		{
			delegateMissionRecordConfig = new DelegateMissionRecordConfig();
			delegateMissionRecordConfig.missionId = _1;
			Data.DelegateMissionRecordList.Add(delegateMissionRecordConfig);
		}
		delegateMissionRecordConfig.actorIdList.Clear();
		if (_1 != null)
		{
			delegateMissionRecordConfig.actorIdList.AddRange(_1);
		}
		Save();
	}

	public List<int> GetDelegateMissionRecordActorList(int _1)
	{
		foreach (DelegateMissionRecordConfig delegateMissionRecord in Data.DelegateMissionRecordList)
		{
			if (delegateMissionRecord.missionId == _1)
			{
				return delegateMissionRecord.actorIdList;
			}
		}
		return null;
	}

	public void AddFishId(int _1)
	{
		List<int> list = ((Data.FishLevelIds == null) ? new List<int>() : new List<int>(Data.FishLevelIds));
		if (!list.Contains(_1))
		{
			list.Add(_1);
		}
		Data.FishLevelIds = list.ToArray();
		Save();
	}

	public void UpdateUserId()
	{
		m_userId = ((PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer)._0024PeD();
		m_savePathFormat = string.Format(m_savePathFormat, m_userId);
	}

	public void AddAppointLevel(AppointType _1, int _1)
	{
		List<int> list = ((Data.m_appointIdsList == null) ? new List<int>() : new List<int>(Data.m_appointIdsList));
		foreach (int item in list)
		{
			if (ConfigDataLoader.Instance.GetConfigDataAppointInfo(item).AppointType == _1)
			{
				list.Remove(item);
				break;
			}
		}
		list.Add(_1);
		Data.m_appointIdsList = list.ToArray();
		Save();
	}

	public int GetAppointLevel(AppointType _1)
	{
		List<int> list = new List<int>();
		if (Data.m_appointIdsList != null)
		{
			list = new List<int>(Data.m_appointIdsList);
		}
		foreach (int item in list)
		{
			if (ConfigDataLoader.Instance.GetConfigDataAppointInfo(item).AppointType == _1)
			{
				return item;
			}
		}
		return 0;
	}

	public void AddEnteredDunHuangMuralArea(int _1)
	{
		if (Data.DunHuangEnteredMuralAreaIds == null || !Data.DunHuangEnteredMuralAreaIds.Contains(_1))
		{
			int[] dunHuangEnteredMuralAreaIds;
			if (Data.DunHuangEnteredMuralAreaIds == null)
			{
				dunHuangEnteredMuralAreaIds = new int[1] { _1 };
			}
			else
			{
				List<int> list = Data.DunHuangEnteredMuralAreaIds.ToList();
				list.Add(_1);
				dunHuangEnteredMuralAreaIds = list.ToArray();
			}
			Data.DunHuangEnteredMuralAreaIds = dunHuangEnteredMuralAreaIds;
			Save();
		}
	}

	public void SaveSuHunData(SoulMergeSuHunPanelData _1, SoulFilterPlanUIData _1, List<int> _1)
	{
		bool flag = false;
		if (_1 != null)
		{
			Data.SuHunData = _1.CopyData();
			flag = true;
		}
		if (_1 != null)
		{
			Data.SuHunFilterData = new SoulFilterPlanUIData(_1.DicFilterValues, _1);
			flag = true;
		}
		if (flag)
		{
			Save();
		}
	}
}
