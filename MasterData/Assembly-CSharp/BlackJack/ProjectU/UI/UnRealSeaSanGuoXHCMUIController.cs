using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaSanGuoXHCMUIController : UIControllerBase
{
	public Action<int, int> EventOnBattleButtonClick;

	private PlayerCurrencyUIController m_currencyCtrl;

	private List<UnRealSeaSanGuoXHCMLevelPanelUIController> m_sectionCtrlList = new List<UnRealSeaSanGuoXHCMLevelPanelUIController>();

	private List<CommonUIStateController> m_lineCtrlList = new List<CommonUIStateController>();

	private UnRealSeaStarBonusUICtrl m_bonusCtrl;

	private int m_curSelectSeaInfoId = -1;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currGameObj;

	[AutoBind("./BottomGroup/RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bonusObj;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./MapScrollView/CloseBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeDetailBtn;

	[AutoBind("./TitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./RightButtonGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bossBtn;

	[AutoBind("./RightButtonGroup/EntryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gameBtn;

	[AutoBind("./RightButtonGroup/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeBtn;

	[AutoBind("./MapScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_sectionContent;

	[AutoBind("./MapScrollView/Viewport/Content/BGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sectionParent;

	[AutoBind("./MapScrollView/Viewport/Content/BGGroup/LineGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sectionLineParent;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_sectionPrefabParent;

	[AutoBind("./Prefab/WayPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sectionPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_currGameObj);
		m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		if (GameStaticVar.gamePlayer != null)
		{
			GameStaticVar.gamePlayer._0024lod(PlayerContext_OnEnergyChange);
		}
		m_bonusCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaStarBonusUICtrl>(m_bonusObj);
		for (int num = m_sectionParent.transform.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject = m_sectionParent.transform.GetChild(num).gameObject;
			if (gameObject.name.StartsWith("Dummy"))
			{
				UnRealSeaSanGuoXHCMLevelPanelUIController unRealSeaSanGuoXHCMLevelPanelUIController = GameObjectUtility.AddControllerToGameObject<UnRealSeaSanGuoXHCMLevelPanelUIController>(GameObjectUtility.CreateObject(m_sectionPrefab, gameObject.transform));
				unRealSeaSanGuoXHCMLevelPanelUIController.EventOnBattleButtonClick = (Action<int, int>)Delegate.Combine(unRealSeaSanGuoXHCMLevelPanelUIController.EventOnBattleButtonClick, new Action<int, int>(OnBattleButtonClick));
				unRealSeaSanGuoXHCMLevelPanelUIController.EventOnSectionButtonClick = (Action<int>)Delegate.Combine(unRealSeaSanGuoXHCMLevelPanelUIController.EventOnSectionButtonClick, new Action<int>(OnSectionBtnClick));
				m_sectionCtrlList.Add(unRealSeaSanGuoXHCMLevelPanelUIController);
			}
		}
		for (int i = 0; i < m_sectionLineParent.transform.childCount; i++)
		{
			CommonUIStateController component = m_sectionLineParent.transform.GetChild(i).gameObject.GetComponent<CommonUIStateController>();
			m_lineCtrlList.Add(component);
		}
		m_closeDetailBtn.AddClickListener(() =>
		{
			CloseDetailPanel();
		});
	}

	public override void Clear()
	{
		if (GameStaticVar.gamePlayer != null)
		{
			GameStaticVar.gamePlayer._0024Lod(PlayerContext_OnEnergyChange);
		}
		base.Clear();
	}

	private void PlayerContext_OnEnergyChange(int _1, int _1)
	{
		m_currencyCtrl.UpdatePlayerResource();
	}

	public UIProcess GetShowUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", _1: false, _1));
	}

	public UIProcess GetCloseUIProcess(bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", _1));
	}

	public void UpdateInfo(int _1, int _1, List<UnRealSeaSanGuoXHCMChapterInfo> _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		if (configDataUnrealSeaSetting == null)
		{
			return;
		}
		m_bonusCtrl.Show(configDataUnrealSeaSetting);
		for (int i = 0; i < m_sectionCtrlList.Count; i++)
		{
			UnRealSeaSanGuoXHCMLevelPanelUIController unRealSeaSanGuoXHCMLevelPanelUIController = m_sectionCtrlList.get_Item(i);
			if (i < _1.Count)
			{
				unRealSeaSanGuoXHCMLevelPanelUIController.gameObject.SetActiveSafely(_1: true);
				unRealSeaSanGuoXHCMLevelPanelUIController.UpdateLevel(_1, i + 1, _1.get_Item(i));
				if (i < m_lineCtrlList.Count)
				{
					m_lineCtrlList.get_Item(i).SetToUIStateExtra(_1.get_Item(i).IsCompletedEx ? "Light" : "Dark");
				}
			}
			else
			{
				unRealSeaSanGuoXHCMLevelPanelUIController.gameObject.SetActiveSafely(_1: false);
			}
		}
		for (int j = 0; j < m_lineCtrlList.Count; j++)
		{
			if (j >= _1.Count)
			{
				m_lineCtrlList.get_Item(j).SetActiveSafely(_1: false);
			}
		}
		CloseDetailPanel(_1: true);
		OnSectionBtnClick(_1);
		UnRealSeaSanGuoXHCMLevelPanelUIController sectionCtrlBySeaInfoId = GetSectionCtrlBySeaInfoId(_1);
		if (!(sectionCtrlBySeaInfoId != null))
		{
			return;
		}
		RectTransform component = sectionCtrlBySeaInfoId.GetComponent<RectTransform>();
		if (!(component != null))
		{
			return;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_sectionContent);
		RectTransform component2 = m_sectionContent.parent.GetComponent<RectTransform>();
		if (component2 != null)
		{
			Vector3 position = component.position;
			float num = component2.InverseTransformPoint(position).x - component2.rect.center.x;
			float value = m_sectionContent.anchoredPosition.x - num;
			float width = m_sectionContent.rect.width;
			float width2 = component2.rect.width;
			float num2 = m_sectionContent.pivot.x * width;
			float num3 = num2;
			float num4 = 0f - (width - width2) + num2;
			if (num4 > num3)
			{
				num4 = num3;
			}
			value = Mathf.Clamp(value, num4, num3);
			m_sectionContent.anchoredPosition = new Vector2(value, m_sectionContent.anchoredPosition.y);
		}
	}

	private void CloseDetailPanel(bool _1 = false)
	{
		UnRealSeaSanGuoXHCMLevelPanelUIController sectionCtrlBySeaInfoId = GetSectionCtrlBySeaInfoId(m_curSelectSeaInfoId);
		m_curSelectSeaInfoId = -1;
		if (sectionCtrlBySeaInfoId != null)
		{
			sectionCtrlBySeaInfoId.ShowLevelDetail(_1: false, _1);
		}
	}

	private void OnSectionBtnClick(int _1)
	{
		if (m_curSelectSeaInfoId != _1)
		{
			UnRealSeaSanGuoXHCMLevelPanelUIController sectionCtrlBySeaInfoId = GetSectionCtrlBySeaInfoId(m_curSelectSeaInfoId);
			if (sectionCtrlBySeaInfoId != null)
			{
				sectionCtrlBySeaInfoId.ShowLevelDetail(false, false);
			}
			m_curSelectSeaInfoId = _1;
			UnRealSeaSanGuoXHCMLevelPanelUIController sectionCtrlBySeaInfoId2 = GetSectionCtrlBySeaInfoId(_1);
			if (sectionCtrlBySeaInfoId2 != null)
			{
				sectionCtrlBySeaInfoId2.ShowLevelDetail(true, false);
			}
		}
	}

	private void OnBattleButtonClick(int _1, int _1)
	{
		EventOnBattleButtonClick?.Invoke(_1, _1);
	}

	private UnRealSeaSanGuoXHCMLevelPanelUIController GetSectionCtrlBySeaInfoId(int _1)
	{
		foreach (UnRealSeaSanGuoXHCMLevelPanelUIController sectionCtrl in m_sectionCtrlList)
		{
			if (sectionCtrl.gameObject.activeSelf && sectionCtrl.SeaInfoCnf != null && sectionCtrl.SeaInfoCnf.ID == _1)
			{
				return sectionCtrl;
			}
		}
		return null;
	}
}
