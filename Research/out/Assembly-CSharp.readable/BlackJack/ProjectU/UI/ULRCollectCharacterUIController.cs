using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectCharacterUIController : UIControllerBase
{
	private int m_boxId;

	private int m_storyId;

	private int m_activityId;

	private int m_unrealSeaId;

	private int m_gaidenLevelId;

	private GameObjectPool<ULRCollectLevelItemUICtrl> m_levelPool = new GameObjectPool<ULRCollectLevelItemUICtrl>();

	private List<ULRCollectLevelItemUICtrl> m_levelItemList = new List<ULRCollectLevelItemUICtrl>();

	private ULRCollectLevelItemUICtrl m_gaidenLevelItemCtrl;

	private CommonCurrencyItemsUIController m_currencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Book", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_pageStateCtrl;

	[AutoBind("./Book/Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_acticityNameText;

	[AutoBind("./Book/Detail1/Left", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reviewObj;

	[AutoBind("./Book/Detail/Character", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Book/Detail1/Right/ViewPort/DetailGroup/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelRoot;

	[AutoBind("./Book/Detail1/Right/ViewPort/DetailGroup/LevelGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelObj;

	[AutoBind("./Book/Detail2/Right/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gaidenLevelRoot;

	[AutoBind("./Book/Detail2/Right/HeroItem/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_gaidenImage;

	[AutoBind("./Book/Detail2/Right/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gaidenText;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyRoot;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Book/PageButton1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pageTurnButton1;

	[AutoBind("./Book/PageButton2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pageTurnButton2;

	[AutoBind("./Book/Detail1/Right/ViewPort/DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_content;

	[AutoBind("./Book/Detail1/Right/ViewPort", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_viewport;

	[AutoBind("./Book/Detail1/Right/ViewPort/DetailGroup/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_layout;

	public event Action<bool, int, int, int> EventOnLevelItemFightButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_currencyRoot);
		m_currencyCtrl.Init(0, null);
		GameObjectUtility.AddControllerToGameObject<ULRCollectLevelItemUICtrl>(m_levelObj);
		m_gaidenLevelItemCtrl = GameObjectUtility.AddControllerToGameObject<ULRCollectLevelItemUICtrl>(m_gaidenLevelRoot);
		m_gaidenLevelItemCtrl.Init(p1: false);
		ULRCollectLevelItemUICtrl gaidenLevelItemCtrl = m_gaidenLevelItemCtrl;
		gaidenLevelItemCtrl.EventOnFightButtonClick = (Action<bool, int, int, int>)Delegate.Combine(gaidenLevelItemCtrl.EventOnFightButtonClick, new Action<bool, int, int, int>(OnFightButtonClick));
		m_levelObj.SetActiveSafely(p2: false);
		m_levelPool.Setup(m_levelObj, m_levelRoot);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public UIProcess GetPageTurnUIProcess(bool p1 = false)
	{
		UIStateDesc currentUIState = m_pageStateCtrl.GetCurrentUIState();
		string p2 = ((currentUIState.StateName == "Detail1Stay" || currentUIState.StateName == "2TO1") ? "1TO2" : "2TO1");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_pageStateCtrl, p2, p1, p4: true));
	}

	public void InitPanel(int p1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p1);
		if (configDataUnrealSeaLevelInfo != null && configDataUnrealSeaLevelInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_ULRBox)
		{
			m_pageStateCtrl.SetToUIStateExtra("Detail2Stay");
			return;
		}
		m_pageStateCtrl.SetToUIStateExtra("Detail1Stay");
		ULRCollectLevelItemUICtrl uLRCollectLevelItemUICtrl = null;
		foreach (ULRCollectLevelItemUICtrl levelItem in m_levelItemList)
		{
			if (levelItem.LevelId == p1 && levelItem.LevelId != 0)
			{
				uLRCollectLevelItemUICtrl = levelItem;
				break;
			}
		}
		if (uLRCollectLevelItemUICtrl != null)
		{
			LayoutElement component = uLRCollectLevelItemUICtrl.GetComponent<LayoutElement>();
			int num = m_levelItemList.IndexOf(uLRCollectLevelItemUICtrl);
			float num2 = (float)m_layout.padding.top + (float)num * (component.preferredHeight + m_layout.spacing) - m_layout.spacing;
			float num3 = (float)m_layout.padding.top + (float)m_levelItemList.Count * (component.preferredHeight + m_layout.spacing) - m_layout.spacing + (float)m_layout.padding.bottom;
			if (num3 - num2 < m_viewport.rect.height)
			{
				num2 = num3 - m_viewport.rect.width;
			}
			Vector2 anchoredPosition = m_content.anchoredPosition;
			anchoredPosition.y = num2;
			m_content.anchoredPosition = anchoredPosition;
		}
	}

	public void UpdatePanel(int p1, int p2, int p3, int p4)
	{
		m_boxId = p1;
		m_storyId = p2;
		m_unrealSeaId = p4;
		m_activityId = p3;
		m_currencyCtrl.Refresh();
		UpdateLevelList();
		ConfigDataULRBoxStoryInfo configDataULRBoxStoryInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxStoryInfo(p2);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p4);
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(configDataUnrealSeaSetting.ActivityID);
		m_reviewObj.SetActiveSafely(iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()));
		m_image.sprite = AssetUtility.GetSprite(configDataULRBoxStoryInfo.Asset);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataULRBoxStoryInfo.CharId);
		if (configDataCharacterInfo != null)
		{
			m_gaidenImage.sprite = UIUtility.GetHeadIconWithSkin(configDataCharacterInfo.ID);
			m_acticityNameText.SetTextSafely(configDataUnrealSeaSetting.Name);
			m_gaidenText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ULRGaidenTip), configDataCharacterInfo.Name));
		}
	}

	private void UpdateLevelList()
	{
		m_levelPool.Deactive();
		m_levelItemList.Clear();
		m_gaidenLevelItemCtrl.SetActiveSafely(p2: false);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_unrealSeaId);
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
			if (configDataUnrealSeaInfo == null)
			{
				continue;
			}
			if (configDataUnrealSeaInfo.BattleSectionId != 0)
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
				for (ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next))
				{
					if (configDataUnrealSeaLevelInfo.ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_ULRBox)
					{
						bool p = false;
						ULRCollectLevelItemUICtrl uLRCollectLevelItemUICtrl = m_levelPool.Allocate(out p);
						if (p)
						{
							uLRCollectLevelItemUICtrl.Init(p1: false);
							uLRCollectLevelItemUICtrl.EventOnFightButtonClick = (Action<bool, int, int, int>)Delegate.Combine(uLRCollectLevelItemUICtrl.EventOnFightButtonClick, new Action<bool, int, int, int>(OnFightButtonClick));
						}
						uLRCollectLevelItemUICtrl.UpdateBattleSectionLevelItem(m_boxId, m_activityId, configDataUnrealSeaInfo.ID, configDataUnrealSeaBattleSectionInfo.ID, configDataUnrealSeaLevelInfo.ID);
						m_levelItemList.Add(uLRCollectLevelItemUICtrl);
					}
					else if (m_gaidenLevelItemCtrl != null)
					{
						m_gaidenLevelItemCtrl.SetActiveSafely(p2: true);
						m_gaidenLevelItemCtrl.UpdateBattleSectionLevelItem(m_boxId, m_activityId, configDataUnrealSeaInfo.ID, configDataUnrealSeaBattleSectionInfo.ID, configDataUnrealSeaLevelInfo.ID, p6: true);
					}
				}
			}
			else if (configDataUnrealSeaInfo.DialogSectionId != 0)
			{
				bool p2 = false;
				ULRCollectLevelItemUICtrl uLRCollectLevelItemUICtrl2 = m_levelPool.Allocate(out p2);
				if (p2)
				{
					uLRCollectLevelItemUICtrl2.Init(p1: false);
				}
				uLRCollectLevelItemUICtrl2.UpdateDialogSectionItem(m_boxId, m_activityId, configDataUnrealSeaInfo.ID, configDataUnrealSeaInfo.DialogSectionId);
				m_levelItemList.Add(uLRCollectLevelItemUICtrl2);
			}
		}
	}

	private void OnFightButtonClick(bool p1, int p2, int p3, int p4)
	{
		if (EventOnLevelItemFightButtonClick != null)
		{
			EventOnLevelItemFightButtonClick(p1, p2, p3, p4);
		}
	}
}
