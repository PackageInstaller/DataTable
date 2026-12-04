#define LOG_WARNING
using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using cfg.client;

namespace Model;

public class ModelLobby : ModelBase
{
	private Dictionary<E_LobbyScene_Type, LobbyScenePrefabComponent> _scenePrefabDict = new Dictionary<E_LobbyScene_Type, LobbyScenePrefabComponent>();

	private ModelRoom _modelRoom;

	private bool _receiveCommandSingle;

	private bool _canUpdateCommand;

	public bool CanUpdateCommand
	{
		get
		{
			if (_canUpdateCommand)
			{
				return _receiveCommandSingle;
			}
			return false;
		}
	}

	protected override void Ctor()
	{
		Signals.Get<ScreenBeginOpenSignal>().AddListener(ScreenBeginOpenHandler);
		Signals.Get<CommandUpdateSignal>().AddListener(OnCommandUpdate);
		NetManager.Instance.AddReconnectListener(OnReconnect);
		Signals.Get<SubpackageTagBeginDownloadSignal>().AddListener(OnBeginDownloadPackageSignal);
		Signals.Get<SubpackageTagCompletedSignal>().AddListener(OnEndDownloadPackageSignal);
	}

	protected override void Dtor()
	{
		Signals.Get<ScreenBeginOpenSignal>().RemoveListener(ScreenBeginOpenHandler);
		Signals.Get<CommandUpdateSignal>().RemoveListener(OnCommandUpdate);
		NetManager.Instance.RemoveReconnectListener(OnReconnect);
		Signals.Get<SubpackageTagBeginDownloadSignal>().RemoveListener(OnBeginDownloadPackageSignal);
		Signals.Get<SubpackageTagCompletedSignal>().RemoveListener(OnEndDownloadPackageSignal);
	}

	protected override void OnReset()
	{
		_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		_receiveCommandSingle = true;
		_canUpdateCommand = true;
	}

	private void ScreenBeginOpenHandler(string screenId)
	{
		SwitchScenePrefabVideoByScreenId(E_LobbyScene_Type.Lobby, screenId);
	}

	public void BindScenePrefab(E_LobbyScene_Type lobbySceneType, LobbyScenePrefabComponent component)
	{
		_scenePrefabDict.set_Item(lobbySceneType, component);
	}

	public LobbyScenePrefabComponent GetScenePrefab(E_LobbyScene_Type lobbySceneType)
	{
		if (!_scenePrefabDict.TryGetValue(lobbySceneType, out var value))
		{
			Log.Warning($"GetLobbyScenePrefab, type={lobbySceneType} failed!");
		}
		return value;
	}

	public void PlayScenePrefabAnim(E_LobbyScene_Type lobbySceneType, string animName)
	{
		LobbyScenePrefabComponent scenePrefab = GetScenePrefab(lobbySceneType);
		if (scenePrefab != null)
		{
			scenePrefab.PlayAnimation(animName);
		}
	}

	public void SetScenePrefabRendererVisible(E_LobbyScene_Type lobbySceneType, bool enable)
	{
		LobbyScenePrefabComponent scenePrefab = GetScenePrefab(lobbySceneType);
		if (scenePrefab != null)
		{
			scenePrefab.SetForceRenderingOff(!enable);
		}
	}

	public void SetAllScenePrefabRenderVisible(bool enable)
	{
		foreach (LobbyScenePrefabComponent value in _scenePrefabDict.Values)
		{
			if (value != null)
			{
				value.SetForceRenderingOff(!enable);
			}
		}
	}

	public void PlayScenePrefabVideo(E_LobbyScene_Type lobbySceneType)
	{
		LobbyScenePrefabComponent scenePrefab = GetScenePrefab(lobbySceneType);
		if (scenePrefab != null)
		{
			scenePrefab.PlayerVideo();
		}
	}

	public void PrepareScenePrefabVideo(E_LobbyScene_Type lobbySceneType, int id)
	{
		LobbyScenePrefabComponent scenePrefab = GetScenePrefab(lobbySceneType);
		if (scenePrefab != null)
		{
			scenePrefab.PrepareVideoById(id);
		}
	}

	public void SwitchScenePrefabVideoByScreenId(E_LobbyScene_Type lobbySceneType, string screenId)
	{
		LobbyScenePrefabComponent scenePrefab = GetScenePrefab(lobbySceneType);
		if (scenePrefab != null)
		{
			scenePrefab.SwitchVideoByScreenId(screenId);
		}
	}

	public void SwitchScenePrefabVideoById(E_LobbyScene_Type lobbySceneType, int id)
	{
		LobbyScenePrefabComponent scenePrefab = GetScenePrefab(lobbySceneType);
		if (scenePrefab != null)
		{
			scenePrefab.SwitchVideoById(id);
		}
	}

	public void SwitchScenePrefabVideoByVideoId(E_LobbyScene_Type lobbySceneType, int videoId)
	{
		LobbyScenePrefabComponent scenePrefab = GetScenePrefab(lobbySceneType);
		if (scenePrefab != null)
		{
			scenePrefab.SwitchVideoByVideoId(videoId);
		}
	}

	public bool IsScenePrefabVideoPlaying(E_LobbyScene_Type lobbySceneType)
	{
		bool result = false;
		LobbyScenePrefabComponent scenePrefab = GetScenePrefab(lobbySceneType);
		if (scenePrefab != null)
		{
			result = scenePrefab.IsVideoPlaying();
		}
		return result;
	}

	public void SetScenePrefabDecoTextShow(E_LobbyScene_Type lobbySceneType, bool showNewRole, bool showRoleSkin, bool showWeaponSkin)
	{
		LobbyScenePrefabComponent scenePrefab = GetScenePrefab(lobbySceneType);
		if (scenePrefab != null)
		{
			scenePrefab.textDecoComponent.SetRoleTextShow(showNewRole, showRoleSkin, showWeaponSkin);
		}
	}

	public LobbySceneTextDecoComponent GetScenePrefabDecoTextShow(E_LobbyScene_Type lobbySceneType)
	{
		LobbyScenePrefabComponent scenePrefab = GetScenePrefab(lobbySceneType);
		if (scenePrefab != null)
		{
			return scenePrefab.textDecoComponent;
		}
		return null;
	}

	public void SetScenePrefabFakeShadowShow(E_LobbyScene_Type lobbySceneType, bool showFakeShadow)
	{
		LobbyScenePrefabComponent scenePrefab = GetScenePrefab(lobbySceneType);
		if (scenePrefab != null && scenePrefab.shadowGameObject != null)
		{
			UIUtils.SetActive(scenePrefab.shadowGameObject, showFakeShadow);
		}
	}

	public Transform GetScenePrefabFakeShadowLight(E_LobbyScene_Type lobbySceneType)
	{
		LobbyScenePrefabComponent scenePrefab = GetScenePrefab(lobbySceneType);
		if (scenePrefab != null && scenePrefab.shadowGameObject != null)
		{
			return scenePrefab.shadowGameObject.transform.GetChild(0);
		}
		return null;
	}

	public void EnterLobbyMain()
	{
		ModelFacade4All.GetModel<ModelGME>()?.OnEnterLobby();
		ModelBanPick model = ModelFacade4Lobby.GetModel<ModelBanPick>();
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LobbyMainWindowController"))
		{
			if (model.IsInBattleBanPick)
			{
				model.EnterBanPickWindow();
			}
			else if (_modelRoom.IsInRoom())
			{
				if (_modelRoom.GetCurRoomData().matchType == E_Room_Match_Type.NewMatch)
				{
					SetReceiveCommandSingle(canReceive: false);
					MonoSingleton<UIViewManager>.Instance.ShowMessageBox(868uL, 711uL, 2, OnReturnToBattleRoom, null, null, null, 0uL);
				}
				else
				{
					MonoSingleton<UIViewManager>.Instance.OpenScreen("RoomListWindowController");
				}
			}
			else if (_modelRoom.IsInBattleTeam())
			{
				if (ModelFacade4All.GetModel<ModelBattleSettle>().CurBattleData.roomType == 99 && _modelRoom.IsSingleBattleTeam() && _modelRoom.GetBattleTeam().teamState < E_Battle_Team_State.MatchedBattleWaitingStart)
				{
					_modelRoom.CS_LeaveMatchTeam();
				}
			}
			else
			{
				ReturnToLobby();
			}
		}
		else if (model.IsInBattleBanPick)
		{
			model.EnterBanPickWindow();
		}
		else if (_modelRoom.IsInRoom())
		{
			if (_modelRoom.GetCurRoomData().matchType == E_Room_Match_Type.NewMatch)
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("LobbyMainWindowController");
				if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen("LobbyMainWindowController", out var ctl))
				{
					SetReceiveCommandSingle(canReceive: false);
					IUIScreenController iUIScreenController = ctl;
					iUIScreenController.InTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController.InTransitionFinished, new Action<IUIScreenController>(ReturnToBattleRoom));
				}
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("RoomListWindowController");
			}
		}
		else if (_modelRoom.IsInBattleTeam())
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LobbyMainWindowController");
			if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen("LobbyMainWindowController", out var ctl2))
			{
				IUIScreenController iUIScreenController2 = ctl2;
				iUIScreenController2.InTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController2.InTransitionFinished, new Action<IUIScreenController>(ReturnToBattleTeam));
			}
		}
		else
		{
			ReturnToLobby();
		}
	}

	public void SetReceiveCommandSingle(bool canReceive)
	{
		_receiveCommandSingle = canReceive;
		DispatchCommandUpdate();
	}

	private void ReturnToLobby()
	{
		MonoSingleton<UIViewManager>.Instance.ReturnToLobbyMain(clearChildPanel: false);
	}

	private void ReturnToBattleRoom(IUIScreenController screen)
	{
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(868uL, 711uL, 2, OnReturnToBattleRoom, null, null, null, 0uL);
		screen.InTransitionFinished = (Action<IUIScreenController>)Delegate.Remove(screen.InTransitionFinished, new Action<IUIScreenController>(ReturnToBattleRoom));
	}

	private void OnReturnToBattleRoom()
	{
		_modelRoom.CS_EnterBattleRoom(_modelRoom.GetCurRoomData().roomId);
	}

	private void ReturnToBattleTeam(IUIScreenController screen)
	{
		if (ModelFacade4All.GetModel<ModelBattleSettle>().CurBattleData.roomType == 99 && _modelRoom.IsSingleBattleTeam() && _modelRoom.GetBattleTeam().teamState < E_Battle_Team_State.MatchedBattleWaitingStart)
		{
			_modelRoom.CS_LeaveMatchTeam();
		}
		screen.InTransitionFinished = (Action<IUIScreenController>)Delegate.Remove(screen.InTransitionFinished, new Action<IUIScreenController>(ReturnToBattleTeam));
	}

	private void OnCommandUpdate(bool openUpdate)
	{
		_canUpdateCommand = openUpdate;
		DispatchCommandUpdate();
	}

	private void OnReLogin(bool isLogined)
	{
		_canUpdateCommand = isLogined;
		DispatchCommandUpdate();
	}

	private void OnReconnect()
	{
		_canUpdateCommand = true;
		DispatchCommandUpdate();
	}

	private void DispatchCommandUpdate()
	{
		Signals.Get<BeginCommandUpdateSignal>().Dispatch(CanUpdateCommand);
	}

	private void OnDownloadPackageSignal(bool isBegin, string tagName)
	{
		_ = PbConfigManager.GetTables().TbSubPackageTags.DataList.Find((SubPackageTags item) => item.Tag == tagName)?.Group;
	}

	private void OnBeginDownloadPackageSignal(string tagName)
	{
		OnDownloadPackageSignal(isBegin: true, tagName);
	}

	private void OnEndDownloadPackageSignal(string tagName)
	{
		OnDownloadPackageSignal(isBegin: false, tagName);
	}
}
