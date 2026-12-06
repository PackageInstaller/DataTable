using System.Collections.Generic;
using UnityEngine;

public class NewBeginnerGuide002ModeCtrl : BaseBattleModeCtrl
{
	private BattleClickFilter _clickFilter;

	private GridVector _skillCasterPos = new GridVector(10, 4);

	private bool _hasGuide;

	public const string COOKIE_KEY = "guide_NewBeginnerGuide002";

	private GuideScriptManager _guideManager;

	private long _casterStartTime;

	private long _skillStartTime;

	private long _attackStartTime;

	public NewBeginnerGuide002ModeCtrl()
	{
		Init();
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
		if (LocalPlayer.inst.model.playerID != null)
		{
			_hasGuide = Cookie.GetPrivate("guide_NewBeginnerGuide002") == "1";
		}
		if (!_hasGuide)
		{
			GameCamera.inst.GuideForbidDrag();
			GuideScriptManager.Init();
			_guideManager = GuideScriptManager.Inst;
			_guideManager.ShowScreenClickMask();
			_clickFilter = BaseBattleScene.inst.ClickFilter;
			_clickFilter.FilterAll();
			BattleEventSystem.Inst.AddEventListener(62, OnClickActiveSkillBtn, this);
			BattleEventSystem.Inst.AddEventListener(63, OnClickIssueSkill, this);
			BattleEventSystem.Inst.AddEventListener(10, OnBattleBegin, this);
			BattleEventSystem.Inst.AddEventListener(35, OnClickUnit, this);
			BattleEventSystem.Inst.AddEventListener(66, OnBattleEnd, this);
			BattleEventSystem.Inst.AddEventListener(47, OnProcessEnd, this);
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

	private void OnBattleEnd(int id, IParam param)
	{
		BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
		if (!_hasGuide && battleEndEvtParam.isVictory)
		{
			Cookie.SetPrivate("guide_NewBeginnerGuide002", "1");
		}
		BattleEventSystem.Inst.RemoveEventListener(66, OnBattleEnd, this);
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

	private void OnBattleBegin(int id, IParam param)
	{
		if (RoundManager.inst.CurRound == 1 && RoundManager.inst.IsPlayerTurn)
		{
			GameCamera.inst.GuideForbidDrag();
			GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key720") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.Tiger1);
			_clickFilter.AddBackDoor(_skillCasterPos);
			_casterStartTime = RpcClient.inst.ServerTime;
			NeteaseLog.SendTutorialMessage("1_12", "选中己方虎1", _casterStartTime, 0L, TutorialStepType.Beginning, TutorialType.NewMapGuide);
			BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
			Vector2 vector = GuideUtils.CalculationPosition(_skillCasterPos);
			_guideManager.ClickBtnResponseArea.localPosition = vector;
			_guideManager.ClickBtnResponseArea.sizeDelta = new Vector2(100f, 100f);
			_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, null, new Vector2(-60f, -60f), new Vector2(60f, 60f));
			_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1359"), new Vector2(482f, 60f), new Vector2(-30f, 60f), 3, _guideManager.ClickBtnResponseArea);
			_guideManager.GuideBtnBanClick();
		}
	}

	private void OnClickUnit(int id, IParam param)
	{
		GuidePointerCtrl.Inst.RecycleAllGrids();
		BattleClickUnitEventParam battleClickUnitEventParam = param as BattleClickUnitEventParam;
		if (battleClickUnitEventParam.unitPos == _skillCasterPos)
		{
			NeteaseLog.SendTutorialMessage("1_12", "选中己方虎1", _casterStartTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
			GuideToClickSkillIcon();
			BattleEventSystem.Inst.RemoveEventListener(35, OnClickUnit, this);
		}
	}

	private void GuideToClickSkillIcon()
	{
		BattleUI.inst.SelectUnitUIAnim.ShowSelfSkillAndIdleBtns();
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key721") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.Tiger1);
		_skillStartTime = RpcClient.inst.ServerTime;
		Transform transform = BattleUI.inst.transform.Find("FieldUIAnchor/SelectUnitInfoParent/SelfInfoParent/SelectSelfUnitInfo/SkillAndIdleBtn/anchor/ActiveSkillBtnParent");
		_guideManager.ClickBtnResponseArea.position = transform.position;
		_guideManager.ClickBtnResponseArea.sizeDelta = new Vector2(120f, 120f);
		NeteaseLog.SendTutorialMessage("1_13", "点击虎1技能", _skillStartTime, 0L, TutorialStepType.Beginning, TutorialType.NewMapGuide);
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, null, new Vector2(0f, 0f), new Vector2(0f, 0f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1360"), new Vector2(482f, 60f), new Vector2(-4f, 42f), 1, _guideManager.ClickBtnResponseArea);
	}

	private void GuideToClickIssueSkill()
	{
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key722") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.Tiger1);
		GameObject skillConfirmBtn = BattleUI.inst.SelectUnitUIAnim.self.issueSkillBtnCtrl.skillConfirmBtn;
		_attackStartTime = RpcClient.inst.ServerTime;
		NeteaseLog.SendTutorialMessage("1_14", "点击确定攻击敌方单位", _attackStartTime, 0L, TutorialStepType.Beginning, TutorialType.NewMapGuide);
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			_guideManager.AddClickMask(skillConfirmBtn.GetComponent<RectTransform>(), null, new Vector2(0f, 0f), new Vector2(-40f, 0f));
			_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1361"), new Vector2(482f, 60f), new Vector2(-4f, 42f), 1, _guideManager.ClickBtnResponseArea);
		});
	}

	private void OnClickActiveSkillBtn(int id, IParam param)
	{
		_guideManager.HideClickMask();
		NeteaseLog.SendTutorialMessage("1_13", "点击虎1技能", _skillStartTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		BattleEventSystem.Inst.RemoveEventListener(62, OnClickActiveSkillBtn, this);
		GuideToClickIssueSkill();
	}

	private void OnClickIssueSkill(int id, IParam param)
	{
		GameCamera.inst.GuideCancelForbidDrag();
		_guideManager.HideClickMask();
		NeteaseLog.SendTutorialMessage("1_14", "点击确定攻击敌方单位", _attackStartTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		BattleEventSystem.Inst.RemoveEventListener(63, OnClickIssueSkill, this);
		GuidePointerCtrl.Inst.Hide();
		_clickFilter.Clear();
	}

	private void OnProcessEnd(int id, IParam param)
	{
		GuideFinish();
		BattleEventSystem.Inst.RemoveEventListener(47, OnProcessEnd, this);
	}

	private void GuideFinish()
	{
		AlertManager.ShowMini(WMClientLanguage.GetString("Key1315"));
		_guideManager.GuideFinish();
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
}
