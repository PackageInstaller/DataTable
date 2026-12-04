using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class LobbyGameModePanelController : APanelController
{
	private MonoLobbyGameModePanelController monoData;

	private bool _isFirstIn;

	[SerializeField]
	private UIPopMaskBlocker _popMaskBlocker;

	private ModelRoom _modelRoom;

	private ModelTower _modelTower;

	private ModelPlayer _modelPlayer;

	private ModelConfig _modelConfig;

	private ModelBattleSeason _modelBS;

	private List<GameModeLobby> _listGameMode;

	private List<int> _listMapPool;

	private int _gameModeIndex;

	private int _selectGameMode;

	private int _mapIndex;

	protected ModelTower modelTower
	{
		get
		{
			if (_modelTower == null)
			{
				_modelTower = ModelFacade4Lobby.GetModel<ModelTower>();
			}
			return _modelTower;
		}
	}

	protected override void OnOpen()
	{
		_isFirstIn = true;
		_listGameMode = CollectionPool<List<GameModeLobby>, GameModeLobby>.Get();
		_listMapPool = CollectionPool<List<int>, int>.Get();
		_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_modelConfig = ModelFacade4All.GetModel<ModelConfig>();
		_modelBS = ModelFacade4All.GetModel<ModelBattleSeason>();
		if (Data is UILobbyGameModeParamData uILobbyGameModeParamData)
		{
			_selectGameMode = uILobbyGameModeParamData.gameMode;
		}
		else
		{
			_selectGameMode = _modelConfig.selectGameMode;
		}
		Signals.Get<ModifyMatchTeamSignal>().AddListener(OnModifyMatchTeam);
		Signals.Get<CustomShowScreenSignal>().AddListener(OnCustomShowScreenSignal);
		Signals.Get<MatchEnterTeamSignal>().AddListener(OnMatchEnterTeamSignal);
		UIUtils.SetActive(monoData.btnTraining.gameObject, flag: false);
	}

	protected override void OnClose()
	{
		if (_listGameMode != null)
		{
			CollectionPool<List<GameModeLobby>, GameModeLobby>.Release(_listGameMode);
			_listGameMode = null;
		}
		if (_listMapPool != null)
		{
			CollectionPool<List<int>, int>.Release(_listMapPool);
			_listMapPool = null;
		}
		Signals.Get<ModifyMatchTeamSignal>().RemoveListener(OnModifyMatchTeam);
		Signals.Get<CustomShowScreenSignal>().RemoveListener(OnCustomShowScreenSignal);
		Signals.Get<MatchEnterTeamSignal>().RemoveListener(OnMatchEnterTeamSignal);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
		Refresh();
	}

	private void Refresh()
	{
		if (_listGameMode.Count == 0)
		{
			Tables tables = PbConfigManager.GetTables();
			bool flag = true;
			foreach (GameModeLobby data in tables.TbGameModeLobby.DataList)
			{
				if (!data.IsOpen || (!data.ModeLabel.Contains(2) && !data.ModeLabel.Contains(3) && !data.ModeLabel.Contains(5)) || (flag && data.ModeLabel.Contains(1)) || data.ModeLabel.Contains(5))
				{
					continue;
				}
				if (data.TimeLimit != null && data.TimeLimit.Count > 1)
				{
					long serverTimeStampMs = Util.GetServerTimeStampMs();
					if (serverTimeStampMs < Util.TBConvertToUnixTimestampMs(data.TimeLimit.get_Item(0), isLocalTime: true) || serverTimeStampMs >= Util.TBConvertToUnixTimestampMs(data.TimeLimit.get_Item(1), isLocalTime: true))
					{
						continue;
					}
				}
				if (!data.IsTest)
				{
					_listGameMode.Add(data);
				}
			}
			_listGameMode.Sort((GameModeLobby l, GameModeLobby r) => l.ListOrder - r.ListOrder);
			_gameModeIndex = _listGameMode.FindIndex((GameModeLobby tbGML) => tbGML.Id == _selectGameMode);
		}
		monoData.scrollMode.Clear();
		monoData.scrollMode.SetItemSizeFunc(CalcGameModeSize);
		monoData.scrollMode.SetSelectChangeCallback(OnGameModeSelectChange);
		monoData.scrollMode.UpdateScrollView(_listGameMode, _gameModeIndex);
	}

	private Vector2 CalcGameModeSize(int index)
	{
		if (index < 0 || index >= _listGameMode.Count)
		{
			return Vector2.zero;
		}
		if (_listGameMode.get_Item(index).ModeLabel.Contains(3))
		{
			return new Vector2(463f, 168f);
		}
		return new Vector2(463f, 108.5f);
	}

	private void OnGameModeSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex < 0 || newIndex >= _listGameMode.Count)
		{
			return;
		}
		PbConfigManager.GetTables();
		GameModeLobby gameModeLobby = _listGameMode.get_Item(newIndex);
		if (!gameModeLobby.IsOpen)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7505uL);
			return;
		}
		if (_modelRoom.IsInBattleTeam() && gameModeLobby.ModeLabel.Contains(5))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7506uL);
			return;
		}
		int selectGameMode = _modelConfig.selectGameMode;
		bool flag = gameModeLobby.ModeLabel.Contains(3);
		bool flag2 = MonoSingleton<FunctionController>.Instance.CheckFunctionOpen(FunctionConst.FunctionType.Season);
		bool flag3 = gameModeLobby.CombatType == 1;
		bool flag4 = MonoSingleton<FunctionController>.Instance.CheckFunctionOpen(FunctionConst.FunctionType.PVE);
		if (_modelRoom.IsInBattleTeam())
		{
			CGameBattleTeamData battleTeam = _modelRoom.GetBattleTeam();
			int num = 0;
			int i = 0;
			for (int num2 = battleTeam.allUsers.Length; i < num2; i++)
			{
				if (battleTeam.allUsers[i].user_base.userId != 0L)
				{
					num++;
				}
			}
			_gameModeIndex = newIndex;
			selectGameMode = gameModeLobby.Id;
			if (flag)
			{
				monoData.btnConfirm.gameObject.SetActive((selectGameMode != _modelConfig.selectGameMode && _modelBS.IsLadderOpen()) & flag2);
				monoData.btnCurrent.gameObject.SetActive((selectGameMode == _modelConfig.selectGameMode && _modelBS.IsLadderOpen()) & flag2);
				monoData.btnDisable.gameObject.SetActive(!flag2);
				monoData.goSettling.gameObject.SetActive(!_modelBS.IsLadderOpen() & flag2);
			}
			else if (flag3)
			{
				monoData.btnConfirm.gameObject.SetActive((selectGameMode != _modelConfig.selectGameMode) & flag4);
				monoData.btnCurrent.gameObject.SetActive((selectGameMode == _modelConfig.selectGameMode) & flag4);
				monoData.btnDisable.gameObject.SetActive(!flag4);
				monoData.goSettling.gameObject.SetActive(value: false);
			}
			else if (num > gameModeLobby.Team.get_Item(0) || !_modelRoom.IsPVEAssetPrepared(showTips: false))
			{
				monoData.btnConfirm.gameObject.SetActive(value: false);
				monoData.btnCurrent.gameObject.SetActive(value: true);
				monoData.btnDisable.gameObject.SetActive(value: false);
				monoData.goSettling.gameObject.SetActive(value: false);
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7506uL);
			}
			else
			{
				monoData.btnConfirm.gameObject.SetActive(selectGameMode != _modelConfig.selectGameMode);
				monoData.btnCurrent.gameObject.SetActive(selectGameMode == _modelConfig.selectGameMode);
				monoData.btnDisable.gameObject.SetActive(value: false);
				monoData.goSettling.gameObject.SetActive(value: false);
			}
			_selectGameMode = selectGameMode;
		}
		else
		{
			_gameModeIndex = newIndex;
			selectGameMode = gameModeLobby.Id;
			if (flag)
			{
				monoData.btnConfirm.gameObject.SetActive((selectGameMode != _modelConfig.selectGameMode && _modelBS.IsLadderOpen()) & flag2);
				monoData.btnCurrent.gameObject.SetActive((selectGameMode == _modelConfig.selectGameMode && _modelBS.IsLadderOpen()) & flag2);
				monoData.btnDisable.gameObject.SetActive(!flag2);
				monoData.goSettling.gameObject.SetActive(!_modelBS.IsLadderOpen() & flag2);
			}
			else if (flag3)
			{
				monoData.btnConfirm.gameObject.SetActive((selectGameMode != _modelConfig.selectGameMode) & flag4);
				monoData.btnCurrent.gameObject.SetActive((selectGameMode == _modelConfig.selectGameMode) & flag4);
				monoData.btnDisable.gameObject.SetActive(!flag4);
				monoData.goSettling.gameObject.SetActive(value: false);
			}
			else
			{
				monoData.btnConfirm.gameObject.SetActive(selectGameMode != _modelConfig.selectGameMode);
				monoData.btnCurrent.gameObject.SetActive(selectGameMode == _modelConfig.selectGameMode);
				monoData.btnDisable.gameObject.SetActive(value: false);
				monoData.goSettling.gameObject.SetActive(value: false);
			}
			_selectGameMode = selectGameMode;
		}
		monoData.btnLevelInfo.gameObject.SetActive(gameModeLobby.Modedescribe != 0);
		monoData.txtTitle.SetTBText(gameModeLobby.GameModeName);
		monoData.txtFeature.SetTBText(gameModeLobby.Label);
		monoData.txtDesc.SetTBText(gameModeLobby.ModeComment);
		monoData.txtDesc.rectTransform.anchoredPosition = new Vector2(0f, 0f);
		if (flag)
		{
			monoData.goLobbyRankScoreItem.SetActive(value: true);
		}
		else
		{
			monoData.goLobbyRankScoreItem.SetActive(value: false);
		}
		_listMapPool.Clear();
		if (gameModeLobby.MapPool != null)
		{
			_listMapPool.AddRange(gameModeLobby.MapPool.Keys);
		}
		_mapIndex = 0;
		RefreshMapInfo();
		if (Anim != null && !_isFirstIn)
		{
			Anim.Stop();
			Anim.Play("Ani_LobbyGameModePanelController_Switch", PlayMode.StopAll);
		}
		_isFirstIn = false;
	}

	private void RefreshMapInfo()
	{
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(_selectGameMode);
		if (gameModeLobby != null)
		{
			UIUtils.SetImageAsync(gameModeLobby.Icon, monoData.rawimgMap);
			if (gameModeLobby.TimeLimit != null && gameModeLobby.TimeLimit.Count > 1)
			{
				string[] array = gameModeLobby.TimeLimit.get_Item(0).Split(' ');
				string[] array2 = gameModeLobby.TimeLimit.get_Item(1).Split(' ');
				monoData.txtTime.gameObject.SetActive(value: true);
				monoData.txtTime.SetText(array[0] + "-" + array2[0]);
			}
			else
			{
				monoData.txtTime.gameObject.SetActive(value: false);
			}
		}
	}

	private void OnModifyMatchTeam()
	{
	}

	private void OnBtnConfirmClick()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("LobbyGameModePanelController");
		if (_modelRoom.IsInBattleTeam())
		{
			GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(_selectGameMode);
			if (!gameModeLobby.ModeLabel.Contains(5))
			{
				int combatType = gameModeLobby.CombatType;
				int modeParam = 0;
				if (combatType == 1)
				{
					modeParam = modelTower.GetDefaultInfinityModeLevel();
				}
				if (gameModeLobby.IfNoMatch)
				{
					_modelRoom.CS_ModifyMatchTeam(gameModeLobby.Id, modeParam, modelTower.GetAutoMatch());
				}
				else
				{
					_modelRoom.CS_ModifyMatchTeam(gameModeLobby.Id, modeParam);
				}
			}
		}
		else
		{
			_modelConfig.selectGameMode = _selectGameMode;
			_modelConfig.DownloadGameModePackage(_selectGameMode);
			Signals.Get<LobbyGameModeChangeSignal>().Dispatch(_selectGameMode, arg2: true);
		}
	}

	private void OnSkipMatchToggled(bool isOn)
	{
	}

	private void OnButtonDifficultClick()
	{
	}

	private void OnBtnBackClick()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("LobbyGameModePanelController");
	}

	private void OnButtonArrowLeftClick()
	{
		if (--_mapIndex < 0)
		{
			_mapIndex = _listMapPool.Count - 1;
		}
		RefreshMapInfo();
		monoData.animationCenter.Stop();
		monoData.animationCenter.Play(PlayMode.StopAll);
	}

	private void OnButtonArrowRightClick()
	{
		if (++_mapIndex >= _listMapPool.Count)
		{
			_mapIndex = 0;
		}
		RefreshMapInfo();
		monoData.animationCenter.Stop();
		monoData.animationCenter.Play(PlayMode.StopAll);
	}

	private void OnButtonTrainingClick()
	{
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(110162uL, 711uL, 0, TrainingConfirmCallBack, null, null, null, 0uL);
	}

	private void TrainingConfirmCallBack()
	{
		foreach (GameModeLobby data in PbConfigManager.GetTables().TbGameModeLobby.DataList)
		{
			if (data.ModeLabel.Contains(5))
			{
				_modelRoom.Req_EnterOfflineMode(data.Id);
				break;
			}
		}
	}

	private void OnButtonRoomClick()
	{
		if (ModelFacade4All.GetModel<ModelTroop>().GetCurTroop().aryTroopInfo[0].id == 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9048uL);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("RoomListWindowController");
		}
	}

	private void OnButtonLevelInfoClick()
	{
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(_selectGameMode);
		if (gameModeLobby != null && gameModeLobby.Modedescribe != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowFunctionDescribe(gameModeLobby.Modedescribe);
		}
	}

	private void OnButtonIllustratedClick()
	{
		if (MonoSingleton<FunctionController>.Instance.CheckFunctionOpen(1500, showTips: true))
		{
			NavigateController.Instance.DoNavigateByCustom(ENavigate.BDComp, -1, 0);
		}
	}

	private void OnButtonDetailClick()
	{
		bool flag = false;
		foreach (GameModeRules data in PbConfigManager.GetTables().TbGameModeRules.DataList)
		{
			if (data.ModeId == _selectGameMode)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LobbyMapModePanelController");
			Signals.Get<LobbyMapModePanelRefreshSignal>().Dispatch(_selectGameMode);
		}
	}

	private void OnCustomShowScreenSignal(string screenId, bool bValue)
	{
		if (screenId == "LobbyMainWindowController")
		{
			CloseUI();
		}
	}

	private void OnMatchEnterTeamSignal()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLobbyGameModePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.toggleSkipMatch.onValueChanged.AddListener(OnSkipMatchToggled);
		monoData.btnDifficult.onClick.AddListener(OnButtonDifficultClick);
		monoData.btnBack.onClick.AddListener(OnBtnBackClick);
		monoData.btnTraining.onClick.AddListener(OnButtonTrainingClick);
		monoData.btnRoom.onClick.AddListener(OnButtonRoomClick);
		monoData.btnArrowLeft.onClick.AddListener(OnButtonArrowLeftClick);
		monoData.btnArrowRigth.onClick.AddListener(OnButtonArrowRightClick);
		monoData.btnLevelInfo.onClick.AddListener(OnButtonLevelInfoClick);
		monoData.btnIllustrated.onClick.AddListener(OnButtonIllustratedClick);
		monoData.btnDetail.onClick.AddListener(OnButtonDetailClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
		monoData.toggleSkipMatch.onValueChanged.RemoveListener(OnSkipMatchToggled);
		monoData.btnDifficult.onClick.RemoveListener(OnButtonDifficultClick);
		monoData.btnBack.onClick.RemoveListener(OnBtnBackClick);
		monoData.btnTraining.onClick.RemoveListener(OnButtonTrainingClick);
		monoData.btnRoom.onClick.RemoveListener(OnButtonRoomClick);
		monoData.btnArrowLeft.onClick.RemoveListener(OnButtonArrowLeftClick);
		monoData.btnArrowRigth.onClick.RemoveListener(OnButtonArrowRightClick);
		monoData.btnLevelInfo.onClick.RemoveListener(OnButtonLevelInfoClick);
		monoData.btnIllustrated.onClick.RemoveListener(OnButtonIllustratedClick);
		monoData.btnDetail.onClick.RemoveListener(OnButtonDetailClick);
	}
}
