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

public class CelebrifyStoryPlayingUICtrl : UIControllerBase
{
	private CelebrityStoryEntryInfo m_entryInfo;

	public GameObjectPool<CelebrifyStoryEventDescItem> m_eventDescIetmPool = new GameObjectPool<CelebrifyStoryEventDescItem>();

	public int m_bgImageId;

	public int m_spineId;

	public bool m_isEnd;

	public bool m_isGoodEnd = true;

	public int m_lastEventId = -1;

	public int m_lastEventCount = -1;

	public int m_testEventId = -1;

	public Dictionary<int, string> m_eventDescDict = new Dictionary<int, string>();

	private Dictionary<int, string> m_eventEffectDescDict = new Dictionary<int, string>();

	public Dictionary<int, int> m_oldProps;

	private Dictionary<CelebrifyStoryOriginPropType, CommonUIStateController> m_decorationShowStateList;

	private Dictionary<CelebrifyStoryOriginPropType, CommonUIStateController> m_decorationRarityStateList;

	public static readonly List<CelebrifyStoryOriginPropType> m_decorationTypeList = new List<CelebrifyStoryOriginPropType>
	{
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu,
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu,
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua,
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi,
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe
	};

	private Dictionary<int, int> m_celebrityProps = new Dictionary<int, int>();

	[AutoBind("./Root/NextYearButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_nextYearBtn;

	[AutoBind("./Root/NextYearButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_nextYearBtnState;

	[AutoBind("./Root/SpineGroup/BG/Img", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImage;

	[AutoBind("./Root/SpineGroup/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spineImage;

	[AutoBind("./Root/Prefab/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descPrefab;

	[AutoBind("./Root/ScrollView2", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./Root/ScrollView2/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descContent;

	[AutoBind("./Root/PropertyGroup2/Property1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tiZhiText;

	[AutoBind("./Root/PropertyGroup2/Property2/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_genGuText;

	[AutoBind("./Root/PropertyGroup2/Property3/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_huiZhiText;

	[AutoBind("./Root/PropertyGroup2/Property4/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_qiYunText;

	[AutoBind("./Root/PropertyGroup2/Property5/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_meiLiText;

	[AutoBind("./Root/PropertyGroup2/TestText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_testText;

	[AutoBind("./Root/SpineGroup/TextState/1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectDecsText1;

	[AutoBind("./Root/SpineGroup/TextState/1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectDecsState1;

	[AutoBind("./Root/SpineGroup/TextState/2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectDecsText2;

	[AutoBind("./Root/SpineGroup/TextState/2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectDecsState2;

	[AutoBind("./Root/SpineGroup/TextState/3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectDecsText3;

	[AutoBind("./Root/SpineGroup/TextState/3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectDecsState3;

	[AutoBind("./Root/SpineGroup/TextState/4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectDecsText4;

	[AutoBind("./Root/SpineGroup/TextState/4", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectDecsState4;

	[AutoBind("./Root/SpineGroup/TextState/5", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectDecsText5;

	[AutoBind("./Root/SpineGroup/TextState/5", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectDecsState5;

	public List<Text> m_effectDecsTextList;

	public List<CommonUIStateController> m_effectDecsStateList;

	[AutoBind("./Root/SpineGroup/ShangYe", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shangYeShowState;

	[AutoBind("./Root/SpineGroup/ShangYe/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shangYeRarityState;

	[AutoBind("./Root/SpineGroup/XianTu", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_xianTuShowState;

	[AutoBind("./Root/SpineGroup/XianTu/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_xianTuRarityState;

	[AutoBind("./Root/SpineGroup/GuanLu", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_guanLuShowState;

	[AutoBind("./Root/SpineGroup/GuanLu/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_guanLuRarityState;

	[AutoBind("./Root/SpineGroup/WuXue", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_wuXueShowState;

	[AutoBind("./Root/SpineGroup/WuXue/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_wuXueRarityState;

	[AutoBind("./Root/SpineGroup/ZhiShi", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_zhiShiShowState;

	[AutoBind("./Root/SpineGroup/ZhiShi/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_zhiShiYeRarityState;

	public CelebrityStoryGameInfo CurGameInfo => m_entryInfo.CurGameInfo;

	public event Action EventOnGameNextYearBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_testText.SetActiveSafely(_1: false);
		m_descPrefab.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<CelebrifyStoryEventDescItem>(m_descPrefab);
		m_eventDescIetmPool.Setup(m_descPrefab, m_descContent);
		m_eventDescIetmPool.Deactive();
		m_nextYearBtn.onClick.AddListener(OnNextYearBtnClick);
		m_effectDecsText1.SetActiveSafely(_1: false);
		m_effectDecsText2.SetActiveSafely(_1: false);
		m_effectDecsText3.SetActiveSafely(_1: false);
		m_effectDecsText4.SetActiveSafely(_1: false);
		m_nextYearBtnState.SetToUIStateExtra("Next");
		m_decorationShowStateList = new Dictionary<CelebrifyStoryOriginPropType, CommonUIStateController>
		{
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu,
				m_guanLuShowState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu,
				m_xianTuShowState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua,
				m_zhiShiShowState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi,
				m_wuXueShowState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe,
				m_shangYeShowState
			}
		};
		m_decorationRarityStateList = new Dictionary<CelebrifyStoryOriginPropType, CommonUIStateController>
		{
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu,
				m_guanLuRarityState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu,
				m_xianTuRarityState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua,
				m_zhiShiYeRarityState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi,
				m_wuXueRarityState
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe,
				m_shangYeRarityState
			}
		};
		foreach (KeyValuePair<CelebrifyStoryOriginPropType, CommonUIStateController> decorationShowState in m_decorationShowStateList)
		{
			decorationShowState.Value.SetToUIStateExtra("None");
		}
		m_effectDecsTextList = new List<Text> { m_effectDecsText1, m_effectDecsText2, m_effectDecsText3, m_effectDecsText4, m_effectDecsText5 };
		m_effectDecsStateList = new List<CommonUIStateController> { m_effectDecsState1, m_effectDecsState2, m_effectDecsState3, m_effectDecsState4, m_effectDecsState5 };
		foreach (Text effectDecsText in m_effectDecsTextList)
		{
			effectDecsText.SetActiveSafely(_1: false);
		}
		m_testEventId = -1;
		CelebrifyStoryUtility.EventOnShowEventWeight -= UpdateEventWeightForTest;
		CelebrifyStoryUtility.EventOnShowEventWeight += UpdateEventWeightForTest;
	}

	public void UpdateView(bool _1 = false)
	{
		m_entryInfo = GameStaticVar.gamePlayer._0024MGD();
		if (m_entryInfo == null)
		{
			m_entryInfo = GameStaticVar.gamePlayer._0024MGD();
			if (m_entryInfo == null)
			{
				Debug.LogError("CelebrifyStoryPlayingUICtrl UpdateView Error");
				return;
			}
		}
		m_tiZhiText.SetTextSafely(CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_TiZi));
		m_qiYunText.SetTextSafely(CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_QiYun));
		m_genGuText.SetTextSafely(CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GengGu));
		m_huiZhiText.SetTextSafely(CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_HuiShi));
		m_meiLiText.SetTextSafely(CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_MeiLi));
		int eventId = CurGameInfo._0024hFb().EventId;
		if (eventId == m_lastEventId && m_lastEventCount == CurGameInfo.EventHisInfos.Count)
		{
			if (GameStaticVar.gamePlayer._0024kGD(m_entryInfo.EntryId, out var _))
			{
				m_nextYearBtn.onClick.Invoke();
				return;
			}
			m_isEnd = true;
			m_nextYearBtnState.SetToUIStateExtra("End");
			CelebrityStoryEventInfo celebrityStoryEventInfo = CurGameInfo._0024hFb();
			m_isGoodEnd = CelebrifyStoryUtility.IsGoodEnd(celebrityStoryEventInfo);
			if (m_isGoodEnd && m_isEnd)
			{
				AddGoodEndDesc();
			}
			ScrollToBottomNextFrame();
			return;
		}
		if (!_1)
		{
			ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEventInfo(eventId);
			if (configDataCelebrifyStoryEventInfo != null)
			{
				AddEventEffectInfo(CurGameInfo._0024hFb(), _1);
				if (m_eventDescDict.TryGetValue(eventId, out var value))
				{
					CelebrifyStoryEventDescItem celebrifyStoryEventDescItem = m_eventDescIetmPool.Allocate();
					string text = (m_eventEffectDescDict.ContainsKey(eventId) ? m_eventEffectDescDict.get_Item(eventId) : null);
					celebrifyStoryEventDescItem.UpdateItem(configDataCelebrifyStoryEventInfo.Rarity, value, text, m_isEnd && !m_isGoodEnd);
					m_nextYearBtn.interactable = false;
					celebrifyStoryEventDescItem.m_uiState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
					{
						m_nextYearBtn.interactable = true;
					});
				}
				else
				{
					Debug.LogError(string.Format("[GamePlayingUI] Key not found: {0}, keys = {1}", eventId, string.Join(",", m_eventDescDict.Keys)));
				}
				if (m_isGoodEnd && m_isEnd)
				{
					AddGoodEndDesc();
				}
			}
			m_lastEventId = eventId;
			m_lastEventCount = CurGameInfo.EventHisInfos.Count;
		}
		else
		{
			for (int num = 0; num < CurGameInfo.EventHisInfos.Count; num++)
			{
				int eventId2 = CurGameInfo.EventHisInfos.get_Item(num).EventId;
				ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo2 = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEventInfo(eventId2);
				if (configDataCelebrifyStoryEventInfo2 != null)
				{
					AddEventEffectInfo(CurGameInfo.EventHisInfos.get_Item(num), _1);
					if (m_eventDescDict.TryGetValue(eventId, out var value2))
					{
						m_eventDescIetmPool.Allocate().UpdateItem(configDataCelebrifyStoryEventInfo2.Rarity, value2, null, m_isEnd);
					}
					else
					{
						Debug.LogError(string.Format("[GamePlayingUI] Key not found: {0}, keys = {1}", eventId, string.Join(",", m_eventDescDict.Keys)));
					}
				}
			}
		}
		if (m_spineId != CurGameInfo.SpineId)
		{
			m_spineId = CurGameInfo.SpineId;
			ConfigDataCelebrifyStorySpineInfo configDataCelebrifyStorySpineInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStorySpineInfo(m_spineId);
			if (configDataCelebrifyStorySpineInfo != null && configDataCelebrifyStorySpineInfo.SpinePath.Length > 0)
			{
				m_spineImage.sprite = AssetUtility.GetSprite(configDataCelebrifyStorySpineInfo.SpinePath);
			}
		}
		if (m_bgImageId != CurGameInfo.BackgroupPic)
		{
			m_bgImageId = CurGameInfo.BackgroupPic;
			ConfigDataCelebrifyStoryBackGroupPicInfo configDataCelebrifyStoryBackGroupPicInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryBackGroupPicInfo(m_bgImageId);
			if (configDataCelebrifyStoryBackGroupPicInfo != null && configDataCelebrifyStoryBackGroupPicInfo.PicturePath.Length > 0)
			{
				m_bgImage.sprite = AssetUtility.GetSprite(configDataCelebrifyStoryBackGroupPicInfo.PicturePath);
			}
		}
		UpdateDecoration();
		ScrollToBottomNextFrame();
		if (GMManager.Instance.IsOpen)
		{
			m_testText.SetActiveSafely(_1: true);
			UpdataPropForTest();
		}
	}

	private void ScrollToBottomNextFrame()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_scrollView.content);
		Canvas.ForceUpdateCanvases();
		m_scrollView.verticalNormalizedPosition = 0f;
	}

	private void AddEventEffectInfo(CelebrityStoryEventInfo _1, bool _1)
	{
		string eventDesc = CelebrifyStoryUtility.GetEventDesc(_1);
		eventDesc = string.Format(StringTableId.StringTableId_CelebrifyStoryEventAgeDesc.GetString(), _1.StartAge, eventDesc);
		if (GMManager.Instance.IsOpen)
		{
			string arg = string.Join(",", _1.DoneEffectIds);
			string text = $"(EventId={_1.EventId},EffectIds={arg})";
			eventDesc += text;
		}
		m_eventDescDict.set_Item(_1.EventId, eventDesc);
		if (!_1)
		{
			string eventEffectDesc = CelebrifyStoryUtility.GetEventEffectDesc(_1, m_oldProps, CurGameInfo.CelebrityProps);
			if (eventEffectDesc != null && eventEffectDesc.Length != 0)
			{
				eventEffectDesc = CelebrifyStoryUtility.ColorizeChangeString(eventEffectDesc);
				m_eventEffectDescDict.set_Item(_1.EventId, eventEffectDesc);
				string[] array = eventEffectDesc.Split('，');
				for (int i = 0; i < array.Length; i++)
				{
					m_effectDecsTextList.get_Item(i).SetTextSafely(array[i]);
					m_effectDecsStateList.get_Item(i).SetToUIStateExtra("Immune");
				}
			}
		}
		if (!GameStaticVar.gamePlayer._0024kGD(m_entryInfo.EntryId, out var _))
		{
			m_isEnd = true;
			m_nextYearBtnState.SetToUIStateExtra("End");
			CelebrityStoryEventInfo celebrityStoryEventInfo = CurGameInfo._0024hFb();
			m_isGoodEnd = CelebrifyStoryUtility.IsGoodEnd(celebrityStoryEventInfo);
		}
	}

	private void AddGoodEndDesc()
	{
		CelebrifyStoryEventDescItem celebrifyStoryEventDescItem = m_eventDescIetmPool.Allocate();
		int num = CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin);
		int curAge = CurGameInfo.CurAge;
		int num2 = ((num >= curAge) ? num : curAge);
		string text = string.Format(StringTableId.StringTableId_CelebrifyStoryEventAgeDesc.GetString(), num2, StringTableId.StringTableId_CelebrifyStoryEndTip.GetString());
		celebrifyStoryEventDescItem.UpdateItem(Rarity.Rarity_R, text, null, _1: true);
	}

	private void UpdateDecoration()
	{
		foreach (CelebrifyStoryOriginPropType decorationType in m_decorationTypeList)
		{
			m_celebrityProps.set_Item((int)decorationType, CurGameInfo._0024EFb(decorationType));
		}
		Dictionary<int, Rarity> decorationRarity = CelebrifyStoryUtility.GetDecorationRarity(m_celebrityProps);
		foreach (CelebrifyStoryOriginPropType decorationType2 in m_decorationTypeList)
		{
			if (decorationRarity.ContainsKey((int)decorationType2) && decorationRarity.get_Item((int)decorationType2) > Rarity.Rarity_N)
			{
				m_decorationShowStateList.get_Item(decorationType2).SetToUIStateExtra("Show", false, false);
				m_decorationRarityStateList.get_Item(decorationType2).SetToUIStateExtra(UIUtility.GetRarityStateName(decorationRarity.get_Item((int)decorationType2)), false, false);
			}
			else
			{
				m_decorationShowStateList.get_Item(decorationType2).SetToUIStateExtra("None", false, false);
			}
		}
	}

	private void OnNextYearBtnClick()
	{
		if (EventOnGameNextYearBtnClick != null)
		{
			EventOnGameNextYearBtnClick();
		}
	}

	private void UpdataPropForTest()
	{
		if (GMManager.Instance.IsOpen)
		{
			string text = $"结局{CurGameInfo.LastEndId}，寿命{CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin)}，武学{CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi)}，道行{CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu)}，财力{CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe)}，权势{CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu)}，学识{CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua)}";
			m_testText.SetTextSafely(text);
			UpdateEventWeightForTest(m_testEventId);
		}
	}

	private void UpdateEventWeightForTest(int _1)
	{
		ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEventInfo(_1);
		if (m_entryInfo != null && CurGameInfo != null && configDataCelebrifyStoryEventInfo != null)
		{
			int num = configDataCelebrifyStoryEventInfo.EventRateBase + CurGameInfo._0024HFb(configDataCelebrifyStoryEventInfo.ID, configDataCelebrifyStoryEventInfo.RateGroupIds);
			string text = $" eventId:{_1} rate:{num}";
			m_testText.SetTextSafely(m_testText.text + text);
			m_testEventId = _1;
		}
	}

	public void CorrectionStartOldPorp(List<int> _1)
	{
		if (m_oldProps == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			foreach (int originEffectId in ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(item).OriginEffectIds)
			{
				foreach (CStoryEffectInfo effectInfo in ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEffectInfo(originEffectId).EffectInfos)
				{
					if (effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_OriginPropModify)
					{
						if (m_oldProps.ContainsKey(effectInfo.P1))
						{
							m_oldProps.get_Item(effectInfo.P1) += effectInfo.P2;
						}
						else
						{
							m_oldProps.set_Item(effectInfo.P1, effectInfo.P2);
						}
					}
				}
			}
		}
	}
}
