using System.Collections.Generic;
using UnityEngine;

public class NewBeginnerGuide001ModeCtrl : BaseBattleModeCtrl
{
	private GridVector _M3LeePos = new GridVector(9, 4);

	private GridVector _targetPos = new GridVector(12, 4);

	private BattleClickFilter _clickFilter;

	private bool _hasGuide;

	public const string COOKIE_KEY = "guide_NewBeginnerGuide001";

	private GuideScriptManager _guideManager;

	private int _clickUnitCount;

	private long _leeStartTime;

	private long _targetStartTime;

	private long _attackStartTime;

	public NewBeginnerGuide001ModeCtrl()
	{
		Init();
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		if (LocalPlayer.inst.model.playerID != null)
		{
			_hasGuide = Cookie.GetPrivate("guide_NewBeginnerGuide001") == "1";
		}
		if (!_hasGuide)
		{
			GameCamera.inst.GuideForbidDrag();
			GuideScriptManager.Init();
			_guideManager = GuideScriptManager.Inst;
			_guideManager.ShowScreenClickMask();
			BattleEventSystem.Inst.AddEventListener(35, OnClickUnit, this);
			BattleEventSystem.Inst.AddEventListener(64, OnClickAttackConfirm, this);
			BattleEventSystem.Inst.AddEventListener(10, OnBattleBegin, this);
			BattleEventSystem.Inst.AddEventListener(66, OnBattleEnd, this);
			BattleEventSystem.Inst.AddEventListener(47, OnProcessEnd, this);
			_clickFilter = BaseBattleScene.inst.ClickFilter;
			_clickFilter.FilterAll();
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
	}

	private void OnBattleEndCheck(int id, IParam param)
	{
		BattleEndCheckParam battleEndCheckParam = param as BattleEndCheckParam;
		if (_checkForceArmyAllDead.CheckArmyAllDead(UnitForcesManager.Inst.enemyUnitForces))
		{
			battleEndCheckParam.IsEnd = true;
			battleEndCheckParam.IsVictory = true;
		}
		else if (_checkForceArmyAllDead.CheckArmyAllDead(UnitForcesManager.Inst.playerUnitForces))
		{
			battleEndCheckParam.IsEnd = true;
			battleEndCheckParam.IsVictory = false;
		}
	}

	protected override void AfterGoalUIFinished()
	{
		BattleUI.inst.OnClickStartBattle();
	}

	private void OnProcessEnd(int id, IParam param)
	{
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key734") }, needMask: true, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.M3lee, () =>
		{
			GameCtrl.inst.AddStateToQueue(BattleStateType.SelectUnitState, null);
			AlertManager.ShowMini(WMClientLanguage.GetString("Key1311"));
			_guideManager.HideClickMask();
			WMTimer.Delay(0.3f, () =>
			{
				GuideFinish();
			});
		});
		BattleEventSystem.Inst.RemoveEventListener(47, OnProcessEnd, this);
	}

	private void GuideFinish()
	{
		GuidePointerCtrl.Inst.Hide();
		_guideManager.GuideFinish();
	}

	private void OnBattleEnd(int id, IParam param)
	{
		BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
		if (!_hasGuide && battleEndEvtParam.isVictory)
		{
			Cookie.SetPrivate("guide_NewBeginnerGuide001", "1");
		}
		BattleEventSystem.Inst.RemoveEventListener(66, OnBattleEnd, this);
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

	private void OnBattleBegin(int id, IParam param)
	{
		if (RoundManager.inst.CurRound == 1 && RoundManager.inst.IsPlayerTurn)
		{
			GameCamera.inst.GuideForbidDrag();
			GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key717") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.M3lee);
			_clickFilter.AddBackDoor(_M3LeePos);
			_leeStartTime = RpcClient.inst.ServerTime;
			NeteaseLog.SendTutorialMessage("1_4", "选中己方单位李", _leeStartTime, 0L, TutorialStepType.Beginning, TutorialType.NewMapGuide);
			BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
			Vector2 vector = GuideUtils.CalculationPosition(_M3LeePos);
			_guideManager.ClickBtnResponseArea.localPosition = vector;
			_guideManager.ClickBtnResponseArea.sizeDelta = new Vector2(100f, 100f);
			_guideManager.CanClick();
			_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, null, new Vector2(-60f, -60f), new Vector2(60f, 60f));
			_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1354"), new Vector2(482f, 60f), new Vector2(41f, 60f), 4, _guideManager.ClickBtnResponseArea);
			_guideManager.GuideBtnBanClick();
		}
	}

	private void OnClickUnit(int id, IParam param)
	{
		BattleClickUnitEventParam battleClickUnitEventParam = param as BattleClickUnitEventParam;
		if (!battleClickUnitEventParam.clickGrid)
		{
			if (battleClickUnitEventParam.unitPos == _M3LeePos)
			{
				NeteaseLog.SendTutorialMessage("1_4", "选中己方单位李", _leeStartTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
				GuideToClickTarget();
				_clickUnitCount++;
			}
			else
			{
				NeteaseLog.SendTutorialMessage("1_5", "选中敌方单位", _targetStartTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
				GuideToClickAttackConfirm();
				_clickUnitCount++;
			}
			if (_clickUnitCount >= 2)
			{
				BattleEventSystem.Inst.RemoveEventListener(35, OnClickUnit, this);
			}
		}
	}

	private void GuideToClickTarget()
	{
		GuidePointerCtrl.Inst.Hide();
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key724") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.M3lee);
		_guideManager.HideClickMask();
		_guideManager.BanClick();
		WMTimer.Delay(0.5f, () =>
		{
			_clickFilter.RefreshBackDoor(_targetPos);
			_targetStartTime = RpcClient.inst.ServerTime;
			NeteaseLog.SendTutorialMessage("1_5", "选中敌方单位", _targetStartTime, 0L, TutorialStepType.Beginning, TutorialType.NewMapGuide);
			Vector2 vector = GuideUtils.CalculationPosition(_targetPos);
			_guideManager.ClickBtnResponseArea.localPosition = vector;
			_guideManager.ClickBtnResponseArea.sizeDelta = new Vector2(100f, 100f);
			_guideManager.CanClick();
			_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, null, new Vector2(-60f, -60f), new Vector2(60f, 60f));
			_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1355"), new Vector2(482f, 60f), new Vector2(-41f, 60f), 3, _guideManager.ClickBtnResponseArea);
		});
	}

	private void GuideToClickAttackConfirm()
	{
		GuidePointerCtrl.Inst.Hide();
		Transform transform = BattleUI.inst.transform.Find("SelectUIAnchor/BtnAttack");
		_attackStartTime = RpcClient.inst.ServerTime;
		NeteaseLog.SendTutorialMessage("1_6", "点击确定按钮攻击", _attackStartTime, 0L, TutorialStepType.Beginning, TutorialType.NewMapGuide);
		_guideManager.CanClick();
		_guideManager.AddClickMask(transform.GetComponent<RectTransform>(), null, new Vector2(-10f, -15f), new Vector2(25f, 15f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1310"), new Vector2(482f, 60f), new Vector2(-4f, 42f), 1, _guideManager.ClickBtnResponseArea);
		transform.SetAsLastSibling();
	}

	private void OnClickAttackConfirm(int id, IParam param)
	{
		NeteaseLog.SendTutorialMessage("1_6", "点击确定按钮攻击", _attackStartTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		GameCamera.inst.GuideCancelForbidDrag();
		BattleEventSystem.Inst.RemoveEventListener(64, OnClickAttackConfirm, this);
		GameCtrl.inst.RemoveStateInQueue(BattleStateType.SelectUnitState);
		_clickFilter.Clear();
		_guideManager.HideClickMask();
		_guideManager.BanClick();
	}
}
