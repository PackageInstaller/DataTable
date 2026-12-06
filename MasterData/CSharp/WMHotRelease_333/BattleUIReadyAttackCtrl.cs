using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleUIReadyAttackCtrl : HotBehaviour
{
	private Transform _btnAttack;

	private Transform _btnRepair;

	private Animator _selectAttackTargetAnimator;

	private GameObject _leftSelectTipParent;

	private GameObject _rightSelectTipParent;

	private Transform _aim;

	private Image _aimImg;

	private Dictionary<int, BattleSelectEnemyTipCtrl> _selectTipDic = new Dictionary<int, BattleSelectEnemyTipCtrl>();

	private BaseUnitCtrl _currentAttacker;

	private BaseUnitCtrl _curVictim;

	private bool _trueHide = true;

	private Vector3 _enemyRotate = new Vector3(0f, 0f, 180f);

	public void Init(GameObject battleUI)
	{
		_btnAttack = battleUI.transform.Find("SelectUIAnchor/BtnAttack");
		_btnRepair = battleUI.transform.Find("SelectUIAnchor/Repair");
		_selectAttackTargetAnimator = battleUI.FindChild("SelectUIAnchor").GetComponent<Animator>();
		_leftSelectTipParent = battleUI.FindChild("SelectUIAnchor/Left");
		_rightSelectTipParent = battleUI.FindChild("SelectUIAnchor/Right");
		_aim = battleUI.FindChild("SelectUIAnchor/BG/aim").transform;
		_aimImg = _aim.GetComponent<Image>();
		BattleSelectEnemyTipCtrl battleAttackTip = BattleSelectEnemyTipCtrl.GetBattleAttackTip(_leftSelectTipParent, UnitForcesManager.Inst.playerUnitForces);
		BattleSelectEnemyTipCtrl battleAttackTip2 = BattleSelectEnemyTipCtrl.GetBattleAttackTip(_rightSelectTipParent, UnitForcesManager.Inst.enemyUnitForces);
		_selectTipDic.Add(0, battleAttackTip);
		_selectTipDic.Add(1, battleAttackTip2);
	}

	public bool ShowReadyAttackUI(BaseUnitCtrl attacker, float attackerForce, float attackerDefense, BaseUnitCtrl victim, PerformData performParam, bool isRepair)
	{
		_currentAttacker = attacker;
		_curVictim = victim;
		_trueHide = false;
		UnitForces forces = RoundManager.inst.CurCorpsTurn.forces;
		if (UnitForcesManager.Inst.IsEnemy(forces, attacker.model.unitForce))
		{
			_aim.Rotate(new Vector3(0f, 0f, 180f));
		}
		if (attacker.model.unitForce == forces)
		{
			SetAttackBtnState(isRepair);
		}
		victim.view.bottomBar?.ShowDeadSign(show: false);
		SetAimImg(isRepair, victim);
		if (isRepair)
		{
			int num = ((!UnitForcesManager.Inst.IsFriend(forces, attacker.model.unitForce)) ? 1 : 0);
			int key = ((num == 0) ? 1 : 0);
			_selectTipDic.get_Item(num).InitShow(attacker, victim, showCantAttackBackIcon: false, performParam);
			_selectTipDic.get_Item(key).InitShowForAddHp(victim, attacker, performParam, unitIsRealAttacker: false);
			_selectAttackTargetAnimator.Play("SelectUIAnchor");
			return true;
		}
		if (victim.model.isBlock)
		{
			int num2 = ((!UnitForcesManager.Inst.IsFriend(forces, attacker.model.unitForce)) ? 1 : 0);
			int key2 = ((num2 == 0) ? 1 : 0);
			bool flag = false;
			_selectTipDic.get_Item(key2).InitShow(victim, attacker, !flag, performParam);
			_selectTipDic.get_Item(num2).InitShowWithAttribute(attacker, attackerForce, attackerDefense, victim, showCantAttackBackIcon: false, performParam);
			_selectAttackTargetAnimator.Play("SelectUIAnchor");
			return flag;
		}
		int num3 = ((!UnitForcesManager.Inst.IsFriend(forces, attacker.model.unitForce)) ? 1 : 0);
		int key3 = ((num3 == 0) ? 1 : 0);
		bool isAttackBack = performParam.PreviewUnits.get_Item(victim.model.dynamicId).IsAttackBack;
		_selectTipDic.get_Item(key3).InitShow(victim, attacker, !isAttackBack, performParam);
		_selectTipDic.get_Item(num3).InitShowWithAttribute(attacker, attackerForce, attackerDefense, victim, showCantAttackBackIcon: false, performParam);
		_selectAttackTargetAnimator.Play("SelectUIAnchor");
		return isAttackBack;
	}

	private void SetAimImg(bool isRepair, BaseUnitCtrl target)
	{
		if (isRepair)
		{
			WMResourcesHelper.LoadSpriteToImage(_aimImg, "Battle", "ui-zy-zltb");
		}
		else if (target.model.isBlock)
		{
			WMResourcesHelper.LoadSpriteToImage(_aimImg, "Battle", "ui-zy-zatb-hf");
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(_aimImg, "Battle", "ui-zy-gjtb");
		}
	}

	public void HideReadyAttackBtnUI()
	{
		_trueHide = true;
		if (_trueHide)
		{
			_aim.localRotation = new Quaternion(0f, 0f, 0f, 0f);
			_selectAttackTargetAnimator.Play("SelectUIAnchor_out");
		}
		_btnAttack.localScale = Vector3.zero;
		foreach (KeyValuePair<int, BattleSelectEnemyTipCtrl> item in _selectTipDic)
		{
			item.Value.Hide();
		}
	}

	public void HideReadyAttackUI()
	{
		HideReadyAttackBtnUI();
	}

	public void ShowReadyRepairUI(BaseUnitCtrl attacker)
	{
		_currentAttacker = attacker;
		SetAttackBtnState(isRepair: true);
	}

	public void HideReadyRepairUI()
	{
		_btnRepair.localScale = Vector3.zero;
	}

	public void HideAttackBtn()
	{
		_btnAttack.localScale = Vector3.zero;
	}

	private void SetAttackBtnState(bool isRepair)
	{
		_btnAttack.localScale = ((!isRepair) ? Vector3.one : Vector3.zero);
		_btnRepair.localScale = ((!isRepair) ? Vector3.zero : Vector3.one);
	}

	public void ShowIssueDataUI(BaseUnitCtrl attacker, BaseUnitCtrl victim, SkillType type, PerformData performParam)
	{
		victim.view.bottomBar?.ShowDeadSign(show: false);
		if (type == SkillType.Attack)
		{
			_currentAttacker = attacker;
			_curVictim = victim;
			SetAimImg(type == SkillType.Recover, victim);
			UnitForces forces = RoundManager.inst.CurCorpsTurn.forces;
			if (UnitForcesManager.Inst.IsEnemy(forces, attacker.model.unitForce))
			{
				_aim.Rotate(_enemyRotate);
			}
			int num = ((!UnitForcesManager.Inst.IsFriend(forces, attacker.model.unitForce)) ? 1 : 0);
			int key = ((num == 0) ? 1 : 0);
			performParam.IsFirstStrike = false;
			bool isAttackBack = performParam.PreviewUnits.get_Item(victim.model.dynamicId).IsAttackBack;
			_selectTipDic.get_Item(key).InitShow(victim, attacker, !isAttackBack, performParam);
			_selectTipDic.get_Item(num).InitShow(attacker, victim, showCantAttackBackIcon: false, performParam);
			_selectAttackTargetAnimator.Play("SelectUIAnchor");
		}
	}

	public void HideIssueDataUI(SkillType type)
	{
		if (type == SkillType.Attack)
		{
			_aim.localRotation = new Quaternion(0f, 0f, 0f, 0f);
			_selectAttackTargetAnimator.Play("SelectUIAnchor_out");
		}
	}

	public void OnClickAttack()
	{
		_currentAttacker.UnitAI.SetAIStateEvent(AIStateEventType.ConfirmAttack, null);
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.Attack);
		BattleEventSystem.Inst.DispatchEvent(64, null);
	}

	public void OnClickRepair()
	{
		_currentAttacker.UnitAI.SetAIStateEvent(AIStateEventType.ConfirmRepair, null);
	}

	public void OnClickBomb()
	{
	}

	public void OnClickCancelBomb()
	{
	}

	public void OnClickCancel()
	{
		_currentAttacker.UnitAI.SetAIStateEvent(AIStateEventType.CancelReadyAttack, null);
	}
}
