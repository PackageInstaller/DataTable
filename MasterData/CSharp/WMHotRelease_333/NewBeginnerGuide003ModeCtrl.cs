using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBeginnerGuide003ModeCtrl : BaseBattleModeCtrl, IGetNPCTargetPoint
{
	private GridVector _leaderPos = new GridVector(4, 4);

	private GridVector _reachPos = new GridVector(12, 4);

	private List<GridVector> _targetPos = new List<GridVector>();

	private long _startTime;

	private bool _hasGuide;

	public const string COOKIE_KEY = "guide_NewBeginnerGuide003";

	private GuideScriptManager _guideManager;

	public NewBeginnerGuide003ModeCtrl()
	{
		Init();
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.AddEventListener(10, OnBattleBegin, this);
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		_hasGuide = Cookie.GetPrivate("guide_NewBeginnerGuide003") == "1";
		if (!_hasGuide)
		{
			BattleEventSystem.Inst.AddEventListener(66, OnBattleEnd, this);
		}
	}

	protected override void InitBattleState()
	{
		StateList.Add(BattleStateType.StoryState);
		StateList.Add(BattleStateType.InitUnitEnterState);
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		BattleEventSystem.Inst.RemoveEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(21, OnRoundEnd, this);
	}

	private void OnBattleBegin(int id, IParam param)
	{
		GameCamera.inst.GuideForbidDrag();
		BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
		RectTransform component = BattleUI.inst.gameObject.FindChild("FieldUIAnchor/TopLeft/Condition").GetComponent<RectTransform>();
		_guideManager.AddClickMask(component, OnShowWinTip, Vector2.zero, Vector2.zero, useFullScreen: true);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1317"), new Vector2(1000f, 60f), new Vector2(0f, -25f), 2, _guideManager.ClickBtnResponseArea);
	}

	private void OnShowWinTip()
	{
		NeteaseLog.SendTutorialMessage("1_18_1", "0-3点击胜利条件标签", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		Cookie.SetPublic("ClickCondition", "false");
		BattleUI.inst.OnClickCondition();
		_guideManager.StartCoroutine(WaitPanelMove());
	}

	private IEnumerator WaitPanelMove()
	{
		Transform panel = BattleUI.inst.gameObject.FindChild("FieldUIAnchor/ConditionInfoPanelBase/ConditionInfoPanel").GetComponent<Transform>();
		while (panel.localPosition.x != 0f)
		{
			yield return new WaitForSeconds(0.1f);
		}
		ShowWinMask();
	}

	private void ShowWinMask()
	{
		RectTransform component = BattleUI.inst.gameObject.FindChild("FieldUIAnchor/ConditionInfoPanelBase/ConditionInfoPanel/Group/win").GetComponent<RectTransform>();
		_guideManager.AddClickMask(component, ShowRoundMask, new Vector2(-13.5f, -95.5f), new Vector2(22f, 11.5f), useFullScreen: true);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1353"), new Vector2(320f, 140f), new Vector2(-27f, 0f), 3, _guideManager.ClickBtnResponseArea);
	}

	private void ShowRoundMask()
	{
		NeteaseLog.SendTutorialMessage("1_18_2", "0-3点击胜利条件文字描述", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		RectTransform component = BattleUI.inst.gameObject.FindChild("FieldUIAnchor/TopRight/Panel/Round").GetComponent<RectTransform>();
		_guideManager.AddClickMask(component, ShowNextMask, new Vector2(0f, 0f), new Vector2(10f, 0f), useFullScreen: true);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1313"), new Vector2(500f, 60f), new Vector2(0f, -22f), 2, _guideManager.ClickBtnResponseArea);
	}

	private void ShowNextMask()
	{
		NeteaseLog.SendTutorialMessage("1_18_3", "0-3点击当前回合数", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		RectTransform component = BattleUI.inst.gameObject.FindChild("FieldUIAnchor/TopRight/Panel/Enemy").GetComponent<RectTransform>();
		_guideManager.AddClickMask(component, ShowLeaderPos, new Vector2(0f, 0f), new Vector2(10f, 0f), useFullScreen: true);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1314"), new Vector2(500f, 60f), new Vector2(0f, -22f), 2, _guideManager.ClickBtnResponseArea);
	}

	private void ShowLeaderPos()
	{
		NeteaseLog.SendTutorialMessage("1_18_4", "0-3点击当前场上敌人数量", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		BattleUI.inst.OnClickCondition();
		Vector2 vector = GuideUtils.CalculationPosition(_leaderPos);
		_guideManager.ClickBtnResponseArea.localPosition = vector;
		_guideManager.ClickBtnResponseArea.sizeDelta = new Vector2(100f, 100f);
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, ShowReachPos, new Vector2(-40f, -40f), new Vector2(40f, 40f), useFullScreen: true);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1318"), new Vector2(500f, 60f), new Vector2(29f, 0f), 4, _guideManager.ClickBtnResponseArea);
	}

	private void ShowReachPos()
	{
		NeteaseLog.SendTutorialMessage("1_18_5", "0-3点击当V1飞机", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		Vector2 vector = GuideUtils.CalculationPosition(_reachPos);
		_guideManager.ClickBtnResponseArea.localPosition = vector;
		_guideManager.ClickBtnResponseArea.sizeDelta = new Vector2(100f, 100f);
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, GuideFinish, new Vector2(-40f, -40f), new Vector2(40f, 40f), useFullScreen: true);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1319"), new Vector2(500f, 60f), new Vector2(-32f, 0f), 3, _guideManager.ClickBtnResponseArea);
	}

	private void GuideFinish()
	{
		NeteaseLog.SendTutorialMessage("1_18_6", "0-3点击当V1飞机需要到达的终点", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		AlertManager.ShowMini(WMClientLanguage.GetString("Key1320"));
		GameCamera.inst.GuideCancelForbidDrag();
		_guideManager.GuideFinish();
	}

	private void OnBattleEnd(int id, IParam param)
	{
		BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
		if (!_hasGuide && battleEndEvtParam.isVictory)
		{
			Cookie.SetPrivate("guide_NewBeginnerGuide003", "1");
		}
		BattleEventSystem.Inst.RemoveEventListener(66, OnBattleEnd, this);
	}

	private void OnBattleEndCheck(int id, IParam param)
	{
		BattleEndCheckParam battleEndCheckParam = param as BattleEndCheckParam;
		if (_checkForceArmyAllDead.CheckArmyAllDead(UnitForcesManager.Inst.playerUnitForces))
		{
			battleEndCheckParam.IsEnd = true;
			battleEndCheckParam.IsVictory = false;
		}
	}

	protected override void OnMapDisplayFinish(int id, IParam param)
	{
		BaseBattleScene.inst.BattleStory.TriggerEvents(() =>
		{
			BattleGoalUICtrl.Show(MapCtrl.inst.mapData.desc, () =>
			{
				BattleUI.inst.OnClickStartBattle();
				GameCamera.inst.GuideForbidDrag();
			});
		});
	}

	public override void OnBack(BattleResult result, string forwardCmd, string param = null)
	{
		if (result == BattleResult.Fail && !PlayerGuideCtrl.HasFinished(LocalPlayer.inst.model.guide_stage))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string id = BaseBattleScene.inst.mapData.id;
			MapType type = BaseBattleScene.inst.mapData.type;
			dictionary.set_Item("typeId", (object)(int)type);
			dictionary.set_Item("mapId", (object)id);
			dictionary.set_Item("teamId", (object)1);
			RpcClient.inst.RpcWithoutBack("main.logic_chapter.on_battle_Map", dictionary);
			BaseBattleScene.inst.OnSceneForwarded();
		}
		else
		{
			base.OnBack(result, forwardCmd);
		}
	}

	private void SearchNPCTargetPoint()
	{
		foreach (KeyValuePair<int, MapGridItemCtrl> lstItem in MapGridLayout.inst.lstItems)
		{
			if (lstItem.Value.data.effects.Contains(GridEffect.DX51))
			{
				_targetPos.Add(lstItem.Value.gridPos);
			}
		}
	}

	public GridVector GetNPCTargetPoint(int npcId)
	{
		if (_targetPos.Count == 0)
		{
			return null;
		}
		return _targetPos.get_Item(0);
	}
}
