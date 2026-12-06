using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class GuideTrainScript1013
{
	private GridVector _su76Pos = new GridVector(3, 3);

	private GuideScriptManager _guideManager;

	private Vector2 _outPos;

	private Vector2 _inPos;

	private bool _isAdd;

	private int _index;

	private GameObject _arror;

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		BattleEventSystem.Inst.AddEventListener(10, OnBattleBegin, this);
		BattleEventSystem.Inst.AddEventListener(66, OnBattleEnd, this);
		BattleEventSystem.Inst.AddEventListener(35, OnClickUnit, this);
	}

	private void OnBattleBegin(int id, IParam param)
	{
		_guideManager.ShowScreenClickMask();
		_guideManager.ScreenMask.SetActive(value: false);
		_outPos = new Vector2(350f, 280f);
		_inPos = new Vector2(-355f, 280f);
		BattleEventSystem.Inst.RemoveEventListener(10, OnBattleBegin, this);
	}

	private void OnClickUnit(int id, IParam param)
	{
		BattleClickUnitEventParam battleClickUnitEventParam = param as BattleClickUnitEventParam;
		if (!battleClickUnitEventParam.clickGrid)
		{
			BaseUnitCtrl unitCtrlByCardId = UnitManager.Inst.GetUnitCtrlByCardId(1005);
			Vector3 vector = MapGridLayout.inst.ToWorldPos(unitCtrlByCardId.model.pos);
			if (battleClickUnitEventParam.unitPos == unitCtrlByCardId.model.pos && RoundManager.inst.CurRound == 2)
			{
				ShowTip("Key753");
				Transform transform = BattleUI.inst.SelectUnitUIAnim.self.CommandSkillBtnParent.transform;
				_arror = Common.AddChild(transform, Define.UIEffect_GuideArror).gameObject;
				_arror.transform.localPosition = new Vector3(-191f, -213f, 0f);
				BattleEventSystem.Inst.RemoveEventListener(35, OnClickUnit, this);
			}
		}
	}

	private void OnBattleEnd(int id, IParam param)
	{
		HideClickMask();
	}

	private void HideClickMask()
	{
		BattleEventSystem.Inst.RemoveEventListener(66, OnBattleEnd, this);
	}

	private void ShowTip(string key)
	{
		GuidePointerCtrl.Inst.ShowTip(new List<string> { WMClientLanguage.GetString(key) }, needMask: true, AnchorType.Right, _outPos, GuideHeadType.M3lee, () =>
		{
			Object.Destroy(_arror);
		});
		GuidePointerCtrl.Inst.tipRect.transform.DOLocalMoveX(GuidePointerCtrl.Inst.tipRect.transform.localPosition.x - 705f, 0.5f).SetEase(Ease.OutCubic);
	}
}
