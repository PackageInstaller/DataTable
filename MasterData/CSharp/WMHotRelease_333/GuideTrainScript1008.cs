using UnityEngine;

public class GuideTrainScript1008
{
	private GuideScriptManager _guideManager;

	private GridVector _he112Pos = new GridVector(2, 4);

	private GridVector _target1Pos = new GridVector(5, 4);

	private GridVector _wolfPos = new GridVector(2, 2);

	private GridVector _target2Pos = new GridVector(5, 2);

	private Vector2 _unitClickArea = new Vector2(180f, 180f);

	private BattleClickFilter _clickFilter;

	private int _attackCount = 2;

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		_guideManager.BanClick();
		_guideManager.GuideImgCtrl.TextBase.gameObject.SetActive(value: false);
		BattleEventSystem.Inst.AddEventListener(10, OnBattleBegin, this);
		BattleEventSystem.Inst.AddEventListener(35, OnClickUnit, this);
		BattleEventSystem.Inst.AddEventListener(125, OnBeforeAutoSelectSelfUnit, this);
		BattleEventSystem.Inst.AddEventListener(64, OnClickAttackConfirm, this);
		_clickFilter = BaseBattleScene.inst.ClickFilter;
		_clickFilter.FilterAll();
		GameCamera.inst.GuideForbidDrag();
	}

	private void OnBattleBegin(int id, IParam param)
	{
		if (RoundManager.inst.CurRound == 1 && RoundManager.inst.IsPlayerTurn)
		{
			GameCamera.inst.GuideForbidDrag();
			_guideManager.GuideBtnBanClick();
			GameCamera.inst.LookAtUnitSmooth(_he112Pos, () =>
			{
				_guideManager.CanClick();
				GuideToClickUnit(_he112Pos, new Vector2(0f, 10f), new Vector2(0f, 10f));
			});
			BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
		}
	}

	private void OnClickUnit(int id, IParam param)
	{
		BattleClickUnitEventParam battleClickUnitEventParam = param as BattleClickUnitEventParam;
		if (battleClickUnitEventParam.clickGrid)
		{
			return;
		}
		if (battleClickUnitEventParam.unitPos == _he112Pos)
		{
			_guideManager.HideClickMask();
			GuideToClickUnit(_target1Pos, new Vector2(-10f, 40f), new Vector2(-10f, 40f));
		}
		else if (battleClickUnitEventParam.unitPos == _wolfPos)
		{
			_guideManager.HideClickMask();
			GuideToClickUnit(_target2Pos, new Vector2(90f, -80f), new Vector2(90f, -80f));
		}
		else if (battleClickUnitEventParam.unitPos == _target1Pos || battleClickUnitEventParam.unitPos == _target2Pos)
		{
			_guideManager.HideClickMask();
			GuideToClickAttack();
			if (battleClickUnitEventParam.unitPos == _target2Pos)
			{
				BattleEventSystem.Inst.RemoveEventListener(35, OnClickUnit, this);
			}
		}
	}

	private void GuideToClickUnit(GridVector gridVector, Vector2 offsetLB, Vector2 offsetRT)
	{
		_clickFilter.RefreshBackDoor(gridVector);
		Vector2 vector = GuideUtils.CalculationPosition(gridVector);
		_guideManager.ClickBtnResponseArea.localPosition = vector;
		_guideManager.ClickBtnResponseArea.sizeDelta = _unitClickArea;
		_guideManager.AddClickMask(_guideManager.ClickBtnResponseArea, null, offsetLB, offsetRT);
	}

	private void GuideToClickAttack()
	{
		Transform transform = BattleUI.inst.transform.Find("SelectUIAnchor/BtnAttack");
		_guideManager.AddClickMask(transform.GetComponent<RectTransform>(), null, new Vector2(-10f, -15f), new Vector2(32f, 15f));
	}

	private void OnBeforeAutoSelectSelfUnit(int id, IParam param)
	{
		AutoSelectSelfUnitParam autoSelectSelfUnitParam = param as AutoSelectSelfUnitParam;
		GameCamera.inst.GuideForbidDrag();
		if (autoSelectSelfUnitParam.willSelectUnit.model.cardId == 1063)
		{
			_guideManager.BanClick();
			GameCamera.inst.LookAtUnitSmooth(_wolfPos, () =>
			{
				_guideManager.CanClick();
				GuideToClickUnit(_wolfPos, new Vector2(90f, -80f), new Vector2(90f, -80f));
			});
			BattleEventSystem.Inst.RemoveEventListener(125, OnBeforeAutoSelectSelfUnit, this);
		}
	}

	private void OnClickAttackConfirm(int id, IParam param)
	{
		_attackCount--;
		_guideManager.HideClickMask();
		if (_attackCount == 0)
		{
			GuideFinish();
			BattleEventSystem.Inst.RemoveEventListener(64, OnClickAttackConfirm, this);
		}
	}

	private void GuideFinish()
	{
		GameCamera.inst.GuideCancelForbidDrag();
		_clickFilter.Clear();
		GuidePointerCtrl.Inst.Hide();
		_guideManager.GuideFinish();
	}
}
