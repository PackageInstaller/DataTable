using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterLifeController : UIControllerBase
{
	private int m_viewType;

	private CharacterShowInfo m_characterInfo;

	private List<ConfigDataCharacterPerformanceInfo> m_characterPerformanceInfoList = new List<ConfigDataCharacterPerformanceInfo>();

	private GameObjectPool<CharacterLifeItemController> m_itemTextPools;

	private GameObjectPool<CharacterLifeItemController> m_itemVoicePools;

	[AutoBind("./LiftDescPanel", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_descStateCtrl;

	[AutoBind("./LiftDescPanel/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeDescPanel;

	[AutoBind("./LiftDescPanel/Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descTitle;

	[AutoBind("./LiftDescPanel/Detail/Viewport/Group/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descDesc;

	[AutoBind("./LiftDescPanel/Detail/Viewport/Group", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_descContent;

	[AutoBind("./LiftDescPanel/Detail/Log/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_smallTitle;

	[AutoBind("./Margin/HeroDetailPanel/LiftPanel/TopButtonGroup/LifeButton", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx LifeButton;

	[AutoBind("./Margin/HeroDetailPanel/LiftPanel/TopButtonGroup/LanguageButton", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx LanguageButton;

	[AutoBind("./Margin/HeroDetailPanel/LiftPanel/InfoList/LifeListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject LifeContent;

	[AutoBind("./Margin/HeroDetailPanel/LiftPanel/InfoList/LifeListScrollView/Viewport/Content/Introdution", AutoBindAttribute.InitState.NotInit, false)]
	private Transform LifeIntroduce;

	[AutoBind("./Margin/HeroDetailPanel/LiftPanel/InfoList/LifeListScrollView/Viewport/Content/LifeItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject LifeItem;

	[AutoBind("./Margin/HeroDetailPanel/LiftPanel/InfoList/LanguageListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject LanguageContent;

	[AutoBind("./Margin/HeroDetailPanel/LiftPanel/InfoList/LanguageListScrollView/Viewport/Content/LifeItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject LanguageItem;

	public event Action<ConfigDataCharacterPerformanceInfo> EventOnVoiceClick;

	protected override void OnBindFiledsCompleted()
	{
		m_itemTextPools = new GameObjectPool<CharacterLifeItemController>();
		m_itemTextPools.Setup(LifeItem, LifeContent);
		m_itemVoicePools = new GameObjectPool<CharacterLifeItemController>();
		m_itemVoicePools.Setup(LanguageItem, LanguageContent);
		SetToggleValueChangedListener("LifeButton", (UIControllerBase uIControllerBase, bool flag) =>
		{
			if (flag)
			{
				ShowLifeTextView();
			}
		});
		SetToggleValueChangedListener("LanguageButton", (UIControllerBase uIControllerBase, bool flag) =>
		{
			if (flag)
			{
				ShowLifeVoiceView();
			}
		});
		SetButtonClickListener("m_closeDescPanel", delegate
		{
			m_descStateCtrl.SetToUIStateExtra("Close");
		});
		base.OnBindFiledsCompleted();
	}

	public void CloseDesc()
	{
		m_descStateCtrl.SetActiveSafely(_1: false);
	}

	public void UpdateView(CharacterShowInfo _1)
	{
		if (_1 != null && _1.m_info != null)
		{
			m_characterInfo = _1;
			if (m_viewType == 0)
			{
				ShowLifeTextView();
			}
			else
			{
				ShowLifeVoiceView();
			}
		}
	}

	private void ShowLifeTextView()
	{
		m_viewType = 0;
		Vector2 anchoredPosition = LifeContent.GetComponent<RectTransform>().anchoredPosition;
		LifeContent.GetComponent<RectTransform>().anchoredPosition = new Vector2(anchoredPosition.x, 0f);
		List<ConfigDataCharacterLifeData> charLife = m_characterInfo.charLife;
		GameObjectUtility.SetGameObjectChildrenActiveCount(LifeContent, 0);
		ConfigDataCharacterIntroduction configDataCharacterIntroduction = ConfigDataLoader.Instance.GetConfigDataCharacterIntroduction(m_characterInfo.m_confInfo.ID);
		LifeIntroduce.SetActiveSafely(_1: true);
		LifeIntroduce.Find("LockGroup/Text").GetComponent<Text>().text = ((configDataCharacterIntroduction != null) ? ConfigDataUtils._0024kGb(configDataCharacterIntroduction.ContentStrKey) : string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterLifeNoIntroduce), m_characterInfo.m_confInfo.ID));
		bool  = false;
		for (int i = 0; i < charLife.Count; i++)
		{
			CharacterLifeItemController characterLifeItemController = m_itemTextPools.Allocate(out );
			characterLifeItemController.UpdateView(m_characterInfo, charLife.get_Item(i));
			if ()
			{
				characterLifeItemController.EventOnTextItemClick += LifeItemClickCb;
			}
		}
	}

	private void ShowLifeVoiceView()
	{
		m_viewType = 1;
		Vector2 anchoredPosition = LanguageContent.GetComponent<RectTransform>().anchoredPosition;
		LanguageContent.GetComponent<RectTransform>().anchoredPosition = new Vector2(anchoredPosition.x, 0f);
		ConfigDataCharacterShowInfo characterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_characterInfo.m_confInfo.ID).GetCharacterShowInfo();
		if (characterShowInfo == null)
		{
			Debug.LogError("In UpdatePerformatceInfo , Character info is null !");
			return;
		}
		int voicePerfermanceId = characterShowInfo.VoicePerfermanceId;
		ConfigDataPerformanceInfo configDataPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataPerformanceInfo(voicePerfermanceId);
		if (configDataPerformanceInfo == null || configDataPerformanceInfo.CharacterPerformances_ID.Count == 0)
		{
			return;
		}
		m_characterPerformanceInfoList.Clear();
		foreach (int item in configDataPerformanceInfo.CharacterPerformances_ID)
		{
			ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(item);
			if (configDataCharacterPerformanceInfo != null)
			{
				m_characterPerformanceInfoList.Add(configDataCharacterPerformanceInfo);
			}
		}
		m_characterPerformanceInfoList.Sort((ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo2, ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo3) =>
		{
			int num2 = configDataCharacterPerformanceInfo2.ID - configDataCharacterPerformanceInfo3.ID;
			bool flag = GameStaticVar.gamePlayer._0024kkD(configDataCharacterPerformanceInfo2.UnlockValue, out var _2);
			bool flag2 = GameStaticVar.gamePlayer._0024kkD(configDataCharacterPerformanceInfo3.UnlockValue, out _2);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			ConditionType conditionType = ((configDataCharacterPerformanceInfo2.UnlockValue.Count > 0) ? configDataCharacterPerformanceInfo2.UnlockValue.get_Item(0).CondType : ConditionType.ConditionType_Unknow);
			ConditionType conditionType2 = ((configDataCharacterPerformanceInfo3.UnlockValue.Count > 0) ? configDataCharacterPerformanceInfo3.UnlockValue.get_Item(0).CondType : ConditionType.ConditionType_Unknow);
			if (conditionType != conditionType2)
			{
				return conditionType - conditionType2;
			}
			int num3 = ((configDataCharacterPerformanceInfo2.UnlockValue.Count > 0) ? configDataCharacterPerformanceInfo2.UnlockValue.get_Item(0).P2 : 0);
			int num4 = ((configDataCharacterPerformanceInfo3.UnlockValue.Count > 0) ? configDataCharacterPerformanceInfo3.UnlockValue.get_Item(0).P2 : 0);
			return (num3 - num4) * 100 + num2;
		});
		GameObjectUtility.SetGameObjectChildrenActiveCount(LanguageContent, 0);
		bool  = false;
		for (int num = 0; num < m_characterPerformanceInfoList.Count; num++)
		{
			CharacterLifeItemController characterLifeItemController = m_itemVoicePools.Allocate(out );
			characterLifeItemController.UpdateView(m_characterInfo, m_characterPerformanceInfoList.get_Item(num), num);
			if ()
			{
				characterLifeItemController.EventOnVoiceItemClick += VoiceItemClickCb;
			}
		}
	}

	private void LifeItemClickCb(ConfigDataCharacterLifeData _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && _1 != null && projectUPlayerContext.GamePlayer._0024kkD(_1.UnlockValue, out var _))
		{
			CharacterLifeRedMarkUtil.SetHaveReaded(_1);
			m_descStateCtrl.SetToUIStateExtra("Show");
			m_descContent.anchoredPosition = Vector2.zero;
			m_descTitle.text = ConfigDataUtils._0024kGb(_1.TitleStrKey);
			m_descDesc.text = ConfigDataUtils._0024kGb(_1.ContentStrKey);
			m_smallTitle.text = ConfigDataUtils._0024kGb(_1.SmallTitleStrKey);
		}
	}

	private void VoiceItemClickCb(ConfigDataCharacterPerformanceInfo _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && _1 != null && projectUPlayerContext.GamePlayer._0024kkD(_1.UnlockValue, out var _))
		{
			CharacterLifeRedMarkUtil.SetHaveReaded(_1);
			if (EventOnVoiceClick != null)
			{
				EventOnVoiceClick(_1);
			}
		}
	}
}
