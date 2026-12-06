using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GuideTrainScript1006
{
	private GuideScriptManager _guideManager;

	private BattleClickFilter _clickFilter;

	private GridVector _gongjianshouPos = new GridVector(2, 3);

	private bool _firstSeeSkillCharge = true;

	private GameObject _arror;

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		_guideManager.GuideImgCtrl.TextBase.gameObject.SetActive(value: false);
		_clickFilter = BaseBattleScene.inst.ClickFilter;
		_clickFilter.FilterAll();
		GameCamera.inst.GuideForbidDrag();
		BattleEventSystem.Inst.AddEventListener(10, OnBattleBegin, this);
		BattleEventSystem.Inst.AddEventListener(62, OnClickActiveSkillBtn, this);
		BattleEventSystem.Inst.AddEventListener(63, OnClickIssueSkill, this);
		BattleEventSystem.Inst.AddEventListener(80, OnVirtualMoveStateStart, this);
	}

	private void OnBattleBegin(int id, IParam param)
	{
		if (RoundManager.inst.CurRound == 1 && RoundManager.inst.IsPlayerTurn)
		{
			GameCamera.inst.GuideForbidDrag();
			_clickFilter.AddBackDoor(_gongjianshouPos);
			GuideClickGrid(_gongjianshouPos);
			_guideManager.GuideBtnBanClick();
		}
	}

	private void OnClickActiveSkillBtn(int id, IParam param)
	{
		GuideToClickCertainBtn();
	}

	private void OnClickIssueSkill(int id, IParam param)
	{
		_clickFilter.Clear();
		_guideManager.HideClickMask();
		GameCamera.inst.GuideForbidDrag();
	}

	private void OnVirtualMoveStateStart(int eventId, IParam param)
	{
		OnlyUnitIdEvtParam onlyUnitIdEvtParam = param as OnlyUnitIdEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(onlyUnitIdEvtParam.dynamicId);
		if (RoundManager.inst.CurRound == 1)
		{
			GameCamera.inst.GuideForbidDrag();
			GuideToClickSkill();
		}
		else if (RoundManager.inst.CurRound == 2 && _firstSeeSkillCharge)
		{
			_firstSeeSkillCharge = false;
			GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key1812") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.M3lee);
			GuideToSeeChargeCount(() =>
			{
				_guideManager.HideClickMask();
				_clickFilter.Clear();
				GameCamera.inst.GuideCancelForbidDrag();
				GuidePointerCtrl.Inst.Hide();
			});
		}
		else if (RoundManager.inst.CurRound == 3)
		{
			GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key1813") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.Archer);
			GuideToSeeChargeCount(() =>
			{
				Talk1814();
			});
			BattleEventSystem.Inst.RemoveEventListener(80, OnVirtualMoveStateStart, this);
		}
	}

	private void Talk1814()
	{
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key1814") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.M3lee);
		GuideToSeeChargeCount(() =>
		{
			GuidePointerCtrl.Inst.Hide();
			Talk1815();
		});
	}

	private void Talk1815()
	{
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key1815") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.M3lee);
		GuideToSeeChargeCount(() =>
		{
			GuidePointerCtrl.Inst.Hide();
			Talk1816();
		});
	}

	private void Talk1816()
	{
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key1816") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.Archer);
		GuideToSeeChargeCount(() =>
		{
			_clickFilter.Clear();
			GameCamera.inst.GuideCancelForbidDrag();
			_guideManager.Clear();
			_guideManager.GuideFinish();
			GuidePointerCtrl.Inst.Hide();
		});
	}

	private void GuideToClickSkill()
	{
		if (_arror == null)
		{
			Transform transform = BattleUI.inst.SelectUnitUIAnim.self.CommandSkillBtnParent.transform;
			_arror = new GameObject("test111");
			_arror.transform.SetParent(transform);
		}
		_arror.transform.localPosition = new Vector3(-200f, -188f, 0f);
		_guideManager.ClickBtnResponseArea.position = _arror.transform.position;
		_guideManager.ClickBtnResponseArea.sizeDelta = new Vector2(120f, 120f);
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, null, Vector2.zero, Vector2.zero);
	}

	private void GuideToClickCertainBtn()
	{
		_arror.transform.localPosition = new Vector3(0f, -190f, 0f);
		_guideManager.ClickBtnResponseArea.position = _arror.transform.position;
		_guideManager.ClickBtnResponseArea.sizeDelta = new Vector2(210f, 210f);
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, null, new Vector2(16f, 5f), new Vector2(0f, -2f));
	}

	private void GuideClickGrid(GridVector pos)
	{
		_clickFilter.FilterAll();
		_clickFilter.AddBackDoor(pos);
		GameCamera.inst.GuideForbidDrag();
		_guideManager.ClickBtnResponseArea.localPosition = GuideUtils.CalculationPosition(pos);
		_guideManager.ClickBtnResponseArea.sizeDelta = new Vector2(100f, 100f);
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, null, new Vector2(-60f, -60f), new Vector2(60f, 60f));
	}

	private void GuideToSeeChargeCount(UnityAction callback)
	{
		_guideManager.ClickBtnCanClick();
		_arror.transform.localPosition = new Vector3(-200f, -188f, 0f);
		_guideManager.ClickBtnResponseArea.position = _arror.transform.position;
		_guideManager.ClickBtnResponseArea.sizeDelta = new Vector2(120f, 120f);
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, callback, Vector2.zero, Vector2.zero, useFullScreen: true);
	}
}
