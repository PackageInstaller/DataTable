using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class NewBeginnerGuide004ModeCtrl : BaseBattleModeCtrl
{
	private int _plantBombCount;

	private bool _hasGuide;

	public const string COOKIE_KEY = "guide_NewBeginnerGuide004";

	private List<BlockUnitCtrl> _blocks = new List<BlockUnitCtrl>();

	private GuideScriptManager _guideManager;

	private BaseUnitCtrl _commander;

	private long _startTime;

	private int _hasBombCount;

	private const float ColorChangeDuration = 0.5f;

	public NewBeginnerGuide004ModeCtrl()
	{
		Init();
		SearchPlantBombCount();
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.AddEventListener(31, OnBomb, this);
		BattleEventSystem.Inst.AddEventListener(10, OnBattleBegin, this);
		BattleEventSystem.Inst.AddEventListener(47, OnProcessEnd, this);
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		_startTime = RpcClient.inst.ServerTime;
		_hasGuide = Cookie.GetPrivate("guide_NewBeginnerGuide004") == "1";
		if (!_hasGuide)
		{
			BattleEventSystem.Inst.AddEventListener(66, OnBattleEnd, this);
		}
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(new GridVector(15, 5));
		_commander = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
		_commander.model.canPlayHit = false;
		BattleUI.inst.turnTip.SkipFriendTurnAnim();
	}

	protected override void InitBattleState()
	{
		StateList.Add(BattleStateType.StoryState);
		StateList.Add(BattleStateType.InitUnitEnterState);
	}

	private void OnBattleBegin(int id, IParam param)
	{
		GameCamera.inst.GuideForbidDrag();
		RectTransform component = BattleUI.inst.gameObject.FindChild("FieldUIAnchor/TopLeft/dengerousBg").GetComponent<RectTransform>();
		_guideManager.AddClickMask(component, ShowDangerous, Vector2.zero, Vector2.zero);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1397"), new Vector2(800f, 60f), new Vector2(0f, -32f), 2, _guideManager.ClickBtnResponseArea);
		BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
	}

	private void ShowDangerous()
	{
		NeteaseLog.SendTutorialMessage("1_22_1", "0-4点击危险范围标签", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		BattleUI.inst.OnClickDengerous();
		Vector2 vector = GuideUtils.CalculationPosition(new GridVector(20, 3));
		Vector2 vector2 = GuideUtils.CalculationPosition(new GridVector(13, 6));
		Vector2 sizeDelta = new Vector2(vector.x - vector2.x, vector2.y - vector.y);
		Vector2 vector3 = (vector + vector2) / 2f;
		_guideManager.ClickBtnResponseArea.localPosition = vector3;
		_guideManager.ClickBtnResponseArea.sizeDelta = sizeDelta;
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, ShowDangerous2, new Vector2(-123f, -72f), new Vector2(90f, 158f), useFullScreen: true);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1398"), new Vector2(1110f, 60f), new Vector2(0f, 32f), 1, _guideManager.ClickBtnResponseArea);
	}

	private void ShowDangerous2()
	{
		NeteaseLog.SendTutorialMessage("1_22_2", "0-4点击危险范围框", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, ShowSpeedBtn, new Vector2(0f, 0f), new Vector2(0f, 0f), useFullScreen: true);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1399"), new Vector2(1110f, 120f), new Vector2(0f, 32f), 1, _guideManager.ClickBtnResponseArea);
	}

	private void ShowSpeedBtn()
	{
		NeteaseLog.SendTutorialMessage("1_22_3", "0-4点击倍速按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		RectTransform component = BattleUI.inst.gameObject.FindChild("FieldUIAnchor/TopRight/Panel/Multispeed").GetComponent<RectTransform>();
		_guideManager.AddClickMask(component, GuideFinish, new Vector2(-10f, 0f), new Vector2(20f, 0f), useFullScreen: true);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key2053"), new Vector2(500f, 60f), new Vector2(0f, -22f), 2, _guideManager.ClickBtnResponseArea);
	}

	private void GuideFinish()
	{
		GameCamera.inst.GuideCancelForbidDrag();
		BattleUI.inst.OnClickDengerous();
		_guideManager.GuideFinish();
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		BattleEventSystem.Inst.RemoveEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.RemoveEventListener(31, OnBomb, this);
		BattleEventSystem.Inst.RemoveEventListener(47, OnProcessEnd, this);
		BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
	}

	private void OnBattleEnd(int id, IParam param)
	{
		BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
		if (!_hasGuide && battleEndEvtParam.isVictory)
		{
			Cookie.SetPrivate("guide_NewBeginnerGuide004", "1");
		}
		BattleEventSystem.Inst.RemoveEventListener(66, OnBattleEnd, this);
	}

	private void SearchPlantBombCount()
	{
		foreach (KeyValuePair<int, MapGridItemCtrl> lstItem in MapGridLayout.inst.lstItems)
		{
			BlockUnitCtrl block = lstItem.Value.block;
			if (block != null && block.model.cardId == 100063)
			{
				_blocks.Add(block);
			}
		}
		BlockUnitCtrl value = _blocks.get_Item(0);
		_blocks.set_Item(0, _blocks.get_Item(1));
		_blocks.set_Item(1, value);
	}

	private void OnBomb(int id, IParam para)
	{
		int count = (para as BombEventParam).Count;
		_hasBombCount += count;
		if (_hasBombCount >= _plantBombCount)
		{
			BattleFinish(isCharacterWin: true);
		}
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

	protected override void OnRoundEnd(int id, IParam param)
	{
		RoundEndParam roundEndParam = param as RoundEndParam;
		BeginBombExplode();
		WaitPerformData.Create(roundEndParam.PerformData, 3f);
		base.OnRoundEnd(id, param);
	}

	private void OnProcessEnd(int id, IParam param)
	{
		BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
		if (battleProcessEndParam.Actor == _commander)
		{
			WMTimer.WaitForSeveralFrame(1, () =>
			{
				_commander.view.PlayAnim(AnimState.npc_passive01);
			});
		}
	}

	private void BeginBombExplode()
	{
		MaterialPropertyBlock block = new MaterialPropertyBlock();
		BlockUnitCtrl blockUnit = _blocks.get_Item(0);
		GameCamera.inst.LookAtSmooth(blockUnit.gameObject.transform.position, null, forceFocus: true);
		GameCamera.inst.GuideForbidDrag();
		_blocks.RemoveAt(0);
		Renderer[] componentsInChildren = blockUnit.gameObject.GetComponentsInChildren<Renderer>();
		foreach (Renderer render in componentsInChildren)
		{
			Color explodeColor;
			DOTween.To(endValue: (explodeColor = render.material.GetColor(ShaderPropertyToID._GlowColor)) * 3f, getter: () => explodeColor, setter: (Color c) =>
			{
				explodeColor = c;
				block.SetColor(ShaderPropertyToID._GlowColor, c);
				render.SetPropertyBlock(block);
			}, duration: 0.5f);
		}
		WMTimer.Delay(0.7f, () =>
		{
			GameCamera.inst.Shake();
			GameObject gameObject = blockUnit.gameObject;
			GameObject gameObject2 = gameObject.FindChild("effect");
			GameObject gameObject3 = null;
			if (gameObject2 != null && gameObject2.transform.childCount >= 1)
			{
				gameObject3 = gameObject2.transform.GetChild(0).gameObject;
				gameObject3.transform.parent = gameObject.transform.parent;
				gameObject3.SetActive(value: true);
				gameObject2.SetActive(value: true);
				blockUnit.view.OnDead();
			}
			WMTimer.Delay(1.5f, () =>
			{
				GameCamera.inst.StopShake();
				GameCamera.inst.GuideCancelForbidDrag();
				_commander.view.PlayAnim(AnimState.npc_passive01b);
			});
			if (_blocks.Count == 0)
			{
				BattleFinish(isCharacterWin: true);
			}
		});
	}
}
