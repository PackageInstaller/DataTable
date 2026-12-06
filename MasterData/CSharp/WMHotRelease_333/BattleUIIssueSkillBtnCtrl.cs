using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattleUIIssueSkillBtnCtrl
{
	private Transform _btnParent;

	private WmCommonButton _skillConfirm;

	private CallBackVoid _hideCallBack;

	private BaseUnitCtrl _currentUnit;

	private GameObject _parentGO;

	public GameObject skillConfirmBtn
	{
		[CompilerGenerated]
		get
		{
			return _skillConfirm.gameObject;
		}
	}

	public BattleUIIssueSkillBtnCtrl(GameObject parent, CallBackVoid hideCallBack)
	{
		_parentGO = parent;
		_btnParent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Battle/BattleUI/SkillCtrlBtn", -1, string.Empty).transform;
		_skillConfirm = _btnParent.Find("Confirm/Btn").GetComponent<WmCommonButton>();
		(_btnParent.transform as RectTransform).anchoredPosition3D = Vector3.zero;
		_skillConfirm.onClick.AddListener(OnConfirmIssueSkill);
		_btnParent.localScale = Vector3.zero;
		_hideCallBack = hideCallBack;
	}

	private void OnConfirmIssueSkill()
	{
		List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls();
		for (int i = 0; i < allAliveUnitCtrls.Count; i++)
		{
			if (!allAliveUnitCtrls.get_Item(i).model.IsDead)
			{
				allAliveUnitCtrls.get_Item(i).view.Select(isSelect: false, isAttack: false, null, null, attackBack: false, GridVector.zero);
			}
		}
		_currentUnit.UnitAI.SetAIStateEvent(AIStateEventType.ConfirmIssue, null);
		BattleEventSystem.Inst.DispatchEvent(63, null);
	}

	public void LeaveReadyIssue()
	{
		_btnParent.localScale = Vector3.zero;
		if (_hideCallBack != null)
		{
			_hideCallBack();
		}
	}

	public void OnEnterReadyIssuseSkill(BaseUnitCtrl unit)
	{
		_currentUnit = unit;
		_btnParent.localScale = Vector3.one;
	}

	public void OnDestroy()
	{
		Object.Destroy(_btnParent.gameObject);
	}
}
