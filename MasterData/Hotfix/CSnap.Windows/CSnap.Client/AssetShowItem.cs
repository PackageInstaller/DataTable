#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class AssetShowItem : AUIItemView
{
	public enum AssetShowType
	{
		None,
		ItemIcon,
		Role,
		RoleSkin,
		WeaponSkin,
		Head,
		LoadingBroder,
		ChatBubble,
		Trailing,
		PersonalCard,
		Emoji
	}

	private AssetShowType _curType;

	private MonoAssetShowItem _monoData;

	private AssetShowParam _assetShowParam;

	private string _subTag;

	private MonoSubpackageProgress _monoSubpackageProgress;

	private const string itemIconPath = "AssetShow_ItemIcon";

	private Image _itemIcon;

	private UserHeadItemView _userHeadItemView;

	private const string UserHeadItemPath = "UserHeadItemView";

	private AssetShow_loadingbroder _loadingBroderItemView;

	private const string LoadingBroderPath = "AssetShow_loadingbroder";

	private AssetShow_ChatBubble _chatBubbleItemView;

	private const string ChatBubblePath = "AssetShow_ChatBubble";

	private AssetShow_PersonalCard _PersonalCardItemView;

	private const string PersonalCardPath = "AssetShow_PersonalCard";

	public void ClearAll()
	{
		SetCurType(AssetShowType.None);
	}

	public void Clear2D(AssetShowType type = AssetShowType.None)
	{
		if (type == AssetShowType.None)
		{
			type = _curType;
		}
		switch (type)
		{
		case AssetShowType.ItemIcon:
		case AssetShowType.Emoji:
			ClearIcon();
			break;
		case AssetShowType.Head:
			ClearHeadShow();
			break;
		case AssetShowType.LoadingBroder:
			ClearLoadingBroder();
			break;
		case AssetShowType.ChatBubble:
			ClearChatBubble();
			break;
		case AssetShowType.PersonalCard:
			ClearPersonalCard();
			break;
		case AssetShowType.Trailing:
			RoleDetailsGoController.Instance.PlayRoleIdleAnim();
			break;
		case AssetShowType.Role:
		case AssetShowType.RoleSkin:
		case AssetShowType.WeaponSkin:
			break;
		}
	}

	public void SetCurType(AssetShowType type)
	{
		if (_curType != type)
		{
			switch (_curType)
			{
			case AssetShowType.Role:
			case AssetShowType.RoleSkin:
			case AssetShowType.Trailing:
				RoleDetailsGoController.Instance.ClearRoleObj();
				_monoSubpackageProgress.OnClose();
				UIUtils.SetActive(_monoSubpackageProgress.gameObject, flag: false);
				break;
			case AssetShowType.WeaponSkin:
				RoleDetailsGoController.Instance.ClearWeapon();
				_monoSubpackageProgress.OnClose();
				UIUtils.SetActive(_monoSubpackageProgress.gameObject, flag: false);
				break;
			case AssetShowType.ItemIcon:
			case AssetShowType.Emoji:
				ClearIcon();
				break;
			case AssetShowType.Head:
				ClearHeadShow();
				break;
			case AssetShowType.LoadingBroder:
				ClearLoadingBroder();
				break;
			case AssetShowType.ChatBubble:
				ClearChatBubble();
				break;
			case AssetShowType.PersonalCard:
				ClearPersonalCard();
				break;
			}
			_curType = type;
			switch (_curType)
			{
			case AssetShowType.Role:
			case AssetShowType.RoleSkin:
				Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleDetails);
				UIUtils.SetActive(_monoSubpackageProgress.gameObject, flag: true);
				_monoSubpackageProgress.OnOpen();
				break;
			case AssetShowType.Trailing:
				Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleTail);
				UIUtils.SetActive(_monoSubpackageProgress.gameObject, flag: true);
				_monoSubpackageProgress.OnOpen();
				break;
			case AssetShowType.WeaponSkin:
				Signals.Get<SceneLightChange>().Dispatch(eLightMode.Weapon_Skin);
				UIUtils.SetActive(_monoSubpackageProgress.gameObject, flag: true);
				_monoSubpackageProgress.OnOpen();
				break;
			case AssetShowType.ItemIcon:
			case AssetShowType.Emoji:
				InitIcon();
				Signals.Get<SceneLightChange>().Dispatch(eLightMode.Lobby);
				break;
			case AssetShowType.Head:
				InitHeadShow();
				Signals.Get<SceneLightChange>().Dispatch(eLightMode.Lobby);
				break;
			case AssetShowType.LoadingBroder:
				InitLoadingBroder();
				Signals.Get<SceneLightChange>().Dispatch(eLightMode.Lobby);
				break;
			case AssetShowType.ChatBubble:
				InitChatBubble();
				Signals.Get<SceneLightChange>().Dispatch(eLightMode.Lobby);
				break;
			case AssetShowType.PersonalCard:
				InitPersonalCard();
				Signals.Get<SceneLightChange>().Dispatch(eLightMode.Lobby);
				break;
			}
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoAssetShowItem>();
		}
		if (_monoSubpackageProgress == null)
		{
			_monoSubpackageProgress = _monoData.SubpackageProgress.GetComponent<MonoSubpackageProgress>();
		}
		RoleDetailsGoController.Instance.ClearAll();
		Signals.Get<RoleDetailChangeCompleteSignal>().AddListener(OnRoleDetailChangeCompleteSignal);
		IUIScreenController window = _window;
		window.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(window.OutTransitionBegin, new Action<IUIScreenController>(OnOutTransitionBegin));
	}

	protected override void OnClose()
	{
		base.OnClose();
		Clear3DTrailing();
		IUIScreenController window = _window;
		window.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(window.OutTransitionBegin, new Action<IUIScreenController>(OnOutTransitionBegin));
		_monoSubpackageProgress.OnClose();
		UIUtils.SetActive(_monoSubpackageProgress.gameObject, flag: false);
	}

	private void OnOutTransitionBegin(IUIScreenController controller)
	{
		Clear3DTrailing();
	}

	private void OnRoleDetailChangeCompleteSignal()
	{
		if (_curType == AssetShowType.Trailing)
		{
			RoleDetailsGoController.Instance.PlayRoleMoveAnim();
		}
	}

	public void Clear3DTrailing()
	{
		Signals.Get<RoleDetailChangeCompleteSignal>().RemoveListener(OnRoleDetailChangeCompleteSignal);
		Clear2D(_curType);
		_curType = AssetShowType.None;
	}

	public void SetItemIcon(int id)
	{
		SetCurType(AssetShowType.ItemIcon);
		if (_itemIcon == null)
		{
			CSnapLogInstance.Error("组件初始化失败" + AssetShowType.ItemIcon);
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + id);
		}
		else
		{
			UIUtils.SetImageAsync(itemsBase.Icon, _itemIcon);
		}
	}

	private void SetIcon(int id)
	{
		SetCurType(AssetShowType.ItemIcon);
		if (_itemIcon == null)
		{
			CSnapLogInstance.Error("组件初始化失败" + AssetShowType.ItemIcon);
		}
		else
		{
			UIUtils.SetImageAsync(id, _itemIcon);
		}
	}

	public void InitIcon()
	{
		if (_itemIcon == null)
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject("AssetShow_ItemIcon", transform);
			if (gameObject != null)
			{
				_itemIcon = gameObject.GetComponent<Image>();
			}
		}
	}

	public void ClearIcon()
	{
		if (_itemIcon != null)
		{
			AssetFacadeAdapter.DestroyGameObject(_itemIcon.gameObject);
			_itemIcon = null;
		}
	}

	public void SetEmoji(int id)
	{
		SetCurType(AssetShowType.Emoji);
		if (_itemIcon == null)
		{
			CSnapLogInstance.Error("组件初始化失败" + AssetShowType.Emoji);
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + id);
			return;
		}
		int param = itemsBase.Param1;
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(param);
		if (decorationConfig == null)
		{
			return;
		}
		ChatEmojiConfig chatEmojiConfig = PbConfigManager.GetTables().TbChatEmojiConfig.Get(decorationConfig.RelevanceId);
		if (chatEmojiConfig != null)
		{
			if (chatEmojiConfig.IsGIF)
			{
				_itemIcon.material = UIUtils.GifMaterial;
			}
			else
			{
				_itemIcon.material = null;
			}
			UIUtils.SetImageAsync(chatEmojiConfig.Icon, _itemIcon);
		}
	}

	public void SetRole(int id, FormationCamera cameraPos, FormationCamera RoleSkinPos, bool isShowTimeLine)
	{
		SetCurType(AssetShowType.Role);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + id);
			return;
		}
		if (itemsBase.Type != 100)
		{
			CSnapLogInstance.Error("道具类型不正确" + id);
			return;
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(itemsBase.Param1);
		if (roleBaseConfig == null)
		{
			CSnapLogInstance.Error("tbRoleSkin配置不存在" + id);
			return;
		}
		PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
		RoleDetailsGoController.Instance.UpdateRolePos(RoleSkinPos);
		RoleDetailsGoController.Instance.ChangeRoleSkin(roleBaseConfig.Id, roleBaseConfig.InitialSkin, null, () =>
		{
			if (isShowTimeLine)
			{
				RoleDetailsGoController.Instance.PlayRoleTimeline();
			}
		});
	}

	public void SetRoleSkin(int id, FormationCamera cameraPos, FormationCamera RoleSkinPos, bool isShowTimeLine)
	{
		SetCurType(AssetShowType.RoleSkin);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + id);
			return;
		}
		if (itemsBase.Type != 105)
		{
			CSnapLogInstance.Error("道具类型不正确" + id);
			return;
		}
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
		if (roleSkin == null)
		{
			CSnapLogInstance.Error("tbRoleSkin配置不存在" + id);
			return;
		}
		RoleDetailsGoController.Instance.UpdateRolePos(RoleSkinPos);
		RoleDetailsGoController.Instance.ChangeRoleSkin(roleSkin.RoleId, roleSkin.Id, null, () =>
		{
			if (isShowTimeLine)
			{
				RoleDetailsGoController.Instance.PlayRoleTimeline();
			}
		});
	}

	public void SetWeaponSkin(int id, FormationCamera cameraPos, TableUtils.WeaponSkinsLocationType WeaponPos, TableUtils.WeaponSkinsLocationType WeaponOffsetPointPos)
	{
		SetCurType(AssetShowType.WeaponSkin);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + id);
			return;
		}
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase.Param1);
		if (weaponSkin == null)
		{
			CSnapLogInstance.Error("TbWeaponSkin 配置不存在" + id);
			return;
		}
		if (PbConfigManager.GetTables().TbWeaponBase.Get(weaponSkin.WeaponId) == null)
		{
			CSnapLogInstance.Error("tbWeaponBase 配置不存在" + id);
			return;
		}
		RoleDetailsGoController.Instance.UpdateWeaponPos((int)WeaponPos);
		RoleDetailsGoController.Instance.SetWeaponOffsetPointType((int)WeaponOffsetPointPos);
		RoleDetailsGoController.Instance.RefreshWeaponInfo(weaponSkin.WeaponId, weaponSkin.Id, isShowEffect: true, playKillEffect: true);
		if (itemsBase.Type == 110)
		{
			WeaponVariantData skinVariantData = ModelFacade4All.GetModel<ModelSkin>().GetSkinVariantData(itemsBase.Param1, itemsBase.Param2);
			RoleDetailsGoController.Instance.RefreshWeaponVariantInfo(skinVariantData);
		}
	}

	public void SetRoleTrailing(int id, FormationCamera cameraPos, FormationCamera RoleSkinPos)
	{
		SetCurType(AssetShowType.Trailing);
		int curRoleId = ModelFacade4All.GetModel<ModelTroop>().CurRoleId;
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(curRoleId);
		if (roleBaseConfig == null)
		{
			CSnapLogInstance.Error("tbRoleSkin配置不存在" + id);
			return;
		}
		RoleDetailsGoController.Instance.UpdateRolePos(RoleSkinPos);
		RoleDetailsGoController.Instance.ChangeRoleSkin(roleBaseConfig.Id, 0, null, () =>
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
			if (itemsBase == null)
			{
				CSnapLogInstance.Error("TbItemsBase配置不存在" + id);
			}
			else if (itemsBase.Type != 130)
			{
				CSnapLogInstance.Error("道具类型不正确" + id);
			}
			else
			{
				RoleDetailsGoController.Instance.OnRoleDetailTEChangeSignal(itemsBase.Param1);
			}
		}, loadRoleSubpackage: false);
	}

	public void SetHeadShow(int id)
	{
		SetCurType(AssetShowType.Head);
		if (_userHeadItemView == null)
		{
			CSnapLogInstance.Error("组件初始化失败" + AssetShowType.Head);
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + id);
			return;
		}
		switch (itemsBase.Type)
		{
		case 102:
		{
			UIUtils.SetActive(_userHeadItemView.gameObject, flag: true);
			ModelPlayer model2 = ModelFacade4All.GetModel<ModelPlayer>();
			_userHeadItemView.Refresh(itemsBase.Param1, model2.UserData.head.frameId);
			break;
		}
		case 103:
		{
			UIUtils.SetActive(_userHeadItemView.gameObject, flag: true);
			ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
			_userHeadItemView.Refresh(model.UserData.head.headId, itemsBase.Param1);
			break;
		}
		}
	}

	public void InitHeadShow()
	{
		if (_userHeadItemView == null)
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject("UserHeadItemView", transform);
			if (gameObject != null && _userHeadItemView == null)
			{
				_userHeadItemView = gameObject.GetComponent<UserHeadItemView>();
			}
		}
	}

	public void ClearHeadShow()
	{
		if (_userHeadItemView != null)
		{
			AssetFacadeAdapter.DestroyGameObject(_userHeadItemView.gameObject);
			_userHeadItemView = null;
		}
	}

	public void SetLoadingBroder(int id)
	{
		SetCurType(AssetShowType.LoadingBroder);
		if (_loadingBroderItemView == null)
		{
			CSnapLogInstance.Error("组件初始化失败" + AssetShowType.LoadingBroder);
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + id);
		}
		else if (itemsBase.Type == 127)
		{
			_loadingBroderItemView.SetData(itemsBase.Param1);
		}
	}

	public void InitLoadingBroder()
	{
		if (_loadingBroderItemView == null)
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject("AssetShow_loadingbroder", transform);
			if (gameObject != null && _loadingBroderItemView == null)
			{
				_loadingBroderItemView = gameObject.GetComponent<AssetShow_loadingbroder>();
			}
		}
	}

	public void ClearLoadingBroder()
	{
		if (_loadingBroderItemView != null)
		{
			AssetFacadeAdapter.DestroyGameObject(_loadingBroderItemView.gameObject);
			_loadingBroderItemView = null;
		}
	}

	public void SetChatBubble(int id)
	{
		SetCurType(AssetShowType.ChatBubble);
		if (_chatBubbleItemView == null)
		{
			CSnapLogInstance.Error("组件初始化失败" + AssetShowType.ChatBubble);
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + id);
		}
		else if (itemsBase.Type == 121)
		{
			_chatBubbleItemView.SetData(itemsBase.Param1);
		}
	}

	public void InitChatBubble()
	{
		if (_chatBubbleItemView == null)
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject("AssetShow_ChatBubble", transform);
			if (gameObject != null && _chatBubbleItemView == null)
			{
				_chatBubbleItemView = gameObject.GetComponent<AssetShow_ChatBubble>();
			}
		}
	}

	public void ClearChatBubble()
	{
		if (_chatBubbleItemView != null)
		{
			_chatBubbleItemView.ClearData();
			AssetFacadeAdapter.DestroyGameObject(_chatBubbleItemView.gameObject);
			_chatBubbleItemView = null;
		}
	}

	public void SetPersonalCard(int id)
	{
		SetCurType(AssetShowType.PersonalCard);
		if (_PersonalCardItemView == null)
		{
			CSnapLogInstance.Error("组件初始化失败" + AssetShowType.PersonalCard);
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + id);
		}
		else if (itemsBase.Type == 120)
		{
			_PersonalCardItemView.RefreshUser(null);
			_PersonalCardItemView.RefreshCardId(itemsBase.Param1);
		}
	}

	public void InitPersonalCard()
	{
		if (_PersonalCardItemView == null)
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject("AssetShow_PersonalCard", transform);
			if (gameObject != null)
			{
				_PersonalCardItemView = gameObject.GetComponent<AssetShow_PersonalCard>();
				_PersonalCardItemView.InitData();
			}
		}
	}

	public void ClearPersonalCard()
	{
		if (_PersonalCardItemView != null)
		{
			_PersonalCardItemView.ClearData();
			AssetFacadeAdapter.DestroyGameObject(_PersonalCardItemView.gameObject);
			_PersonalCardItemView = null;
		}
	}

	public void SetDataAll(AssetShowParam assetShowParam)
	{
		_assetShowParam = assetShowParam;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_assetShowParam.id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("TbItemsBase配置不存在" + _assetShowParam.id);
			return;
		}
		RoleDetailsGoController.Instance.SetCameraPos(_assetShowParam.tbCamera, 0f);
		switch (itemsBase.Type)
		{
		case 100:
			SetRole(_assetShowParam.id, _assetShowParam.tbCamera, _assetShowParam.tbAvatarData, _assetShowParam.isTimeLineShow);
			break;
		case 105:
			SetRoleSkin(_assetShowParam.id, _assetShowParam.tbCamera, _assetShowParam.tbAvatarData, _assetShowParam.isTimeLineShow);
			break;
		case 106:
			SetWeaponSkin(_assetShowParam.id, _assetShowParam.tbCamera, _assetShowParam.eLocation, _assetShowParam.eRotary);
			break;
		case 110:
			SetWeaponSkin(_assetShowParam.id, _assetShowParam.tbCamera, _assetShowParam.eLocation, _assetShowParam.eRotary);
			break;
		case 130:
			SetRoleTrailing(_assetShowParam.id, _assetShowParam.tbCamera, _assetShowParam.tbTrailingData);
			break;
		case 131:
			SetEmoji(_assetShowParam.id);
			break;
		case 127:
			SetLoadingBroder(_assetShowParam.id);
			break;
		case 121:
			SetChatBubble(_assetShowParam.id);
			break;
		case 120:
			SetPersonalCard(_assetShowParam.id);
			break;
		case 102:
		case 103:
			SetHeadShow(_assetShowParam.id);
			break;
		default:
			SetItemIcon(_assetShowParam.id);
			break;
		}
	}

	public void SetDataAll(int id, FormationCamera tbCamera, FormationCamera tbAvatarData, TableUtils.WeaponSkinsLocationType eLocation, TableUtils.WeaponSkinsLocationType eRotary, FormationCamera tbTrailingData)
	{
		SetDataAll(new AssetShowParam(id, tbCamera, tbAvatarData, eLocation, eRotary, tbTrailingData));
	}

	public void SetDataByShop(int id)
	{
		FormationCamera shopSkinCameraPosData = TbFormationCamera.Instance.GetShopSkinCameraPosData();
		FormationCamera shopRoleSkinPosData = TbFormationCamera.Instance.GetShopRoleSkinPosData();
		FormationCamera lotteryTrailingPosData = TbFormationCamera.Instance.GetLotteryTrailingPosData();
		SetDataAll(id, shopSkinCameraPosData, shopRoleSkinPosData, TableUtils.WeaponSkinsLocationType.LotteryLocation, TableUtils.WeaponSkinsLocationType.LotteryRotary, lotteryTrailingPosData);
	}
}
