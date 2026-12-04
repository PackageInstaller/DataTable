#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace Model;

public class ModelRole : ModelBase
{
	public enum RoleConst
	{
		RewardContent = 5073,
		BuyFromShop = 7005,
		GotoObtain = 190,
		Upgrade = 189,
		MaxGrade = 191,
		UpgradSuccess = 192,
		ObtainRole = 555,
		SkillTag = 837,
		RoleExpConst = 17006,
		KeyReward = 53301,
		RoleMaxGradeTips = 53302,
		QuickSelect = 53303,
		ClearSelect = 53304,
		SendSelect = 53305,
		UpgradeLvLessTips = 53306,
		UpgradeWithMaxTips = 53307,
		UpgradeNoItemSelectTips = 53308,
		UpgradeExtraExpNotReturnTip = 53309,
		UpgradeLvPreviewTitle = 53312,
		UpgradeLvUpTitle = 53313,
		UpgradeItemLackTips = 53314,
		UpgradeLvFinished = 53315,
		UpgradeLvUnfinished = 53316,
		UpgradeItemUseMore = 53317
	}

	private class RoleVOInfo
	{
		public string eventName;

		public int cfgId;

		private bool isPlaying;

		private string animEffectName;

		public RoleVOInfo(string eventName)
		{
			isPlaying = false;
			this.eventName = eventName;
			Play();
		}

		public RoleVOInfo(int cfgId)
		{
			this.cfgId = cfgId;
			isPlaying = false;
			VoiceConfig voiceConfig = PbConfigManager.GetTables().TbVoiceConfig.Get(cfgId);
			eventName = voiceConfig.Voice;
			animEffectName = ((voiceConfig.TriggerTypeCondition.Length > 1) ? voiceConfig.TriggerTypeCondition[1] : string.Empty);
			Play();
		}

		public void Play(string eventName = "")
		{
			if (!string.IsNullOrEmpty(eventName))
			{
				this.eventName = eventName;
				cfgId = 0;
			}
			isPlaying = true;
			Debug.Log("Role Voice " + this.eventName);
			AudioManager.Instance.PostVOXEvent(this.eventName, EventFinishedCb);
			if (!string.IsNullOrEmpty(animEffectName))
			{
				Debug.Log("Role Post Effect " + animEffectName);
				AudioManager.Instance.PostVOXEvent(animEffectName);
			}
		}

		public bool IsTroopVO()
		{
			if (cfgId == 0)
			{
				return false;
			}
			VoiceConfig voiceConfig = PbConfigManager.GetTables().TbVoiceConfig.Get(cfgId);
			if (voiceConfig == null)
			{
				return false;
			}
			if (voiceConfig.TriggerType == 1)
			{
				return true;
			}
			return false;
		}

		private void EventFinishedCb()
		{
			isPlaying = false;
		}

		public void Stop()
		{
			Debug.Log("Role Voice Stop " + eventName);
			string stopEventName = GetStopEventName(eventName);
			if (!string.IsNullOrEmpty(stopEventName))
			{
				AudioManager.Instance.PostVOXEvent(stopEventName);
			}
			string stopEventName2 = GetStopEventName(animEffectName);
			AudioManager.Instance.PostVOXEvent(stopEventName2);
		}

		private string GetStopEventName(string playName)
		{
			if (string.IsNullOrEmpty(playName) || !playName.StartsWith("play_"))
			{
				return "";
			}
			return "stop_" + playName.Substring(5);
		}
	}

	private Dictionary<int, RoleInfo> _dicRoleInfo = new Dictionary<int, RoleInfo>();

	public RoleSelectData UI_RoleData;

	private bool isPlayBgm;

	private string roleBgm = "play_bgm_main_character_01";

	private RoleVOInfo _curPlayingVO;

	public Dictionary<int, RoleInfo> DicRoleInfo => _dicRoleInfo;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_NotifyALLRoleInfo), On_SC_RefreshAllRole);
		BindServerMessage(typeof(SC_NotifyRoleInfo), On_SC_RefreshRole);
		BindServerMessage(typeof(SC_RoleGradeUp), On_SC_RoleGradeUp);
		BindServerMessage(typeof(SC_GetRoleBuildPassiveSkillIdList), On_SC_RefreshRoleSkill);
		BindServerMessage(typeof(SC_NotifyRoleBuildPassiveSkillId), On_SC_RoleGradeNewSkill);
		BindServerMessage(typeof(SC_NotifyExpireRole), On_SC_NotifyExpireRole);
		BindServerMessage(typeof(SC_GetGradeReward), On_SC_GetGradeReward);
		BindServerMessage(typeof(SC_RoleAddAffection), On_SC_RoleAddAffection);
		Signals.Get<OnItemTypeRefresh>().AddListener(OnItemDataRefresh);
		Signals.Get<ReLoginSignal>().AddListener(OnReLogin);
		Signals.Get<PostRoleVOEventByEventName>().AddListener(PostRoleVOEvent);
		Signals.Get<PostRoleVOEventByVOCfgId>().AddListener(PostRoleVOEvent);
		FullScreenWindowController instance = MonoSingleton<FullScreenWindowController>.Instance;
		instance.OnBeginInFullScreenWindow = (Action<bool>)Delegate.Combine(instance.OnBeginInFullScreenWindow, new Action<bool>(OpenFullScreenWindow));
		UI_RoleData = new RoleSelectData();
	}

	protected override void Dtor()
	{
		FullScreenWindowController instance = MonoSingleton<FullScreenWindowController>.Instance;
		instance.OnInFullScreenWindow = (Action<bool>)Delegate.Remove(instance.OnInFullScreenWindow, new Action<bool>(OpenFullScreenWindow));
		Signals.Get<PostRoleVOEventByEventName>().RemoveListener(PostRoleVOEvent);
		Signals.Get<PostRoleVOEventByVOCfgId>().RemoveListener(PostRoleVOEvent);
		UnbindServerMessage(typeof(SC_NotifyALLRoleInfo), On_SC_RefreshAllRole);
		UnbindServerMessage(typeof(SC_NotifyRoleInfo), On_SC_RefreshRole);
		UnbindServerMessage(typeof(SC_RoleGradeUp), On_SC_RoleGradeUp);
		UnbindServerMessage(typeof(SC_GetRoleBuildPassiveSkillIdList), On_SC_RefreshRoleSkill);
		UnbindServerMessage(typeof(SC_NotifyRoleBuildPassiveSkillId), On_SC_RoleGradeNewSkill);
		UnbindServerMessage(typeof(SC_NotifyExpireRole), On_SC_NotifyExpireRole);
		UnbindServerMessage(typeof(SC_GetGradeReward), On_SC_GetGradeReward);
		UnbindServerMessage(typeof(SC_RoleAddAffection), On_SC_RoleAddAffection);
		Signals.Get<OnItemTypeRefresh>().RemoveListener(OnItemDataRefresh);
		Signals.Get<ReLoginSignal>().RemoveListener(OnReLogin);
	}

	protected override void OnReset()
	{
		_dicRoleInfo.Clear();
		UI_RoleData.Clear();
	}

	public void ShowRoleListWindow(int roleId = 0, int tabIndex = 0, bool resetRoleData = true)
	{
		ModelTroop model = ModelFacade4All.GetModel<ModelTroop>();
		if (!model.CanEditTeam(showTips: false))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110206uL);
			return;
		}
		if (roleId == 0)
		{
			roleId = model.GetCurTroop().aryTroopInfo[0].id;
		}
		if (resetRoleData)
		{
			UI_RoleData = new RoleSelectData();
			UI_RoleData.roleId = roleId;
			UI_RoleData.filter = int.MaxValue;
			UI_RoleData.sortOrder = RoleSortOrder.Descending;
			UI_RoleData.sortType = RoleSortType.Level;
		}
		if (!IsRoleUIWindowOpen())
		{
			if (tabIndex == 0)
			{
				MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("RoleDetailsMainWindowController", UI_RoleData);
				return;
			}
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("RoleDetailsWindowController", UI_RoleData);
			Signals.Get<ScreenTopTabChangeSignal>().Dispatch("RoleDetailsWindowController", tabIndex);
		}
	}

	public bool ShowRoleUpgradeWindow(int roleId, bool showTips = false)
	{
		if (roleId == 0)
		{
			return false;
		}
		bool flag = TryGetRole(roleId, out var role);
		if (!flag || !role.IsOwned())
		{
			if (showTips)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(335uL);
			}
			return false;
		}
		int nextKeyRewardGrade = GetNextKeyRewardGrade(roleId);
		RoleGradeData roleGradeData = new RoleGradeData();
		roleGradeData.roleId = roleId;
		roleGradeData.beforeGrade = (flag ? role.grade : 0);
		roleGradeData.afterGrade = roleGradeData.beforeGrade + 1;
		roleGradeData.windowType = ((nextKeyRewardGrade != -1) ? 1 : 0);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsStrategyUpgradeWindowController", roleGradeData);
		return true;
	}

	public void PlayRoleBgm(bool play)
	{
		if (play && !isPlayBgm)
		{
			isPlayBgm = true;
			BgmManager.Instance.PlayBGM(roleBgm);
		}
		else if (!play && isPlayBgm)
		{
			isPlayBgm = false;
			BgmManager.Instance.StopBGM(roleBgm);
		}
	}

	public void ShowRoleSkinWindow(int skinId)
	{
		cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(skinId);
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("RoleDetailsWindowController"))
		{
			UI_RoleData.roleId = roleSkin.RoleId;
			UI_RoleData.skinId = skinId;
			UI_RoleData.openWindowType = EUIRoleOpenWindowType.RoleSkin;
			UI_RoleData.closeWindowType = EUIRoleCloseWindowType.BackToPreviousWindow;
			Signals.Get<OnRoleNavigateChanged>().Dispatch();
		}
		else
		{
			RoleSelectData roleSelectData = new RoleSelectData(roleSkin.RoleId);
			roleSelectData.openWindowType = EUIRoleOpenWindowType.RoleSkin;
			roleSelectData.closeWindowType = EUIRoleCloseWindowType.BackToPreviousWindow;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsWindowController", roleSelectData);
		}
	}

	public void ShowWeaponSkinWindow(int skinId)
	{
		int roleIDByWeaponSkin = ModelFacade4All.GetModel<ModelSkin>().GetRoleIDByWeaponSkin(skinId);
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("RoleDetailsWindowController"))
		{
			UI_RoleData.roleId = roleIDByWeaponSkin;
			UI_RoleData.skinId = skinId;
			UI_RoleData.openWindowType = EUIRoleOpenWindowType.RoleWeapon;
			UI_RoleData.closeWindowType = EUIRoleCloseWindowType.BackToPreviousWindow;
			Signals.Get<OnRoleNavigateChanged>().Dispatch();
		}
		else
		{
			RoleSelectData roleSelectData = new RoleSelectData(roleIDByWeaponSkin);
			roleSelectData.skinId = skinId;
			roleSelectData.openWindowType = EUIRoleOpenWindowType.RoleWeapon;
			roleSelectData.closeWindowType = EUIRoleCloseWindowType.BackToPreviousWindow;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsWindowController", roleSelectData);
		}
	}

	public void ShowUpgradeWindow(int roleId)
	{
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("RoleDetailsWindowController"))
		{
			UI_RoleData.roleId = roleId;
			UI_RoleData.openWindowType = EUIRoleOpenWindowType.Upgrade;
			UI_RoleData.closeWindowType = EUIRoleCloseWindowType.BackToPreviousWindow;
			Signals.Get<OnRoleNavigateChanged>().Dispatch();
		}
		else
		{
			RoleSelectData roleSelectData = new RoleSelectData(roleId);
			roleSelectData.roleId = roleId;
			roleSelectData.openWindowType = EUIRoleOpenWindowType.Upgrade;
			roleSelectData.closeWindowType = EUIRoleCloseWindowType.BackToPreviousWindow;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsWindowController", roleSelectData);
		}
	}

	public void ShowWeaponTypeInfoWindow(int roleId = 0, string parentId = null)
	{
		RoleSelectData roleSelectData = new RoleSelectData();
		roleSelectData.roleId = roleId;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleWeaponTypeInfoPanelController", roleSelectData);
	}

	public override bool OnCheckNavigateUI(int tbId)
	{
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(tbId);
		if (navigate == null)
		{
			return false;
		}
		switch (navigate.Type)
		{
		case 1000:
			ShowRoleListWindow(navigate.IParam1, navigate.IParam2);
			if (navigate.IParam2 == 3)
			{
				Signals.Get<ScreenLeftTabChangeSignal>().Dispatch("RoleAvatarDecorationPanelController", navigate.IParam2);
			}
			else if (navigate.IParam2 == 4)
			{
				ShowRoleUpgradeWindow(navigate.IParam1, showTips: true);
			}
			return true;
		case 1010:
			ShowRoleListWindow(navigate.IParam1, 1);
			return true;
		case 1030:
			ShowRoleListWindow(navigate.IParam1, 2);
			return true;
		case 1040:
			ShowRoleListWindow(navigate.IParam1, 3);
			Signals.Get<ScreenLeftTabChangeSignal>().Dispatch("RoleAvatarDecorationPanelController", navigate.IParam2);
			return true;
		case 1013:
			ShowRoleUpgradeWindow(navigate.IParam1, showTips: true);
			return true;
		default:
			return false;
		}
	}

	public bool TryGetRole(int id, out RoleInfo role)
	{
		if (_dicRoleInfo.TryGetValue(id, out role) && role.IsAvailable())
		{
			return true;
		}
		return false;
	}

	public bool TryGetRoleByItemId(int itemId, out RoleInfo role)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			role = null;
			return false;
		}
		if (_dicRoleInfo.TryGetValue(itemsBase.Param1, out role) && role.IsAvailable())
		{
			return true;
		}
		return false;
	}

	public bool IsInTrial(int id)
	{
		if (!_dicRoleInfo.ContainsKey(id))
		{
			return false;
		}
		return _dicRoleInfo.get_Item(id).IsInTrial();
	}

	public void GetRoleList(ref List<RoleSort> listSort, int troopIndex = -1)
	{
		listSort.Clear();
		foreach (RoleBaseConfig data in PbConfigManager.GetTables().TbRoleBase.DataList)
		{
			bool owned = TryGetRole(data.Id, out var role);
			RoleSort roleSort = new RoleSort();
			roleSort.id = data.Id;
			roleSort.grade = role?.grade ?? 0;
			roleSort.owned = owned;
			roleSort.order = data.Order;
			Dictionary<int, int> dic = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
			UIUtils.GetRoleGradeAttributeDic(roleSort.id, roleSort.grade, ref dic);
			roleSort.maxHp = dic.get_Item(4);
			roleSort.maxArmor = dic.get_Item(6);
			roleSort.bulletDamage = dic.get_Item(9004);
			roleSort.type = ((troopIndex != -1) ? 1 : 0);
			listSort.Add(roleSort);
		}
		listSort.Sort(SortRole_Lv_Descending);
	}

	public List<RoleBaseConfig> GetRoleCfgList()
	{
		return PbConfigManager.GetTables().TbRoleBase.DataList.Where((RoleBaseConfig cfg) => cfg.IfShow).ToList();
	}

	public void GetOwnedRoleList(ref List<RoleSort> listSort, int troopIndex = -1)
	{
		listSort.Clear();
		foreach (RoleBaseConfig data in PbConfigManager.GetTables().TbRoleBase.DataList)
		{
			if (data.IfShow)
			{
				bool flag = TryGetRole(data.Id, out var role);
				if (flag)
				{
					RoleSort roleSort = new RoleSort();
					roleSort.id = data.Id;
					roleSort.grade = role?.grade ?? 0;
					roleSort.owned = flag;
					Dictionary<int, int> dic = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
					UIUtils.GetRoleGradeAttributeDic(roleSort.id, roleSort.grade, ref dic);
					roleSort.maxHp = dic.get_Item(4);
					roleSort.maxArmor = dic.get_Item(6);
					roleSort.bulletDamage = dic.get_Item(9004);
					roleSort.type = ((troopIndex != -1) ? 1 : 0);
					roleSort.order = data.Order;
					listSort.Add(roleSort);
				}
			}
		}
		listSort.Sort(SortRole_Lv_Descending);
	}

	public void GetOwnedRoleList_ByGetTime(ref List<RoleSort> listSort, bool isSortAcending = true)
	{
		listSort.Clear();
		foreach (RoleBaseConfig data in PbConfigManager.GetTables().TbRoleBase.DataList)
		{
			if (TryGetRole(data.Id, out var role) && role.IsOwned())
			{
				RoleSort roleSort = new RoleSort();
				roleSort.id = data.Id;
				roleSort.getTime = role.getTime;
				roleSort.grade = role?.grade ?? 0;
				roleSort.order = data.Order;
				roleSort.type = 2;
				listSort.Add(roleSort);
			}
		}
		if (isSortAcending)
		{
			listSort.Sort(SortRole_GetTime_Acending);
		}
		else
		{
			listSort.Sort(SortRole_GetTime_Descending);
		}
	}

	public (int, int) GetRoleNum()
	{
		List<RoleSort> listSort = new List<RoleSort>();
		GetRoleList(ref listSort);
		int num = 0;
		foreach (RoleSort item in listSort)
		{
			if (item.owned)
			{
				num++;
			}
		}
		return (num, listSort.Count);
	}

	public void GetRoleList4Show(ref List<RoleSort> roleList4Show)
	{
		List<RoleSort> listSort = CollectionPool<List<RoleSort>, RoleSort>.Get();
		GetRoleList(ref listSort);
		List<RoleType> dataList = PbConfigManager.GetTables().TbRoleType.DataList;
		int[] array = new int[dataList.Count];
		int i = 0;
		for (int count = dataList.Count; i < count; i++)
		{
			array[i] = dataList.get_Item(i).Id;
		}
		roleList4Show.Clear();
		foreach (RoleSort item in listSort)
		{
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(item.id);
			if (!roleBaseConfig.IfShow)
			{
				continue;
			}
			RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
			int num = Array.IndexOf(array, roleType.Id);
			if (num != -1 && (UI_RoleData.filter & (1 << num)) <= 0)
			{
				continue;
			}
			if (UI_RoleData.roleLockType == ERoleSelectLockType.All)
			{
				roleList4Show.Add(item);
				continue;
			}
			bool owned = item.owned;
			if ((owned && UI_RoleData.roleLockType == ERoleSelectLockType.Unlock) || (!owned && UI_RoleData.roleLockType == ERoleSelectLockType.Lock))
			{
				roleList4Show.Add(item);
			}
		}
		SortRoleByTypeOrder(ref roleList4Show);
	}

	public int SortRole_GetTime_Descending(RoleSort l, RoleSort r)
	{
		if (l.getTime == r.getTime)
		{
			if (l.order != r.order)
			{
				return r.order - l.order;
			}
			return l.id - r.id;
		}
		return (int)(r.getTime - l.getTime);
	}

	public int SortRole_GetTime_Acending(RoleSort l, RoleSort r)
	{
		if (l.getTime == r.getTime)
		{
			if (l.order != r.order)
			{
				return r.order - l.order;
			}
			return l.id - r.id;
		}
		return (int)(l.getTime - r.getTime);
	}

	public void SortRoleByTypeOrder(ref List<RoleSort> sortList)
	{
		RoleSortType sortType = UI_RoleData.sortType;
		RoleSortOrder sortOrder = UI_RoleData.sortOrder;
		switch (sortType)
		{
		case RoleSortType.Level:
			if (sortOrder == RoleSortOrder.Descending)
			{
				sortList.Sort(SortRole_Lv_Descending);
			}
			else
			{
				sortList.Sort(SortRole_Lv_Acending);
			}
			break;
		case RoleSortType.MaxHp:
			if (sortOrder == RoleSortOrder.Descending)
			{
				sortList.Sort(SortRole_MaxHp_Descending);
			}
			else
			{
				sortList.Sort(SortRole_MaxHp_Ascending);
			}
			break;
		case RoleSortType.MaxArmor:
			if (sortOrder == RoleSortOrder.Descending)
			{
				sortList.Sort(SortRole_MaxArmor_Descending);
			}
			else
			{
				sortList.Sort(SortRole_MaxArmor_Ascending);
			}
			break;
		case RoleSortType.BulletDamage:
			if (sortOrder == RoleSortOrder.Descending)
			{
				sortList.Sort(SortRole_Damage_Descending);
			}
			else
			{
				sortList.Sort(SortRole_Damage_Ascending);
			}
			break;
		}
	}

	public static int SortRole_Lv_Descending(RoleSort l, RoleSort r)
	{
		if (l.owned == r.owned)
		{
			if (r.grade == l.grade)
			{
				if (l.order != r.order)
				{
					return r.order - l.order;
				}
				return l.id - r.id;
			}
			return r.grade - l.grade;
		}
		if (!l.owned)
		{
			return 1;
		}
		return -1;
	}

	public static int SortRole_Lv_Acending(RoleSort l, RoleSort r)
	{
		if (l.owned == r.owned)
		{
			if (r.grade == l.grade)
			{
				if (l.order != r.order)
				{
					return r.order - l.order;
				}
				return l.id - r.id;
			}
			return l.grade - r.grade;
		}
		if (!l.owned)
		{
			return 1;
		}
		return -1;
	}

	public static int SortRole_MaxHp_Descending(RoleSort l, RoleSort r)
	{
		return SortFunc(l, r, l.maxHp, r.maxHp, isAscending: false);
	}

	public static int SortRole_MaxHp_Ascending(RoleSort l, RoleSort r)
	{
		return SortFunc(l, r, l.maxHp, r.maxHp, isAscending: true);
	}

	public static int SortRole_MaxArmor_Descending(RoleSort l, RoleSort r)
	{
		return SortFunc(l, r, l.maxArmor, r.maxArmor, isAscending: false);
	}

	public static int SortRole_MaxArmor_Ascending(RoleSort l, RoleSort r)
	{
		return SortFunc(l, r, l.maxArmor, r.maxArmor, isAscending: true);
	}

	public static int SortRole_Damage_Descending(RoleSort l, RoleSort r)
	{
		return SortFunc(l, r, l.bulletDamage, r.bulletDamage, isAscending: false);
	}

	public static int SortRole_Damage_Ascending(RoleSort l, RoleSort r)
	{
		return SortFunc(l, r, l.bulletDamage, r.bulletDamage, isAscending: true);
	}

	private static int SortFunc(RoleSort l, RoleSort r, int l_num, int r_num, bool isAscending)
	{
		if (l.owned == r.owned)
		{
			if (l_num == r_num)
			{
				if (l.order != r.order)
				{
					return r.order - l.order;
				}
				return l.id - r.id;
			}
			if (!isAscending)
			{
				return r_num - l_num;
			}
			return l_num - r_num;
		}
		if (!l.owned)
		{
			return 1;
		}
		return -1;
	}

	public Dictionary<int, int> GetMaxAttrDicFromRoles()
	{
		Dictionary<int, int> dictionary = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		List<RoleBaseConfig> dataList = PbConfigManager.GetTables().TbRoleBase.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			RoleBaseConfig roleBaseConfig = dataList.get_Item(i);
			bool flag = TryGetRole(roleBaseConfig.Id, out var role);
			Dictionary<int, int> dic = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
			UIUtils.GetRoleGradeAttributeDic(roleBaseConfig.Id, flag ? role.grade : 0, ref dic);
			foreach (KeyValuePair<int, int> item in dic)
			{
				dictionary.set_Item(item.Key, math.max(dictionary.ContainsKey(item.Key) ? dictionary.get_Item(item.Key) : 0, item.Value));
			}
			Dictionary<int, int> dic2 = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
			UIUtils.GetWeaponAttrWithGrad(roleBaseConfig.Id, flag ? role.grade : 0, ref dic2);
			foreach (KeyValuePair<int, int> item2 in dic2)
			{
				if (roleBaseConfig.Id != 2001004001 || item2.Key != 1005)
				{
					dictionary.set_Item(item2.Key, math.max(dictionary.ContainsKey(item2.Key) ? dictionary.get_Item(item2.Key) : 0, item2.Value));
				}
			}
			CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(dic);
			CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(dic2);
		}
		return dictionary;
	}

	public int GetRoleMainSkillLevel(int roleId, int grade = -1)
	{
		bool flag = TryGetRole(roleId, out var role);
		int result = -1;
		if (flag && grade == -1)
		{
			grade = role.grade;
		}
		if (flag)
		{
			for (int num = grade; num >= 1; num--)
			{
				RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(role.id, num);
				if (roleGrade.SkillLevel != 0)
				{
					return roleGrade.SkillLevel;
				}
			}
			return 1;
		}
		return result;
	}

	public void GetRoleWeaponAttrText(int roleId, ref Dictionary<int, string> dic, int grade = -1)
	{
		if (grade == -1)
		{
			grade = (TryGetRole(roleId, out var role) ? role.grade : 0);
		}
		Dictionary<int, int> dic2 = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		UIUtils.GetWeaponAttrWithGrad(roleId, grade, ref dic2);
		foreach (KeyValuePair<int, int> item in dic2)
		{
			cfg.common.Attribute data = PbConfigManager.GetTables().TbAttribute.Get(item.Key);
			if (roleId == 2001004001 && item.Key == 1005)
			{
				dic.set_Item(item.Key, "∞");
			}
			else
			{
				dic.set_Item(item.Key, data.GetTbAttrUIText(item.Value));
			}
		}
		CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(dic2);
	}

	public int GetDefaultRoleSkin(int roleId)
	{
		if (TryGetRole(roleId, out var role))
		{
			return role.usingSkin;
		}
		return PbConfigManager.GetTables().TbRoleBase.Get(roleId).InitialSkin;
	}

	public int GetDefaultWeaponSkin(int roleId)
	{
		if (TryGetRole(roleId, out var role))
		{
			return role.usingWeaponSkin;
		}
		return PbConfigManager.GetTables().TbRoleBase.Get(roleId).InitEquip.get_Item(0);
	}

	public void ApplyTrailingEffect(int roleId, int effectId)
	{
		if (roleId == 0)
		{
			foreach (KeyValuePair<int, RoleInfo> item in _dicRoleInfo)
			{
				item.Value.trailingEffectId = effectId;
			}
			return;
		}
		if (TryGetRole(roleId, out var role))
		{
			role.trailingEffectId = effectId;
		}
	}

	public void WearAvatarDecoration(int roleId, int partId, int adId, int index)
	{
		if (_dicRoleInfo.TryGetValue(roleId, out var value))
		{
			RoleWearADData value2 = null;
			if (!value.dicRoleWearADData.TryGetValue(partId, out value2))
			{
				value2 = GenericPool<RoleWearADData>.Get();
				value.dicRoleWearADData.set_Item(partId, value2);
			}
			value2.id = adId;
			value2.index = index;
		}
	}

	public int GetADWearIndex(int roleId, int adId)
	{
		if (_dicRoleInfo.TryGetValue(roleId, out var value))
		{
			foreach (KeyValuePair<int, RoleWearADData> dicRoleWearADDatum in value.dicRoleWearADData)
			{
				if (dicRoleWearADDatum.Value.id == adId)
				{
					return dicRoleWearADDatum.Value.index;
				}
			}
		}
		return -1;
	}

	public int GetADWearRole(int adId, int index)
	{
		foreach (KeyValuePair<int, RoleInfo> item in _dicRoleInfo)
		{
			foreach (KeyValuePair<int, RoleWearADData> dicRoleWearADDatum in item.Value.dicRoleWearADData)
			{
				if (dicRoleWearADDatum.Value.id == adId && dicRoleWearADDatum.Value.index == index)
				{
					return item.Key;
				}
			}
		}
		return 0;
	}

	public int GetADWearId(int roleId, int partId)
	{
		if (_dicRoleInfo.TryGetValue(roleId, out var value) && value.dicRoleWearADData.TryGetValue(partId, out var value2))
		{
			return value2.id;
		}
		return 0;
	}

	public int GetADWearPart(int roleId, int adId)
	{
		if (_dicRoleInfo.TryGetValue(roleId, out var value))
		{
			foreach (KeyValuePair<int, RoleWearADData> dicRoleWearADDatum in value.dicRoleWearADData)
			{
				if (dicRoleWearADDatum.Value.id == adId)
				{
					return dicRoleWearADDatum.Key;
				}
			}
		}
		return 0;
	}

	public void GoToBuyRoleDirectly(int roleId, Transform transform)
	{
		PbConfigManager.GetTables();
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (roleBaseConfig != null)
		{
			if (roleBaseConfig.ProductId != 0)
			{
				ModelFacade4Lobby.GetModel<ModelShop>().ShowStorePurchaseWindow(roleBaseConfig.ProductId);
			}
			else if (roleBaseConfig.ObtainNavigate != 0)
			{
				ModelFacade4All.GetModel<ModelItem>().ShowItemDetailsTips(roleBaseConfig.ObtainNavigate, 1L, transform);
			}
		}
	}

	public void GoToBuyRole(int roleId, Transform transform)
	{
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (roleBaseConfig != null)
		{
			model.GoToObtain(roleBaseConfig.ObtainNavigate, 1L, transform);
		}
	}

	private bool IsRoleUIWindowOpen()
	{
		List<string> list = CollectionPool<List<string>, string>.Get();
		list.Add("RoleDetailsWindowController");
		list.Add("RoleDetailsStrategyUpgradeWindowController");
		list.Add("RoleDetailsStrategyUpgradeSuccessWindowController");
		list.Add("RoleDetailsStrategyViewPanelController");
		for (int i = 0; i < list.Count; i++)
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(list.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckAnyRoleGrade(int grade)
	{
		foreach (RoleInfo value in _dicRoleInfo.Values)
		{
			if (value.IsAvailable() && value.grade >= grade)
			{
				return true;
			}
		}
		return false;
	}

	public int GetOwnedRoleCount()
	{
		int num = 0;
		foreach (RoleBaseConfig data in PbConfigManager.GetTables().TbRoleBase.DataList)
		{
			if (data.IfShow && TryGetRole(data.Id, out var _))
			{
				num++;
			}
		}
		return num;
	}

	public void SimulateOwnedBattleHeroSyncInfo(List<CustomGamePlay.RoleInfo> _fillList)
	{
		foreach (RoleInfo value in _dicRoleInfo.Values)
		{
			CustomGamePlay.RoleInfo item = new CustomGamePlay.RoleInfo
			{
				RoleId = (uint)value.id,
				Level = value.grade,
				AiId = 0,
				RoleSkinID = value.usingSkin
			};
			_fillList.Add(item);
		}
	}

	public void SimulateNotOwnedBattleHeroSyncInfo(List<CustomGamePlay.RoleInfo> _fillList)
	{
		List<RoleBaseConfig> dataList = PbConfigManager.GetTables().TbRoleBase.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			RoleBaseConfig roleBaseConfig = dataList.get_Item(i);
			if (!TryGetRole(roleBaseConfig.Id, out var _))
			{
				CustomGamePlay.RoleInfo item = new CustomGamePlay.RoleInfo
				{
					RoleId = (uint)roleBaseConfig.Id,
					Level = 1,
					AiId = 0,
					RoleSkinID = 0
				};
				_fillList.Add(item);
			}
		}
	}

	private void OnReLogin(bool isLogin)
	{
		UI_RoleData.Clear();
	}

	public void On_CS_RoleGrade(int id, int grade)
	{
		CS_RoleGradeUp cS_RoleGradeUp = GenericPool<CS_RoleGradeUp>.Get();
		cS_RoleGradeUp.RoleId = id;
		cS_RoleGradeUp.Grade = grade;
		NetManager.Instance.Send(cS_RoleGradeUp);
		GenericPool<CS_RoleGradeUp>.Release(cS_RoleGradeUp, collectionCheck: false);
	}

	public void On_CS_RoleAddAffection(int roleId, List<RoleUpgradeItemData> itemList)
	{
		if (roleId == 0)
		{
			return;
		}
		if (itemList == null || itemList.Count == 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(53308uL);
			return;
		}
		if (!ModelFacade4All.GetModel<ModelTroop>().CanEditTeam(showTips: false))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110208uL);
		}
		CS_RoleAddAffection cS_RoleAddAffection = GenericPool<CS_RoleAddAffection>.Get();
		cS_RoleAddAffection.RoleId = roleId;
		cS_RoleAddAffection.AffectionMap.Clear();
		for (int i = 0; i < itemList.Count; i++)
		{
			RoleUpgradeItemData roleUpgradeItemData = itemList.get_Item(i);
			if (roleUpgradeItemData.useCount > 0)
			{
				if (cS_RoleAddAffection.AffectionMap.ContainsKey(roleUpgradeItemData.itemId))
				{
					cS_RoleAddAffection.AffectionMap.get_Item(roleUpgradeItemData.itemId) += roleUpgradeItemData.useCount;
				}
				else
				{
					cS_RoleAddAffection.AffectionMap.set_Item(roleUpgradeItemData.itemId, roleUpgradeItemData.useCount);
				}
			}
		}
		NetManager.Instance.Send(cS_RoleAddAffection);
		GenericPool<CS_RoleAddAffection>.Release(cS_RoleAddAffection, collectionCheck: false);
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: true);
	}

	public void On_CS_RefreshRoleSkill(int id)
	{
		if (TryGetRole(id, out var role))
		{
			role.listSkillRedPoint.Clear();
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.BDCompendiumRole_Mul, id);
		}
		CS_GetRoleBuildPassiveSkillIdList cS_GetRoleBuildPassiveSkillIdList = GenericPool<CS_GetRoleBuildPassiveSkillIdList>.Get();
		cS_GetRoleBuildPassiveSkillIdList.RoleId = id;
		NetManager.Instance.Send(cS_GetRoleBuildPassiveSkillIdList);
		GenericPool<CS_GetRoleBuildPassiveSkillIdList>.Release(cS_GetRoleBuildPassiveSkillIdList, collectionCheck: false);
	}

	public void On_CS_LookUserRole(int id)
	{
		if (_dicRoleInfo.ContainsKey(id) && _dicRoleInfo.get_Item(id).isNew)
		{
			_dicRoleInfo.get_Item(id).isNew = false;
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewRoleNum_Mul, id);
			CS_LookUserRole cS_LookUserRole = GenericPool<CS_LookUserRole>.Get();
			cS_LookUserRole.RoleId = id;
			NetManager.Instance.Send(cS_LookUserRole);
			GenericPool<CS_LookUserRole>.Release(cS_LookUserRole, collectionCheck: false);
		}
	}

	public void On_CS_GetGrageReward(int roleId, List<int> gradeList)
	{
		CS_GetGradeReward cS_GetGradeReward = GenericPool<CS_GetGradeReward>.Get();
		cS_GetGradeReward.GradeIdList.Clear();
		cS_GetGradeReward.RoleId = roleId;
		for (int i = 0; i < gradeList.Count; i++)
		{
			cS_GetGradeReward.GradeIdList.Add(gradeList.get_Item(i));
		}
		NetManager.Instance.Send(cS_GetGradeReward);
		GenericPool<CS_GetGradeReward>.Release(cS_GetGradeReward, collectionCheck: false);
	}

	private int CheckSkinId(int roleId, int skinId)
	{
		if (PbConfigManager.GetTables().TbRoleSkin.Get(skinId) == null)
		{
			return PbConfigManager.GetTables().TbRoleBase.Get(roleId)?.InitialSkin ?? 0;
		}
		return skinId;
	}

	private int CheckWeaponSkinId(int roleId, int skinId)
	{
		if (PbConfigManager.GetTables().TbWeaponSkin.Get(skinId) == null)
		{
			return PbConfigManager.GetTables().TbRoleBase.Get(roleId)?.InitEquip.get_Item(0) ?? 0;
		}
		return skinId;
	}

	private void On_SC_RefreshAllRole(IMessage iMsg)
	{
		if (!(iMsg is SC_NotifyALLRoleInfo sC_NotifyALLRoleInfo))
		{
			CSnapLogInstance.Error("SC_GetUserRoleInfo Error");
			return;
		}
		_dicRoleInfo = new Dictionary<int, RoleInfo>();
		List<int> list = CollectionPool<List<int>, int>.Get();
		list.AddRange(sC_NotifyALLRoleInfo.Roles.Keys);
		list.Sort();
		foreach (int item in list)
		{
			if (sC_NotifyALLRoleInfo.Roles.TryGetValue(item, out var value))
			{
				_dicRoleInfo.set_Item(item, PBRole2RoleInfo(value));
				ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewRoleNum_Mul, item, notify: false);
				ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.BDCompendiumRole_Mul, item);
			}
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	private void On_SC_RefreshRole(IMessage iMsg)
	{
		if (!(iMsg is SC_NotifyRoleInfo sC_NotifyRoleInfo))
		{
			CSnapLogInstance.Error("SC_NotifyRoleInfo Error");
			return;
		}
		if (_dicRoleInfo == null)
		{
			_dicRoleInfo = new Dictionary<int, RoleInfo>();
		}
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		foreach (KeyValuePair<int, Role> role in sC_NotifyRoleInfo.Roles)
		{
			RoleInfo roleInfo = PBRole2RoleInfo(role.Value);
			if (_dicRoleInfo.ContainsKey(role.Key))
			{
				if (_dicRoleInfo.get_Item(role.Key).IsInTrial() && roleInfo.IsInTrial())
				{
					MonoSingleton<UIViewManager>.Instance.ShowMessageTips(roleInfo.GetAddedTimeTips());
				}
			}
			else if (roleInfo.IsInTrial())
			{
				model.AddRolePopShow(role.Key, isGet: true);
			}
			_dicRoleInfo.set_Item(role.Key, roleInfo);
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewRoleNum_Mul, role.Key, notify: false);
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.BDCompendiumRole_Mul, role.Key);
			Signals.Get<UpdateRoleSignal>().Dispatch();
		}
		model.CheckQueuePopShow();
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewRoleNum_Mul);
	}

	private RoleInfo PBRole2RoleInfo(Role pbRole)
	{
		RoleInfo roleInfo = new RoleInfo();
		roleInfo.id = pbRole.CfgId;
		roleInfo.grade = pbRole.Grade;
		roleInfo.gradeExp = pbRole.GradeExp;
		roleInfo.getTime = pbRole.GetTime;
		roleInfo.usingWeaponSkin = CheckWeaponSkinId(roleInfo.id, pbRole.WeaponSkinId);
		roleInfo.usingWeaponSkin_2 = pbRole.SecondaryWeaponSkinId;
		roleInfo.usingSkin = CheckSkinId(roleInfo.id, pbRole.SkinId);
		roleInfo.listPassiveSkill = new List<int>(pbRole.PassiveSkillIdList);
		roleInfo.listSkillRedPoint = new List<int>(pbRole.BDReds);
		roleInfo.listRewardFlags = new List<int>(pbRole.GradeRewardFlags);
		roleInfo.isNew = pbRole.IsNew;
		roleInfo.trailingEffectId = pbRole.TrailingEffectId;
		roleInfo.SetTrialData(pbRole.ExperienceCardId, pbRole.ExpireTime, pbRole.LastAddTime);
		roleInfo.dicRoleWearADData = new Dictionary<int, RoleWearADData>();
		foreach (KeyValuePair<int, RoleAvatarDecoration> item in pbRole.AvatarDecorationWearMap)
		{
			RoleWearADData roleWearADData = new RoleWearADData();
			roleWearADData.id = item.Value.Id;
			roleWearADData.index = item.Value.Index;
			roleInfo.dicRoleWearADData.set_Item(item.Key, roleWearADData);
		}
		return roleInfo;
	}

	private void On_SC_RoleGradeUp(IMessage iMsg)
	{
		SC_RoleGradeUp sC_RoleGradeUp = iMsg as SC_RoleGradeUp;
		if (sC_RoleGradeUp.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_RoleGradeUp.ErrorCode);
			return;
		}
		if (TryGetRole(sC_RoleGradeUp.RoleId, out var role))
		{
			role.grade = sC_RoleGradeUp.AfterGrade;
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewRoleNum_Mul, sC_RoleGradeUp.RoleId);
		Signals.Get<RoleGradeUpSignal>().Dispatch(new RoleGradeData(sC_RoleGradeUp.RoleId, sC_RoleGradeUp.BeforeGrade, sC_RoleGradeUp.AfterGrade));
		CSnapLogInstance.Publish($"[ModelRole] 角色升阶 role:{sC_RoleGradeUp.RoleId} 引导中：{MonoSingleton<GuideManager>.Instance.Guiding}");
		if (!MonoSingleton<GuideManager>.Instance.Guiding)
		{
			MonoSingleton<DataAnalyticsManager>.Instance.DAMicaEvent_PVP_Num();
		}
	}

	private void On_SC_RefreshRoleSkill(IMessage iMsg)
	{
		SC_GetRoleBuildPassiveSkillIdList sC_GetRoleBuildPassiveSkillIdList = iMsg as SC_GetRoleBuildPassiveSkillIdList;
		RoleInfo role;
		if (sC_GetRoleBuildPassiveSkillIdList.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GetRoleBuildPassiveSkillIdList.ErrorCode);
		}
		else if (TryGetRole(sC_GetRoleBuildPassiveSkillIdList.RoleId, out role))
		{
			role.listPassiveSkill.Clear();
			role.listPassiveSkill.AddRange(sC_GetRoleBuildPassiveSkillIdList.PassiveSkillIdList);
			role.listSkillRedPoint.Clear();
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.BDCompendiumRole_Mul, role.id);
		}
	}

	private void On_SC_RoleGradeNewSkill(IMessage iMsg)
	{
		if (!(iMsg is SC_NotifyRoleBuildPassiveSkillId sC_NotifyRoleBuildPassiveSkillId))
		{
			CSnapLogInstance.Error("SC_NotifyRoleBuildPassiveSkillId Error");
			return;
		}
		if (TryGetRole(sC_NotifyRoleBuildPassiveSkillId.RoleId, out var role) && !role.listPassiveSkill.Contains(sC_NotifyRoleBuildPassiveSkillId.PassiveSkillId))
		{
			role.listPassiveSkill.Add(sC_NotifyRoleBuildPassiveSkillId.PassiveSkillId);
			role.listSkillRedPoint.Add(sC_NotifyRoleBuildPassiveSkillId.PassiveSkillId);
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.BDCompendiumRole_Mul, sC_NotifyRoleBuildPassiveSkillId.RoleId);
		}
		Signals.Get<RoleGradeNewBuildSignal>().Dispatch(sC_NotifyRoleBuildPassiveSkillId.PassiveSkillId);
	}

	private void On_SC_NotifyExpireRole(IMessage iMsg)
	{
		if (!(iMsg is SC_NotifyExpireRole sC_NotifyExpireRole) || sC_NotifyExpireRole.RoleIds.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < sC_NotifyExpireRole.RoleIds.Count; i++)
		{
			if (_dicRoleInfo.ContainsKey(sC_NotifyExpireRole.RoleIds.get_Item(i)))
			{
				_dicRoleInfo.get_Item(sC_NotifyExpireRole.RoleIds.get_Item(i)).SetTrialExpired();
				_dicRoleInfo.Remove(sC_NotifyExpireRole.RoleIds.get_Item(i));
				ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewRoleNum_Mul, sC_NotifyExpireRole.RoleIds.get_Item(i), notify: false);
				ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.BDCompendiumRole_Mul, sC_NotifyExpireRole.RoleIds.get_Item(i), notify: false);
				Signals.Get<RoleTrialExpiredSignal>().Dispatch(new RoleExpiredData(sC_NotifyExpireRole.RoleIds.get_Item(i), 0, 0, 0, 0uL));
			}
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewRoleNum_Mul);
	}

	private void On_SC_GetGradeReward(IMessage iMsg)
	{
		SC_GetGradeReward sC_GetGradeReward = iMsg as SC_GetGradeReward;
		if (sC_GetGradeReward.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GetGradeReward.ErrorCode);
			return;
		}
		if (TryGetRole(sC_GetGradeReward.RoleId, out var role))
		{
			role.listRewardFlags.AddRange(sC_GetGradeReward.GradeIdList);
		}
		Signals.Get<RoleGetUpgradeRewardSignal>().Dispatch(sC_GetGradeReward.RoleId);
	}

	private void On_SC_RoleAddAffection(IMessage iMsg)
	{
		SC_RoleAddAffection sC_RoleAddAffection = iMsg as SC_RoleAddAffection;
		if (sC_RoleAddAffection.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_RoleAddAffection.ErrorCode);
			ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false);
		}
		else
		{
			UpdateRoleGradeData(sC_RoleAddAffection.RoleId, sC_RoleAddAffection.Grade, sC_RoleAddAffection.GradeExp);
		}
	}

	public void ShowRoleLvUpSuccessWindow(RoleGradeData roleGradeData)
	{
		MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("RoleDetailsStrategyUpgradeSuccessWindowController", roleGradeData);
	}

	public bool IsStrategyUpgradeHasRed(int roleId)
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (roleBaseConfig == null)
		{
			return false;
		}
		if (!TryGetRole(roleId, out var role) || !role.IsOwned())
		{
			return false;
		}
		if (IsMaxGrade(roleId))
		{
			return false;
		}
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(role.id, role.grade + 1);
		long num = long.MaxValue;
		if (roleGrade != null)
		{
			num = roleGrade.Affection - role.gradeExp;
		}
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(17006);
		long num2 = 0L;
		for (int i = 0; i < gameConst.IntArray.Count; i++)
		{
			int num3 = gameConst.IntArray.get_Item(i);
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num3);
			if (itemsBase == null)
			{
				continue;
			}
			long itemCount = model.GetItemCount(num3);
			if (itemCount > 0)
			{
				num2 += itemCount * itemsBase.Param1;
				if (num2 > num)
				{
					return true;
				}
			}
		}
		if (roleBaseConfig.AffectionExtra.Count > 0)
		{
			foreach (KeyValuePair<int, int> item in roleBaseConfig.AffectionExtra)
			{
				int key = item.Key;
				ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(key);
				if (itemsBase2 == null)
				{
					continue;
				}
				long itemCount2 = model.GetItemCount(key);
				if (itemCount2 > 0)
				{
					num2 += itemCount2 * (itemsBase2.Param1 + item.Value);
					if (num2 > num)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool CheckRoleCanStageUp(RoleInfo role, bool showTips = false)
	{
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(role.id, role.grade + 1);
		if (roleGrade != null)
		{
			List<int> list = new List<int>(roleGrade.Costs.Keys);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				int num2 = list.get_Item(num);
				long itemCount = ModelFacade4All.GetModel<ModelItem>().GetItemCount(num2);
				int num3 = roleGrade.Costs.get_Item(num2);
				if (itemCount < num3)
				{
					if (showTips)
					{
						ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num2);
						MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7200uL, (ulong)itemsBase.Name);
					}
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public (ERoleUpgradeStatus, List<RoleUpgradeItem>) GetRoleGradeStatus(int roleId, bool showTips = false)
	{
		if (!TryGetRole(roleId, out var role))
		{
			return (ERoleUpgradeStatus.RoleLocked, null);
		}
		if (role.IsInTrial())
		{
			return (ERoleUpgradeStatus.InTrial, null);
		}
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(role.id, role.grade + 1);
		if (roleGrade != null)
		{
			ERoleUpgradeStatus eRoleUpgradeStatus = ERoleUpgradeStatus.Available;
			if (roleGrade.Condition.Length != 0)
			{
				List<RoleUpgradeItem> list = new List<RoleUpgradeItem>();
				int[][] condition = roleGrade.Condition;
				foreach (int[] array in condition)
				{
					if (!MonoSingleton<ConditionManager>.Instance.CheckCondition(array[0], false, array[1]))
					{
						eRoleUpgradeStatus = ERoleUpgradeStatus.CondLocked;
						RoleUpgradeItem item = new RoleUpgradeItem(param: new int[1] { array[1] }, cond: array[0]);
						list.Add(item);
					}
				}
				if (eRoleUpgradeStatus == ERoleUpgradeStatus.CondLocked)
				{
					return (ERoleUpgradeStatus.CondLocked, list);
				}
			}
			List<RoleUpgradeItem> list2 = new List<RoleUpgradeItem>();
			List<int> list3 = new List<int>(roleGrade.Costs.Keys);
			for (int num = list3.Count - 1; num >= 0; num--)
			{
				int num2 = list3.get_Item(num);
				int tarNum = roleGrade.Costs.get_Item(num2);
				RoleUpgradeItem roleUpgradeItem = new RoleUpgradeItem(num2, tarNum);
				if (!roleUpgradeItem.IsEnough())
				{
					eRoleUpgradeStatus = ERoleUpgradeStatus.ItemLack;
					if (showTips)
					{
						ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num2);
						MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7200uL, (ulong)itemsBase.Name);
					}
				}
				list2.Add(roleUpgradeItem);
			}
			return (eRoleUpgradeStatus, list2);
		}
		return (ERoleUpgradeStatus.Max, null);
	}

	public bool IsMaxGrade(int roleId)
	{
		if (!TryGetRole(roleId, out var role))
		{
			return false;
		}
		return PbConfigManager.GetTables().TbRoleGrade.Get(role.id, role.grade + 1) == null;
	}

	public void GetRoleGradeStatusList(int roleId, ref List<RoleUpgradeData> _listUpgradeItem, int startGrade = 0)
	{
		if (_listUpgradeItem == null)
		{
			_listUpgradeItem = CollectionPool<List<RoleUpgradeData>, RoleUpgradeData>.Get();
		}
		else
		{
			_listUpgradeItem.Clear();
		}
		int num = (TryGetRole(roleId, out var role) ? role.grade : 0);
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(roleId, startGrade);
		while (roleGrade != null)
		{
			RoleUpgradeData item = new RoleUpgradeData
			{
				roleId = roleId,
				grade = roleGrade.Grade
			};
			RoleGrade roleGrade2 = PbConfigManager.GetTables().TbRoleGrade.Get(roleId, item.grade + 1);
			item.isMaxLv = roleGrade2 == null;
			if (item.grade == role.grade)
			{
				item.exp = role.gradeExp;
			}
			else if (item.grade < role.grade)
			{
				item.exp = ((!item.isMaxLv) ? roleGrade2.Affection : 0);
			}
			else
			{
				item.exp = 0L;
			}
			item.isKeyGrade = roleGrade.KeyRewardPreview.Count > 0 || item.isMaxLv;
			item.tarExp = ((!item.isMaxLv) ? roleGrade2.Affection : 0);
			item.status = ERoleUpgradeStatus.Available;
			item.isFinished = item.grade <= num;
			_listUpgradeItem.Add(item);
			num++;
			roleGrade = roleGrade2;
		}
	}

	public List<RoleUpgradeItem> GetRoleGradeItem(int roleId)
	{
		RoleGrade roleGrade = ((!TryGetRole(roleId, out var role)) ? PbConfigManager.GetTables().TbRoleGrade.Get(roleId, 1) : PbConfigManager.GetTables().TbRoleGrade.Get(role.id, role.grade + 1));
		List<RoleUpgradeItem> list = new List<RoleUpgradeItem>();
		if (roleGrade == null)
		{
			return list;
		}
		List<int> list2 = new List<int>(roleGrade.Costs.Keys);
		for (int num = list2.Count - 1; num >= 0; num--)
		{
			int num2 = list2.get_Item(num);
			int tarNum = roleGrade.Costs.get_Item(num2);
			RoleUpgradeItem item = new RoleUpgradeItem(num2, tarNum);
			list.Add(item);
		}
		return list;
	}

	public (bool, int) HasSkillLevelUp(int roleId, int grade)
	{
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(roleId, grade);
		if (roleGrade == null)
		{
			return (false, 0);
		}
		if (roleGrade.SkillLevel != 0)
		{
			return (true, roleGrade.SkillLevel);
		}
		return (false, 0);
	}

	public (bool, int) HasBDUnlock(int roleId, int grade)
	{
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(roleId, grade);
		if (roleGrade == null)
		{
			return (false, 0);
		}
		if (roleGrade.BdCard != 0)
		{
			return (true, roleGrade.BdCard);
		}
		return (false, 0);
	}

	private void OnItemDataRefresh(int type)
	{
		if (type != 125)
		{
			return;
		}
		List<RoleBaseConfig> dataList = PbConfigManager.GetTables().TbRoleBase.DataList;
		ModelRedDot model = ModelFacade4All.GetModel<ModelRedDot>();
		foreach (RoleBaseConfig item in dataList)
		{
			model.MarkRedDotUnitDirty(eRedDotUnit.NewRoleNum_Mul, item.Id);
		}
	}

	public bool HasRoleCanLvUp()
	{
		foreach (RoleInfo value in _dicRoleInfo.Values)
		{
			if (CheckRoleCanStageUp(value))
			{
				return true;
			}
		}
		return false;
	}

	public int GetMaxGainRewardGrade(int roleId)
	{
		if (!TryGetRole(roleId, out var role))
		{
			return 0;
		}
		return role.grade;
	}

	public (bool, int) GetNextGradeRewardStatus(int roleId)
	{
		if (!TryGetRole(roleId, out var role))
		{
			return (false, -1);
		}
		int maxGainRewardGrade = GetMaxGainRewardGrade(roleId);
		int gradeNextRewardGrade = GetGradeNextRewardGrade(roleId, maxGainRewardGrade);
		if (gradeNextRewardGrade > -1)
		{
			if (role.grade >= gradeNextRewardGrade)
			{
				return (true, gradeNextRewardGrade);
			}
			return (false, GetGradeNextRewardGrade(roleId, role.grade));
		}
		return (false, -1);
	}

	public int GetNextKeyRewardGrade(int roleId)
	{
		bool flag = TryGetRole(roleId, out var role);
		if (!flag)
		{
			return -1;
		}
		int curGrad = (flag ? role.grade : 0);
		List<RoleGrade> list = (from cfg in PbConfigManager.GetTables().TbRoleGrade.DataList
			where cfg.RoleId == roleId && cfg.Grade > curGrad && cfg.KeyRewardPreview.Count > 0
			orderby cfg.Grade
			select cfg).ToList();
		if (list.Count > 0)
		{
			return list.get_Item(0).Grade;
		}
		return -1;
	}

	public int GetGradeNextRewardGrade(int roleId, int grade)
	{
		List<RoleGrade> list = (from cfg in PbConfigManager.GetTables().TbRoleGrade.DataList
			where cfg.RoleId == roleId
			orderby cfg.Grade
			select cfg).ToList();
		for (int num = grade + 1; num < list.Count; num++)
		{
			if (list.get_Item(num).GradeReward.Count > 0)
			{
				return num;
			}
		}
		return -1;
	}

	public void GetUpgradeRewardList(int roleId, ref List<RoleUpgradeReward> rewardList)
	{
		rewardList.Clear();
		List<RoleGrade> list = (from cfg in PbConfigManager.GetTables().TbRoleGrade.DataList
			where cfg.RoleId == roleId && cfg.GradeReward.Count > 0
			orderby cfg.Grade
			select cfg).ToList();
		bool flag = TryGetRole(roleId, out var _);
		int maxGainRewardGrade = GetMaxGainRewardGrade(roleId);
		int gradeNextRewardGrade = GetGradeNextRewardGrade(roleId, maxGainRewardGrade);
		for (int num = 0; num < list.Count; num++)
		{
			RoleGrade roleGrade = list.get_Item(num);
			if (roleGrade.Grade == 0)
			{
				continue;
			}
			RoleUpgradeReward item = default;
			item.m_roleId = roleId;
			item.m_grade = roleGrade.Grade;
			item.isGet = flag && roleGrade.Grade <= maxGainRewardGrade;
			item.isCurState = !item.isGet && item.m_grade <= gradeNextRewardGrade;
			item.rewards = CollectionPool<List<RewardData>, RewardData>.Get();
			foreach (KeyValuePair<int, int> item3 in roleGrade.GradeReward)
			{
				RewardData item2 = new RewardData((uint)item3.Key, item3.Value, item.isGet);
				item.rewards.Add(item2);
			}
			rewardList.Add(item);
		}
	}

	public void GetUpgradeRewardList(int roleId, int beforeGrade, int afterGrade, bool showOwned, ref List<RewardData> rewardList)
	{
		rewardList.Clear();
		List<RoleGrade> list = (from cfg in PbConfigManager.GetTables().TbRoleGrade.DataList
			where cfg.RoleId == roleId && cfg.Grade > beforeGrade && cfg.Grade <= afterGrade && cfg.GradeReward.Count > 0
			orderby cfg.Grade
			select cfg).ToList();
		bool flag = TryGetRole(roleId, out var role);
		for (int num = 0; num < list.Count; num++)
		{
			RoleGrade roleGrade = list.get_Item(num);
			if (roleGrade.Grade == 0)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item2 in roleGrade.GradeReward)
			{
				RewardData item = new RewardData((uint)item2.Key, item2.Value, (showOwned & flag) && role.grade >= roleGrade.Grade);
				rewardList.Add(item);
			}
		}
	}

	public void GetUpgradeRoleList(ref List<RoleSort> listSort, int troopIndex = -1)
	{
		listSort.Clear();
		foreach (RoleBaseConfig data in PbConfigManager.GetTables().TbRoleBase.DataList)
		{
			bool flag = TryGetRole(data.Id, out var role);
			if (flag && role.IsOwned())
			{
				RoleSort roleSort = new RoleSort();
				roleSort.id = data.Id;
				roleSort.grade = role?.grade ?? 0;
				roleSort.owned = flag;
				Dictionary<int, int> dic = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
				UIUtils.GetRoleGradeAttributeDic(roleSort.id, roleSort.grade, ref dic);
				roleSort.maxHp = dic.get_Item(4);
				roleSort.maxArmor = dic.get_Item(6);
				roleSort.bulletDamage = dic.get_Item(9004);
				roleSort.type = ((troopIndex != -1) ? 1 : 0);
				listSort.Add(roleSort);
			}
		}
		listSort.Sort(SortRole_Lv_Descending);
	}

	public void GetUpgradeItemList(ref Dictionary<int, RoleUpgradeItemData> _itemDic, int roleId)
	{
		_itemDic.Clear();
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(17006);
		for (int i = 0; i < gameConst.IntArray.Count; i++)
		{
			RoleUpgradeItemData roleUpgradeItemData = new RoleUpgradeItemData();
			roleUpgradeItemData.itemId = gameConst.IntArray.get_Item(i);
			roleUpgradeItemData.totalCount = model.GetItemCount(gameConst.IntArray.get_Item(i));
			roleUpgradeItemData.exp = PbConfigManager.GetTables().TbItemsBase.Get(gameConst.IntArray.get_Item(i)).Param1;
			roleUpgradeItemData.useCount = 0L;
			roleUpgradeItemData.roleId = roleId;
			_itemDic.Add(gameConst.IntArray.get_Item(i), roleUpgradeItemData);
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (roleBaseConfig == null || roleBaseConfig.AffectionExtra.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in roleBaseConfig.AffectionExtra)
		{
			if (_itemDic.ContainsKey(item.Key))
			{
				_itemDic.get_Item(item.Key).AddExtraExp(roleBaseConfig.Id, item.Value);
				continue;
			}
			RoleUpgradeItemData roleUpgradeItemData2 = new RoleUpgradeItemData();
			roleUpgradeItemData2.itemId = item.Key;
			roleUpgradeItemData2.totalCount = model.GetItemCount(item.Key);
			roleUpgradeItemData2.exp = PbConfigManager.GetTables().TbItemsBase.Get(item.Key).Param1;
			roleUpgradeItemData2.roleId = roleId;
			roleUpgradeItemData2.useCount = 0L;
			roleUpgradeItemData2.AddExtraExp(roleBaseConfig.Id, item.Value);
			_itemDic.Add(item.Key, roleUpgradeItemData2);
		}
	}

	public void GetPreUpgradeData(int roleId, List<RoleUpgradeData> gradeList, long preAddExp, out int tarGrade, out long tarExp, out long extraExp)
	{
		bool flag = TryGetRole(roleId, out var role);
		tarGrade = (flag ? role.grade : 0);
		tarExp = (flag ? role.gradeExp : 0);
		extraExp = 0L;
		if (!flag)
		{
			return;
		}
		for (int i = role.grade; i < gradeList.Count - 1; i++)
		{
			RoleUpgradeData roleUpgradeData = gradeList.get_Item(i);
			if (preAddExp >= roleUpgradeData.tarExp - roleUpgradeData.exp)
			{
				tarGrade++;
				preAddExp -= roleUpgradeData.tarExp - roleUpgradeData.exp;
				continue;
			}
			if (tarGrade == role.grade)
			{
				tarExp = preAddExp + role.gradeExp;
			}
			else
			{
				tarExp = preAddExp;
			}
			preAddExp = 0L;
			break;
		}
		extraExp = preAddExp;
	}

	public long CalculateQuickUpgradeExp(int roleId, int tarGrade, List<RoleUpgradeData> gradeList)
	{
		if (!TryGetRole(roleId, out var role))
		{
			return 0L;
		}
		long num = 0L;
		for (int i = role.grade; i < tarGrade; i++)
		{
			num += gradeList.get_Item(i).tarExp - gradeList.get_Item(i).exp;
		}
		return num;
	}

	private void UpdateRoleGradeData(int roleId, int grade, long exp)
	{
		if (_dicRoleInfo.ContainsKey(roleId))
		{
			int grade2 = _dicRoleInfo.get_Item(roleId).grade;
			long gradeExp = _dicRoleInfo.get_Item(roleId).gradeExp;
			_dicRoleInfo.get_Item(roleId).grade = grade;
			_dicRoleInfo.get_Item(roleId).gradeExp = exp;
			Signals.Get<RoleUpgradeSuccess>().Dispatch(roleId, grade2, gradeExp);
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewRoleNum_Mul, roleId);
		}
	}

	public void PostRoleVOEvent(int cfgId)
	{
		VoiceConfig voiceConfig = PbConfigManager.GetTables().TbVoiceConfig.Get(cfgId);
		if (voiceConfig == null || !IsVoiceUnlock(cfgId) || !IsRoleVoiceAvailable())
		{
			return;
		}
		if (_curPlayingVO != null)
		{
			if (_curPlayingVO.IsTroopVO() && voiceConfig.Voicetype != 1 && voiceConfig.Voicetype != 101)
			{
				return;
			}
			_curPlayingVO.Stop();
		}
		_curPlayingVO = new RoleVOInfo(cfgId);
	}

	public void PostRoleVOEvent(string eventName)
	{
		if (IsRoleVoiceAvailable())
		{
			if (_curPlayingVO != null)
			{
				_curPlayingVO.Stop();
				_curPlayingVO.Play(eventName);
			}
			else
			{
				_curPlayingVO = new RoleVOInfo(eventName);
			}
		}
	}

	public void StopCurVO()
	{
		if (_curPlayingVO != null)
		{
			_curPlayingVO.Stop();
		}
	}

	public bool IsRoleVoiceAvailable()
	{
		if (MonoSingleton<FullScreenWindowController>.Instance.IsShowFullScreenWindow())
		{
			return false;
		}
		return true;
	}

	private void OpenFullScreenWindow(bool isOpen)
	{
		if (isOpen)
		{
			StopCurVO();
		}
	}

	private bool IsVoiceUnlock(int cfgId)
	{
		VoiceConfig voiceConfig = PbConfigManager.GetTables().TbVoiceConfig.Get(cfgId);
		if (voiceConfig == null)
		{
			return false;
		}
		if (voiceConfig.Condition.Length != 0)
		{
			int[][] condition = voiceConfig.Condition;
			foreach (int[] array in condition)
			{
				if (!MonoSingleton<ConditionManager>.Instance.CheckCondition(array[0], false, array[1]))
				{
					return false;
				}
			}
		}
		return true;
	}
}
