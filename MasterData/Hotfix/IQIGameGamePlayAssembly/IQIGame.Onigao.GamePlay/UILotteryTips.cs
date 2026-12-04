using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILotteryTips : UIBaseWindow
{
	public enum Category
	{
		Up,
		Hero,
		Equip
	}

	protected class UIB_UILotteryTips
	{
		public ExButtonBack btnClose { get; protected set; }

		public ExButton btnClose2 { get; protected set; }

		public ExText textPoolName { get; protected set; }

		public GameObject ruleInfo { get; protected set; }

		public GameObject itemInfo { get; protected set; }

		public ExText textRuleDesc { get; protected set; }

		public ExText textPosibilityDesc { get; protected set; }

		public GameObject mouldCategory { get; protected set; }

		public GameObject mouldItem { get; protected set; }

		public ExToggle toggleItem { get; protected set; }

		public ExToggle toggleDesc { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExButton>("btnClose2", out var value2);
			btnClose2 = value2;
			__binding.TryGetVariableValue<ExText>("textPoolName", out var value3);
			textPoolName = value3;
			__binding.TryGetVariableValue<GameObject>("ruleInfo", out var value4);
			ruleInfo = value4;
			__binding.TryGetVariableValue<GameObject>("itemInfo", out var value5);
			itemInfo = value5;
			__binding.TryGetVariableValue<ExText>("textRuleDesc", out var value6);
			textRuleDesc = value6;
			__binding.TryGetVariableValue<ExText>("textPosibilityDesc", out var value7);
			textPosibilityDesc = value7;
			__binding.TryGetVariableValue<GameObject>("mouldCategory", out var value8);
			mouldCategory = value8;
			__binding.TryGetVariableValue<GameObject>("mouldItem", out var value9);
			mouldItem = value9;
			__binding.TryGetVariableValue<ExToggle>("toggleItem", out var value10);
			toggleItem = value10;
			__binding.TryGetVariableValue<ExToggle>("toggleDesc", out var value11);
			toggleDesc = value11;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILotteryTips",
		layer = EUILayer.Normal
	};

	private List<CfgLotteryCard> _upCards = new List<CfgLotteryCard>();

	private List<CfgLotteryCard> _heroCards = new List<CfgLotteryCard>();

	private List<CfgLotteryCard> _equipCards = new List<CfgLotteryCard>();

	private UIItemPool<UIN_LotteryIntroCategory> _categoryPool;

	private UIItemPool<UIN_LotteryIntroItem> _itemPool;

	private int _lotteryCid;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILotteryTips ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UILotteryTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_categoryPool = InitPool<UIN_LotteryIntroCategory>(ui.mouldCategory);
		_itemPool = InitPool<UIN_LotteryIntroItem>(ui.mouldItem);
	}

	protected override void OnShow(UIBaseData data)
	{
		_lotteryCid = (data as UD_LotteryTips).lotteryCid;
		if (ui.toggleItem.isOn)
		{
			RefreshItems();
		}
		else
		{
			ui.toggleItem.isOn = true;
		}
		RefreshDesc();
	}

	protected override void OnHide()
	{
		ClearItemList();
		_lotteryCid = 0;
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(Close);
		ui.btnClose2.onClick.AddListener(Close);
		ui.toggleItem.onValueChanged.AddListener(OnToggleItemValueChanged);
		ui.toggleDesc.onValueChanged.AddListener(OnToggleDescValueChanged);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void ClearItemList()
	{
		_upCards.Clear();
		_heroCards.Clear();
		_equipCards.Clear();
		_itemPool.HideAll();
		_categoryPool.HideAll();
	}

	private void OnToggleItemValueChanged(bool isOn)
	{
		if (isOn)
		{
			ui.ruleInfo.SetActive(value: false);
			ui.itemInfo.SetActive(value: true);
			RefreshItems();
		}
	}

	private void OnToggleDescValueChanged(bool isOn)
	{
		if (isOn)
		{
			ui.ruleInfo.SetActive(value: true);
			ui.itemInfo.SetActive(value: false);
			ClearItemList();
		}
	}

	private void RefreshDesc()
	{
		CfgLottery cfgLottery = TableCenter.lottery.Get(_lotteryCid);
		ui.textRuleDesc.text = cfgLottery.RuleDesc;
		ui.textPosibilityDesc.text = cfgLottery.PosibilityDesc;
	}

	private void RefreshItems()
	{
		ClearItemList();
		CfgLottery cfgLottery = TableCenter.lottery.Get(_lotteryCid);
		ui.textPoolName.text = cfgLottery.Name;
		if (cfgLottery.UpCardId != 0)
		{
			CfgLotteryCard item = TableCenter.lotteryCard.Get(cfgLottery.UpCardId);
			_upCards.Add(item);
		}
		CfgLotteryPool cfgLotteryPool = TableCenter.lotteryPool.Get(cfgLottery.PoolId);
		if (TableCenter.lotteryCard.packCardsMap.TryGetValue(cfgLotteryPool.SPPack, out var value))
		{
			foreach (int item2 in value)
			{
				CfgLotteryCard cfgLotteryCard = TableCenter.lotteryCard.Get(item2);
				if (cfgLotteryCard.Id != cfgLottery.UpCardId)
				{
					if (cfgLotteryCard.HeroId != 0)
					{
						_heroCards.Add(cfgLotteryCard);
					}
					else
					{
						_equipCards.Add(cfgLotteryCard);
					}
				}
			}
		}
		foreach (int otherPack in cfgLotteryPool.OtherPacks)
		{
			if (!TableCenter.lotteryCard.packCardsMap.TryGetValue(otherPack, out var value2))
			{
				continue;
			}
			foreach (int item3 in value2)
			{
				CfgLotteryCard cfgLotteryCard2 = TableCenter.lotteryCard.Get(item3);
				if (cfgLotteryCard2.Id != cfgLottery.UpCardId)
				{
					if (cfgLotteryCard2.HeroId != 0)
					{
						_heroCards.Add(cfgLotteryCard2);
					}
					else
					{
						_equipCards.Add(cfgLotteryCard2);
					}
				}
			}
		}
		RefreshCategory(Category.Up, _upCards);
		RefreshCategory(Category.Hero, _heroCards);
		RefreshCategory(Category.Equip, _equipCards);
	}

	private void RefreshCategory(Category category, List<CfgLotteryCard> cards)
	{
		if (cards.Count != 0)
		{
			_categoryPool.GetOne().Show(category, cards, _itemPool);
		}
	}
}
