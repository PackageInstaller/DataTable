#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.Setting;
using CustomGamePlay;
using Google.Protobuf;
using Google.Protobuf.Collections;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using UnityEngine.SceneManagement;
using cfg;
using cfg.common;

namespace Model;

public class ModelPlayer : ModelBase
{
	private string _roleName;

	private uint _roleId;

	private UserData _userData;

	private bool _isGuest;

	private Dictionary<int, long> _showUserParams = new Dictionary<int, long>();

	private Dictionary<int, UserBuff> _userBuffs = new Dictionary<int, UserBuff>();

	private Dictionary<int, UserBuff> _changeUserBuffs = new Dictionary<int, UserBuff>();

	private BuffUpdateReason UserBuffConsumeReason;

	private List<int> _listGainLevelIds = new List<int>();

	private const string LOCAL_IS_GUEST_KEY = "IsGuestKey";

	private CommandPlayerLevelUp commandPlayerLevelUp;

	public Dictionary<int, long> ShowUserParams
	{
		get
		{
			return _showUserParams;
		}
		set
		{
			_showUserParams = value;
		}
	}

	public Dictionary<int, UserBuff> UserBuffs
	{
		get
		{
			return _userBuffs;
		}
		set
		{
			_userBuffs = value;
		}
	}

	public string RoleName
	{
		get
		{
			return _roleName;
		}
		set
		{
			string text = UIUtils.ClientDisplayUserName(value);
			if (!(_roleName == text))
			{
				_roleName = text;
				Signals.Get<ChangeNameSignal>().Dispatch();
			}
		}
	}

	public uint RoleId
	{
		get
		{
			return _roleId;
		}
		set
		{
			_roleId = value;
			if (_roleId != 0)
			{
				PlayerPrefs.SetInt("CurrentRoleId", (int)_roleId);
				CSnapLogInstance.Publish($"[ModelPlayer] Set CurrentRoleId：{_roleId}");
				PublishInfoPanelController.Instance.ExitBattle();
			}
		}
	}

	public UserData UserData => _userData;

	public bool IsGuest
	{
		get
		{
			if (_userData.userId != 0)
			{
				return _isGuest;
			}
			return PlayerPrefs.GetInt("IsGuestKey", 0) == 1;
		}
		set
		{
			PlayerPrefs.SetInt("IsGuestKey", value ? 1 : 0);
			_isGuest = value;
		}
	}

	public RoleSkinShow UserSkinShow
	{
		get
		{
			if (UserData.arySkinShow != null && UserData.arySkinShow.Length != 0)
			{
				return UserData.arySkinShow[0];
			}
			return default;
		}
	}

	public bool IsParamActive(int key)
	{
		if (ShowUserParams.TryGetValue(key, out var value) && value > 0)
		{
			return true;
		}
		return false;
	}

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_Login), On_SC_Login);
		BindServerMessage(typeof(SC_ChangeNickname), On_SC_ChangeNickname);
		BindServerMessage(typeof(SC_ChangeSignature), On_SC_ChangeSignature);
		BindServerMessage(typeof(SC_UserBase), On_SC_UserBase);
		BindServerMessage(typeof(SC_ApplyDecoration), On_SC_ApplyDecoration);
		BindServerMessage(typeof(SC_UserAddExp), On_SC_UserAddExp);
		BindServerMessage(typeof(SC_NotifyUserBaseInfo), On_SC_NotifyUserBaseInfo);
		BindServerMessage(typeof(SC_SaveSetting), On_SC_SaveSetting);
		BindServerMessage(typeof(SC_SettingLoginData), On_SC_SettingLoginData);
		BindServerMessage(typeof(SC_UseCdKey), On_SC_UseCDK);
		BindServerMessage(typeof(SC_LevelRewardInfo), On_SC_LevelRewardInfo);
		BindServerMessage(typeof(SC_GainLevelReward), On_SC_GainLevelReward);
		BindServerMessage(typeof(SC_ParamLoginDataNotify), On_SC_ParamLoginDataNotify);
		BindServerMessage(typeof(SC_ParamNotify), On_SC_ParamNotify);
		BindServerMessage(typeof(SC_UpdateUserExportLevel), On_SC_UpdateUserExportLevel);
		BindServerMessage(typeof(SC_UserInfinitePoiInfo), On_SC_UserInfinitePoiInfo);
		BindServerMessage(typeof(SC_GainExportLevelReward), On_SC_GainExportLevelReward);
		BindServerMessage(typeof(SC_TakeOnRoleSkinShow), On_SC_TakeOnRoleSkinShow);
		BindServerMessage(typeof(SC_PlayPersonalizedGesture), On_SC_PlayPersonalizedGesture);
		BindServerMessage(typeof(SC_AllBuffNotify), On_SC_AllBuffNotify);
		BindServerMessage(typeof(SC_UpdateBuffNotify), On_SC_UpdateBuffNotify);
		BindServerMessage(typeof(SC_PersonalityShowingLike), SC_PersonalityShowingLike);
		BindServerMessage(typeof(SC_CommonErrorCodeTips), On_SC_CommonErrorCodeTips);
		BindServerMessage(typeof(SC_BattleSettleProhibitedView), On_SC_BattleSettleProhibitedView);
		Signals.Get<RefreshLobbyPlayerData>().AddListener(OnRefreshLobbyPlayerData);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_Login), On_SC_Login);
		UnbindServerMessage(typeof(SC_ChangeNickname), On_SC_ChangeNickname);
		UnbindServerMessage(typeof(SC_ChangeSignature), On_SC_ChangeSignature);
		UnbindServerMessage(typeof(SC_UserBase), On_SC_UserBase);
		UnbindServerMessage(typeof(SC_ApplyDecoration), On_SC_ApplyDecoration);
		UnbindServerMessage(typeof(SC_UserAddExp), On_SC_UserAddExp);
		UnbindServerMessage(typeof(SC_NotifyUserBaseInfo), On_SC_NotifyUserBaseInfo);
		UnbindServerMessage(typeof(SC_SaveSetting), On_SC_SaveSetting);
		UnbindServerMessage(typeof(SC_SettingLoginData), On_SC_SettingLoginData);
		UnbindServerMessage(typeof(SC_UseCdKey), On_SC_UseCDK);
		UnbindServerMessage(typeof(SC_LevelRewardInfo), On_SC_LevelRewardInfo);
		UnbindServerMessage(typeof(SC_GainLevelReward), On_SC_GainLevelReward);
		UnbindServerMessage(typeof(SC_UpdateUserExportLevel), On_SC_UpdateUserExportLevel);
		UnbindServerMessage(typeof(SC_UserInfinitePoiInfo), On_SC_UserInfinitePoiInfo);
		UnbindServerMessage(typeof(SC_GainExportLevelReward), On_SC_GainExportLevelReward);
		UnbindServerMessage(typeof(SC_TakeOnRoleSkinShow), On_SC_TakeOnRoleSkinShow);
		UnbindServerMessage(typeof(SC_PlayPersonalizedGesture), On_SC_PlayPersonalizedGesture);
		UnbindServerMessage(typeof(SC_AllBuffNotify), On_SC_AllBuffNotify);
		UnbindServerMessage(typeof(SC_UpdateBuffNotify), On_SC_UpdateBuffNotify);
		UnbindServerMessage(typeof(SC_PersonalityShowingLike), SC_PersonalityShowingLike);
		UnbindServerMessage(typeof(SC_CommonErrorCodeTips), On_SC_CommonErrorCodeTips);
		UnbindServerMessage(typeof(SC_BattleSettleProhibitedView), On_SC_BattleSettleProhibitedView);
		Signals.Get<RefreshLobbyPlayerData>().RemoveListener(OnRefreshLobbyPlayerData);
	}

	protected override void OnReset()
	{
		RoleName = null;
		RoleId = 0u;
		_userData = default;
		_listGainLevelIds.Clear();
		ShowUserParams.Clear();
		ClearBuffs();
	}

	public bool IsLevelRewardGained(int level)
	{
		if (_listGainLevelIds == null)
		{
			return false;
		}
		return _listGainLevelIds.Contains(level);
	}

	public bool IsLevelRewardRedDot()
	{
		Tables tables = PbConfigManager.GetTables();
		bool result = false;
		foreach (AccountConfig data in tables.TbAccount.DataList)
		{
			if (data.Reward != null && data.Reward.Count != 0 && !IsLevelRewardGained(data.Id) && _userData.Level >= data.Id)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool IsExploreGained(int level)
	{
		return UserData.HasGainedExploreLevel.Contains(level);
	}

	public RoleSkinShow GetUserInfoSkin(UserBase userBase)
	{
		if (userBase != null && userBase.SkinShowData != null && userBase.SkinShowData.Count > 0)
		{
			return new RoleSkinShow(userBase.SkinShowData.get_Item(0));
		}
		return default;
	}

	public void AddLiedUser(uint userId)
	{
		ModelFacade4All.GetModel<ModelDecoration>().AddLiedUser(userId);
	}

	public bool IsUserLiked(uint userId)
	{
		return ModelFacade4All.GetModel<ModelDecoration>().IsUserLiked(userId);
	}

	private void OnRefreshLobbyPlayerData()
	{
		CheckShowCommand();
	}

	public BattlePlayerSyncInfo SimulateBattlePlayerSyncInfo(int _simulateHeroFlag, uint _groupId, uint _groupIndex)
	{
		BattlePlayerSyncInfo battlePlayerSyncInfo = new BattlePlayerSyncInfo
		{
			PlayerId = _userData.userId,
			PlayerName = _userData.serverName,
			IsAIPlayer = false,
			GroupId = 1u,
			GroupIndex = 0u
		};
		SimulateFillSelfHeroInfo(battlePlayerSyncInfo.RoleInfos, _simulateHeroFlag);
		SimulateFillNotGotHeroInfo(battlePlayerSyncInfo.RoleInfos, _simulateHeroFlag);
		return battlePlayerSyncInfo;
	}

	private void SimulateFillSelfHeroInfo(List<CustomGamePlay.RoleInfo> _fillList, int _simulateHeroFlag)
	{
		if ((_simulateHeroFlag & 1) != 0)
		{
			ModelFacade4All.GetModel<ModelRole>()?.SimulateOwnedBattleHeroSyncInfo(_fillList);
		}
	}

	private void SimulateFillNotGotHeroInfo(List<CustomGamePlay.RoleInfo> _fillList, int _simulateHeroFlag)
	{
		if ((_simulateHeroFlag & 2) != 0)
		{
			ModelFacade4All.GetModel<ModelRole>()?.SimulateNotOwnedBattleHeroSyncInfo(_fillList);
		}
	}

	public void CheckShowCommand()
	{
		if (this.commandPlayerLevelUp != null && this.commandPlayerLevelUp.UserId != UserData.userId)
		{
			ClearCommandPlayerLevelUp();
			this.commandPlayerLevelUp = null;
		}
		if (this.commandPlayerLevelUp == null)
		{
			this.commandPlayerLevelUp = new CommandPlayerLevelUp();
			this.commandPlayerLevelUp.OldLevel = UserData.Level;
			this.commandPlayerLevelUp.NewLevel = UserData.Level;
			this.commandPlayerLevelUp.UserId = UserData.userId;
		}
		else if (UserData.Level > this.commandPlayerLevelUp.NewLevel)
		{
			CommandPlayerLevelUp commandPlayerLevelUp = new CommandPlayerLevelUp();
			commandPlayerLevelUp.OldLevel = this.commandPlayerLevelUp.NewLevel;
			commandPlayerLevelUp.NewLevel = UserData.Level;
			commandPlayerLevelUp.UserId = UserData.userId;
			this.commandPlayerLevelUp = commandPlayerLevelUp;
			MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_User_LvUp();
			if (ModelFacade4All.GetModel<ModelCommand>().TryAddSingleCommand(CommandConst.CommandPriority.PlayerLevelUp, this.commandPlayerLevelUp.OldLevel))
			{
				ModelCommand.AddEasyCommand(this.commandPlayerLevelUp, CommandConst.CommandPriority.PlayerLevelUp);
			}
		}
	}

	public void ClearCommandPlayerLevelUp()
	{
		if (commandPlayerLevelUp != null)
		{
			commandPlayerLevelUp.DoFinish();
		}
	}

	private void ClearBuffs()
	{
		foreach (KeyValuePair<int, UserBuff> userBuff in _userBuffs)
		{
			GenericPool<UserBuff>.Release(userBuff.Value);
		}
		_userBuffs.Clear();
		foreach (KeyValuePair<int, UserBuff> changeUserBuff in _changeUserBuffs)
		{
			GenericPool<UserBuff>.Release(changeUserBuff.Value);
		}
		_changeUserBuffs.Clear();
	}

	private void RemoveBuff(int id)
	{
		if (_userBuffs.TryGetValue(id, out var value))
		{
			GenericPool<UserBuff>.Release(value);
			_userBuffs.Remove(id);
		}
	}

	public List<UserBuff> GetUseUserBuffBySource(ERewardSource eRewardSource, int param)
	{
		List<UserBuff> list = new List<UserBuff>();
		if (UserBuffConsumeReason == null || !UserBuffConsumeReason.UseGoldBoostCard || UserBuffConsumeReason.BattleId != param)
		{
			return list;
		}
		foreach (KeyValuePair<int, UserBuff> changeUserBuff in _changeUserBuffs)
		{
			list.Add(changeUserBuff.Value);
		}
		return list;
	}

	public void AddItemBuff(ItemInfo item)
	{
		if (ModelItem.IsBuffItem(item))
		{
			UserBuff value = null;
			if (_userBuffs.TryGetValue(item.itemBase.Id, out value))
			{
				value.count += (int)item.count;
			}
			else
			{
				value = GenericPool<UserBuff>.Get();
				value.Init(item);
			}
			_userBuffs.set_Item(value.id, value);
			Signals.Get<UpdateUserBuffSignal>().Dispatch();
		}
	}

	public void RemoveItemBuff(ItemInfo item)
	{
		if (ModelItem.IsBuffItem(item))
		{
			RemoveBuff(item.itemBase.Id);
			UserBuff value = null;
			if (!_changeUserBuffs.TryGetValue(item.itemBase.BuffId, out value))
			{
				value = GenericPool<UserBuff>.Get();
			}
			value.Init(item);
			_changeUserBuffs.set_Item(item.itemBase.BuffId, value);
			Signals.Get<UpdateUserBuffSignal>().Dispatch();
		}
	}

	public UserBuff GetBuffByType(int type)
	{
		foreach (KeyValuePair<int, UserBuff> userBuff in _userBuffs)
		{
			if (userBuff.Value.buffType == type)
			{
				return userBuff.Value;
			}
		}
		return null;
	}

	public void GetBuffByType(int[] aryType, ref List<UserBuff> list)
	{
		foreach (KeyValuePair<int, UserBuff> userBuff in _userBuffs)
		{
			if (Array.IndexOf(aryType, userBuff.Value.buffType) != -1)
			{
				list.Add(userBuff.Value);
			}
		}
	}

	public void Req_GainExportLevelReward(int exploreLevel)
	{
		CS_GainExportLevelReward cS_GainExportLevelReward = GenericPool<CS_GainExportLevelReward>.Get();
		cS_GainExportLevelReward.ExportLevel = exploreLevel;
		NetManager.Instance.Send(cS_GainExportLevelReward);
		GenericPool<CS_GainExportLevelReward>.Release(cS_GainExportLevelReward, collectionCheck: false);
	}

	public void CS_ChangeNickname(string name)
	{
		CS_ChangeNickname cS_ChangeNickname = GenericPool<ProtoCsmsg.CS_ChangeNickname>.Get();
		cS_ChangeNickname.NameCfgIds.Clear();
		cS_ChangeNickname.Nickname = name;
		NetManager.Instance.Send(cS_ChangeNickname);
		GenericPool<ProtoCsmsg.CS_ChangeNickname>.Release(cS_ChangeNickname, collectionCheck: false);
	}

	public void CS_ChangeNickname(int[] nameCfgIds)
	{
		CS_ChangeNickname cS_ChangeNickname = GenericPool<ProtoCsmsg.CS_ChangeNickname>.Get();
		cS_ChangeNickname.NameCfgIds.Clear();
		cS_ChangeNickname.Nickname = string.Empty;
		for (int i = 0; i < nameCfgIds.Length; i++)
		{
			cS_ChangeNickname.NameCfgIds.Add(nameCfgIds[i]);
		}
		int languageId = PbConfigManager.GetTables().TbLocalizationOpen.GetByLanguageName(RuntimeSetting<LocalizationSetting>.inst.languageSelectType).LanguageId;
		cS_ChangeNickname.NameLanguage = languageId;
		NetManager.Instance.Send(cS_ChangeNickname);
		GenericPool<ProtoCsmsg.CS_ChangeNickname>.Release(cS_ChangeNickname, collectionCheck: false);
	}

	public void CS_ChangeSignature(string signature)
	{
		CS_ChangeSignature cS_ChangeSignature = GenericPool<ProtoCsmsg.CS_ChangeSignature>.Get();
		cS_ChangeSignature.Signature = signature;
		NetManager.Instance.Send(cS_ChangeSignature);
		GenericPool<ProtoCsmsg.CS_ChangeSignature>.Release(cS_ChangeSignature, collectionCheck: false);
	}

	public void On_CS_UserBase(uint userId = 0u)
	{
		CS_UserBase cS_UserBase = GenericPool<CS_UserBase>.Get();
		if (userId == 0)
		{
			cS_UserBase.UserId = _userData.userId;
		}
		else
		{
			cS_UserBase.UserId = userId;
		}
		NetManager.Instance.Send(cS_UserBase);
		GenericPool<CS_UserBase>.Release(cS_UserBase, collectionCheck: false);
	}

	public void RequestUserBase(uint userId)
	{
		CS_UserBase cS_UserBase = GenericPool<CS_UserBase>.Get();
		cS_UserBase.UserId = userId;
		NetManager.Instance.Send(cS_UserBase);
		GenericPool<CS_UserBase>.Release(cS_UserBase, collectionCheck: false);
	}

	public void On_CS_ApplyDecoration(int id)
	{
		CS_ApplyDecoration cS_ApplyDecoration = GenericPool<CS_ApplyDecoration>.Get();
		cS_ApplyDecoration.DecorationId = id;
		NetManager.Instance.Send(cS_ApplyDecoration);
		GenericPool<CS_ApplyDecoration>.Release(cS_ApplyDecoration, collectionCheck: false);
	}

	public void CS_SaveSetting(SETTING_TYPE type, string value)
	{
		CS_SaveSetting cS_SaveSetting = GenericPool<ProtoCsmsg.CS_SaveSetting>.Get();
		cS_SaveSetting.AddSetting.Clear();
		if (cS_SaveSetting.AddSetting.ContainsKey((int)type))
		{
			cS_SaveSetting.AddSetting.set_Item((int)type, value);
		}
		else
		{
			cS_SaveSetting.AddSetting.Add((int)type, value);
		}
		NetManager.Instance.Send(cS_SaveSetting);
		GenericPool<ProtoCsmsg.CS_SaveSetting>.Release(cS_SaveSetting, collectionCheck: false);
	}

	public void CS_SendCDK(string cdkey)
	{
		CS_UseCdKey cS_UseCdKey = GenericPool<CS_UseCdKey>.Get();
		cS_UseCdKey.CdKey = cdkey;
		NetManager.Instance.Send(cS_UseCdKey);
		GenericPool<CS_UseCdKey>.Release(cS_UseCdKey, collectionCheck: false);
	}

	public void CS_GainLevelReward(int[] levelIds, bool gain_all)
	{
		CS_GainLevelReward cS_GainLevelReward = GenericPool<ProtoCsmsg.CS_GainLevelReward>.Get();
		cS_GainLevelReward.LevelIds.Clear();
		if (levelIds != null)
		{
			cS_GainLevelReward.LevelIds.AddRange(levelIds);
		}
		cS_GainLevelReward.GainAll = gain_all;
		NetManager.Instance.Send(cS_GainLevelReward);
		GenericPool<ProtoCsmsg.CS_GainLevelReward>.Release(cS_GainLevelReward, collectionCheck: false);
	}

	public void CS_TakeOnRoleSkinShow(int index, int skinId, int weaponSkinId, int weaponVariantId)
	{
		CS_TakeOnRoleSkinShow cS_TakeOnRoleSkinShow = GenericPool<ProtoCsmsg.CS_TakeOnRoleSkinShow>.Get();
		cS_TakeOnRoleSkinShow.Index = index;
		cS_TakeOnRoleSkinShow.RoleSkinId = skinId;
		cS_TakeOnRoleSkinShow.WeaponSkinId = weaponSkinId;
		cS_TakeOnRoleSkinShow.WeaponVariantSkinId = weaponVariantId;
		NetManager.Instance.Send(cS_TakeOnRoleSkinShow);
		GenericPool<ProtoCsmsg.CS_TakeOnRoleSkinShow>.Release(cS_TakeOnRoleSkinShow, collectionCheck: false);
	}

	public void CS_PlayDecoration(int id)
	{
		CS_PlayDecoration cS_PlayDecoration = GenericPool<ProtoCsmsg.CS_PlayDecoration>.Get();
		cS_PlayDecoration.DecorationId = id;
		NetManager.Instance.Send(cS_PlayDecoration);
		GenericPool<ProtoCsmsg.CS_PlayDecoration>.Release(cS_PlayDecoration, collectionCheck: false);
	}

	public void CS_SetUserPowerLevel()
	{
		if (MonoSingleton<GuideManager>.Instance.NoviceOrVeteran != eNoviceOrVeteran.None)
		{
			CSnapLogInstance.Publish($"[ModelPlayer] NoviceOrVeteran：{MonoSingleton<GuideManager>.Instance.NoviceOrVeteran}");
			CS_SetUserPowerLevel cS_SetUserPowerLevel = GenericPool<ProtoCsmsg.CS_SetUserPowerLevel>.Get();
			cS_SetUserPowerLevel.PowerLevel = (int)MonoSingleton<GuideManager>.Instance.NoviceOrVeteran;
			NetManager.Instance.Send(cS_SetUserPowerLevel);
			GenericPool<ProtoCsmsg.CS_SetUserPowerLevel>.Release(cS_SetUserPowerLevel, collectionCheck: false);
			CS_SaveSetting cS_SaveSetting = GenericPool<ProtoCsmsg.CS_SaveSetting>.Get();
			cS_SaveSetting.AddSetting.Clear();
			MapField<int, string> addSetting = cS_SaveSetting.AddSetting;
			int noviceOrVeteran = (int)MonoSingleton<GuideManager>.Instance.NoviceOrVeteran;
			addSetting.set_Item(8, noviceOrVeteran.ToString());
			NetManager.Instance.Send(cS_SaveSetting);
			GenericPool<ProtoCsmsg.CS_SaveSetting>.Release(cS_SaveSetting, collectionCheck: false);
		}
	}

	public void CS_PersonalityShowingLike(uint userId)
	{
		if (!IsUserLiked(userId))
		{
			CS_PersonalityShowingLike cS_PersonalityShowingLike = GenericPool<ProtoCsmsg.CS_PersonalityShowingLike>.Get();
			cS_PersonalityShowingLike.TargetUserId = userId;
			NetManager.Instance.Send(cS_PersonalityShowingLike);
			GenericPool<ProtoCsmsg.CS_PersonalityShowingLike>.Release(cS_PersonalityShowingLike);
		}
	}

	private void On_SC_Login(IMessage iMsg)
	{
		SC_Login sC_Login = (SC_Login)iMsg;
		if (sC_Login.ErrorCode != 0)
		{
			return;
		}
		if (!string.IsNullOrEmpty(sC_Login.NickName))
		{
			RoleName = sC_Login.NickName;
		}
		else
		{
			ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandChangeName>(), CommandConst.CommandPriority.ChangeName);
		}
		RoleId = sC_Login.Id;
		if (Debug.isDebugBuild)
		{
			WaterMarkTextPanelController waterMarkTextPanelController = SetUIDToWaterMark<WaterMarkTextPanelController>(sC_Login.Id);
			if (waterMarkTextPanelController != null)
			{
				waterMarkTextPanelController.SetModelPlayer(sC_Login.Id);
			}
		}
	}

	private T SetUIDToWaterMark<T>(ulong Id) where T : Component
	{
		if (Debug.isDebugBuild)
		{
			GameObject gameObject = new GameObject();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			Scene scene = gameObject.scene;
			UnityEngine.Object.Destroy(gameObject);
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				T componentInChildren = rootGameObjects[i].GetComponentInChildren<T>(includeInactive: true);
				if (componentInChildren != null)
				{
					return componentInChildren;
				}
			}
		}
		return null;
	}

	private void On_SC_ChangeNickname(IMessage iMsg)
	{
		SC_ChangeNickname sC_ChangeNickname = (SC_ChangeNickname)iMsg;
		if (sC_ChangeNickname.ErrCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ChangeNickname.ErrCode);
			return;
		}
		bool flag = string.IsNullOrEmpty(RoleName);
		RoleName = sC_ChangeNickname.Nickname;
		_userData.UserName = sC_ChangeNickname.Nickname;
		if (flag)
		{
			MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_Create_User();
		}
	}

	private void On_SC_ChangeSignature(IMessage iMsg)
	{
		SC_ChangeSignature sC_ChangeSignature = iMsg as SC_ChangeSignature;
		if (sC_ChangeSignature.ErrCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ChangeSignature.ErrCode);
			return;
		}
		_userData.signature = sC_ChangeSignature.Signature;
		Signals.Get<ChangeSignatureSignal>().Dispatch();
	}

	private void On_SC_UserBase(IMessage iMsg)
	{
		SC_UserBase sC_UserBase = (SC_UserBase)iMsg;
		if (sC_UserBase.ErrCode != 0)
		{
			CSnapLogInstance.Error("SC_GuestBind Error:{0}", sC_UserBase.ErrCode.ToString());
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_UserBase.ErrCode);
			return;
		}
		Signals.Get<RequestUserBaseSignal>().Dispatch(sC_UserBase.BaseInfo);
		if (_userData.userId == 0)
		{
			_userData.userId = sC_UserBase.BaseInfo.UserId;
			_userData.UserName = UIUtils.ClientDisplayUserName(sC_UserBase.BaseInfo.UserName);
			_userData.signature = sC_UserBase.BaseInfo.Signature;
			_userData.Level = sC_UserBase.BaseInfo.Level;
			_userData.accountId = sC_UserBase.BaseInfo.Account;
			_userData.serverId = sC_UserBase.BaseInfo.ServerId;
			_userData.serverName = sC_UserBase.BaseInfo.ServerName;
			_userData.exp = sC_UserBase.BaseInfo.StatisticData.Exp;
			_userData.bPHProhibit = sC_UserBase.BaseInfo.StatisticData.ProhibitedViewByOthers;
			_userData.head = new UserHead(sC_UserBase.BaseInfo.Head);
			_userData.arySkinShow = new RoleSkinShow[sC_UserBase.BaseInfo.SkinShowData.Count];
			int i = 0;
			for (int num = _userData.arySkinShow.Length; i < num; i++)
			{
				_userData.arySkinShow[i] = new RoleSkinShow(sC_UserBase.BaseInfo.SkinShowData.get_Item(i));
			}
			IsGuest = sC_UserBase.BaseInfo.Guest;
			Signals.Get<RefreshLobbyPlayerData>().Dispatch();
		}
	}

	private void On_SC_ApplyDecoration(IMessage iMsg)
	{
		SC_ApplyDecoration sC_ApplyDecoration = iMsg as SC_ApplyDecoration;
		if (sC_ApplyDecoration.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ApplyDecoration.ErrorCode);
			return;
		}
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(sC_ApplyDecoration.DecorationId);
		if (decorationConfig.Type == 1)
		{
			UserHead head = _userData.head;
			head.headId = sC_ApplyDecoration.DecorationId;
			_userData.head = head;
		}
		else if (decorationConfig.Type == 2)
		{
			UserHead head2 = _userData.head;
			head2.frameId = sC_ApplyDecoration.DecorationId;
			_userData.head = head2;
		}
		else if (decorationConfig.Type == 3)
		{
			UserHead head3 = _userData.head;
			head3.cardId = sC_ApplyDecoration.DecorationId;
			_userData.head = head3;
		}
		else if (decorationConfig.Type == 4)
		{
			UserHead head4 = _userData.head;
			head4.bubbleId = sC_ApplyDecoration.DecorationId;
			_userData.head = head4;
		}
		else if (decorationConfig.Type == 5)
		{
			UserHead head5 = _userData.head;
			head5.honorificId = sC_ApplyDecoration.DecorationId;
			_userData.head = head5;
		}
		else if (decorationConfig.Type == 7)
		{
			UserHead head6 = _userData.head;
			head6.nameplateId = sC_ApplyDecoration.DecorationId;
			_userData.head = head6;
		}
		else if (decorationConfig.Type == 6)
		{
			UserHead head7 = _userData.head;
			head7.loadingBorderId = sC_ApplyDecoration.DecorationId;
			_userData.head = head7;
		}
		Signals.Get<ApplyDecorationSignal>().Dispatch();
	}

	private void On_SC_UserLevelUp(IMessage iMsg)
	{
		SC_UserLevelUp sC_UserLevelUp = iMsg as SC_UserLevelUp;
		_userData.Level = sC_UserLevelUp.NewLevel;
		Signals.Get<RefreshLobbyPlayerData>().Dispatch();
	}

	private void On_SC_UserAddExp(IMessage iMsg)
	{
		SC_UserAddExp sC_UserAddExp = iMsg as SC_UserAddExp;
		_userData.Level = sC_UserAddExp.Level;
		_userData.exp = sC_UserAddExp.Exp;
		Signals.Get<RefreshLobbyPlayerData>().Dispatch();
	}

	private void On_SC_NotifyUserBaseInfo(IMessage iMsg)
	{
		SC_NotifyUserBaseInfo sC_NotifyUserBaseInfo = iMsg as SC_NotifyUserBaseInfo;
		if (sC_NotifyUserBaseInfo.Level != _userData.Level)
		{
			_userData.Level = sC_NotifyUserBaseInfo.Level;
			Signals.Get<RefreshLobbyPlayerData>().Dispatch();
		}
		if (!_userData.signature.Equals(sC_NotifyUserBaseInfo.Signature))
		{
			_userData.signature = sC_NotifyUserBaseInfo.Signature;
			Signals.Get<ChangeSignatureSignal>().Dispatch();
		}
		if (!RoleName.Equals(sC_NotifyUserBaseInfo.Name))
		{
			RoleName = sC_NotifyUserBaseInfo.Name;
		}
	}

	private void On_SC_SaveSetting(IMessage iMsg)
	{
		SC_SaveSetting sC_SaveSetting = iMsg as SC_SaveSetting;
		if (sC_SaveSetting.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_SaveSetting Error:{0}", sC_SaveSetting.ErrorCode.ToString());
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_SaveSetting.ErrorCode);
			return;
		}
		foreach (KeyValuePair<int, string> item in sC_SaveSetting.AddSetting)
		{
			if (item.Key == 10000)
			{
				ModelFacade4All.GetModel<ModelLimitedTimeEvent>().SetSettingAddData(item.Value);
			}
		}
	}

	private void On_SC_SettingLoginData(IMessage iMsg)
	{
		bool flag = false;
		foreach (KeyValuePair<int, string> item in (iMsg as SC_SettingLoginData).AllSetting)
		{
			if (item.Key == 3 && item.Value == "1")
			{
				flag = true;
			}
			if (item.Key == 10000)
			{
				ModelFacade4All.GetModel<ModelLimitedTimeEvent>().SetSettingLoginData(item.Value);
			}
		}
		if (!flag && RuntimeSetting<GameSetting>.inst.enableTuorial && RuntimeSetting<GameSetting>.inst.enableGuide)
		{
			ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandTutorialScene>().Init(50001), CommandConst.CommandPriority.TutorialScene);
			if (ModelFacade4All.GetModel<ModelCommand>().TryAddSingleCommand(CommandConst.CommandPriority.NewRoleShow, 2001001001))
			{
				CommandNewRoleGetShow command = CommandPool.Instance.GetCommand<CommandNewRoleGetShow>();
				command.Init(2001001001, isGet: true);
				ModelCommand.AddEasyCommand(command, CommandConst.CommandPriority.NewRoleShow);
			}
		}
	}

	public void On_SC_UseCDK(IMessage iMsg)
	{
		SC_UseCdKey sC_UseCdKey = (SC_UseCdKey)iMsg;
		if (sC_UseCdKey.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_UseCdKey.ErrorCode);
			return;
		}
		ulong messageId = 9226uL;
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(messageId);
		Signals.Get<OnCDKRecieved>().Dispatch();
	}

	private void On_SC_LevelRewardInfo(IMessage iMsg)
	{
		if (!(iMsg is SC_LevelRewardInfo sC_LevelRewardInfo))
		{
			CSnapLogInstance.Error("SC_LevelRewardInfo Error");
			return;
		}
		_listGainLevelIds.Clear();
		_listGainLevelIds.AddRange(sC_LevelRewardInfo.GainLevelIds);
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.AccountLevelReward);
	}

	private void On_SC_GainLevelReward(IMessage iMsg)
	{
		SC_GainLevelReward sC_GainLevelReward = iMsg as SC_GainLevelReward;
		if (sC_GainLevelReward.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GainLevelReward.ErrorCode);
			return;
		}
		_listGainLevelIds.AddRange(sC_GainLevelReward.LevelIds);
		Signals.Get<GainedLevelRewardSignal>().Dispatch();
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.AccountLevelReward);
	}

	private void On_SC_ParamLoginDataNotify(IMessage iMsg)
	{
		SC_ParamLoginDataNotify obj = iMsg as SC_ParamLoginDataNotify;
		ShowUserParams.Clear();
		foreach (KeyValuePair<int, long> item in obj.Param.Param)
		{
			ShowUserParams.Add(item.Key, item.Value);
		}
		Signals.Get<RefreshShowUserParamsSignal>().Dispatch();
	}

	private void On_SC_ParamNotify(IMessage iMsg)
	{
		SC_ParamNotify sC_ParamNotify = iMsg as SC_ParamNotify;
		ShowUserParams.set_Item(sC_ParamNotify.ParamId, sC_ParamNotify.ParamValue);
		Signals.Get<RefreshShowUserParamsSignal>().Dispatch();
	}

	private void On_SC_UserInfinitePoiInfo(IMessage obj)
	{
		if (obj is SC_UserInfinitePoiInfo sC_UserInfinitePoiInfo)
		{
			_userData.ExploreExp = sC_UserInfinitePoiInfo.ExportExp;
			_userData.ExploreLevel = sC_UserInfinitePoiInfo.ExportLevel;
			_userData.HasGainedExploreLevel.AddRange(sC_UserInfinitePoiInfo.HasGainedLevel);
			Signals.Get<PlayerExploreExpOrLevelChange>().Dispatch(_userData.ExploreLevel, _userData.ExploreExp);
		}
	}

	private void On_SC_UpdateUserExportLevel(IMessage obj)
	{
		if (obj is SC_UpdateUserExportLevel sC_UpdateUserExportLevel)
		{
			_userData.ExploreExp = sC_UpdateUserExportLevel.ExportExp;
			_userData.ExploreLevel = sC_UpdateUserExportLevel.ExportLevel;
			Signals.Get<PlayerExploreExpOrLevelChange>().Dispatch(_userData.ExploreLevel, _userData.ExploreExp);
		}
	}

	private void On_SC_GainExportLevelReward(IMessage obj)
	{
		if (obj is SC_GainExportLevelReward sC_GainExportLevelReward)
		{
			_userData.HasGainedExploreLevel.Add(sC_GainExportLevelReward.ExportLevel);
			Signals.Get<ExplorRewardGainedSignal>().Dispatch(sC_GainExportLevelReward.ExportLevel);
		}
	}

	private void On_SC_TakeOnRoleSkinShow(IMessage iMsg)
	{
		SC_TakeOnRoleSkinShow sC_TakeOnRoleSkinShow = iMsg as SC_TakeOnRoleSkinShow;
		if (sC_TakeOnRoleSkinShow.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_TakeOnRoleSkinShow.ErrorCode);
			return;
		}
		if (_userData.arySkinShow == null || _userData.arySkinShow.Length < 3)
		{
			_userData.arySkinShow = new RoleSkinShow[3];
		}
		if (sC_TakeOnRoleSkinShow.Index < _userData.arySkinShow.Length)
		{
			_userData.arySkinShow[sC_TakeOnRoleSkinShow.Index] = new RoleSkinShow(sC_TakeOnRoleSkinShow);
		}
		else
		{
			CSnapLogInstance.Error($"SC_TakeOnRoleSkinShow ERROR Index {sC_TakeOnRoleSkinShow.Index}");
		}
		Signals.Get<UserInfoRoleSkinShowChangeSignal>().Dispatch();
	}

	private void On_SC_PlayPersonalizedGesture(IMessage iMsg)
	{
		SC_PlayPersonalizedGesture sC_PlayPersonalizedGesture = iMsg as SC_PlayPersonalizedGesture;
		if (sC_PlayPersonalizedGesture.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_PlayPersonalizedGesture.ErrorCode);
			return;
		}
		if (sC_PlayPersonalizedGesture.PlayerUserId != _userData.userId)
		{
			Signals.Get<RolePlayGestureSignal>().Dispatch(sC_PlayPersonalizedGesture.PlayerUserId, sC_PlayPersonalizedGesture.DecorationId, sC_PlayPersonalizedGesture.AnimId);
		}
		MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_EmotesAni_Use(sC_PlayPersonalizedGesture.DecorationId, inBattle: false);
	}

	private void On_SC_AllBuffNotify(IMessage iMsg)
	{
		SC_AllBuffNotify sC_AllBuffNotify = iMsg as SC_AllBuffNotify;
		ClearBuffs();
		UpdateBuffs(sC_AllBuffNotify.Buffs);
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		List<ItemInfo> list = CollectionPool<List<ItemInfo>, ItemInfo>.Get();
		model.GetBuffItemList(ref list);
		foreach (ItemInfo item in list)
		{
			AddItemBuff(item);
		}
		CollectionPool<List<ItemInfo>, ItemInfo>.Release(list);
		Signals.Get<UpdateUserBuffSignal>().Dispatch();
	}

	private void On_SC_UpdateBuffNotify(IMessage iMsg)
	{
		SC_UpdateBuffNotify sC_UpdateBuffNotify = iMsg as SC_UpdateBuffNotify;
		_changeUserBuffs.Clear();
		UpdateBuffs(sC_UpdateBuffNotify.AddedBuffs);
		UpdateBuffs(sC_UpdateBuffNotify.UpdatedBuffs);
		RemoveBuffs(sC_UpdateBuffNotify.RemovedBuffs);
		if (sC_UpdateBuffNotify.Reason != null)
		{
			UserBuffConsumeReason = sC_UpdateBuffNotify.Reason;
		}
		Signals.Get<UpdateUserBuffSignal>().Dispatch();
	}

	private List<UserBuff> UpdateBuffs(IEnumerable<ProtoObject.Buff> buffs)
	{
		List<UserBuff> result = null;
		foreach (ProtoObject.Buff buff in buffs)
		{
			if (_userBuffs.ContainsKey(buff.Id))
			{
				switch (buff.BuffType)
				{
				case 1:
				{
					int num = _userBuffs.get_Item(buff.Id).count - buff.Count;
					if (num > 0)
					{
						UserBuff userBuff = GenericPool<UserBuff>.Get();
						userBuff.Init(buff);
						userBuff.count = num;
						_changeUserBuffs.set_Item(buff.Id, userBuff);
					}
					break;
				}
				case 2:
				case 3:
					buff.Count += _userBuffs.get_Item(buff.Id).count;
					break;
				}
			}
			UserBuff userBuff2 = GenericPool<UserBuff>.Get();
			userBuff2.Init(buff);
			_userBuffs.set_Item(buff.Id, userBuff2);
		}
		return result;
	}

	private void RemoveBuffs(IEnumerable<ProtoObject.Buff> buffs)
	{
		foreach (ProtoObject.Buff buff in buffs)
		{
			UserBuff userBuff = GenericPool<UserBuff>.Get();
			userBuff.Init(buff);
			_changeUserBuffs.set_Item(buff.Id, userBuff);
			RemoveBuff(buff.Id);
		}
	}

	private void SC_PersonalityShowingLike(IMessage iMsg)
	{
		SC_PersonalityShowingLike sC_PersonalityShowingLike = iMsg as SC_PersonalityShowingLike;
		if (sC_PersonalityShowingLike.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_PersonalityShowingLike.ErrorCode);
			return;
		}
		AddLiedUser(sC_PersonalityShowingLike.TargetUserId);
		Signals.Get<RefreshUserLikeSignal>().Dispatch(sC_PersonalityShowingLike.TargetUserId);
	}

	private void On_SC_CommonErrorCodeTips(IMessage iMsg)
	{
		SC_CommonErrorCodeTips sC_CommonErrorCodeTips = iMsg as SC_CommonErrorCodeTips;
		MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_CommonErrorCodeTips.ErrorCode);
	}

	private void On_SC_BattleSettleProhibitedView(IMessage iMsg)
	{
		SC_BattleSettleProhibitedView sC_BattleSettleProhibitedView = iMsg as SC_BattleSettleProhibitedView;
		if (sC_BattleSettleProhibitedView.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_BattleSettleProhibitedView.ErrorCode);
		}
		else
		{
			_userData.bPHProhibit = sC_BattleSettleProhibitedView.Ban;
		}
	}
}
