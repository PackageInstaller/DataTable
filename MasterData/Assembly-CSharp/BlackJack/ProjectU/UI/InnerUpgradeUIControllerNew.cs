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

	public void UpdateView(int _1, InnerPowerBranch _1, bool _1)
	{
		m_charId = _1;
		m_selectBranch = _1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		m_charSwitchButton.SetActiveSafely(staticActor != null);
		m_charInnerPointText.SetTextSafely((staticActor != null) ? staticActor._0024whd().ToString() : "0");
		m_commonInnerPointText.SetTextSafely(projectUPlayerContext.GamePlayer._0024ehD().ToString());
		m_innersCtrl.UpdateView(m_charId, m_selectBranch);
		m_linesCtrl.UpdateView(m_charId, _1, _1);
		if (SpecificMaterialUtility.HaveExclusiveInnerPowerMaterial(_1, out var _2, out var _3))
		{
			m_zhuanshuInnerPointBtn.SetActiveSafely(_1: true);
			if (_3.Length != 0)
			{
				m_zhuanshuInnerPointImg.SetSpriteSafely(UIUtility.GetItemIcon(_3[0], ItemType.ItemType_Item));
			}
			m_zhuanshuInnerPointText.SetTextSafely(_2);
		}
		else
		{
			m_zhuanshuInnerPointBtn.SetActiveSafely(_1: false);
		}
	}

	public void ShowActiveState(ConfigDataInnerPowerUnitInfo _1, Action _1 = null)
	{
		List<InnerUpgradeItemUIController> list = null;
		if ((bool)m_linesCtrl.m_main.ItemCtrls.Find((InnerUpgradeItemUIController innerUpgradeItemUIController) => innerUpgradeItemUIController.InnerInfo == _1))
		{
			list = m_linesCtrl.m_main.ItemCtrls;
		}
		else if ((bool)m_linesCtrl.m_branch1.ItemCtrls.Find((InnerUpgradeItemUIController innerUpgradeItemUIController) => innerUpgradeItemUIController.InnerInfo == _1))
		{
			list = m_linesCtrl.m_branch1.ItemCtrls;
		}
		else if ((bool)m_linesCtrl.m_branch2.ItemCtrls.Find((InnerUpgradeItemUIController innerUpgradeItemUIController) => innerUpgradeItemUIController.InnerInfo == _1))
		{
			list = m_linesCtrl.m_branch2.ItemCtrls;
		}
		if (list == null || _1 == null)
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
		bool _2 = true;
		bool _3 = true;
		CharacterInnerUIUtil.GetInnerDSkillServerInfo(m_charId, m_linesCtrl.m_branch1.ItemCenterCtrl.InnerSkillInfo, out _3, out _2);
		if (_3)
		{
			m_linesCtrl.m_branch1.ItemCenterCtrl.GetActiveEffects(middleSkillEffects);
			m_linesCtrl.m_branch1.ItemCenterCtrl.GetOpenEffects(middleSkillEffects);
		}
		CharacterInnerUIUtil.GetInnerDSkillServerInfo(m_charId, m_linesCtrl.m_branch2.ItemCenterCtrl.InnerSkillInfo, out _3, out _2);
		if (_3)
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
					PlayDSkillEffect(middleSkillEffects, _1);
				}
				else if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	private void PlayOpenState(List<UIPlayingEffectInfo> _1, Action _1 = null)
	{
		if (_1 == null || _1.Count <= 0)
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, _1.ToArray()).Start(delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void PlayDSkillEffect(List<UIPlayingEffectInfo> _1, Action _1 = null)
	{
		if (_1 != null && _1.Count > 0)
		{
			PlayActiveEffect(_1, UIProcess.ProcessExecMode.Serial, _1);
		}
		else
		{
			_1?.Invoke();
		}
	}

	private void PlayActiveEffect(List<UIPlayingEffectInfo> _1, UIProcess.ProcessExecMode _1, Action _1 = null)
	{
		AudioPlayUtility.PlaySoundIndependently("Play_ui_system01_yingling_wunei_sfx_01upgraded");
		UIProcessFactory.CreateCommonUIStateEffectProcess(_1, _1.ToArray()).Start(delegate
		{
			AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.Sound, "Play_ui_system01_yingling_wunei_sfx_01upgraded");
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void ShowActiveStateAwaken(Action _1 = null)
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
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	public void ShowActiveStateAwakenSkill(int _1, Action _1 = null)
	{
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		List<UIPlayingEffectInfo> openEffects = new List<UIPlayingEffectInfo>();
		m_linesCtrl.m_main.ItemAwakenCtrl.GetSkillActiveEffects(list, _1);
		m_linesCtrl.m_main.ItemAwakenCtrl.GetSkillOpenEffects(openEffects, _1);
		if (list.Count > 0)
		{
			PlayActiveEffect(list, UIProcess.ProcessExecMode.Parallel, () =>
			{
				PlayOpenState(openEffects);
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (_1 != null)
		{
			_1();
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

	public void OpenUnitInfo(ConfigDataInnerPowerUnitInfo _1, int _1 = 0)
	{
		m_innersCtrl.FadeInOut(2);
		m_linesCtrl.OpenUnitInfo(m_charId, _1, _1);
	}

	public void OpenUnitInfo(InnerPowerSkillInfo _1)
	{
		m_innersCtrl.FadeInOut(2);
		m_linesCtrl.OpenUnitInfo(m_charId, _1);
	}

	public void OpenReinforceUnitInfo()
	{
		m_innersCtrl.FadeInOut(2);
		m_linesCtrl.OpenReinforceUnitInfo();
	}

	public void TryShowOneClickUpgradeBtn()
	{
		int ;
		if (InnerFakeStaticActorHelper.HaveFakeActor)
		{
			m_oneClickUpgradeBtn.SetActiveSafely(_1: false);
		}
		else if (!GameStaticVar.gamePlayer._0024RHD(m_charId, 1, out ))
		{
			switch ()
			{
			case 3212:
			case 11119:
				m_oneClickUpgradeBtn.SetActiveSafely(_1: false);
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
		m_oneClickUpgradeBtn.SetActiveSafely(_1: false);
	}

	public void OpenOneClickUpgradeBtn()
	{
		m_oneClickUpgradeBtn.SetActiveSafely(_1: true);
	}

	private void OnOneClickUpgradeBtnClick()
	{
		if (ActionOnOneClickUpgradeBtnClick != null)
		{
			ActionOnOneClickUpgradeBtnClick();
		}
	}

	public void MoveToInnerItem(InnerPowerBranch _1, int _1, InnerMoveType _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IStaticActor staticActor = ((projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024ahD(_1) : null);
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo != null && configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			CharacterInnerUIUtil.GetCurInnerLevel(_1, _1);
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ((staticActor != null) ? staticActor._0024Thd(_1) : configDataInnerPowerInfo.Branch2Units.get_Item(_1).get_Item(configDataInnerPowerInfo.Branch2Units.get_Item(_1).Count - 1));
			if (configDataInnerPowerUnitInfo != null)
			{
				m_linesCtrl.MoveToInnerItem(configDataInnerPowerUnitInfo, _1, _1, ScrollRect.MovementType.Clamped);
			}
		}
	}

	public void MoveToInnerItem(ConfigDataInnerPowerUnitInfo _1, int _1, InnerMoveType _1, ScrollRect.MovementType _1)
	{
		m_linesCtrl.MoveToInnerItem(_1, _1, _1, _1);
	}

	public void MoveToInnerItem(InnerPowerSkillInfo _1, int _1, InnerMoveType _1)
	{
		m_linesCtrl.MoveToInnerItem(_1, _1, _1, ScrollRect.MovementType.Unrestricted);
	}

	private void EventOnItemClickCb(ENInnerPipeLineMaskType _1, object _1)
	{
		if (EventOnItemClick != null && _1 != null)
		{
			EventOnItemClick(_1, _1);
		}
	}

	private void EventOnBranchBtnClickCb(InnerPowerBranch _1)
	{
		if (EventOnBranchClick != null)
		{
			EventOnBranchClick(_1);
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
