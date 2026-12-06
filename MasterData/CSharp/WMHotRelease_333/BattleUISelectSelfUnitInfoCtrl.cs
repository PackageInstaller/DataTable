using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class BattleUISelectSelfUnitInfoCtrl : BattleUISelectUnitInfoCtrl
{
	public GameObject BtnIdle;

	public Image IdleBtnIcon;

	public GameObject SkillCtrlBtnParent;

	public GameObject SkillAndIdleButtons;

	public GameObject SkillBtnParent;

	public GameObject CommandSkillBtnParent;

	public Animator RightAnimator;

	public Transform arror;

	private Transform _skillAndIdle;

	private UIItemPoolComponent<BtnSkillCtrl> _activeBtnPool;

	private UIItemPoolComponent<ChargeBtnSkillCtrl> _chargeBtnPool;

	private List<BtnSkillCtrl> _activeBtnList;

	private List<ChargeBtnSkillCtrl> _chargeBtnList;

	private BtnSkillCtrl _commonBtnCtrl;

	private BaseUnitCtrl _nowUnit;

	private BattleUIIssueSkillBtnCtrl _issueSkillBtnCtrl;

	private bool _skillAndIdleActive;

	private WMTimer _delayShow;

	public BattleUIIssueSkillBtnCtrl issueSkillBtnCtrl
	{
		[CompilerGenerated]
		get
		{
			return _issueSkillBtnCtrl;
		}
	}

	private void Awake()
	{
		_activeBtnList = new List<BtnSkillCtrl>();
		_chargeBtnList = new List<ChargeBtnSkillCtrl>();
		_activeBtnPool = new UIItemPoolComponent<BtnSkillCtrl>();
		_chargeBtnPool = new UIItemPoolComponent<ChargeBtnSkillCtrl>();
		_activeBtnPool.Init(CreateActiveBtn, HideActiveBtn);
		_chargeBtnPool.Init(CreateChargeBtn, HideChargeBtn);
	}

	private void OnEnble()
	{
		_nowUnit = null;
	}

	private BtnSkillCtrl CreateActiveBtn()
	{
		return LogicUtils.AddChild<BtnSkillCtrl>(SkillBtnParent.transform, "ScenePrefabs/Battle/BattleUI/BtnSkill.prefab", -1, string.Empty);
	}

	private ChargeBtnSkillCtrl CreateChargeBtn()
	{
		return LogicUtils.AddChild<ChargeBtnSkillCtrl>(SkillBtnParent.transform, "ScenePrefabs/Battle/BattleUI/ChargeBtnSkill.prefab", -1, string.Empty);
	}

	private void HideActiveBtn(BtnSkillCtrl item)
	{
		item.transform.localScale = Vector3.zero;
	}

	private void HideChargeBtn(ChargeBtnSkillCtrl item)
	{
		item.transform.SetAsFirstSibling();
		item.transform.localScale = Vector3.zero;
	}

	private void OnDestroy()
	{
		_activeBtnList.Clear();
		_chargeBtnList.Clear();
		_activeBtnPool.Clear();
		_chargeBtnPool.Clear();
	}

	public static BattleUISelectSelfUnitInfoCtrl GetInfoCtrl(Transform parent, string path)
	{
		BattleUISelectSelfUnitInfoCtrl battleUISelectSelfUnitInfoCtrl = LogicUtils.AddChild<BattleUISelectSelfUnitInfoCtrl>(parent, path, -1, string.Empty, isSetSizeZero: false);
		battleUISelectSelfUnitInfoCtrl.Init();
		return battleUISelectSelfUnitInfoCtrl;
	}

	protected override void Init()
	{
		IdleBtnIcon.raycastTarget = false;
		base.Init();
		(transform as RectTransform).offsetMax = new Vector2(0f, 99f);
		(transform as RectTransform).offsetMin = new Vector2(0f, -99f);
		InitSkillCtrlBtn();
		_skillAndIdle = BtnIdle.transform.parent;
	}

	public override void ShowInfo(BaseUnitCtrl unit, bool showStatic, bool hideSkillIcon)
	{
		base.ShowInfo(unit, showStatic, hideSkillIcon);
		if (showStatic)
		{
			ShowSkillAndIdleUI(show: false, delay: false);
		}
		else
		{
			ShowSkillAndIdleUI(unit.UnitAI.State != AIState.AIStaticSelectState, delay: false);
		}
		ShowSkillIcon(unit, hideSkillIcon);
		IdleBtnIcon.raycastTarget = true;
	}

	public override void OnHide()
	{
		base.OnHide();
		IdleBtnIcon.raycastTarget = false;
	}

	private void ShowSkillIcon(BaseUnitCtrl unit, bool hideSkillIcon)
	{
		if (BaseBattleScene.inst.Mode == BattleMode.NewBeginnerGuide001 || hideSkillIcon)
		{
			SkillBtnParent.SetActive(value: false);
			CommandSkillBtnParent.SetActive(value: false);
			return;
		}
		if (!SkillBtnParent.activeSelf)
		{
			SkillBtnParent.SetActive(value: true);
			CommandSkillBtnParent.SetActive(value: true);
		}
		if (!(unit == null))
		{
			ShowActiveSkill(unit.model.ActiveSkill);
			ShowAppendSkill(unit, unit.model.CommandSkill);
		}
	}

	public void ShowActiveSkill(List<SkillInfo> skillInfoList)
	{
		if (_unit == null || _unit.UnitAI.State == AIState.AIIdleState)
		{
			return;
		}
		if (_nowUnit != _unit)
		{
			for (int i = 0; i < _chargeBtnList.Count; i++)
			{
				_chargeBtnPool.HideObject(_chargeBtnList.get_Item(i));
			}
			for (int j = 0; j < _activeBtnList.Count; j++)
			{
				_activeBtnPool.HideObject(_activeBtnList.get_Item(j));
			}
			_activeBtnList.Clear();
			_chargeBtnList.Clear();
			for (int k = 0; k < skillInfoList.Count; k++)
			{
				SkillInfo skillInfo = skillInfoList.get_Item(k);
				if (skillInfo.skBase.CDType == SkillCDType.CD)
				{
					BtnSkillCtrl btnSkillCtrl = _activeBtnPool.GetObject();
					btnSkillCtrl.Init(SkillMode.Active, skillInfo, _unit);
					btnSkillCtrl.transform.SetAsLastSibling();
					_activeBtnList.Add(btnSkillCtrl);
				}
				else
				{
					ChargeBtnSkillCtrl chargeBtnSkillCtrl = _chargeBtnPool.GetObject();
					chargeBtnSkillCtrl.Init(SkillMode.Active, skillInfo, _unit);
					_chargeBtnList.Add(chargeBtnSkillCtrl);
				}
			}
			_nowUnit = _unit;
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int l = 0; l < skillInfoList.Count; l++)
		{
			SkillInfo skillInfo2 = skillInfoList.get_Item(l);
			if (skillInfo2.skBase.CDType != SkillCDType.CD)
			{
				ChargeBtnSkillCtrl chargeBtnSkillCtrl2 = _chargeBtnList.get_Item(num);
				chargeBtnSkillCtrl2.Init(SkillMode.Active, skillInfo2, _unit);
				num++;
			}
			else
			{
				BtnSkillCtrl btnSkillCtrl2 = _activeBtnList.get_Item(num2);
				btnSkillCtrl2.Init(SkillMode.Active, skillInfo2, _unit);
				num2++;
			}
		}
	}

	public void ShowAppendSkill(BaseUnitCtrl unit, SkillInfo skillInfo)
	{
		if (unit.UnitAI.State != AIState.AIIdleState)
		{
			_unit = unit;
			if (_commonBtnCtrl == null)
			{
				_commonBtnCtrl = LogicUtils.AddChild<BtnSkillCtrl>(CommandSkillBtnParent.transform, "ScenePrefabs/Battle/BattleUI/BtnSkill.prefab", -1, string.Empty);
				_commonBtnCtrl.Init(SkillMode.Command, skillInfo, _unit);
			}
			else
			{
				_commonBtnCtrl.Init(SkillMode.Command, skillInfo, _unit);
			}
		}
	}

	public void HideSkillAndIdleButtons()
	{
		SkillAndIdleButtons.SetActive(value: false);
	}

	public void ShowSkillAndIdleButtons()
	{
		SkillAndIdleButtons.SetActive(value: true);
	}

	public bool OnShowDetail()
	{
		return _detailCtrl != null;
	}

	private void InitSkillCtrlBtn()
	{
		_issueSkillBtnCtrl = new BattleUIIssueSkillBtnCtrl(SkillCtrlBtnParent, null);
	}

	public void ShowReadyIssueUI(SkillInfo skill)
	{
		ShowSkillAndIdleUI(show: false, delay: false);
		LeftAnimator.Play("moveout");
		_issueSkillBtnCtrl.OnEnterReadyIssuseSkill(_unit);
	}

	public void HideReadyIssueUI(bool isCancel)
	{
		_issueSkillBtnCtrl.LeaveReadyIssue();
		if (isCancel)
		{
			LeftAnimator.Play("movein");
			ShowSkillAndIdleUI(show: true, delay: false);
		}
		else
		{
			ShowSkillAndIdleUI(show: true, delay: true);
		}
	}

	public void ShowWarningFieldReadyIssueUI(CallBackInt selectCallBack, CallBackVoid confirmCallBack, CallBackVoid cancelCallBack)
	{
		ShowSkillAndIdleUI(show: false, delay: false);
		LeftAnimator.Play("moveout");
	}

	public void HideWarningFieldReadyIssueUI(bool isCancel)
	{
		if (isCancel)
		{
			LeftAnimator.Play("movein");
			ShowSkillAndIdleUI(show: true, delay: false);
		}
		else
		{
			ShowSkillAndIdleUI(show: true, delay: true);
		}
	}

	private void ShowSkillAndIdleUI(bool show, bool delay)
	{
		WMTimer.Cancel(_delayShow);
		if (!delay || !show)
		{
			_skillAndIdle.localScale = ((!show) ? Vector3.zero : Vector3.one);
			_skillAndIdleActive = show;
		}
		else if (show != _skillAndIdleActive)
		{
			_delayShow = WMTimer.Delay(0.5f, () =>
			{
				_skillAndIdleActive = show;
				_skillAndIdle.localScale = Vector3.one;
			});
		}
	}

	public override void BeforeDestroy()
	{
		base.BeforeDestroy();
		_issueSkillBtnCtrl.OnDestroy();
	}

	public void OnClickToIdle()
	{
		_unit.UnitAI.SetAIStateEvent(AIStateEventType.ClickIdleBtn, null);
	}

	public override void AttributeDetailBtnPress()
	{
		base.AttributeDetailBtnPress();
		RightAnimator.Play("moveout");
		BattleEventParam.OnlyUnitIdEvtParam.dynamicId = _unit.model.dynamicId;
		BattleEventSystem.Inst.DispatchEvent(61, BattleEventParam.OnlyUnitIdEvtParam);
	}

	protected override void ShowAfterCardInfo()
	{
		base.ShowAfterCardInfo();
		RightAnimator.Play("movein");
	}

	public BaseUnitCtrl GetNowUnit()
	{
		return _nowUnit;
	}
}
