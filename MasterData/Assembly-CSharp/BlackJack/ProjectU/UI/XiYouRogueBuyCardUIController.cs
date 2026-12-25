using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueBuyCardUIController : UIControllerBase
{
	public Action<int[]> ActionOnChooseCardConfirm;

	public Action<int> ActionOnCardDetailBtnClick;

	private Dictionary<SouShenCardType, List<int>> m_cardGroups = new Dictionary<SouShenCardType, List<int>>();

	private SouShenCardType m_selectCardType;

	private int m_maxSelectCount;

	private bool m_showOwnedCount;

	private List<int> m_selectCardIds = new List<int>();

	private List<int> m_selectCardIds4Fill = new List<int>();

	private Dictionary<int, int> m_gotCardIds = new Dictionary<int, int>();

	private List<KeyValuePair<int, int>> m_filteredCardIds = new List<KeyValuePair<int, int>>();

	private Dictionary<int, int> m_cardCostDict = new Dictionary<int, int>();

	private CharFiltrateInfo m_heroFiltrateInfo = new CharFiltrateInfo();

	private SouShenCardGroupInfo m_cardGroupInfo;

	private Dictionary<SouShenCardType, CommonUIStateController> m_tabSelectMap;

	private HashSet<int> m_chooseCosts = new HashSet<int>();

	[AutoBind("./RightGroup/CentalFlagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_priceShowState;

	[AutoBind("./ItemCharScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopScrollRect m_loopScrollRect;

	[AutoBind("./ItemCharScrollView/Viewport/Content/HeroItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProto;

	[AutoBind("./ListButton/Button01", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_charCardsBtn;

	[AutoBind("./ListButton/Button01/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_charCardsCount;

	[AutoBind("./ListButton/Button02", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_monsterCardsBtn;

	[AutoBind("./ListButton/Button02/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_monsterCardsCount;

	[AutoBind("./ListButton/Button03", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_spellCardsBtn;

	[AutoBind("./ListButton/Button03/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spellCardsCount;

	[AutoBind("./RightGroup/RemoveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./BG/RemindText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chooseCountText;

	[AutoBind("./SelectGroup/ListGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_costBtnParent;

	[AutoBind("./SelectGroup/CharFilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_charFilterBtn;

	[AutoBind("./RightGroup/CentalFlagGroup/ItemGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_priceIcon;

	[AutoBind("./RightGroup/CentalFlagGroup/ItemGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_priceText;

	[AutoBind("./RightGroup/CentalFlagGroup/NoticeBoard/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_useTimesText;

	public int[] SelectCardIds => m_selectCardIds.ToArray();

	private int MaxCost => m_costBtnParent.childCount;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_loopScrollRect.prefabPool.EventOnPoolObjectCreated += OnActorItemCreate;
		m_loopScrollRect.prefabPool.CreatePools();
		m_itemProto.SetActiveSafely(p2: false);
		m_confirmBtn.AddClickListener(OnConfirm);
		m_charFilterBtn.AddClickListener(OnCharFilterBtnClick);
		m_charCardsBtn.AddClickListener(() =>
		{
			OnSwitchCardTypeTab(SouShenCardType.SouShenCardType_Character);
		});
		m_monsterCardsBtn.AddClickListener(() =>
		{
			OnSwitchCardTypeTab(SouShenCardType.SouShenCardType_Monster);
		});
		m_spellCardsBtn.AddClickListener(() =>
		{
			OnSwitchCardTypeTab(SouShenCardType.SouShenCardType_Spell);
		});
		m_tabSelectMap = new Dictionary<SouShenCardType, CommonUIStateController>
		{
			{
				SouShenCardType.SouShenCardType_Character,
				m_charCardsBtn.GetComponent<CommonUIStateController>()
			},
			{
				SouShenCardType.SouShenCardType_Monster,
				m_monsterCardsBtn.GetComponent<CommonUIStateController>()
			},
			{
				SouShenCardType.SouShenCardType_Spell,
				m_spellCardsBtn.GetComponent<CommonUIStateController>()
			}
		};
		for (int num = 0; num < m_costBtnParent.childCount; num++)
		{
			int idx = num;
			ButtonEx component = m_costBtnParent.GetChild(num).GetComponent<ButtonEx>();
			component.SetCanTriggerLongPress(p1: true);
			component.AddClickListener(() =>
			{
				OnCostChooseChange(idx + 1);
			});
			component.onLongPressEnd.AddListener(ClearChooseCosts);
		}
	}

	private void OnActorItemCreate(string p1, GameObject p2)
	{
		XiYouRogueBuyCardItem xiYouRogueBuyCardItem = GameObjectUtility.AddControllerToGameObject<XiYouRogueBuyCardItem>(p2);
		xiYouRogueBuyCardItem.Init(xiYouRogueBuyCardItem);
		xiYouRogueBuyCardItem.EventOnUIItemNeedFill = OnItemNeedFill;
		xiYouRogueBuyCardItem.ActionOnCardBtnClick = OnCardItemClick;
		xiYouRogueBuyCardItem.ActionOnCardDetailBtnClick = (int obj) =>
		{
			if (ActionOnCardDetailBtnClick != null)
			{
				ActionOnCardDetailBtnClick(obj);
			}
		};
	}

	private void OnItemNeedFill(UIControllerBase p1)
	{
		XiYouRogueBuyCardItem xiYouRogueBuyCardItem = p1 as XiYouRogueBuyCardItem;
		if (xiYouRogueBuyCardItem == null || xiYouRogueBuyCardItem.ItemIndex >= m_cardGroups.get_Item(m_selectCardType).Count)
		{
			Debug.LogError("buyCardItemCtrl == null || buyCardItemCtrl.ItemIndex >= m_cardGroups.Count");
			return;
		}
		KeyValuePair<int, int> p2 = m_filteredCardIds.get_Item(xiYouRogueBuyCardItem.ItemIndex);
		m_gotCardIds.TryGetValue(p2.Key, out var value);
		bool p3 = m_selectCardIds4Fill.Contains(p2.Key);
		xiYouRogueBuyCardItem.FillInfo(p2, m_showOwnedCount ? value : 0, p3);
		m_selectCardIds4Fill.Remove(p2.Key);
	}

	private void OnCardItemClick(UIControllerBase p1)
	{
		XiYouRogueBuyCardItem xiYouRogueBuyCardItem = p1 as XiYouRogueBuyCardItem;
		if (!(xiYouRogueBuyCardItem == null))
		{
			if (xiYouRogueBuyCardItem.IsSelect && m_selectCardIds.Contains(xiYouRogueBuyCardItem.CardId))
			{
				m_selectCardIds.Remove(xiYouRogueBuyCardItem.CardId);
				xiYouRogueBuyCardItem.SetSelect(p1: false);
			}
			else if (m_selectCardIds.Count >= m_maxSelectCount)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_XiyouChooseMaxCountTip.GetString(), m_maxSelectCount));
			}
			else
			{
				m_selectCardIds.Add(xiYouRogueBuyCardItem.CardId);
				xiYouRogueBuyCardItem.SetSelect(p1: true);
			}
		}
	}

	public void ShowBuyCardUI(List<int> p1, SouShenCardGroupInfo p2, int p3, int p4 = 1, bool p5 = true, int p6 = 1)
	{
		m_maxSelectCount = p4;
		m_showOwnedCount = p5;
		m_useTimesText.SetTextSafely(p6);
		string p7 = string.Format(StringTableId.StringTableId_XiyouChooseMaxCountTip.GetString(), p4);
		m_chooseCountText.SetTextSafely(p7);
		m_priceShowState.SetToUIStateExtra((p3 > 0) ? "Other" : "Normal");
		m_priceText.SetTextSafely(p3);
		ConfigDataXiyouConstInfo value = ConfigDataLoader.Instance.GetAllConfigDataXiyouConstInfo().LastOrDefault().Value;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(value.GoldItemId);
		if (configDataItemInfo != null)
		{
			m_priceIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		m_cardGroupInfo = p2;
		m_gotCardIds.Clear();
		p2.CharacterCards.ForEach((KeyValuePair<int, SouShenCardGroupCharacterInfo> keyValuePair) =>
		{
			m_gotCardIds.Add(keyValuePair.Key, 1);
		});
		p2.MonsterCardIds.ForEach((KeyValuePair<int, int> keyValuePair) =>
		{
			m_gotCardIds.Add(keyValuePair.Key, keyValuePair.Value);
		});
		p2.SpellCardIds.ForEach((KeyValuePair<int, int> keyValuePair) =>
		{
			m_gotCardIds.Add(keyValuePair.Key, keyValuePair.Value);
		});
		m_cardGroups.Clear();
		foreach (int item in p1)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item);
			if (!m_cardGroups.ContainsKey(configDataSouShenCardInfo.CardType))
			{
				m_cardGroups.set_Item(configDataSouShenCardInfo.CardType, new List<int>());
			}
			m_cardGroups.get_Item(configDataSouShenCardInfo.CardType).Add(configDataSouShenCardInfo.ID);
		}
		m_selectCardType = (m_cardGroups.ContainsKey(SouShenCardType.SouShenCardType_Character) ? SouShenCardType.SouShenCardType_Character : (m_cardGroups.ContainsKey(SouShenCardType.SouShenCardType_Monster) ? SouShenCardType.SouShenCardType_Monster : SouShenCardType.SouShenCardType_Spell));
		m_heroFiltrateInfo.ClearValue();
		m_chooseCosts.Clear();
		UpdateCostToggles();
		UpdateFilterCardList();
	}

	private void UpdateFilterCardList()
	{
		m_filteredCardIds.Clear();
		if (m_cardGroups.ContainsKey(m_selectCardType))
		{
			m_cardGroups.get_Item(m_selectCardType).ForEach((int p1) =>
			{
				m_filteredCardIds.Add(new KeyValuePair<int, int>(p1, XiYouShopUtil.GetCardCost(p1, m_cardGroupInfo, MaxCost)));
			});
		}
		m_filteredCardIds = m_filteredCardIds.Where((KeyValuePair<int, int> p1) => (m_chooseCosts.Count == 0 || m_chooseCosts.Contains(p1.Value)) && (m_selectCardType != SouShenCardType.SouShenCardType_Character || m_heroFiltrateInfo.FiltrateChar(p1.Key))).ToList();
		m_filteredCardIds.Sort(SortCardByCost);
		m_selectCardIds4Fill.Clear();
		m_selectCardIds4Fill.AddRange(m_selectCardIds);
		m_loopScrollRect.totalCount = m_filteredCardIds.Count;
		m_loopScrollRect.RefillCells();
		UpdateCardTypeTabs();
	}

	private void OnSwitchCardTypeTab(SouShenCardType p1)
	{
		m_selectCardType = p1;
		UpdateFilterCardList();
	}

	private void UpdateCardTypeTabs(SouShenCardType p1 = SouShenCardType.SouShenCardType_None)
	{
		m_charFilterBtn.SetActiveSafely(m_selectCardType == SouShenCardType.SouShenCardType_Character);
		if (p1 == SouShenCardType.SouShenCardType_None || p1 == SouShenCardType.SouShenCardType_Character)
		{
			List<int> list = (m_cardGroups.ContainsKey(SouShenCardType.SouShenCardType_Character) ? m_cardGroups.get_Item(SouShenCardType.SouShenCardType_Character) : new List<int>(0));
			if (list.Count > 0)
			{
				list = list.Where((int p2) => (m_chooseCosts.Count == 0 || m_chooseCosts.Contains(XiYouShopUtil.GetCardCost(p2, m_cardGroupInfo, MaxCost))) && m_heroFiltrateInfo.FiltrateChar(p2)).ToList();
			}
			m_charCardsCount.SetTextSafely(list.Count);
			if (p1 == SouShenCardType.SouShenCardType_None)
			{
				m_charCardsBtn.SetActiveSafely(list.Count > 0);
			}
		}
		if (p1 == SouShenCardType.SouShenCardType_None || p1 == SouShenCardType.SouShenCardType_Monster)
		{
			List<int> list2 = (m_cardGroups.ContainsKey(SouShenCardType.SouShenCardType_Monster) ? m_cardGroups.get_Item(SouShenCardType.SouShenCardType_Monster) : new List<int>(0));
			if (list2.Count > 0)
			{
				list2 = list2.Where((int p2) => (m_chooseCosts.Count == 0 || m_chooseCosts.Contains(XiYouShopUtil.GetCardCost(p2, m_cardGroupInfo, MaxCost))) && m_heroFiltrateInfo.FiltrateChar(p2)).ToList();
			}
			m_monsterCardsCount.SetTextSafely(list2.Count);
		}
		if (p1 == SouShenCardType.SouShenCardType_None || p1 == SouShenCardType.SouShenCardType_Spell)
		{
			List<int> list3 = (m_cardGroups.ContainsKey(SouShenCardType.SouShenCardType_Spell) ? m_cardGroups.get_Item(SouShenCardType.SouShenCardType_Spell) : new List<int>(0));
			if (list3.Count > 0)
			{
				list3 = list3.Where((int p2) => (m_chooseCosts.Count == 0 || m_chooseCosts.Contains(XiYouShopUtil.GetCardCost(p2, m_cardGroupInfo, MaxCost))) && m_heroFiltrateInfo.FiltrateChar(p2)).ToList();
			}
			m_spellCardsCount.SetTextSafely(list3.Count);
		}
		m_tabSelectMap.ForEach((KeyValuePair<SouShenCardType, CommonUIStateController> keyValuePair) =>
		{
			if (keyValuePair.Value.gameObject.activeSelf)
			{
				keyValuePair.Value.SetToUIStateExtra((keyValuePair.Key == m_selectCardType) ? "Select" : "Normal");
			}
		});
	}

	private void UpdateCostToggles()
	{
		for (int i = 0; i < m_costBtnParent.childCount; i++)
		{
			CommonUIStateController component = m_costBtnParent.GetChild(i).GetComponent<CommonUIStateController>();
			string p = (m_chooseCosts.Contains(i + 1) ? "Normal" : "Dark");
			component.SetToUIStateExtra(p);
		}
	}

	private void OnCostChooseChange(int p1)
	{
		if (m_chooseCosts.Contains(p1))
		{
			m_chooseCosts.Remove(p1);
		}
		else
		{
			m_chooseCosts.Add(p1);
		}
		UpdateCostToggles();
		UpdateFilterCardList();
	}

	private void ClearChooseCosts()
	{
		m_chooseCosts.Clear();
		UpdateCostToggles();
		UpdateFilterCardList();
	}

	private void OnConfirm()
	{
		ActionOnChooseCardConfirm(m_selectCardIds.ToArray());
	}

	private void OnCharFilterBtnClick()
	{
		List<Type> p = new List<Type>
		{
			typeof(Rarity),
			typeof(ActorSign),
			typeof(CareerType),
			typeof(OwnStateCharFiltrateType)
		};
		CharacterFiltrateUITask.StartUITask(null, m_heroFiltrateInfo, p, UpdateFilterCardList);
	}

	private int SortCardByCost(KeyValuePair<int, int> p1, KeyValuePair<int, int> p2)
	{
		return p1.Value - p2.Value;
	}
}
