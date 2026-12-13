using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryGameOverUICtrl : UIControllerBase
{
	public bool m_isGoodEnd = true;

	public Dictionary<int, string> m_eventDescDict;

	public Dictionary<CelebrifyStoryOriginPropType, Text> m_endPropDict;

	public HashSet<int> m_unlockOriginIds;

	public GameObjectPool<CelebrifyStoryNewOriginItem> m_newOriginIetmPool = new GameObjectPool<CelebrifyStoryNewOriginItem>();

	public GameObjectPool<CelebrifyStoryEventDescItem> m_eventDescIetmPool = new GameObjectPool<CelebrifyStoryEventDescItem>();

	[AutoBind("./Root/ScrollView3", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./Root/Prefab/EndItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descPrefab;

	[AutoBind("./Root/ScrollView3/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descContent;

	[AutoBind("./Root/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quitBtn;

	[AutoBind("./Root/EndTitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_endNameText;

	[AutoBind("./Root/EndTitleGroup/EndText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_endDescText;

	[AutoBind("./Root/EndTitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_endTextState;

	[AutoBind("./Root/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shareBtn;

	[AutoBind("./Root/ShengShiGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shenShiObj;

	[AutoBind("./Root/ShengShiGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shenShiPrefab;

	[AutoBind("./Root/PropertyGroup3/Property1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_endPropVaule1;

	[AutoBind("./Root/PropertyGroup3/Property2/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_endPropVaule2;

	[AutoBind("./Root/PropertyGroup3/Property3/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_endPropVaule3;

	[AutoBind("./Root/PropertyGroup3/Property4/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_endPropVaule4;

	[AutoBind("./Root/PropertyGroup3/Property5/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_endPropVaule5;

	[AutoBind("./Root/PropertyGroup3/Property6/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_endPropVaule6;

	private CelebrityStoryEntryInfo m_entryInfo => GameStaticVar.gamePlayer._0024MGD();

	public CelebrityStoryGameInfo CurGameInfo => m_entryInfo.CurGameInfo;

	public event Action EventOnQuitBtnClick;

	public event Action EventOnShareBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_descPrefab.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<CelebrifyStoryEventDescItem>(m_descPrefab);
		m_eventDescIetmPool.Setup(m_descPrefab, m_descContent);
		m_eventDescIetmPool.Deactive();
		m_newOriginIetmPool.Setup(m_shenShiPrefab, m_shenShiObj);
		m_shenShiPrefab.SetActiveSafely(_1: false);
		m_quitBtn.onClick.AddListener(OnQuitBtnClick);
		m_shareBtn.onClick.AddListener(OnShareBtnClick);
		m_endPropDict = new Dictionary<CelebrifyStoryOriginPropType, Text>
		{
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin,
				m_endPropVaule1
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi,
				m_endPropVaule2
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu,
				m_endPropVaule3
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe,
				m_endPropVaule4
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu,
				m_endPropVaule5
			},
			{
				CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua,
				m_endPropVaule6
			}
		};
	}

	public void UpdateView()
	{
		m_isGoodEnd = CelebrifyStoryUtility.IsGoodEnd(CurGameInfo._0024hFb());
		if (m_eventDescDict != null)
		{
			for (int i = 0; i < CurGameInfo.EventHisInfos.Count; i++)
			{
				int eventId = CurGameInfo.EventHisInfos.get_Item(i).EventId;
				ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEventInfo(eventId);
				if (configDataCelebrifyStoryEventInfo != null && configDataCelebrifyStoryEventInfo.ShowAtResult)
				{
					if (m_eventDescDict.TryGetValue(eventId, out var value))
					{
						CelebrifyStoryEventDescItem celebrifyStoryEventDescItem = m_eventDescIetmPool.Allocate();
						bool flag = eventId == CurGameInfo._0024hFb().EventId;
						celebrifyStoryEventDescItem.UpdateItem(configDataCelebrifyStoryEventInfo.Rarity, value, null, flag && !m_isGoodEnd);
					}
					else
					{
						Debug.LogError(string.Format("[GameOverUI] Key not found: {0}, keys = {1}", eventId, string.Join(",", m_eventDescDict.Keys)));
					}
				}
			}
		}
		if (m_isGoodEnd)
		{
			AddGoodEndDesc();
		}
		foreach (KeyValuePair<CelebrifyStoryOriginPropType, Text> item in m_endPropDict)
		{
			item.Value.SetTextSafely(CurGameInfo._0024EFb(item.Key));
		}
		int curAge = CurGameInfo.CurAge;
		if (CurGameInfo._0024EFb(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin) < curAge)
		{
			m_endPropDict.get_Item(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_SouMin).SetTextSafely(curAge);
		}
		List<ConfigDataCelebrifyStoryOriginInfo> list = GameStaticVar.gamePlayer._0024lGD(m_entryInfo.EntryId);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (ConfigDataCelebrifyStoryOriginInfo item2 in list)
		{
			hashSet.Add(item2.ID);
		}
		hashSet.ExceptWith(m_unlockOriginIds);
		List<int> list2 = hashSet.ToList();
		list2.Sort((int num, int num2) =>
		{
			ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(num);
			ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo2 = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(num2);
			if (configDataCelebrifyStoryOriginInfo2 == null || configDataCelebrifyStoryOriginInfo == null)
			{
				return 0;
			}
			int num3 = configDataCelebrifyStoryOriginInfo.Rarity.CompareTo(configDataCelebrifyStoryOriginInfo2.Rarity);
			return (num3 != 0) ? num3 : configDataCelebrifyStoryOriginInfo.ID.CompareTo(configDataCelebrifyStoryOriginInfo2.ID);
		});
		m_newOriginIetmPool.Deactive();
		foreach (int item3 in list2)
		{
			m_newOriginIetmPool.Allocate().UpdateItem(item3);
		}
		ConfigDataCelebrifyStoryEndInfo configDataCelebrifyStoryEndInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEndInfo(CurGameInfo.LastEndId);
		if (configDataCelebrifyStoryEndInfo == null)
		{
			Debug.LogError("CelebrifyStoryGameOverUICtrl EndInfo Error ID:" + CurGameInfo.LastEndId);
			return;
		}
		m_endNameText.SetTextSafely(configDataCelebrifyStoryEndInfo.EndName);
		m_endDescText.SetTextSafely(configDataCelebrifyStoryEndInfo.EndDesc);
		m_endTextState.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataCelebrifyStoryEndInfo.Rarity));
	}

	private void OnQuitBtnClick()
	{
		if (EventOnQuitBtnClick != null)
		{
			EventOnQuitBtnClick();
		}
	}

	private void OnShareBtnClick()
	{
		if (EventOnShareBtnClick != null)
		{
			EventOnShareBtnClick();
		}
	}

	public void ShareToShow(bool _1)
	{
		m_shenShiObj.SetActiveSafely(_1);
		m_shareBtn.SetActiveSafely(_1);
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
}
