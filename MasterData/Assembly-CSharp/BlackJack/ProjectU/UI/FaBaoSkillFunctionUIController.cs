using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSkillFunctionUIController : UIControllerBase
{
	private RectTransform m_parentTransform;

	private Camera m_canvasCamera;

	private bool m_isExpand;

	private FaBaoSkillItemUIController m_skillItem1;

	private FaBaoSkillItemUIController m_skillItem2;

	private FaBaoSkillItemUIController m_skillItem3;

	private readonly Dictionary<int, FaBaoSkillItemUIController> m_faBaoDic = new Dictionary<int, FaBaoSkillItemUIController>();

	private BattleFaBaoSkillDescItemUIController m_faBaoSkillDescCtrl;

	public bool m_isShow;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_root;

	[AutoBind("./Root/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_starGroup;

	[AutoBind("./Root/StarGroup/GrayState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_starGrayState;

	[AutoBind("./Root/NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_powerValueText;

	[AutoBind("./Root/Skill1", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skill1;

	[AutoBind("./Root/Skill2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skill2;

	[AutoBind("./Root/Skill3", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skill3;

	[AutoBind("./Root/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_expandButton;

	[AutoBind("./FaBaoDetailRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_faBaoSkillDetailRoot;

	[AutoBind("./Root/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchModeState;

	[AutoBind("./Root/BarGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_powerProgressBarImage;

	protected override void OnBindFiledsCompleted()
	{
		m_faBaoSkillDescCtrl = GameObjectUtility.AddControllerToGameObject<BattleFaBaoSkillDescItemUIController>(m_faBaoSkillDetailRoot);
		m_skillItem1 = GameObjectUtility.AddControllerToGameObject<FaBaoSkillItemUIController>(m_skill1);
		m_skillItem2 = GameObjectUtility.AddControllerToGameObject<FaBaoSkillItemUIController>(m_skill2);
		m_skillItem3 = GameObjectUtility.AddControllerToGameObject<FaBaoSkillItemUIController>(m_skill3);
		m_faBaoDic.Add(1, m_skillItem1);
		m_faBaoDic.Add(2, m_skillItem2);
		m_faBaoDic.Add(3, m_skillItem3);
		foreach (KeyValuePair<int, FaBaoSkillItemUIController> item in m_faBaoDic)
		{
			if (item.Value != null)
			{
				item.Value.EventOnSkillButtonClick += OnClickSkillButton;
				item.Value.EventOnSkillButtonLongPressBegin += OnSkillLongPressBeginCallBack;
				item.Value.EventOnSkillButtonLongPressEnd += OnSkillLongPressEndCallBack;
			}
		}
		SetButtonClickListener("m_expandButton", OnExpandButtonClick);
		m_parentTransform = transform.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		m_canvasCamera = transform.GetComponentInParent<Camera>();
		ShowOrCloseUI(false, true);
		ExpandOrShrinkUI(false, true);
		int num = BattleStaticVar.hostTeam._0024UuC();
		string text = $"{10 - num}";
		m_starGrayState.SetToUIStateExtra(text);
	}

	public override void Clear()
	{
		base.Clear();
		if (m_skillItem1 != null)
		{
			m_skillItem1.Clear();
			m_skillItem1 = null;
		}
		if (m_skillItem2 != null)
		{
			m_skillItem2.Clear();
			m_skillItem2 = null;
		}
		if (m_skillItem3 != null)
		{
			m_skillItem3.Clear();
			m_skillItem3 = null;
		}
		if (m_faBaoSkillDescCtrl != null)
		{
			m_faBaoSkillDescCtrl.Clear();
			m_faBaoSkillDescCtrl = null;
		}
	}

	public void ShowAndUpdateInfoForFaBaoChallenge(bool _1)
	{
		BattleActorFaBao battleActorFaBao = BattleHelper._0024yUb();
		ShowAndUpdateInfoForSingleFaBaoActor(_1, battleActorFaBao);
	}

	public void ShowAndUpdateInfoForGDTribulation(bool _1)
	{
		BattleFaBaoHelper.TryGetFaBaoActorWithSlotId(1, out var _2);
		ShowAndUpdateInfoForSingleFaBaoActor(_1, _2);
	}

	private void ShowAndUpdateInfoForSingleFaBaoActor(bool _1, BattleActorFaBao _1)
	{
		int num = 1;
		int num2 = BattleStaticVar.hostTeam._0024TuC();
		int num3 = BattleStaticVar.hostTeam._0024UuC();
		m_powerValueText.text = $"{num2.ToString()}/{num3.ToString()}";
		m_powerProgressBarImage.fillAmount = (float)num2 * 1f / (float)num3;
		if (_1)
		{
			m_switchModeState.SetToUIStateExtra("Single", true);
			m_skillItem1.UpdateBaseInfo(_1, _1: true, num);
		}
		m_skillItem1.UpdateDynamicInfo(num2);
		ExpandOrShrinkUI(_1: false, _1: true, _1);
	}

	public void ShowAndUpdateInfo(bool _1)
	{
		BattleFaBaoHelper.DebugLogError("FaBaoSkillFunction ShowAndUpdateInfo isInit: " + _1);
		if (BattleHelper._0024XUb())
		{
			ShowAndUpdateInfoForFaBaoChallenge(_1);
			return;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_GDTribulation)
		{
			ShowAndUpdateInfoForGDTribulation(_1);
			return;
		}
		int unLockSlotCount = BattleFaBaoHelper.GetUnLockSlotCount();
		int num = BattleStaticVar.hostTeam._0024TuC();
		int num2 = BattleStaticVar.hostTeam._0024UuC();
		m_powerValueText.text = $"{num.ToString()}/{num2.ToString()}";
		m_starGroup.SetToUIStateExtra(num.ToString());
		foreach (KeyValuePair<int, FaBaoSkillItemUIController> item in m_faBaoDic)
		{
			int key = item.Key;
			if (m_faBaoDic.TryGetValue(key, out var value))
			{
				bool flag = BattleFaBaoHelper.TryGetFaBaoActorWithSlotId(key, out var _2);
				if (_1)
				{
					value.UpdateBaseInfo(_2, flag, unLockSlotCount);
				}
				value.UpdateDynamicInfo(num);
			}
		}
		ExpandOrShrinkUI(_1: false, _1: true, _1);
	}

	public void ExpandOrShrinkUI(bool _1, bool _1 = false, bool _1 = true)
	{
		BattleFaBaoHelper.DebugLogError($"FaBaoSkillFunction.ExpandOrShrinkUI isExpand：{_1} {_1} {_1}");
		m_isExpand = _1;
		m_root.SetToUIStateExtra(_1 ? "Expand" : "Shrink", _1, _1);
		if (BattleHelper._0024XUb() || BattleStaticVar.battleType == BattleType.BattleType_GDTribulation)
		{
			m_skillItem1.ExpandOrShrinkUI(_1, _1, _1);
		}
		else
		{
			m_skillItem1.ExpandOrShrinkUI(_1, _1, _1);
			m_skillItem2.ExpandOrShrinkUI(_1, _1, _1);
			m_skillItem3.ExpandOrShrinkUI(_1, _1, _1);
		}
		if (!_1)
		{
			OnSkillLongPressEndCallBack();
		}
	}

	public void ShowOrCloseUI(bool _1, bool _1 = false, bool _1 = true)
	{
		m_isShow = _1;
		BattleFaBaoHelper.DebugLogError($"FaBaoSkillFunction.ShowOrCloseUI isShow：{_1} {_1} {_1}");
		m_mainUIState.SetToUIStateExtra(_1 ? "Show" : "Close", _1, _1);
	}

	private void OnExpandButtonClick(UIControllerBase _1)
	{
		if (BattleStaticVar.isHostTeamTrusteeship || Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			BattleFaBaoHelper.DebugLogError("BattleUITask.OnFaBaoSkillButtonClick 自动战斗、悔棋 锁定点击");
			return;
		}
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask != null && uITask.IsHaveForceActionActor)
		{
			string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_SelectForceMoveActorTip);
			BattleActorInfo highestPriorityForceMoveActorInfo = Singleton<BattleModeHandler>.Instance.GetHighestPriorityForceMoveActorInfo();
			TipWindowUITask.ShowTipWindow(string.Format(format, (highestPriorityForceMoveActorInfo != null) ? highestPriorityForceMoveActorInfo.Name : ""));
			BattleFaBaoHelper.DebugLogError("BattleUITask.OnFaBaoSkillButtonClick 强制行动 锁定点击");
		}
		else
		{
			Singleton<EventManager>.Instance._0024vNb(EventID.FaBaoSkillFunctionUIExpandButtonClick);
			ExpandOrShrinkUI(true, false, false);
		}
	}

	private void OnClickSkillButton(BattleActorInfo _1, ISkill _1)
	{
		if (_1 != null)
		{
			Singleton<EventManager>.Instance._0024wNb(EventID.FaBaoSkillFunctionUISkillButtonClick, _1, _1);
		}
	}

	private void OnSkillLongPressBeginCallBack(IFaBaoActor _1, ISkill _1, BattleActorFaBao _1)
	{
		if (_1 == null)
		{
			return;
		}
		Debug.Log("[fabao] FaBaoSkillFunctionUIController.OnSkillLongPressBeginCallBack SkillID: " + _1._0024XsC());
		if ((bool)m_faBaoSkillDescCtrl && RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, Input.mousePosition, m_canvasCamera, out var localPoint))
		{
			if (_1 != null)
			{
				m_faBaoSkillDescCtrl.UpdateAndShowFaBaoSkillInfo(_1, _1, localPoint);
			}
			else if (_1 != null)
			{
				m_faBaoSkillDescCtrl.UpdateAndShowFaBaoSkillInfo(_1, _1, localPoint);
			}
		}
	}

	private void OnSkillLongPressEndCallBack()
	{
		BattleFaBaoHelper.DebugLogError("FaBaoSkillFunctionUIController.OnSkillLongPressEndCallBack");
		if (m_faBaoSkillDescCtrl != null)
		{
			m_faBaoSkillDescCtrl.ShowOrHideUI(_1: false);
		}
	}
}
