#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BattleResultMainWindowController : AWindowController
{
	private enum eLanguageId
	{
		NextSec = 12107
	}

	private const string Ani_Scene_Victory = "Ani_Settlement_Victory";

	private const string Ani_Scene_Defeat = "Ani_Settlement_Defeat";

	private const string Ani_Scene_Draw = "Ani_Settlement_Draw";

	private const string Ani_Scene_Normal = "Ani_Settlement_Complete";

	private int DelaySwitchPageTime = 5;

	private MonoBattleResultMainWindowController monoData;

	private ModelBattleSettle _modelBattleSettle;

	private BattleSettleData m_settleData;

	private bool _showDescPanel;

	private bool _isPveMode;

	private bool _isThreePlayer;

	private uint m_timerToken;

	private int _remainSec;

	protected override void OnOpen()
	{
		GameConst gameConst = PbConfigManager.GetTables()?.TbGameConst.Get(60011);
		if (gameConst != null && gameConst.IntData > 0)
		{
			DelaySwitchPageTime = gameConst.IntData;
		}
		UIUtils.DoCamera(TbFormationCamera.Instance.GetBattleSettleMainCameraStartData(), isTween: false, 0f, correct: true);
		UIUtils.DoCamera(TbFormationCamera.Instance.GetBattleSettleMainCameraEndData(), isTween: true, 2f, correct: true);
		InitView();
		if (_modelBattleSettle.Source == eBattleSettleSource.GameOver)
		{
			_showDescPanel = false;
			ShowOrHideDescPanel();
			ModelFacade4All.GetModel<ModelSideTip>().PushSideTips(SideTipType.Task);
			if (m_timerToken != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(m_timerToken);
			}
			m_timerToken = MonoSingleton<TimerManager>.Instance.AddTimer(coTimer());
		}
		else
		{
			_showDescPanel = true;
			ShowOrHideDescPanel();
		}
		UIUtils.SetActive(monoData.btnShare.gameObject, _modelBattleSettle.Source == eBattleSettleSource.History || _modelBattleSettle.Source == eBattleSettleSource.GameOver);
		if (_modelBattleSettle.Source == eBattleSettleSource.History)
		{
			monoData.txtContinue.SetText(579uL);
		}
		else
		{
			monoData.txtContinue.SetText(12108uL);
		}
	}

	protected override void OnClose()
	{
		_modelBattleSettle.Source = eBattleSettleSource.None;
		if (m_timerToken != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_timerToken);
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		EGameMode curGameMode = _modelBattleSettle.CurGameMode;
		empty = (((uint)(curGameMode - 4001) > 1u && curGameMode != EGameMode.GM_ARAM_Rank) ? "BattleResultThreePlayerInfoPanelController" : "BattleResultFivePlayerInfoPanelController");
		empty2 = ((!GameModeUtils.IsPVEMode(_modelBattleSettle.CurGameMode)) ? "BattleResultPVPDataPanelController" : "BattleResultPVEDataPanelController");
		MonoSingleton<UIViewManager>.Instance.CloseScreen(empty);
		MonoSingleton<UIViewManager>.Instance.CloseScreen(empty2);
	}

	private void InitView()
	{
		_modelBattleSettle = ModelFacade4All.GetModel<ModelBattleSettle>();
		m_settleData = _modelBattleSettle.CurBattleData;
		_isPveMode = _modelBattleSettle.CurBattleData.comBatType == E_Battle_Room_Type.PvE;
		if (_modelBattleSettle.CurBattleData.showPlayerNum == 3)
		{
			_isThreePlayer = true;
		}
		else
		{
			_isThreePlayer = false;
		}
		UIUtils.SetActive(monoData.txtBattleRes.gameObject, _isPveMode);
		UIUtils.SetActive(monoData.grpPvpRes.gameObject, !_isPveMode);
		string text = string.Empty;
		if (_isPveMode)
		{
			UIUtils.SetImage(300028, monoData.rawImgBg);
			if (m_settleData.battleResult == eBattleResult.Victory)
			{
				monoData.txtBattleRes.SetText(635uL);
				text = "Ani_Settlement_Victory";
			}
			else
			{
				monoData.txtBattleRes.SetText(636uL);
				text = "Ani_Settlement_Complete";
			}
		}
		else
		{
			UIUtils.SetImage(300027, monoData.rawImgBg);
			switch (m_settleData.battleResult)
			{
			case eBattleResult.Victory:
				monoData.txtBattleResPvp.SetText(146uL);
				text = "Ani_Settlement_Victory";
				break;
			case eBattleResult.Defeat:
				monoData.txtBattleResPvp.SetText(147uL);
				text = "Ani_Settlement_Defeat";
				break;
			case eBattleResult.Draw:
				monoData.txtBattleResPvp.SetText(148uL);
				text = "Ani_Settlement_Draw";
				break;
			}
			int num = 0;
			if (m_settleData.userDatas != null)
			{
				for (int i = 0; i < m_settleData.userDatas.Count; i++)
				{
					BattleUserData battleUserData = m_settleData.userDatas.get_Item(i);
					num += battleUserData.killNum;
				}
			}
			monoData.txtBattleResOwner.SetText(IntToStringCache.ToStringCached(num));
			int num2 = 0;
			if (m_settleData.userDatas_enemy != null)
			{
				for (int j = 0; j < m_settleData.userDatas_enemy.Count; j++)
				{
					BattleUserData battleUserData2 = m_settleData.userDatas_enemy.get_Item(j);
					num2 += battleUserData2.killNum;
				}
			}
			monoData.txtBattleResEnemy.SetText(IntToStringCache.ToStringCached(num2));
		}
		if (text != null)
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().PlayScenePrefabAnim(E_LobbyScene_Type.BattleRes, text);
		}
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get((int)_modelBattleSettle.CurGameMode);
		if (modeSceneConfig == null)
		{
			Log.Error("No mode in config! id:{0}.", m_settleData.mapId);
			return;
		}
		ulong text2 = 0uL;
		if (modeSceneConfig.GameModeName.HasValue)
		{
			text2 = (ulong)modeSceneConfig.GameModeName.Value;
		}
		monoData.txtMode.SetText(text2);
		SceneGameModeConfig sceneGameModeConfig = PbConfigManager.GetTables().TbGameModesConfig.Get(m_settleData.mapId);
		if (sceneGameModeConfig == null)
		{
			Log.Error("No map in config! id:{0}.", m_settleData.mapId);
			return;
		}
		if (sceneGameModeConfig.SceneName.HasValue)
		{
			monoData.txtMapName.SetText((ulong)sceneGameModeConfig.SceneName.Value);
		}
		else
		{
			monoData.txtMapName.SetText($"<color=red>{sceneGameModeConfig.IdMS}");
		}
		int lessTime = (int)(m_settleData.gameTotalTime / 1000);
		monoData.txtMapTime.SetText(Util.TimeFormatParse(lessTime, ":", Util.TimeFormatEnum.MS));
	}

	private void ShowOrHideDescPanel()
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		empty = ((!_isThreePlayer) ? "BattleResultFivePlayerInfoPanelController" : "BattleResultThreePlayerInfoPanelController");
		empty2 = ((!_isPveMode) ? "BattleResultPVPDataPanelController" : "BattleResultPVEDataPanelController");
		if (_showDescPanel)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen(empty2, "BattleResultMainWindowController");
			MonoSingleton<UIViewManager>.Instance.CloseScreen(empty);
			ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.BattleRes, enable: false);
			ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.Lobby, enable: true);
			UIUtils.DoCamera(TbFormationCamera.Instance.GetLobbyCameraData(), isTween: false, 0f);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen(empty2);
			MonoSingleton<UIViewManager>.Instance.OpenScreen(empty, "BattleResultMainWindowController");
			ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.BattleRes, enable: true);
		}
		UIUtils.SetActive(monoData.grpTop.gameObject, !_showDescPanel);
		UIUtils.SetActive(monoData.btnNext.gameObject, !_showDescPanel);
		UIUtils.SetActive(monoData.btnContinue.gameObject, _showDescPanel);
		UIUtils.SetActive(monoData.rawImgBg.gameObject, _showDescPanel);
	}

	private IEnumerator coTimer()
	{
		float remainTimer = DelaySwitchPageTime;
		while (remainTimer > 0f)
		{
			RefereshTimer(remainTimer);
			remainTimer -= Time.deltaTime;
			yield return null;
		}
		_showDescPanel = true;
		ShowOrHideDescPanel();
	}

	private void RefereshTimer(float remainTime)
	{
		int num = Mathf.CeilToInt(remainTime);
		if (num != _remainSec)
		{
			_remainSec = num;
			monoData.txtNext.SetText(12107uL, IntToStringCache.ToStringCached(_remainSec));
		}
	}

	private void OnBtnShareClick()
	{
		ShareManager.OpenSharePanel(ShareDataAnalyticsType.BattleResult, _modelBattleSettle.CurBattleData.battleId.ToString());
	}

	private void OnBtnNextClick()
	{
		_showDescPanel = true;
		ShowOrHideDescPanel();
	}

	private void OnBtnContinueClick()
	{
		if (_modelBattleSettle.Source == eBattleSettleSource.History)
		{
			CloseRequest(this);
			return;
		}
		MonoSingleton<UIViewManager>.Instance.ClearWindowStack();
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (model != null && model.IsSingleBattleTeam())
		{
			model.CS_LeaveMatchTeam();
		}
		ModelFacade4All.GetModel<ModelBattle>().OnExitBattleSettle();
		ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
		Signals.Get<RefreshLobbyStateSignal>().Dispatch();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultMainWindowController>();
			UIUtils.SetActive(monoData.btnShare.gameObject, flag: false);
		}
	}

	protected override void AddListeners()
	{
		monoData.btnShare.onClick.AddListener(OnBtnShareClick);
		monoData.btnNext.onClick.AddListener(OnBtnNextClick);
		monoData.btnContinue.onClick.AddListener(OnBtnContinueClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnShare.onClick.RemoveListener(OnBtnShareClick);
		monoData.btnNext.onClick.RemoveListener(OnBtnNextClick);
		monoData.btnContinue.onClick.RemoveListener(OnBtnContinueClick);
	}
}
