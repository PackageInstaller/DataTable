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
		ShowOrCloseUI(p1: false, p2: true);
		ExpandOrShrinkUI(p1: false, p2: true);
		int num = BattleStaticVar.hostTeam._0024vvC();
		string p = $"{10 - num}";
		m_starGrayState.SetToUIStateExtra(p);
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

	public void ShowAndUpdateInfoForFaBaoChallenge(bool p1)
	{
		BattleActorFaBao p2 = BattleHelper._0024FVb();
		ShowAndUpdateInfoForSingleFaBaoActor(p1, p2);
	}

	public void ShowAndUpdateInfoForGDTribulation(bool p1)
	{
		BattleFaBaoHelper.TryGetFaBaoActorWithSlotId(1, out var p2);
		ShowAndUpdateInfoForSingleFaBaoActor(p1, p2);
	}

	private void ShowAndUpdateInfoForSingleFaBaoActor(bool p1, BattleActorFaBao p2)
	{
		int p3 = 1;
		int num = BattleStaticVar.hostTeam._0024uvC();
		int num2 = BattleStaticVar.hostTeam._0024vvC();
		m_powerValueText.text = $"{num.ToString()}/{num2.ToString()}";
		m_powerProgressBarImage.fillAmount = (float)num * 1f / (float)num2;
		if (p1)
		{
			m_switchModeState.SetToUIStateExtra("Single", p2: true);
			m_skillItem1.UpdateBaseInfo(p2, p2: true, p3);
		}
		m_skillItem1.UpdateDynamicInfo(num);
		ExpandOrShrinkUI(p1: false, p2: true, p1);
	}

	public void ShowAndUpdateInfo(bool p1)
	{
		BattleFaBaoHelper.DebugLogError("FaBaoSkillFunction ShowAndUpdateInfo isInit: " + p1);
		if (BattleHelper._0024fVb())
		{
			ShowAndUpdateInfoForFaBaoChallenge(p1);
			return;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_GDTribulation)
		{
			ShowAndUpdateInfoForGDTribulation(p1);
			return;
		}
		int unLockSlotCount = BattleFaBaoHelper.GetUnLockSlotCount();
		int p2 = BattleStaticVar.hostTeam._0024uvC();
		int num = BattleStaticVar.hostTeam._0024vvC();
		m_powerValueText.text = $"{p2.ToString()}/{num.ToString()}";
		m_starGroup.SetToUIStateExtra(p2.ToString());
		foreach (KeyValuePair<int, FaBaoSkillItemUIController> item in m_faBaoDic)
		{
			int key = item.Key;
			if (m_faBaoDic.TryGetValue(key, out var value))
			{
				bool p3 = BattleFaBaoHelper.TryGetFaBaoActorWithSlotId(key, out var p4);
				if (p1)
				{
					value.UpdateBaseInfo(p4, p3, unLockSlotCount);
				}
				value.UpdateDynamicInfo(p2);
			}
		}
		ExpandOrShrinkUI(p1: false, p2: true, p1);
	}

	public void ExpandOrShrinkUI(bool p1, bool p2 = false, bool p3 = true)
	{
		BattleFaBaoHelper.DebugLogError($"FaBaoSkillFunction.ExpandOrShrinkUI isExpand：{p1} {p2} {p3}");
		m_isExpand = p1;
		m_root.SetToUIStateExtra(p1 ? "Expand" : "Shrink", p2, p3);
		if (BattleHelper._0024fVb() || BattleStaticVar.battleType == BattleType.BattleType_GDTribulation)
		{
			m_skillItem1.ExpandOrShrinkUI(p1, p2, p3);
		}
		else
		{
			m_skillItem1.ExpandOrShrinkUI(p1, p2, p3);
			m_skillItem2.ExpandOrShrinkUI(p1, p2, p3);
			m_skillItem3.ExpandOrShrinkUI(p1, p2, p3);
		}
		if (!p1)
		{
			OnSkillLongPressEndCallBack();
		}
	}

	public void ShowOrCloseUI(bool p1, bool p2 = false, bool p3 = true)
	{
		m_isShow = p1;
		BattleFaBaoHelper.DebugLogError($"FaBaoSkillFunction.ShowOrCloseUI isShow：{p1} {p2} {p3}");
		m_mainUIState.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3);
	}

	private void OnExpandButtonClick(UIControllerBase p1)
	{
		if (BattleStaticVar.isHostTeamTrusteeship || Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			BattleFaBaoHelper.DebugLogError("BattleUITask.OnFaBaoSkillButtonClick 自动战斗、悔棋 锁定点击");
			return;
		}
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask != null && uITask.IsHaveForceActionActor)
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_SelectForceMoveActorTip);
			BattleActorInfo highestPriorityForceMoveActorInfo = Singleton<BattleModeHandler>.Instance.GetHighestPriorityForceMoveActorInfo();
			TipWindowUITask.ShowTipWindow(string.Format(format, (highestPriorityForceMoveActorInfo != null) ? highestPriorityForceMoveActorInfo.Name : ""));
			BattleFaBaoHelper.DebugLogError("BattleUITask.OnFaBaoSkillButtonClick 强制行动 锁定点击");
		}
		else
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.FaBaoSkillFunctionUIExpandButtonClick);
			ExpandOrShrinkUI(p1: true, p2: false, p3: false);
		}
	}

	private void OnClickSkillButton(BattleActorInfo p1, ISkill p2)
	{
		if (p2 != null)
		{
			Singleton<EventManager>.Instance._0024cOb(EventID.FaBaoSkillFunctionUISkillButtonClick, p1, p2);
		}
	}

	private void OnSkillLongPressBeginCallBack(IFaBaoActor p1, ISkill p2, BattleActorFaBao p3)
	{
		if (p2 == null)
		{
			return;
		}
		Debug.Log("[fabao] FaBaoSkillFunctionUIController.OnSkillLongPressBeginCallBack SkillID: " + p2._0024wtC());
		if ((bool)m_faBaoSkillDescCtrl && RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, Input.mousePosition, m_canvasCamera, out var localPoint))
		{
			if (p1 != null)
			{
				m_faBaoSkillDescCtrl.UpdateAndShowFaBaoSkillInfo(p1, p2, localPoint);
			}
			else if (p3 != null)
			{
				m_faBaoSkillDescCtrl.UpdateAndShowFaBaoSkillInfo(p3, p2, localPoint);
			}
		}
	}

	private void OnSkillLongPressEndCallBack()
	{
		BattleFaBaoHelper.DebugLogError("FaBaoSkillFunctionUIController.OnSkillLongPressEndCallBack");
		if (m_faBaoSkillDescCtrl != null)
		{
			m_faBaoSkillDescCtrl.ShowOrHideUI(p1: false);
		}
	}
}
