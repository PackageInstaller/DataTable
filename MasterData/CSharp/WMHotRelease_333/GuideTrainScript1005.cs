using System.Collections.Generic;
using UnityEngine;

public class GuideTrainScript1005
{
	private GuideScriptManager _guideManager;

	private BattleClickFilter _clickFilter;

	private GridVector _gongjianshouPos = new GridVector(1, 2);

	private GridVector _gongjianshouAttackPos = new GridVector(4, 4);

	private bool _isFirstIssueSkill = true;

	private bool _hasGuideInRound2;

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
		BattleEventSystem.Inst.AddEventListener(35, OnClickUnit, this);
		BattleEventSystem.Inst.AddEventListener(62, OnClickActiveSkillBtn, this);
		BattleEventSystem.Inst.AddEventListener(63, OnClickIssueSkill, this);
		BattleEventSystem.Inst.AddEventListener(64, OnClickAttackConfirm, this);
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
		else if (RoundManager.inst.CurRound == 2 && RoundManager.inst.IsPlayerTurn)
		{
			GameCamera.inst.GuideForbidDrag();
			WMTimer.Delay(1f, () =>
			{
				GuideClickGrid(_gongjianshouPos);
			});
		}
		else if (RoundManager.inst.CurRound == 3 && !RoundManager.inst.IsPlayerTurn)
		{
		}
	}

	private void OnClickUnit(int id, IParam param)
	{
		BattleClickUnitEventParam battleClickUnitEventParam = param as BattleClickUnitEventParam;
		if (!battleClickUnitEventParam.clickGrid && battleClickUnitEventParam.unitPos == _gongjianshouAttackPos)
		{
			GuideToClickCertainBtn();
			BattleEventSystem.Inst.RemoveEventListener(35, OnClickUnit, this);
		}
	}

	private void OnClickActiveSkillBtn(int id, IParam param)
	{
		GuideToClickCertainBtn();
	}

	private void OnClickIssueSkill(int id, IParam param)
	{
		if (_isFirstIssueSkill)
		{
			_isFirstIssueSkill = false;
			_clickFilter.FilterAll();
			_guideManager.HideClickMask();
			GameCamera.inst.GuideForbidDrag();
		}
		else
		{
			_guideManager.HideClickMask();
		}
	}

	private void OnClickAttackConfirm(int id, IParam param)
	{
		_guideManager.HideClickMask();
	}

	private void OnVirtualMoveStateStart(int eventId, IParam param)
	{
		OnlyUnitIdEvtParam onlyUnitIdEvtParam = param as OnlyUnitIdEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(onlyUnitIdEvtParam.dynamicId);
		if (RoundManager.inst.CurRound == 1)
		{
			GameCamera.inst.GuideForbidDrag();
			GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key1817") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.M3lee);
			GuideToClickSkill();
		}
		else if (RoundManager.inst.CurRound == 2)
		{
			if (!_hasGuideInRound2)
			{
				_hasGuideInRound2 = true;
				GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key1818") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.M3lee);
				GuideToSeeChargeCount();
			}
		}
		else if (RoundManager.inst.CurRound == 3)
		{
			GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString("Key1819") }, needMask: false, AnchorType.Right, new Vector3(-360f, 280f), GuideHeadType.M3lee);
			GuideToSeeChargeCount(isLastGuide: true);
			BattleEventSystem.Inst.RemoveEventListener(80, OnVirtualMoveStateStart, this);
		}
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
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, () =>
		{
			GuidePointerCtrl.Inst.Hide();
		}, Vector2.zero, Vector2.zero);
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
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, () =>
		{
			GuidePointerCtrl.Inst.Hide();
		}, new Vector2(-60f, -60f), new Vector2(60f, 60f));
	}

	private void GuideToSeeChargeCount(bool isLastGuide = false)
	{
		_guideManager.ClickBtnCanClick();
		_arror.transform.localPosition = new Vector3(-200f, -188f, 0f);
		_guideManager.ClickBtnResponseArea.position = _arror.transform.position;
		_guideManager.ClickBtnResponseArea.sizeDelta = new Vector2(120f, 120f);
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, () =>
		{
			GuidePointerCtrl.Inst.Hide();
			_guideManager.HideClickMask();
			_clickFilter.Clear();
			if (isLastGuide)
			{
				_guideManager.Clear();
				_guideManager.GuideFinish();
				GameCamera.inst.GuideCancelForbidDrag();
			}
		}, Vector2.zero, Vector2.zero, useFullScreen: true);
	}
}
