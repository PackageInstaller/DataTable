using System;
using CSnap.UIFramework;
using Model;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class NewRoleGetShowWindowController : AWindowController
{
	private MonoNewRoleGetShowWindowController monoData;

	private ModelItem _modelItem;

	private ModelRole _modelRole;

	private int _roleId;

	private bool _isGet;

	private bool _isInTrial;

	private bool _activelyClose;

	protected override void OnOpen()
	{
		_activelyClose = false;
		Signals.Get<RoleUITransparentChanged>().AddListener(SetCanvasGroup);
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
	}

	protected override void OnReset()
	{
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleDetails);
		if (Data != null)
		{
			if (_modelItem.TryPopCacheRoleQueue(out var id, out var isGet))
			{
				_roleId = id;
				_isGet = isGet;
				RefreshGetNewShow();
			}
		}
		else
		{
			RefreshGetNewShow();
		}
	}

	protected override void OnClose()
	{
		ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabDecoTextShow(E_LobbyScene_Type.Lobby, showNewRole: false, showRoleSkin: false, showWeaponSkin: false);
		InTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(InTransitionBegin, new Action<IUIScreenController>(ChangeScreenVideo));
		OutTransitionFinished = (Action<IUIScreenController>)Delegate.Remove(OutTransitionFinished, new Action<IUIScreenController>(ChangeScreenVideoBack));
		Signals.Get<RoleUITransparentChanged>().RemoveListener(SetCanvasGroup);
		if (!_activelyClose)
		{
			_modelItem.ClearAllCache();
		}
	}

	protected override void OnShow()
	{
		InTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(InTransitionBegin, new Action<IUIScreenController>(ChangeScreenVideo));
		OutTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(OutTransitionFinished, new Action<IUIScreenController>(ChangeScreenVideoBack));
	}

	private void ChangeScreenVideo(IUIScreenController screen)
	{
		ChangeScreenVideo();
	}

	private void ChangeScreenVideoBack(IUIScreenController screen)
	{
		ModelFacade4All.GetModel<ModelSkin>().ChangeRoleSkinScreenVideo(0, "GetNewSkinWindowController");
	}

	protected void ChangeScreenVideo()
	{
		ModelFacade4All.GetModel<ModelSkin>().ChangeRoleSkinScreenVideo(_roleId, "GetNewSkinWindowController");
	}

	private void RefreshGetNewShow()
	{
		if (Anim != null)
		{
			if (Anim.isPlaying)
			{
				Anim.Stop();
			}
			Anim.Play("Ani_SkinMainPanelController_In");
		}
		Tables tables = PbConfigManager.GetTables();
		FormationCamera newRoleSkinCameraData = TbFormationCamera.Instance.GetNewRoleSkinCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(newRoleSkinCameraData, 0f);
		FormationCamera newSkinModelData = TbFormationCamera.Instance.GetNewSkinModelData();
		RoleDetailsGoController.Instance.UpdateRolePos(newSkinModelData);
		RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(_roleId);
		RoleDetailsGoController.Instance.ChangeRoleSkin(_roleId, roleBaseConfig.InitialSkin, newSkinModelData, () =>
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabDecoTextShow(E_LobbyScene_Type.Lobby, showNewRole: true, showRoleSkin: false, showWeaponSkin: false);
			RoleDetailsGoController.Instance.PlayRoleTimeline();
		});
		monoData.txtCharacterrName.SetText((ulong)roleBaseConfig.Name.Value);
		bool flag = _modelRole.TryGetRole(_roleId, out var role);
		_isInTrial = flag && role.IsInTrial();
		UIUtils.SetActive(monoData.goTrialInfo, _isInTrial);
		if (_isInTrial)
		{
			monoData.txtTrialTime.SetText(role.GetAddTimeString());
		}
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(roleBaseConfig.InitialSkin);
		if (roleSkin == null || _isInTrial)
		{
			return;
		}
		int obtainId = roleSkin.ObtainId;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(obtainId);
		if (itemsBase == null)
		{
			return;
		}
		bool bIsFirst = !_isInTrial && _isGet;
		monoData.listRewardList.Clear();
		if (_isGet && itemsBase.Associateditem != null && itemsBase.Associateditem.Count >= 2)
		{
			GetPropRewardItem component = monoData.listRewardList.AddListItem().GetComponent<GetPropRewardItem>();
			if (component != null)
			{
				component.RefreshItemInfo((uint)itemsBase.Associateditem.get_Item(0), itemsBase.Associateditem.get_Item(1), bIsFirst);
			}
		}
		if (!_isGet && itemsBase.Transform != null && itemsBase.Transform.Count >= 2)
		{
			GetPropRewardItem component2 = monoData.listRewardList.AddListItem().GetComponent<GetPropRewardItem>();
			if (component2 != null)
			{
				component2.RefreshItemInfo((uint)itemsBase.Transform.get_Item(0), itemsBase.Transform.get_Item(1), bIsFirst);
			}
		}
	}

	private void OnBtnSureClick()
	{
		if (_modelItem.TryPopCacheRoleQueue(out var id, out var isGet))
		{
			_roleId = id;
			_isGet = isGet;
			RefreshGetNewShow();
		}
		else
		{
			_modelItem.ClearShowCacheRoleQueue();
			_activelyClose = true;
			ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabDecoTextShow(E_LobbyScene_Type.Lobby, showNewRole: false, showRoleSkin: false, showWeaponSkin: false);
			CloseUI();
			_modelItem.ResetQueuePopShowDiry();
		}
	}

	private void OnBtnShareClick()
	{
		ShareManager.OpenSharePanel(ShareDataAnalyticsType.Character, _roleId.ToString());
	}

	private void OnBtnSkipAllClick()
	{
		_modelItem.JumpAllImportantItemShow();
		_activelyClose = true;
		ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabDecoTextShow(E_LobbyScene_Type.Lobby, showNewRole: false, showRoleSkin: false, showWeaponSkin: false);
		CloseUI();
		_modelItem.ResetQueuePopShowDiry();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoNewRoleGetShowWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnSure.onClick.AddListener(OnBtnSureClick);
		monoData.btnShare.onClick.AddListener(OnBtnShareClick);
		monoData.btnSkipAll.onClick.AddListener(OnBtnSkipAllClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnSure.onClick.RemoveListener(OnBtnSureClick);
		monoData.btnShare.onClick.RemoveListener(OnBtnShareClick);
		monoData.btnSkipAll.onClick.RemoveListener(OnBtnSkipAllClick);
	}
}
