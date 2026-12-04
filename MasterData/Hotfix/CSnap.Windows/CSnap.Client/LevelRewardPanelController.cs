using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class LevelRewardPanelController : APanelController
{
	private MonoLevelRewardPanelController monoData;

	public MonoSubpackageProgress _subpackageItem;

	private ModelPlayer _modelPlayer;

	private int _selectIndex;

	private int _selectItem;

	private int _disaplayIdx;

	private int _lastUpdateIndex;

	private int _stageRewardLevel;

	private List<AccountConfig> _listAccountCfg;

	private List<AccountConfig> _listPrizeCfg;

	private LobbyMemberGObjInfo _lobbyGobjInfo;

	private LobbyWeaponGObjInfo _weaponGobjInfo;

	private LobbyRoleAvatarDecorationInfo _roleADInfo;

	private LobbyUserDecorationInfo _decorationInfo;

	private GameObject _curGobj;

	private Dictionary<string, GameObject> _dicCommobGobj = new Dictionary<string, GameObject>();

	private bool hasRedDot;

	private bool allRewardReceive;

	protected override void OnOpen()
	{
		_listAccountCfg = CollectionPool<List<AccountConfig>, AccountConfig>.Get();
		_listPrizeCfg = CollectionPool<List<AccountConfig>, AccountConfig>.Get();
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_subpackageItem.OnOpen();
		Signals.Get<GainedLevelRewardSignal>().AddListener(OnGainLevelRewardSignal);
		Signals.Get<SelectLevelRewardSignal>().AddListener(OnSelectLevelRewardSignal);
		Signals.Get<RefreshLobbyPlayerData>().AddListener(Refresh);
		Signals.Get<ScreenBeginCloseSignal>().AddListener(OnScreenBeginCloseSignal);
		Signals.Get<SubpackageTagCompletedSignal>().AddListener(OnSubpackageTagCompletedSignal);
		RoleDetailsGoController.Instance.ClearAll();
		Refresh();
		UIUtils.DoCamera(TbFormationCamera.Instance.GetLobbyCameraData());
	}

	protected override void OnClose()
	{
		if (_listAccountCfg != null)
		{
			CollectionPool<List<AccountConfig>, AccountConfig>.Release(_listAccountCfg);
			_listAccountCfg = null;
		}
		if (_listPrizeCfg != null)
		{
			CollectionPool<List<AccountConfig>, AccountConfig>.Release(_listPrizeCfg);
			_listPrizeCfg = null;
		}
		_subpackageItem.OnClose();
		Signals.Get<GainedLevelRewardSignal>().RemoveListener(OnGainLevelRewardSignal);
		Signals.Get<SelectLevelRewardSignal>().RemoveListener(OnSelectLevelRewardSignal);
		Signals.Get<RefreshLobbyPlayerData>().RemoveListener(Refresh);
		Signals.Get<ScreenBeginCloseSignal>().RemoveListener(OnScreenBeginCloseSignal);
		Signals.Get<SubpackageTagCompletedSignal>().RemoveListener(OnSubpackageTagCompletedSignal);
		RecycleAll();
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.Lobby);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		Tables tables = PbConfigManager.GetTables();
		_selectIndex = -1;
		int num = 0;
		int num2 = 0;
		bool active = false;
		_listAccountCfg.Clear();
		_listPrizeCfg.Clear();
		int i = 0;
		for (int count = tables.TbAccount.DataList.Count; i < count; i++)
		{
			AccountConfig accountConfig = tables.TbAccount.DataList.get_Item(i);
			if (accountConfig.DisplayReward == null || accountConfig.DisplayReward.Count == 0)
			{
				continue;
			}
			bool flag = _modelPlayer.IsLevelRewardGained(accountConfig.Id);
			bool flag2 = _modelPlayer.UserData.Level >= accountConfig.Id;
			if (accountConfig.PrizeTag)
			{
				_listPrizeCfg.Add(accountConfig);
				if (i == count - 1)
				{
					if (flag2 && !flag)
					{
						active = true;
					}
					_selectIndex = num - 1;
					continue;
				}
			}
			if (flag2 && !flag)
			{
				_selectIndex = num;
				active = true;
			}
			else if (accountConfig.Id >= _modelPlayer.UserData.Level && _selectIndex == -1)
			{
				_selectIndex = num;
			}
			if (accountConfig.PrizeTag)
			{
				if (flag)
				{
					_stageRewardLevel = accountConfig.Id;
				}
				else if (flag2)
				{
					_stageRewardLevel = accountConfig.Id;
				}
				else if (_stageRewardLevel == 0)
				{
					_stageRewardLevel = accountConfig.Id;
				}
			}
			if (_modelPlayer.UserData.Level >= accountConfig.Id)
			{
				num2++;
			}
			num++;
			_listAccountCfg.Add(accountConfig);
		}
		RefreshPlayerLevel();
		monoData.scrollReward.ClearSelect();
		monoData.scrollReward.Clear();
		monoData.scrollReward.SetUpdateFunc(UpdateLoopCell);
		monoData.scrollReward.SetItemSizeFunc(UpdateCellSize);
		monoData.scrollReward.UpdateScrollView(_listAccountCfg, _selectIndex);
		monoData.scrollReward.ScrollTo(_selectIndex);
		monoData.btnGainall.gameObject.SetActive(active);
		RefreshStageReward(isOpen: true);
		RefreshBtnState();
	}

	private void UpdateLoopCell(int index, AUILoopCell cell)
	{
		if (index < 0 || index >= _listAccountCfg.Count)
		{
			return;
		}
		AccountConfig tbAccount = _listAccountCfg.get_Item(index);
		LevelRewardLoopCell levelRewardLoopCell = cell as LevelRewardLoopCell;
		if (levelRewardLoopCell.button != null)
		{
			levelRewardLoopCell.button.interactable = true;
		}
		if (index > _lastUpdateIndex)
		{
			_lastUpdateIndex = index;
		}
		else if (index < _lastUpdateIndex)
		{
			_lastUpdateIndex = Mathf.Max(0, _lastUpdateIndex - 1);
		}
		int num = 0;
		int i = 0;
		for (int count = _listPrizeCfg.Count; i < count; i++)
		{
			AccountConfig accountConfig = _listPrizeCfg.get_Item(i);
			if (_lastUpdateIndex < _listAccountCfg.Count && accountConfig.Id > _listAccountCfg.get_Item(_lastUpdateIndex).Id && !_modelPlayer.IsLevelRewardGained(accountConfig.Id))
			{
				num = accountConfig.Id;
				break;
			}
		}
		if (num == 0 && _listPrizeCfg.Count > 0)
		{
			num = _listPrizeCfg.get_Item(_listPrizeCfg.Count - 1).Id;
		}
		if (_stageRewardLevel != num)
		{
			_stageRewardLevel = num;
			RefreshStageReward();
		}
		RefreshLoopCell(index == _selectIndex, levelRewardLoopCell, tbAccount);
	}

	private Vector2 UpdateCellSize(int index)
	{
		if (index < 0 || index >= _listAccountCfg.Count)
		{
			return Vector2.zero;
		}
		AccountConfig tbAccount = _listAccountCfg.get_Item(index);
		return CalcCellSize(tbAccount);
	}

	private Vector2 CalcCellSize(AccountConfig tbAccount)
	{
		int num = tbAccount.DisplayReward.Count + tbAccount.Hints.Count / 2;
		return new Vector2(180f * (float)num + 10f * (float)(num - 1), 260f);
	}

	private void OnRewardSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && newIndex < _listAccountCfg.Count)
		{
			_selectIndex = newIndex;
			_disaplayIdx = newIndex;
		}
		OnRewardSelectChange(newIndex);
	}

	private void OnRewardSelectChange(int newIndex)
	{
		_disaplayIdx = newIndex;
		OnRewardSelectChange();
	}

	private void OnRewardSelectChange()
	{
		monoData.listFunc.IdleAll();
		if (_disaplayIdx < 0 || _disaplayIdx >= _listAccountCfg.Count)
		{
			return;
		}
		AccountConfig accountConfig = _listAccountCfg.get_Item(_disaplayIdx);
		foreach (int item in accountConfig.Hints2)
		{
			monoData.listFunc.AddListItem().GetComponent<LevelRewardFuncUnlockItemView>().txt.SetText((ulong)item);
		}
		monoData.btnDetail.gameObject.SetActive(accountConfig.ResourceType == 1 || accountConfig.ResourceType == 2);
		RecycleAll();
		Vector3 vector = ((accountConfig.Location.Count >= 3) ? new Vector3(accountConfig.Location.get_Item(0), accountConfig.Location.get_Item(1), accountConfig.Location.get_Item(2)) : Vector3.zero);
		Vector3 vector2 = ((accountConfig.Location.Count >= 6) ? new Vector3(accountConfig.Location.get_Item(3), accountConfig.Location.get_Item(4), accountConfig.Location.get_Item(5)) : Vector3.zero);
		Vector3 vector3 = ((accountConfig.Location.Count >= 9) ? new Vector3(accountConfig.Location.get_Item(6), accountConfig.Location.get_Item(7), accountConfig.Location.get_Item(8)) : Vector3.one);
		Tables tables = PbConfigManager.GetTables();
		if (string.IsNullOrEmpty(accountConfig.CommonResource))
		{
			switch (accountConfig.ResourceType)
			{
			case 1:
			{
				RoleSkin roleSkin = tables.TbRoleSkin.Get(accountConfig.ResourceId);
				if (roleSkin != null)
				{
					_lobbyGobjInfo = MonoSingleton<LobbyFactory>.Instance.PopLobbyGobj(roleSkin.RoleId, roleSkin.Id, 0, vector, vector2, vector3);
					if (_lobbyGobjInfo.role.gObj != null)
					{
						_lobbyGobjInfo.role.gObj.transform.localScale = vector3;
					}
					monoData.txtItemName.SetText((ulong)roleSkin.Name.Value);
					monoData.txtItemDesc.SetText((ulong)roleSkin.Explain.Value);
					UIUtils.SetImageQuality(monoData.imgQuality, roleSkin.Quality);
					Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleDetails);
				}
				return;
			}
			case 2:
			{
				WeaponSkin weaponSkin = tables.TbWeaponSkin.Get(accountConfig.ResourceId);
				if (weaponSkin != null)
				{
					_weaponGobjInfo = MonoSingleton<LobbyFactory>.Instance.PopWeaponGObjInfo(weaponSkin.Id, vector, vector2, vector3, bLoadDual: false);
					monoData.txtItemName.SetText((ulong)weaponSkin.Name.Value);
					monoData.txtItemDesc.SetText((ulong)weaponSkin.Explain.Value);
					UIUtils.SetImageQuality(monoData.imgQuality, weaponSkin.Quality);
					Signals.Get<SceneLightChange>().Dispatch(eLightMode.Weapon_Skin);
				}
				return;
			}
			case 3:
			{
				AvatarDecoration avatarDecoration = tables.TbAvatarDecoration.Get(accountConfig.ResourceId);
				if (avatarDecoration != null)
				{
					_roleADInfo = MonoSingleton<LobbyFactory>.Instance.PopRoleAvatarDecorationInfo(accountConfig.ResourceId, null, vector, vector2, vector3);
					monoData.txtItemName.SetText((ulong)avatarDecoration.Name);
					monoData.txtItemDesc.SetText((ulong)avatarDecoration.Explain.Value);
					UIUtils.SetImageQuality(monoData.imgQuality, avatarDecoration.Quality);
					Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleDetails);
				}
				return;
			}
			case 4:
			{
				DecorationConfig decorationConfig = tables.TbDecoration.Get(accountConfig.ResourceId);
				if (decorationConfig != null)
				{
					_decorationInfo = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(decorationConfig.Id, monoData.transRewardPreview, vector, vector2, vector3);
					monoData.txtItemName.SetText((ulong)decorationConfig.Name.Value);
					monoData.txtItemDesc.SetText((ulong)decorationConfig.Explain.Value);
					UIUtils.SetImageQuality(monoData.imgQuality, decorationConfig.Quality);
					Signals.Get<SceneLightChange>().Dispatch(eLightMode.Lobby);
				}
				return;
			}
			}
			ItemsBase itemsBase = null;
			{
				foreach (KeyValuePair<int, int> item2 in accountConfig.DisplayReward)
				{
					ItemsBase itemsBase2 = tables.TbItemsBase.Get(item2.Key);
					if (itemsBase2 != null && (itemsBase == null || itemsBase2.Quality > itemsBase.Quality))
					{
						itemsBase = itemsBase2;
						monoData.txtItemName.SetText((ulong)itemsBase.Name);
						monoData.txtItemDesc.SetText((ulong)itemsBase.Explain.Value);
						UIUtils.SetImageQuality(monoData.imgQuality, itemsBase.Quality);
						Signals.Get<SceneLightChange>().Dispatch(eLightMode.Lobby);
					}
				}
				return;
			}
		}
		if (_curGobj != null)
		{
			_curGobj.SetActive(value: false);
		}
		if (!_dicCommobGobj.TryGetValue(accountConfig.CommonResource, out _curGobj))
		{
			_curGobj = AssetFacade4Lobby.InstantiateGameObject(accountConfig.CommonResource);
			if (_curGobj != null)
			{
				_dicCommobGobj.set_Item(accountConfig.CommonResource, _curGobj);
			}
		}
		if (_dicCommobGobj != null && _curGobj != null)
		{
			_curGobj.SetActive(value: true);
			_curGobj.transform.localPosition = vector;
			_curGobj.transform.localEulerAngles = vector2;
			_curGobj.transform.localScale = vector3;
			Dictionary<int, int>.Enumerator enumerator3 = accountConfig.DisplayReward.GetEnumerator();
			enumerator3.MoveNext();
			ItemsBase itemsBase3 = tables.TbItemsBase.Get(enumerator3.Current.Key);
			if (itemsBase3 != null)
			{
				monoData.txtItemName.SetText((ulong)itemsBase3.Name);
				monoData.txtItemDesc.SetText((ulong)itemsBase3.Explain.Value);
				UIUtils.SetImageQuality(monoData.imgQuality, itemsBase3.Quality);
			}
		}
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.Lobby);
	}

	private void RefreshLoopCell(bool bSelect, LevelRewardLoopCell loopCell, AccountConfig tbAccount)
	{
		loopCell.OnClickItemCallback = (int cfgIdx, int rewardIdx) =>
		{
			if (cfgIdx < 0)
			{
				cfgIdx = _stageRewardLevel;
			}
			int num4 = _listAccountCfg.FindIndex((AccountConfig tbAC) => tbAC.Id == tbAccount.Id);
			if (num4 != -1)
			{
				OnRewardSelectChange(0, num4);
				monoData.scrollReward.SetSelect(num4);
				OnButtonRewardItemClick(num4, rewardIdx);
			}
		};
		bool flag = _modelPlayer.IsLevelRewardGained(tbAccount.Id);
		int num = 0;
		foreach (KeyValuePair<int, int> item in tbAccount.DisplayReward)
		{
			ComItem comItem = loopCell.GetComItem(num++);
			UIUtils.SetActive(comItem.gameObject, flag: true);
			comItem.ShowItemView(item.Key, item.Value, hideName: true);
			_listAccountCfg.FindIndex((AccountConfig tbAC) => tbAC.Id == tbAccount.Id);
			if (tbAccount.Id > _modelPlayer.UserData.Level)
			{
				comItem.SetState(ComItem.ItemState.Lock);
			}
			else if (flag)
			{
				comItem.SetState(ComItem.ItemState.Received);
			}
			else
			{
				comItem.SetState(ComItem.ItemState.CanReceive);
			}
		}
		loopCell.goNewFunc.SetActive(tbAccount.Hints.Count > 0 && tbAccount.Id > _modelPlayer.UserData.Level);
		LevelRewardFuncItemView component = loopCell.list_reward.AddMultiItem("LevelRewardFuncItem").GetComponent<LevelRewardFuncItemView>();
		if (component != null)
		{
			int num2 = 0;
			int num3 = 1;
			if (num2 < tbAccount.Hints.Count)
			{
				component.gameObject.SetActive(value: true);
				UIUtils.SetImageAsync(tbAccount.Hints.get_Item(num2), component.imgIcon);
			}
			else
			{
				component.gameObject.SetActive(value: false);
			}
			if (num3 < tbAccount.Hints.Count)
			{
				component.txtFunc.SetTBText(tbAccount.Hints.get_Item(num3));
			}
		}
		loopCell.goSelect.SetActive(bSelect);
		loopCell.txtLv.SetText(IntToStringCache.ToStringCached(tbAccount.Id));
		bool flag2 = _modelPlayer.UserData.Level >= tbAccount.Id;
		loopCell.goRectBlue.SetActive(flag2);
		loopCell.goRectGray.SetActive(!flag2);
		UIUtils.SetTextColor(loopCell.txtLv, flag2 ? "ffffff" : "818184");
		UIUtils.SetTextColor(loopCell.txtLvStatic, flag2 ? "ffffff" : "818184");
	}

	private void RefreshStageItem(LevelRewardLoopCell loopCell, AccountConfig tbAccount)
	{
		loopCell.OnClickItemCallback = (int cfgIdx, int rewardIdx) =>
		{
			if (cfgIdx < 0)
			{
				cfgIdx = _stageRewardLevel;
			}
			int num4 = _listAccountCfg.FindIndex((AccountConfig tbAC) => tbAC.Id == tbAccount.Id);
			if (num4 != -1)
			{
				OnRewardSelectChange(num4);
				OnButtonRewardItemClick(num4, 0);
			}
		};
		bool flag = _modelPlayer.IsLevelRewardGained(tbAccount.Id);
		ItemsBase itemsBase = null;
		int num = 0;
		foreach (KeyValuePair<int, int> item in tbAccount.DisplayReward)
		{
			ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(item.Key);
			if (itemsBase2 != null && (itemsBase == null || itemsBase2.Quality > itemsBase.Quality))
			{
				itemsBase = itemsBase2;
				num = item.Value;
			}
		}
		if (itemsBase != null)
		{
			ComItem comItem = loopCell.GetComItem(0);
			UIUtils.SetActive(comItem.gameObject, flag: true);
			comItem.ShowItemView(itemsBase.Id, num, hideName: true);
			_listAccountCfg.FindIndex((AccountConfig tbAC) => tbAC.Id == tbAccount.Id);
			if (tbAccount.Id > _modelPlayer.UserData.Level)
			{
				comItem.SetState(ComItem.ItemState.Lock);
			}
			else if (flag)
			{
				comItem.SetState(ComItem.ItemState.Received);
			}
			else
			{
				comItem.SetState(ComItem.ItemState.CanReceive);
			}
		}
		loopCell.goNewFunc.SetActive(tbAccount.Hints.Count > 0 && tbAccount.Id > _modelPlayer.UserData.Level);
		LevelRewardFuncItemView component = loopCell.list_reward.AddMultiItem("LevelRewardFuncItem").GetComponent<LevelRewardFuncItemView>();
		if (component != null)
		{
			int num2 = 0;
			int num3 = 1;
			if (num2 < tbAccount.Hints.Count)
			{
				component.gameObject.SetActive(value: true);
				UIUtils.SetImageAsync(tbAccount.Hints.get_Item(num2), component.imgIcon);
			}
			else
			{
				component.gameObject.SetActive(value: false);
			}
			if (num3 < tbAccount.Hints.Count)
			{
				component.txtFunc.SetTBText(tbAccount.Hints.get_Item(num3));
			}
		}
		loopCell.goSelect.SetActive(value: false);
		loopCell.txtLv.SetText(IntToStringCache.ToStringCached(tbAccount.Id));
		bool flag2 = _modelPlayer.UserData.Level >= tbAccount.Id;
		loopCell.goRectBlue.SetActive(flag2);
		loopCell.goRectGray.SetActive(!flag2);
		UIUtils.SetTextColor(loopCell.txtLv, flag2 ? "ffffff" : "818184");
		UIUtils.SetTextColor(loopCell.txtLvStatic, flag2 ? "ffffff" : "818184");
	}

	private void OnButtonRewardItemClick(int listIdx, int itemIdx, bool getReward = true)
	{
		if (listIdx >= 0 && listIdx < _listAccountCfg.Count)
		{
			AccountConfig accountConfig = _listAccountCfg.get_Item(listIdx);
			if (getReward && _modelPlayer.UserData.Level >= accountConfig.Id && !_modelPlayer.IsLevelRewardGained(accountConfig.Id))
			{
				_modelPlayer.CS_GainLevelReward(new int[1] { accountConfig.Id }, gain_all: false);
			}
			if (accountConfig.ResourceType > 0 || !string.IsNullOrEmpty(accountConfig.CommonResource))
			{
				UIUtils.SetActive(monoData.imgItemIcon.gameObject, flag: false);
				return;
			}
			UIUtils.SetActive(monoData.imgItemIcon.gameObject, flag: true);
			int itemId = (monoData.scrollReward.GetItem(listIdx) as LevelRewardLoopCell).GetComItem(itemIdx).GetItemId();
			ItemsBase rewardItemDesc = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
			SetRewardItemDesc(rewardItemDesc);
		}
	}

	private void SetRewardItemDesc(ItemsBase cfg)
	{
		if (cfg != null)
		{
			if (cfg.Image > 0)
			{
				UIUtils.SetImage(cfg.Image, monoData.imgItemIcon);
			}
			else
			{
				UIUtils.SetImage(cfg.Icon, monoData.imgItemIcon);
			}
		}
		monoData.txtItemName.SetText((ulong)cfg.Name);
		monoData.txtItemDesc.SetText((ulong)cfg.Explain.Value);
	}

	private void OnButtonStageRewardItemClick()
	{
		AccountConfig accountConfig = PbConfigManager.GetTables().TbAccount.Get(_stageRewardLevel);
		if (accountConfig != null && _modelPlayer.UserData.Level >= accountConfig.Id && !_modelPlayer.IsLevelRewardGained(accountConfig.Id))
		{
			_modelPlayer.CS_GainLevelReward(new int[1] { accountConfig.Id }, gain_all: false);
		}
		Dictionary<int, int>.Enumerator enumerator = accountConfig.DisplayReward.GetEnumerator();
		enumerator.MoveNext();
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(enumerator.Current.Key);
		if (itemsBase != null)
		{
			monoData.txtItemName.SetText((ulong)itemsBase.Name);
			monoData.txtItemDesc.SetText((ulong)itemsBase.Explain.Value);
			UIUtils.SetImageQuality(monoData.imgQuality, itemsBase.Quality);
			Signals.Get<SceneLightChange>().Dispatch(eLightMode.Lobby);
		}
	}

	private void RefreshStageReward(bool isOpen = false)
	{
		LevelRewardLoopCell component = monoData.LevelRewardItemView.GetComponent<LevelRewardLoopCell>();
		AccountConfig tbAccount = PbConfigManager.GetTables().TbAccount.Get(_stageRewardLevel);
		if (tbAccount != null)
		{
			RefreshStageItem(component, tbAccount);
			int num = _listAccountCfg.FindIndex((AccountConfig tbAC) => tbAC.Id == tbAccount.Id);
			if (num != -1)
			{
				OnRewardSelectChange(num);
				OnButtonRewardItemClick(num, 0, getReward: false);
			}
			RectTransform obj = component.transform as RectTransform;
			Vector2 vector = CalcCellSize(tbAccount);
			obj.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, vector.x);
			obj.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, vector.y);
		}
	}

	private void RefreshPlayerLevel()
	{
		monoData.txtLevel.SetText(IntToStringCache.ToStringCached(_modelPlayer.UserData.Level));
		Tables tables = PbConfigManager.GetTables();
		AccountConfig accountConfig = tables.TbAccount.Get(_modelPlayer.UserData.Level + 1);
		if (accountConfig != null)
		{
			monoData.txtCurExp.SetText(LongToStringCache.ToStringCached(_modelPlayer.UserData.exp));
			monoData.txtRequireEXP.SetText(IntToStringCache.ToStringCached(accountConfig.Exp));
			monoData.sliderRewardExp.SetValueWithoutNotify((accountConfig.Exp != 0) ? ((float)_modelPlayer.UserData.exp / (float)accountConfig.Exp) : 1f);
			return;
		}
		accountConfig = tables.TbAccount.Get(_modelPlayer.UserData.Level);
		if (accountConfig != null)
		{
			monoData.txtCurExp.SetText(IntToStringCache.ToStringCached(accountConfig.Exp));
			monoData.txtRequireEXP.SetText(IntToStringCache.ToStringCached(accountConfig.Exp));
		}
		monoData.sliderRewardExp.SetValueWithoutNotify(1f);
	}

	private void RecycleAll()
	{
		MonoSingleton<LobbyFactory>.Instance.RecycleLobbyGobj(_lobbyGobjInfo);
		_lobbyGobjInfo = null;
		MonoSingleton<LobbyFactory>.Instance.RecycleWeaponGobj(_weaponGobjInfo);
		_weaponGobjInfo = null;
		MonoSingleton<LobbyFactory>.Instance.RecycleRoleAvatarDecoration(ref _roleADInfo);
		_roleADInfo = default;
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_decorationInfo);
		_decorationInfo = default;
		foreach (KeyValuePair<string, GameObject> item in _dicCommobGobj)
		{
			item.Value.SetActive(value: false);
		}
		_curGobj = null;
	}

	private void OnSelectLevelRewardSignal(int level)
	{
		int i = 0;
		for (int count = _listAccountCfg.Count; i < count; i++)
		{
			if (_listAccountCfg.get_Item(i).Id == level)
			{
				monoData.scrollReward.UpdateScrollView(_listAccountCfg, i);
				break;
			}
		}
	}

	private void OnGainLevelRewardSignal()
	{
		bool active = false;
		int i = 0;
		for (int count = _listAccountCfg.Count; i < count; i++)
		{
			AccountConfig accountConfig = _listAccountCfg.get_Item(i);
			AUILoopCell item = monoData.scrollReward.GetItem(i);
			if (item != null)
			{
				UpdateLoopCell(i, item);
			}
			bool flag = _modelPlayer.IsLevelRewardGained(accountConfig.Id);
			if (_modelPlayer.UserData.Level >= accountConfig.Id && !flag)
			{
				active = true;
			}
		}
		monoData.btnGainall.gameObject.SetActive(active);
	}

	private void OnScreenBeginCloseSignal(string screenId)
	{
		if (screenId == "LevelRewardPanelController")
		{
			RecycleAll();
		}
	}

	private void OnSubpackageTagCompletedSignal(string tag)
	{
		if (_roleADInfo.subTag == tag)
		{
			AccountConfig accountConfig = _listAccountCfg.get_Item(_selectIndex);
			RecycleAll();
			Vector3 pos = ((accountConfig.Location.Count >= 3) ? new Vector3(accountConfig.Location.get_Item(0), accountConfig.Location.get_Item(1), accountConfig.Location.get_Item(2)) : Vector3.zero);
			Vector3 rot = ((accountConfig.Location.Count >= 6) ? new Vector3(accountConfig.Location.get_Item(3), accountConfig.Location.get_Item(4), accountConfig.Location.get_Item(5)) : Vector3.zero);
			Vector3 scale = ((accountConfig.Location.Count >= 9) ? new Vector3(accountConfig.Location.get_Item(6), accountConfig.Location.get_Item(7), accountConfig.Location.get_Item(8)) : Vector3.one);
			_roleADInfo = MonoSingleton<LobbyFactory>.Instance.PopRoleAvatarDecorationInfo(accountConfig.ResourceId, null, pos, rot, scale);
		}
	}

	private void RefreshBtnState()
	{
	}

	private void OnBtnDetailClick()
	{
		if (_disaplayIdx >= 0 && _disaplayIdx < _listAccountCfg.Count)
		{
			AccountConfig accountConfig = _listAccountCfg.get_Item(_disaplayIdx);
			switch (accountConfig.ResourceType)
			{
			case 1:
				ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(accountConfig.ResourceId, 0);
				break;
			case 2:
				ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(accountConfig.ResourceId, 1);
				break;
			case 3:
			case 4:
				break;
			}
		}
	}

	private void OnBtnGainallClick()
	{
		_modelPlayer.CS_GainLevelReward(null, gain_all: true);
	}

	private void ClickPrivilege()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("UserInfoWindowController");
		ModelFacade4Lobby.GetModel<ModelShop>().ShowStoreWindow(12002);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLevelRewardPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnDetail.onClick.AddListener(OnBtnDetailClick);
		monoData.btnGainall.onClick.AddListener(OnBtnGainallClick);
		monoData.btnGrowthFund.onClick.AddListener(ClickPrivilege);
	}

	protected override void RemoveListeners()
	{
		monoData.btnDetail.onClick.RemoveListener(OnBtnDetailClick);
		monoData.btnGainall.onClick.RemoveListener(OnBtnGainallClick);
		monoData.btnGrowthFund.onClick.RemoveListener(ClickPrivilege);
	}
}
