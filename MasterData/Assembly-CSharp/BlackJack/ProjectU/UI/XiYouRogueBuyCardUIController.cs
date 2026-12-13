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
		m_itemProto.SetActiveSafely(_1: false);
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
			component.SetCanTriggerLongPress(_1: true);
			component.AddClickListener(() =>
			{
				OnCostChooseChange(idx + 1);
			});
			component.onLongPressEnd.AddListener(ClearChooseCosts);
		}
	}

	private void OnActorItemCreate(string _1, GameObject _1)
	{
		XiYouRogueBuyCardItem xiYouRogueBuyCardItem = GameObjectUtility.AddControllerToGameObject<XiYouRogueBuyCardItem>(_1);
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

	private void OnItemNeedFill(UIControllerBase _1)
	{
		XiYouRogueBuyCardItem xiYouRogueBuyCardItem = _1 as XiYouRogueBuyCardItem;
		if (xiYouRogueBuyCardItem == null || xiYouRogueBuyCardItem.ItemIndex >= m_cardGroups.get_Item(m_selectCardType).Count)
		{
			Debug.LogError("buyCardItemCtrl == null || buyCardItemCtrl.ItemIndex >= m_cardGroups.Count");
			return;
		}
		KeyValuePair<int, int> keyValuePair = m_filteredCardIds.get_Item(xiYouRogueBuyCardItem.ItemIndex);
		m_gotCardIds.TryGetValue(keyValuePair.Key, out var value);
		bool flag = m_selectCardIds4Fill.Contains(keyValuePair.Key);
		xiYouRogueBuyCardItem.FillInfo(keyValuePair, m_showOwnedCount ? value : 0, flag);
		m_selectCardIds4Fill.Remove(keyValuePair.Key);
	}

	private void OnCardItemClick(UIControllerBase _1)
	{
		XiYouRogueBuyCardItem xiYouRogueBuyCardItem = _1 as XiYouRogueBuyCardItem;
		if (!(xiYouRogueBuyCardItem == null))
		{
			if (xiYouRogueBuyCardItem.IsSelect && m_selectCardIds.Contains(xiYouRogueBuyCardItem.CardId))
			{
				m_selectCardIds.Remove(xiYouRogueBuyCardItem.CardId);
				xiYouRogueBuyCardItem.SetSelect(_1: false);
			}
			else if (m_selectCardIds.Count >= m_maxSelectCount)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_XiyouChooseMaxCountTip.GetString(), m_maxSelectCount));
			}
			else
			{
				m_selectCardIds.Add(xiYouRogueBuyCardItem.CardId);
				xiYouRogueBuyCardItem.SetSelect(_1: true);
			}
		}
	}

	public void ShowBuyCardUI(List<int> _1, SouShenCardGroupInfo _1, int _1, int _1 = 1, bool _1 = true, int _1 = 1)
	{
		m_maxSelectCount = _1;
		m_showOwnedCount = _1;
		m_useTimesText.SetTextSafely(_1);
		string text = string.Format(StringTableId.StringTableId_XiyouChooseMaxCountTip.GetString(), _1);
		m_chooseCountText.SetTextSafely(text);
		m_priceShowState.SetToUIStateExtra((_1 > 0) ? "Other" : "Normal");
		m_priceText.SetTextSafely(_1);
		ConfigDataXiyouConstInfo value = ConfigDataLoader.Instance.GetAllConfigDataXiyouConstInfo().LastOrDefault().Value;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(value.GoldItemId);
		if (configDataItemInfo != null)
		{
			m_priceIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		m_cardGroupInfo = _1;
		m_gotCardIds.Clear();
		_1.CharacterCards.ForEach((KeyValuePair<int, SouShenCardGroupCharacterInfo> keyValuePair) =>
		{
			m_gotCardIds.Add(keyValuePair.Key, 1);
		});
		_1.MonsterCardIds.ForEach((KeyValuePair<int, int> keyValuePair) =>
		{
			m_gotCardIds.Add(keyValuePair.Key, keyValuePair.Value);
		});
		_1.SpellCardIds.ForEach((KeyValuePair<int, int> keyValuePair) =>
		{
			m_gotCardIds.Add(keyValuePair.Key, keyValuePair.Value);
		});
		m_cardGroups.Clear();
		foreach (int item in _1)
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
			m_cardGroups.get_Item(m_selectCardType).ForEach((int num) =>
			{
				m_filteredCardIds.Add(new KeyValuePair<int, int>(num, XiYouShopUtil.GetCardCost(num, m_cardGroupInfo, MaxCost)));
			});
		}
		m_filteredCardIds = m_filteredCardIds.Where((KeyValuePair<int, int> keyValuePair) => (m_chooseCosts.Count == 0 || m_chooseCosts.Contains(keyValuePair.Value)) && (m_selectCardType != SouShenCardType.SouShenCardType_Character || m_heroFiltrateInfo.FiltrateChar(keyValuePair.Key))).ToList();
		m_filteredCardIds.Sort(SortCardByCost);
		m_selectCardIds4Fill.Clear();
		m_selectCardIds4Fill.AddRange(m_selectCardIds);
		m_loopScrollRect.totalCount = m_filteredCardIds.Count;
		m_loopScrollRect.RefillCells();
		UpdateCardTypeTabs();
	}

	private void OnSwitchCardTypeTab(SouShenCardType _1)
	{
		m_selectCardType = _1;
		UpdateFilterCardList();
	}

	private void UpdateCardTypeTabs(SouShenCardType _1 = SouShenCardType.SouShenCardType_None)
	{
		m_charFilterBtn.SetActiveSafely(m_selectCardType == SouShenCardType.SouShenCardType_Character);
		if (_1 == SouShenCardType.SouShenCardType_None || _1 == SouShenCardType.SouShenCardType_Character)
		{
			List<int> list = (m_cardGroups.ContainsKey(SouShenCardType.SouShenCardType_Character) ? m_cardGroups.get_Item(SouShenCardType.SouShenCardType_Character) : new List<int>(0));
			if (list.Count > 0)
			{
				list = list.Where((int num) => (m_chooseCosts.Count == 0 || m_chooseCosts.Contains(XiYouShopUtil.GetCardCost(num, m_cardGroupInfo, MaxCost))) && m_heroFiltrateInfo.FiltrateChar(num)).ToList();
			}
			m_charCardsCount.SetTextSafely(list.Count);
			if (_1 == SouShenCardType.SouShenCardType_None)
			{
				m_charCardsBtn.SetActiveSafely(list.Count > 0);
			}
		}
		if (_1 == SouShenCardType.SouShenCardType_None || _1 == SouShenCardType.SouShenCardType_Monster)
		{
			List<int> list2 = (m_cardGroups.ContainsKey(SouShenCardType.SouShenCardType_Monster) ? m_cardGroups.get_Item(SouShenCardType.SouShenCardType_Monster) : new List<int>(0));
			if (list2.Count > 0)
			{
				list2 = list2.Where((int num) => (m_chooseCosts.Count == 0 || m_chooseCosts.Contains(XiYouShopUtil.GetCardCost(num, m_cardGroupInfo, MaxCost))) && m_heroFiltrateInfo.FiltrateChar(num)).ToList();
			}
			m_monsterCardsCount.SetTextSafely(list2.Count);
		}
		if (_1 == SouShenCardType.SouShenCardType_None || _1 == SouShenCardType.SouShenCardType_Spell)
		{
			List<int> list3 = (m_cardGroups.ContainsKey(SouShenCardType.SouShenCardType_Spell) ? m_cardGroups.get_Item(SouShenCardType.SouShenCardType_Spell) : new List<int>(0));
			if (list3.Count > 0)
			{
				list3 = list3.Where((int num) => (m_chooseCosts.Count == 0 || m_chooseCosts.Contains(XiYouShopUtil.GetCardCost(num, m_cardGroupInfo, MaxCost))) && m_heroFiltrateInfo.FiltrateChar(num)).ToList();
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
			string text = (m_chooseCosts.Contains(i + 1) ? "Normal" : "Dark");
			component.SetToUIStateExtra(text);
		}
	}

	private void OnCostChooseChange(int _1)
	{
		if (m_chooseCosts.Contains(_1))
		{
			m_chooseCosts.Remove(_1);
		}
		else
		{
			m_chooseCosts.Add(_1);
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
		List<Type> list = new List<Type>
		{
			typeof(Rarity),
			typeof(ActorSign),
			typeof(CareerType),
			typeof(OwnStateCharFiltrateType)
		};
		CharacterFiltrateUITask.StartUITask(null, m_heroFiltrateInfo, list, UpdateFilterCardList);
	}

	private int SortCardByCost(KeyValuePair<int, int> _1, KeyValuePair<int, int> _1)
	{
		return _1.Value - _1.Value;
	}
}
