using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeUIControllerNew : UIControllerBase
{
	private InnerUpgardeInnersUIController m_innersCtrl;

	private InnerUpgradeLinesUIController m_linesCtrl;

	private int m_charId;

	private InnerPowerBranch m_selectBranch = InnerPowerBranch.InnerPowerBranch_Main;

	public Action ActionOnOneClickUpgradeBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_returnBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./ThreeButtonPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_inners;

	[AutoBind("./RecommendButtonBig", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recommendBtn;

	[AutoBind("./WuNeiPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_innerContentScroll;

	[AutoBind("./OneClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_oneClickUpgradeBtn;

	[AutoBind("./CurrencyGroup/YunDian/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_commonInnerPointText;

	[AutoBind("./CurrencyGroup/YunDian", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_commonInnerPointBtn;

	[AutoBind("./CurrencyGroup/LingYunStone/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_charInnerPointText;

	[AutoBind("./CurrencyGroup/LingYunStone", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_charInnerPointBtn;

	[AutoBind("./CurrencyGroup/ZhuanShu", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_zhuanshuInnerPointBtn;

	[AutoBind("./CurrencyGroup/ZhuanShu/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_zhuanshuInnerPointText;

	[AutoBind("./CurrencyGroup/ZhuanShu/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_zhuanshuInnerPointImg;

	[AutoBind("./WuNeiInnerInfoDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unitDummy;

	[AutoBind("./Prefabs/InnerItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_innerItemPrefab;

	[AutoBind("./Prefabs/Inner3CSkillPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_3cSkillItemPrefab;

	[AutoBind("./Prefabs/InnerItemActiveEffect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_innerItemActiveEffect;

	[AutoBind("./SwitchButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_charSwitchButton;

	public event Action<ENInnerPipeLineMaskType, object> EventOnItemClick;

	public event Action<InnerPowerBranch> EventOnBranchClick;

	public event Action<ItemInfo> EventOnNeedMaterialClick;

	public event Action EventOnBeginDrag;

	public event Action EventOnClickScrollBackground;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_innersCtrl = m_inners.AddComponent<InnerUpgardeInnersUIController>();
		m_innersCtrl.EventOnBranchClick += EventOnBranchBtnClickCb;
		m_linesCtrl = m_innerContentScroll.AddComponent<InnerUpgradeLinesUIController>();
		m_linesCtrl.EventOnItemClick += EventOnItemClickCb;
		m_linesCtrl.EventOnEndDrag += EventOnEndDragCb;
		m_linesCtrl.EventOnBeginDrag += EventOnBeginDragCb;
		m_linesCtrl.EventOnClickScrollBackground += EventOnClickScrollBackgroundCb;
		m_linesCtrl.SetLineItemPrefabs(m_innerItemPrefab, m_3cSkillItemPrefab, m_innerItemActiveEffect);
		m_charInnerPointBtn.onClick.AddListener(InnerPointBtnClick);
		m_commonInnerPointBtn.onClick.AddListener(CommonInnerPointBtnClick);
		m_zhuanshuInnerPointBtn.onClick.AddListener(InnerPointBtnClick);
		m_oneClickUpgradeBtn.AddClickListener(OnOneClickUpgradeBtnClick);
	}

	public void ShowState()
	{
		m_stateCtrl.SetToUIStateExtra("Show");
	}

	public void UpdateView(int p1, InnerPowerBranch p2, bool p3)
	{
		m_charId = p1;
		m_selectBranch = p2;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		m_charSwitchButton.SetActiveSafely(staticActor != null);
		m_charInnerPointText.SetTextSafely((staticActor != null) ? staticActor._0024And().ToString() : "0");
		m_commonInnerPointText.SetTextSafely(projectUPlayerContext.GamePlayer._0024wnD().ToString());
		m_innersCtrl.UpdateView(m_charId, m_selectBranch);
		m_linesCtrl.UpdateView(m_charId, p2, p3);
		if (SpecificMaterialUtility.HaveExclusiveInnerPowerMaterial(p1, out var p4, out var p5))
		{
			m_zhuanshuInnerPointBtn.SetActiveSafely(p2: true);
			if (p5.Length != 0)
			{
				m_zhuanshuInnerPointImg.SetSpriteSafely(UIUtility.GetItemIcon(p5[0], ItemType.ItemType_Item));
			}
			m_zhuanshuInnerPointText.SetTextSafely(p4);
		}
		else
		{
			m_zhuanshuInnerPointBtn.SetActiveSafely(p2: false);
		}
	}

	public void ShowActiveState(ConfigDataInnerPowerUnitInfo p1, Action p2 = null)
	{
		List<InnerUpgradeItemUIController> list = null;
		if ((bool)m_linesCtrl.m_main.ItemCtrls.Find((InnerUpgradeItemUIController innerUpgradeItemUIController) => innerUpgradeItemUIController.InnerInfo == p1))
		{
			list = m_linesCtrl.m_main.ItemCtrls;
		}
		else if ((bool)m_linesCtrl.m_branch1.ItemCtrls.Find((InnerUpgradeItemUIController innerUpgradeItemUIController) => innerUpgradeItemUIController.InnerInfo == p1))
		{
			list = m_linesCtrl.m_branch1.ItemCtrls;
		}
		else if ((bool)m_linesCtrl.m_branch2.ItemCtrls.Find((InnerUpgradeItemUIController innerUpgradeItemUIController) => innerUpgradeItemUIController.InnerInfo == p1))
		{
			list = m_linesCtrl.m_branch2.ItemCtrls;
		}
		if (list == null || p1 == null)
		{
			return;
		}
		List<UIPlayingEffectInfo> activeEffects = new List<UIPlayingEffectInfo>();
		List<UIPlayingEffectInfo> openEffects = new List<UIPlayingEffectInfo>();
		for (int num = 0; num < list.Count; num++)
		{
			if (!CharacterInnerUIUtil.IsInnerUnitLock(m_charId, list.get_Item(num).InnerInfo))
			{
				list.get_Item(num).GetActiveEffects(activeEffects);
				list.get_Item(num).GetOpenEffects(openEffects);
			}
		}
		List<UIPlayingEffectInfo> middleSkillEffects = new List<UIPlayingEffectInfo>();
		bool p3 = true;
		bool p4 = true;
		CharacterInnerUIUtil.GetInnerDSkillServerInfo(m_charId, m_linesCtrl.m_branch1.ItemCenterCtrl.InnerSkillInfo, out p4, out p3);
		if (p4)
		{
			m_linesCtrl.m_branch1.ItemCenterCtrl.GetActiveEffects(middleSkillEffects);
			m_linesCtrl.m_branch1.ItemCenterCtrl.GetOpenEffects(middleSkillEffects);
		}
		CharacterInnerUIUtil.GetInnerDSkillServerInfo(m_charId, m_linesCtrl.m_branch2.ItemCenterCtrl.InnerSkillInfo, out p4, out p3);
		if (p4)
		{
			m_linesCtrl.m_branch2.ItemCenterCtrl.GetActiveEffects(middleSkillEffects);
			m_linesCtrl.m_branch2.ItemCenterCtrl.GetOpenEffects(middleSkillEffects);
		}
		if (activeEffects.Count > 0)
		{
			PlayActiveEffect(activeEffects, UIProcess.ProcessExecMode.Parallel, () =>
			{
				PlayOpenState(openEffects);
				if (middleSkillEffects.Count > 0 && activeEffects.Count <= 2)
				{
					PlayDSkillEffect(middleSkillEffects, p2);
				}
				else if (p2 != null)
				{
					p2();
				}
			});
		}
		else if (p2 != null)
		{
			p2();
		}
	}

	private void PlayOpenState(List<UIPlayingEffectInfo> p1, Action p2 = null)
	{
		if (p1 == null || p1.Count <= 0)
		{
			if (p2 != null)
			{
				p2();
			}
			return;
		}
		UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, p1.ToArray()).Start((UIProcess uIProcess, bool flag) =>
		{
			if (p2 != null)
			{
				p2();
			}
		});
	}

	private void PlayDSkillEffect(List<UIPlayingEffectInfo> p1, Action p2 = null)
	{
		if (p1 != null && p1.Count > 0)
		{
			PlayActiveEffect(p1, UIProcess.ProcessExecMode.Serial, p2);
		}
		else
		{
			p2?.Invoke();
		}
	}

	private void PlayActiveEffect(List<UIPlayingEffectInfo> p1, UIProcess.ProcessExecMode p2, Action p3 = null)
	{
		AudioPlayUtility.PlaySoundIndependently("Play_ui_system01_yingling_wunei_sfx_01upgraded");
		UIProcessFactory.CreateCommonUIStateEffectProcess(p2, p1.ToArray()).Start((UIProcess uIProcess, bool flag) =>
		{
			AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.Sound, "Play_ui_system01_yingling_wunei_sfx_01upgraded");
			if (p3 != null)
			{
				p3();
			}
		});
	}

	public void ShowActiveStateAwaken(Action p1 = null)
	{
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		List<UIPlayingEffectInfo> openEffects = new List<UIPlayingEffectInfo>();
		m_linesCtrl.m_main.ItemAwakenCtrl.GetActiveEffects(list);
		m_linesCtrl.m_main.ItemAwakenCtrl.GetOpenEffects(openEffects);
		if (list.Count > 0)
		{
			PlayActiveEffect(list, UIProcess.ProcessExecMode.Parallel, () =>
			{
				PlayOpenState(openEffects);
				if (p1 != null)
				{
					p1();
				}
			});
		}
		else if (p1 != null)
		{
			p1();
		}
	}

	public void ShowActiveStateAwakenSkill(int p1, Action p2 = null)
	{
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		List<UIPlayingEffectInfo> openEffects = new List<UIPlayingEffectInfo>();
		m_linesCtrl.m_main.ItemAwakenCtrl.GetSkillActiveEffects(list, p1);
		m_linesCtrl.m_main.ItemAwakenCtrl.GetSkillOpenEffects(openEffects, p1);
		if (list.Count > 0)
		{
			PlayActiveEffect(list, UIProcess.ProcessExecMode.Parallel, () =>
			{
				PlayOpenState(openEffects);
				if (p2 != null)
				{
					p2();
				}
			});
		}
		else if (p2 != null)
		{
			p2();
		}
	}

	public void BeginDrag()
	{
		m_innersCtrl.FadeInOut(1);
		m_linesCtrl.CloseUnitInfo();
		CloseOneClickUpgradeBtn();
	}

	public void CloseUnitInfo()
	{
		m_innersCtrl.FadeInOut(0);
		m_linesCtrl.CloseUnitInfo();
		CloseOneClickUpgradeBtn();
	}

	public void OpenUnitInfo(ConfigDataInnerPowerUnitInfo p1, int p2 = 0)
	{
		m_innersCtrl.FadeInOut(2);
		m_linesCtrl.OpenUnitInfo(m_charId, p1, p2);
	}

	public void OpenUnitInfo(InnerPowerSkillInfo p1)
	{
		m_innersCtrl.FadeInOut(2);
		m_linesCtrl.OpenUnitInfo(m_charId, p1);
	}

	public void OpenReinforceUnitInfo()
	{
		m_innersCtrl.FadeInOut(2);
		m_linesCtrl.OpenReinforceUnitInfo();
	}

	public void TryShowOneClickUpgradeBtn()
	{
		int p;
		if (InnerFakeStaticActorHelper.HaveFakeActor)
		{
			m_oneClickUpgradeBtn.SetActiveSafely(p2: false);
		}
		else if (!GameStaticVar.gamePlayer._0024JoD(m_charId, 1, out p))
		{
			switch (p)
			{
			case 3212:
			case 11119:
				m_oneClickUpgradeBtn.SetActiveSafely(p2: false);
				break;
			case 3002:
				m_oneClickUpgradeBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal");
				break;
			default:
				m_oneClickUpgradeBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra("Gray");
				break;
			}
		}
		else
		{
			m_oneClickUpgradeBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal");
		}
	}

	public void CloseOneClickUpgradeBtn()
	{
		m_oneClickUpgradeBtn.SetActiveSafely(p2: false);
	}

	public void OpenOneClickUpgradeBtn()
	{
		m_oneClickUpgradeBtn.SetActiveSafely(p2: true);
	}

	private void OnOneClickUpgradeBtnClick()
	{
		if (ActionOnOneClickUpgradeBtnClick != null)
		{
			ActionOnOneClickUpgradeBtnClick();
		}
	}

	public void MoveToInnerItem(InnerPowerBranch p1, int p2, InnerMoveType p3)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IStaticActor staticActor = ((projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024snD(p2) : null);
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p2);
		if (configDataInnerPowerInfo != null && configDataInnerPowerInfo.Branch2Units.ContainsKey(p1))
		{
			CharacterInnerUIUtil.GetCurInnerLevel(p2, p1);
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ((staticActor != null) ? staticActor._0024yMd(p1) : configDataInnerPowerInfo.Branch2Units.get_Item(p1).get_Item(configDataInnerPowerInfo.Branch2Units.get_Item(p1).Count - 1));
			if (configDataInnerPowerUnitInfo != null)
			{
				m_linesCtrl.MoveToInnerItem(configDataInnerPowerUnitInfo, p2, p3, ScrollRect.MovementType.Clamped);
			}
		}
	}

	public void MoveToInnerItem(ConfigDataInnerPowerUnitInfo p1, int p2, InnerMoveType p3, ScrollRect.MovementType p4)
	{
		m_linesCtrl.MoveToInnerItem(p1, p2, p3, p4);
	}

	public void MoveToInnerItem(InnerPowerSkillInfo p1, int p2, InnerMoveType p3)
	{
		m_linesCtrl.MoveToInnerItem(p1, p2, p3, ScrollRect.MovementType.Unrestricted);
	}

	private void EventOnItemClickCb(ENInnerPipeLineMaskType p1, object p2)
	{
		if (EventOnItemClick != null && p2 != null)
		{
			EventOnItemClick(p1, p2);
		}
	}

	private void EventOnBranchBtnClickCb(InnerPowerBranch p1)
	{
		if (EventOnBranchClick != null)
		{
			EventOnBranchClick(p1);
		}
	}

	private void EventOnBeginDragCb()
	{
		if (EventOnBeginDrag != null)
		{
			EventOnBeginDrag();
		}
	}

	private void EventOnEndDragCb()
	{
		m_innersCtrl.FadeInOut(0);
	}

	private void EventOnClickScrollBackgroundCb()
	{
		if (EventOnClickScrollBackground != null)
		{
			EventOnClickScrollBackground();
		}
	}

	private void InnerPointBtnClick()
	{
		if (EventOnNeedMaterialClick != null)
		{
			EventOnNeedMaterialClick(CharacterInnerUIUtil.GetInnerPointItemInfo());
		}
	}

	private void CommonInnerPointBtnClick()
	{
		if (EventOnNeedMaterialClick != null)
		{
			EventOnNeedMaterialClick(CharacterInnerUIUtil.GetCommonInnerPointItemInfo());
		}
	}
}
