using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class BattleUISelectUnitAnimCtrl
{
	private GameObject _btnFinishRound;

	private GameObject _settingBtns;

	private Animator _hero;

	private RectTransform _leftInfoParent;

	private RectTransform _rightEnemyInfoParent;

	private RectTransform _blockInfoParent;

	private BattleUISelectSelfUnitInfoCtrl _self;

	private BattleUISelectUnitInfoCtrl _enemy;

	private BattleUISelectBlockUnitInfoCtrl _blockInfo;

	private BattleUIReadyAttackCtrl _readyAttackUI;

	private bool _isShowNoSelectUnitUI;

	private WMTimer _moveInTimer;

	private WMTimer _moveOutTimer;

	private bool _trueHide = true;

	public BattleUISelectSelfUnitInfoCtrl self
	{
		[CompilerGenerated]
		get
		{
			return _self;
		}
	}

	public void Init(GameObject battleUI)
	{
		_leftInfoParent = battleUI.FindChild("FieldUIAnchor/SelectUnitInfoParent/SelfInfoParent").GetComponent<RectTransform>();
		_rightEnemyInfoParent = battleUI.FindChild("FieldUIAnchor/SelectUnitInfoParent/EnemyInfoParent").GetComponent<RectTransform>();
		_blockInfoParent = battleUI.FindChild("FieldUIAnchor/SelectUnitInfoParent/BlockInfoParent").GetComponent<RectTransform>();
		_settingBtns = battleUI.FindChild("FieldUIAnchor/TopLeft");
		_hero = battleUI.FindChild("FieldUIAnchor/BottomCenter/HerosParent").GetComponent<Animator>();
		_btnFinishRound = battleUI.FindChild("FieldUIAnchor/BottomRight/FinishUI");
		_readyAttackUI = battleUI.FindChild("SelectUIAnchor").GetHotComponent<BattleUIReadyAttackCtrl>();
		_readyAttackUI.Init(battleUI);
		LoadInfoUI();
	}

	public void ShowTopLeftBtns()
	{
		_settingBtns.SetActive(value: true);
	}

	public void SetHeroHeadAfterStory()
	{
		BattleHeroIconFieldCtrl hotComponent = _hero.gameObject.GetHotComponent<BattleHeroIconFieldCtrl>();
		GridLayoutGroup component = hotComponent.FieldRect.GetComponent<GridLayoutGroup>();
		int childCount = hotComponent.FieldRect.childCount;
		float x = (float)childCount * component.cellSize.x + (float)(childCount - 1) * component.spacing.x;
		hotComponent.ShowHead(new Vector2(x, hotComponent.FieldRect.sizeDelta.y));
	}

	public void ShowNoSelectUnitUI()
	{
		if (!_isShowNoSelectUnitUI)
		{
			_isShowNoSelectUnitUI = true;
			_hero.Play("movein");
			if (RoundManager.inst.CurCorpsTurn.CanOperate)
			{
				_btnFinishRound.transform.localScale = Vector3.one;
			}
			else
			{
				_btnFinishRound.transform.localScale = Vector3.zero;
			}
		}
	}

	public void HideNoSelectUnitUI()
	{
		_isShowNoSelectUnitUI = false;
		_hero.Play("moveout");
		_btnFinishRound.transform.localScale = Vector3.zero;
	}

	public void ShowSelectUnitUI(BaseUnitCtrl unit, bool hideSkillIcon = false)
	{
		if (Define.CardIdIsSelf(unit.model.cardId))
		{
			Vector3 focusPos = MapGridLayout.inst.ToWorldPos(unit.view.GetViewPos());
			GameCamera.inst.Rotate(unit.model.faceTo == FaceTo.Right, focusPos, fouce: true);
			if (!_self.OnShowDetail())
			{
				_self.ShowInfo(unit, showStatic: false, hideSkillIcon);
				SelfInfoUIMoveIn();
			}
		}
		else
		{
			ShowSelectEnemyUnitUI(unit);
		}
	}

	public void HideSelectUnitUI()
	{
		if (RoundManager.inst.IsPlayerTurn)
		{
			GameCamera.inst.RevertRotationY();
			_self.OnHide();
			SelfInfoUIMoveOut();
		}
		else
		{
			HideSelectEnemyUnitUI();
		}
	}

	public void ShowStaticSelectSelfUnitUI(BaseUnitCtrl unit)
	{
		_self.ShowInfo(unit, showStatic: true, hideSkillIcon: false);
		SelfInfoUIMoveIn();
	}

	public void UpdateSelfAppendSkillState(BaseUnitCtrl unit, SkillInfo skillInfo)
	{
		if (_self != null)
		{
			_self.ShowAppendSkill(unit, skillInfo);
		}
	}

	public void UpdateSelfActiveSkillState(BaseUnitCtrl unit, SkillInfo skillInfo)
	{
		if (_self != null)
		{
			BaseUnitCtrl nowUnit = _self.GetNowUnit();
			if (!(nowUnit == null) && nowUnit.model.dynamicId == unit.model.dynamicId)
			{
				_self.ShowActiveSkill(unit.model.ActiveSkill);
			}
		}
	}

	public void HideStaticSelectSelfUnitUI()
	{
		_self.OnHide();
		SelfInfoUIMoveOut();
	}

	public void ShowSelectEnemyUnitUI(BaseUnitCtrl unit)
	{
		_enemy.ShowInfo(unit, showStatic: false, hideSkillIcon: false);
		_enemy.LeftAnimator.Play("movein");
	}

	public void HideSelectEnemyUnitUI()
	{
		_enemy.OnHide();
		_enemy.LeftAnimator.Play("moveout");
	}

	public void ShowSelectBlockUnitUI(BlockUnitCtrl unit)
	{
		_blockInfo.ShowInfo(unit);
		_blockInfo.LeftAnimator.Play("movein");
		HideSelectEnemyUnitUI();
	}

	public void HideSelectBlockUnitUI()
	{
		_blockInfo.OnHide();
		_blockInfo.LeftAnimator.Play("moveout");
	}

	private void SelfInfoUIMoveIn()
	{
		WMTimer.Cancel(_moveInTimer);
		WMTimer.Cancel(_moveOutTimer);
		_moveInTimer = WMTimer.Delay(0.1f, () =>
		{
			if (!_self.LeftAnimator.GetCurrentAnimatorStateInfo(0).IsName("movein"))
			{
				_self.LeftAnimator.Play("movein");
				_self.RightAnimator.Play("movein");
				_self.RightAnimator.transform.localScale = Vector3.one;
			}
		});
	}

	private void SelfInfoUIMoveOut()
	{
		WMTimer.Cancel(_moveInTimer);
		WMTimer.Cancel(_moveOutTimer);
		_self.RightAnimator.transform.localScale = Vector3.zero;
		_moveOutTimer = WMTimer.Delay(0.1f, () =>
		{
			_self.LeftAnimator.Play("moveout");
			_self.RightAnimator.Play("moveout");
		});
	}

	public bool ShowReadyAttackUI(BaseUnitCtrl attacker, float attackerForce, float attackerDefense, BaseUnitCtrl victim, PerformData performParam, bool isRepair)
	{
		return _readyAttackUI.ShowReadyAttackUI(attacker, attackerForce, attackerDefense, victim, performParam, isRepair);
	}

	public void HideReadyAttackBtnUI()
	{
		_readyAttackUI.HideReadyAttackBtnUI();
	}

	public void HideReadyAttackUI()
	{
		_readyAttackUI.HideReadyAttackUI();
	}

	public void ShowReadyRepairUI(BaseUnitCtrl unit)
	{
		_readyAttackUI.ShowReadyRepairUI(unit);
	}

	public void HideReadyRepairUI()
	{
		_readyAttackUI.HideReadyRepairUI();
	}

	public void HideAttackBtn()
	{
		_readyAttackUI.HideAttackBtn();
	}

	public void ShowReadyIssueUI(SkillInfo skill)
	{
		_self.ShowReadyIssueUI(skill);
	}

	public void HideReadyIssueUI(bool isCancel)
	{
		_self.HideReadyIssueUI(isCancel);
	}

	public void ShowWarningFieldReadyIssueUI(CallBackInt selectCallBack, CallBackVoid confirmCallBack, CallBackVoid cancelCallBack)
	{
		_self.ShowWarningFieldReadyIssueUI(selectCallBack, confirmCallBack, cancelCallBack);
	}

	public void HideWarningFieldReadyIssueUI(bool isCancel)
	{
		_self.HideWarningFieldReadyIssueUI(isCancel);
	}

	public void ShowIssueDataUI(BaseUnitCtrl attacker, BaseUnitCtrl victim, SkillType type, PerformData performParam)
	{
		_readyAttackUI.ShowIssueDataUI(attacker, victim, type, performParam);
	}

	public void HideIssueDataUI(SkillType type)
	{
		_readyAttackUI.HideIssueDataUI(type);
	}

	public void HideFinishSelfTurnBtn()
	{
		_btnFinishRound.transform.localScale = Vector3.zero;
	}

	public void OnEnterNewTurn()
	{
		if (RoundManager.inst.CurCorpsTurn.CanOperate)
		{
			_btnFinishRound.transform.localScale = Vector3.one;
		}
		else
		{
			_btnFinishRound.transform.localScale = Vector3.zero;
		}
	}

	public void HideSelfSkillAndIdleBtns()
	{
		_self.HideSkillAndIdleButtons();
	}

	public void ShowSelfSkillAndIdleBtns()
	{
		_self.ShowSkillAndIdleButtons();
	}

	private void LoadInfoUI()
	{
		_self = BattleUISelectSelfUnitInfoCtrl.GetInfoCtrl(_leftInfoParent, "ScenePrefabs/Battle/BattleUI/SelectSelfUnitInfo");
		_enemy = BattleUISelectUnitInfoCtrl.GetTip(_rightEnemyInfoParent, "ScenePrefabs/Battle/BattleUI/SelectEnemyInfo");
		RectTransform rectTransform = _enemy.transform as RectTransform;
		rectTransform.anchoredPosition3D = Vector3.zero;
		_blockInfo = BattleUISelectBlockUnitInfoCtrl.GetTip(_blockInfoParent, "ScenePrefabs/Battle/BattleUI/SelectBlockInfo");
		RectTransform rectTransform2 = _blockInfo.transform as RectTransform;
		rectTransform2.anchoredPosition3D = Vector3.zero;
	}

	public void BeforeDestroy()
	{
		_self.BeforeDestroy();
		_enemy.BeforeDestroy();
		_blockInfo.BeforeDestroy();
	}
}
