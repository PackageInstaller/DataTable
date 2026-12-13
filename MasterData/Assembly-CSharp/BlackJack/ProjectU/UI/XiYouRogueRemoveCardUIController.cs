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

public class XiYouRogueRemoveCardUIController : UIControllerBase
{
	public Action<int[]> ActionOnChooseCardConfirm;

	public Action<int> ActionOnCardDetailBtnClick;

	private int m_maxSelectCount = 1;

	private bool m_showOwnedCount;

	private SouShenCardGroupInfo m_groupInfo;

	private List<int> m_cardIds = new List<int>();

	private List<int> m_selectCardIds = new List<int>(1);

	private List<int> m_selectCardIds4Fill = new List<int>();

	private SouShenCardGroupCostPreviewController m_refinerPreviewCtrl;

	[AutoBind("./RightGroup/CentalFlagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_priceShowState;

	[AutoBind("./InfoDetail/HeroGroup/HeroGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./InfoDetail/HeroGroup/DetailGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroName;

	[AutoBind("./InfoDetail/HeroGroup/DetailGroup/ScrollView/Viewport/Content/DescriptionText", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillDesc;

	[AutoBind("./InfoDetail/HeroGroup/DetailGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillIconImg;

	[AutoBind("./InfoDetail/HeroGroup/DetailGroup/SkillImage/PassiveTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passiveGroup;

	[AutoBind("./InfoDetail/HeroGroup/DetailGroup/SkillImage/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGroup;

	[AutoBind("./InfoDetail/HeroGroup/DetailGroup/SkillImage/CostGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costNum;

	[AutoBind("./InfoDetail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollRect;

	[AutoBind("./InfoDetail/ScrollView/Viewport/Content/Dummy1", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_itemProto;

	[AutoBind("./InfoDetail/NumericalPreviewGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countBarSliderRoot;

	[AutoBind("./InfoDetail/NumericalPreviewGroup/Symbol/BarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_cardType;

	[AutoBind("./InfoDetail/NumericalPreviewGroup/Power/BarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_cardCost;

	[AutoBind("./RightGroup/RemoveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_removeBtn;

	[AutoBind("./RightGroup/CentalFlagGroup/ItemGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_priceIcon;

	[AutoBind("./RightGroup/CentalFlagGroup/ItemGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_priceText;

	[AutoBind("./RightGroup/CentalFlagGroup/NoticeBoard/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_useTimesText;

	public int[] SelectCardIds => m_selectCardIds.ToArray();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_loopScrollRect.prefabPool.EventOnPoolObjectCreated += OnActorItemCreate;
		m_loopScrollRect.prefabPool.CreatePools();
		m_itemProto.SetActiveSafely(_1: false);
		m_refinerPreviewCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupCostPreviewController>(m_countBarSliderRoot);
		m_refinerPreviewCtrl.Init(m_cardType, m_cardCost);
		m_removeBtn.AddClickListener(OnRemoveBtnClick);
	}

	private void OnActorItemCreate(string _1, GameObject _1)
	{
		XiYouRogueRemoveCardItem xiYouRogueRemoveCardItem = GameObjectUtility.AddControllerToGameObject<XiYouRogueRemoveCardItem>(_1);
		xiYouRogueRemoveCardItem.Init(xiYouRogueRemoveCardItem);
		xiYouRogueRemoveCardItem.EventOnUIItemNeedFill = OnItemNeedFill;
		xiYouRogueRemoveCardItem.ActionOnCardBtnClick = OnCardItemClick;
		xiYouRogueRemoveCardItem.ActionOnCardDetailBtnClick = (int obj) =>
		{
			if (ActionOnCardDetailBtnClick != null)
			{
				ActionOnCardDetailBtnClick(obj);
			}
		};
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		XiYouRogueRemoveCardItem xiYouRogueRemoveCardItem = _1 as XiYouRogueRemoveCardItem;
		if (xiYouRogueRemoveCardItem == null || xiYouRogueRemoveCardItem.ItemIndex >= m_cardIds.Count)
		{
			Debug.LogError("removeCardItemCtrl == null || removeCardItemCtrl.ItemIndex >= m_cardGroups.Count");
			return;
		}
		int num = m_cardIds.get_Item(xiYouRogueRemoveCardItem.ItemIndex);
		bool flag = m_selectCardIds4Fill.Contains(num);
		int cardCost = XiYouShopUtil.GetCardCost(num, m_groupInfo);
		xiYouRogueRemoveCardItem.FillInfo(num, cardCost, 1, flag);
		m_selectCardIds4Fill.Remove(num);
	}

	public void ShowRemoveCardUI(SouShenCardGroupInfo _1, int _1, int _1 = 1, bool _1 = true, int _1 = 1)
	{
		m_groupInfo = _1;
		m_cardIds.Clear();
		m_cardIds.AddRange(_1.CharacterCards.Keys);
		m_cardIds.AddRange(_1.MonsterCardIds.SelectMany((KeyValuePair<int, int> keyValuePair) => Enumerable.Repeat(keyValuePair.Key, keyValuePair.Value)));
		m_cardIds.AddRange(_1.SpellCardIds.SelectMany((KeyValuePair<int, int> keyValuePair) => Enumerable.Repeat(keyValuePair.Key, keyValuePair.Value)));
		m_cardIds.Sort(SortComparer);
		m_maxSelectCount = _1;
		m_showOwnedCount = _1;
		m_useTimesText.SetTextSafely(_1);
		bool flag = !SouShenUIUtility.IsRefinerHasSpellEffect(_1._0024nLb());
		m_costGroup.SetActiveSafely(!flag);
		m_passiveGroup.SetActiveSafely(flag);
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1._0024nLb());
		int num = ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId);
		m_heroImg.SetSpriteSafely(UIUtility.GetHeadIconWithSkin(num, _1: false));
		m_heroName.SetTextSafely(configDataSouShenMonsterRefinerInfo.Name);
		m_costNum.text = configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost.ToString();
		m_skillIconImg.sprite = AssetUtility.GetSprite(configDataSouShenMonsterRefinerInfo.SepllIcon);
		m_skillDesc.SetTextSafely(configDataSouShenMonsterRefinerInfo.SpellEffectDesc);
		m_refinerPreviewCtrl.UpdateView(_1);
		m_priceShowState.SetToUIStateExtra((_1 > 0) ? "Other" : "Normal");
		m_priceText.SetTextSafely(_1);
		ConfigDataXiyouConstInfo value = ConfigDataLoader.Instance.GetAllConfigDataXiyouConstInfo().LastOrDefault().Value;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(value.GoldItemId);
		if (configDataItemInfo != null)
		{
			m_priceIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		m_selectCardIds4Fill.Clear();
		m_selectCardIds4Fill.AddRange(m_selectCardIds);
		m_loopScrollRect.totalCount = m_cardIds.Count;
		m_loopScrollRect.RefillCells();
	}

	private void OnCardItemClick(UIControllerBase _1)
	{
		XiYouRogueRemoveCardItem xiYouRogueRemoveCardItem = _1 as XiYouRogueRemoveCardItem;
		if (!(xiYouRogueRemoveCardItem == null))
		{
			if (xiYouRogueRemoveCardItem.IsSelect && m_selectCardIds.Contains(xiYouRogueRemoveCardItem.CardId))
			{
				m_selectCardIds.Remove(xiYouRogueRemoveCardItem.CardId);
				xiYouRogueRemoveCardItem.SetSelect(_1: false);
			}
			else if (m_selectCardIds.Count >= m_maxSelectCount)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_XiyouChooseMaxCountTip.GetString(), m_maxSelectCount));
			}
			else
			{
				m_selectCardIds.Add(xiYouRogueRemoveCardItem.CardId);
				xiYouRogueRemoveCardItem.SetSelect(_1: true);
			}
		}
	}

	private void OnRemoveBtnClick()
	{
		if (ActionOnChooseCardConfirm != null)
		{
			ActionOnChooseCardConfirm(SelectCardIds);
		}
	}

	private int SortComparer(int _1, int _1)
	{
		int cardCost = XiYouShopUtil.GetCardCost(_1, m_groupInfo);
		int cardCost2 = XiYouShopUtil.GetCardCost(_1, m_groupInfo);
		if (cardCost != cardCost2)
		{
			return cardCost - cardCost2;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo.CardType != configDataSouShenCardInfo2.CardType)
		{
			return configDataSouShenCardInfo.CardType - configDataSouShenCardInfo2.CardType;
		}
		return _1 - _1;
	}
}
