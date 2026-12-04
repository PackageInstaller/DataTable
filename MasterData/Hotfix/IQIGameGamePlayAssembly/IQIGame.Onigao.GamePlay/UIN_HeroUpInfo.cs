using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroUpInfo : UIBaseNode
{
	protected class UIB_UIN_HeroUpInfo
	{
		public GameObject costMoney { get; protected set; }

		public GameObject needRoot { get; protected set; }

		public GameObject maxLv { get; protected set; }

		public ExButton btnMax { get; protected set; }

		public ExButton btnNext { get; protected set; }

		public ExButton btnAwake { get; protected set; }

		public ExButton btnUpdate { get; protected set; }

		public ExButton btnClear { get; protected set; }

		public GameObject costItems { get; protected set; }

		public ExText textLv { get; protected set; }

		public ExText textAwakeLv { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value);
			costMoney = value;
			__binding.TryGetVariableValue<GameObject>("needRoot", out var value2);
			needRoot = value2;
			__binding.TryGetVariableValue<GameObject>("maxLv", out var value3);
			maxLv = value3;
			__binding.TryGetVariableValue<ExButton>("btnMax", out var value4);
			btnMax = value4;
			__binding.TryGetVariableValue<ExButton>("btnNext", out var value5);
			btnNext = value5;
			__binding.TryGetVariableValue<ExButton>("btnAwake", out var value6);
			btnAwake = value6;
			__binding.TryGetVariableValue<ExButton>("btnUpdate", out var value7);
			btnUpdate = value7;
			__binding.TryGetVariableValue<ExButton>("btnClear", out var value8);
			btnClear = value8;
			__binding.TryGetVariableValue<GameObject>("costItems", out var value9);
			costItems = value9;
			__binding.TryGetVariableValue<ExText>("textLv", out var value10);
			textLv = value10;
			__binding.TryGetVariableValue<ExText>("textAwakeLv", out var value11);
			textAwakeLv = value11;
		}
	}

	private UIN_CostMoney costMoney;

	private PrearrangedListAdapter<UIN_HeroUpItem> costItems;

	private int cntItemCost;

	private HeroData heroData;

	private int lvInit;

	private int lvCurr;

	private int lvMax;

	private int expInit;

	private int expAddTotal;

	private int expCurr;

	private int expNext;

	private int upLvCostMoney;

	private Dictionary<int, int> itemCost = new Dictionary<int, int>();

	private Dictionary<int, int> _itemExp = new Dictionary<int, int>();

	private Dictionary<int, int> itemExp
	{
		get
		{
			if (_itemExp.Count <= 0)
			{
				IReadOnlyList<int> upLvCostItems = APIUIHeroInfo.UpLvCostItems;
				for (int i = 0; i < upLvCostItems.Count; i += 2)
				{
					_itemExp.set_Item(upLvCostItems.get_Item(i), upLvCostItems.get_Item(i + 1));
				}
			}
			return _itemExp;
		}
	}

	protected UIB_UIN_HeroUpInfo ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroUpInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		costItems = InitPrearrangedList<UIN_HeroUpItem>(ui.costItems, OnCostItemChanged);
		UIN_HeroUpItem.onItemClicked = ManuallySelectItem;
		UIN_HeroUpItem.onItemSubClicked = SubSelectItem;
		ui.btnAwake.onClick.AddListener(OnClickBtnAwake);
		ui.btnClear.onClick.AddListener(OnClickBtnClear);
		ui.btnMax.onClick.AddListener(OnClickBtnMaxLv);
		ui.btnNext.onClick.AddListener(OnClickBtnNextLv);
		ui.btnUpdate.onClick.AddListener(OnClickBtnUpdate);
		cntItemCost = APIUIHeroInfo.UpLvCostItems.Count / APIUIHeroInfo.OneUpHeroLvCostCount;
	}

	private void ManuallySelectItem(int itemCid)
	{
		if (lvCurr < lvMax)
		{
			itemCost.TryGetValue(itemCid, out var value);
			if (value >= Singleton<ItemModule>.Instance.GetNum(itemCid))
			{
				NoticeModule.ShowNoticeNoCall(20086);
				return;
			}
			AddItemCost(itemCid, 1);
			RefreshPreview();
		}
	}

	private void SubSelectItem(int itemCid)
	{
		if (itemCost.TryGetValue(itemCid, out var value) && value > 0)
		{
			AddItemCost(itemCid, -1);
			RefreshPreview();
		}
	}

	private void RefreshPreview()
	{
		int num = lvInit;
		int num2 = expInit + expAddTotal;
		while (num2 >= 0 && num < lvMax)
		{
			CfgHeroLevel cfgHeroLevel = TableCenter.heroLevel.Get(num);
			num2 -= cfgHeroLevel.NextEXP;
			if (num2 >= 0)
			{
				num++;
			}
		}
		lvCurr = num;
		expNext = TableCenter.heroLevel.Get(lvCurr).NextEXP;
		if (num == lvMax)
		{
			expCurr = expNext;
		}
		else
		{
			expCurr = num2 + expNext;
		}
		ViewUpPreview();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		heroData = null;
	}

	protected override void OnDispose()
	{
		costMoney = null;
		costItems = null;
	}

	public void Show(HeroData heroData)
	{
		this.heroData = heroData;
		if (heroData != null)
		{
			Show();
			ViewShow();
		}
	}

	private void OnClickBtnAwake()
	{
		if (parentNode is UIN_HeroUpdate uIN_HeroUpdate)
		{
			uIN_HeroUpdate.ViewUp(isAwaken: true);
		}
	}

	private void OnClickBtnClear()
	{
		ViewOriginal();
	}

	private void OnClickBtnMaxLv()
	{
		if (lvCurr == lvMax)
		{
			return;
		}
		int num = lvMax - lvCurr;
		int toLv = ((num > 2) ? (lvCurr + num / 2) : (lvCurr + 1));
		int num2 = toLv;
		bool flag = false;
		while (CalcPreview(ref toLv))
		{
			flag = true;
			if (toLv < num2 || toLv == lvMax)
			{
				break;
			}
			if (toLv > lvMax)
			{
				toLv = lvMax;
				CalcPreview(ref toLv);
				break;
			}
			num = lvMax - toLv;
			toLv = ((num > 2) ? (toLv + num / 2) : (toLv + 1));
			num2 = toLv;
		}
		if (flag)
		{
			RefreshPreview();
		}
	}

	private void OnClickBtnNextLv()
	{
		int toLv = Math.Min(lvCurr + 1, lvMax);
		if (lvCurr != toLv && CalcPreview(ref toLv))
		{
			lvCurr = toLv;
			ViewUpPreview();
		}
	}

	private void OnClickBtnUpdate()
	{
		if (itemCost.Count == 0)
		{
			NoticeModule.ShowNoticeNoCall(11000);
		}
		else if (costMoney.CheckIsEnough())
		{
			SendUpLv().Forget();
		}
	}

	private async UniTaskVoid SendUpLv()
	{
		Dictionary<int, int> allCost = DictionaryPool<int, int>.Get();
		foreach (KeyValuePair<int, int> item in itemCost)
		{
			if (item.Value > 0)
			{
				allCost.Add(item.Key, item.Value);
			}
		}
		if (allCost.Count <= 0)
		{
			DictionaryPool<int, int>.Put(allCost);
			return;
		}
		CNetHero.UpLevelResultData upLevelResultData = await HeroModule.NetCore.CS_upLevel(heroData.cid, allCost);
		DictionaryPool<int, int>.Put(allCost);
		if (upLevelResultData.IsSuccess)
		{
			List<int> list = ListPool<int>.Get();
			int[] upLevelShowAttributeIds = APIUIHeroInfo.UpLevelShowAttributeIds;
			foreach (int attrType in upLevelShowAttributeIds)
			{
				list.Add(heroData.GetAttr(attrType));
			}
			Singleton<HeroModule>.Instance.UpHeroByPOD(upLevelResultData.heroPOD);
			if (lvInit < heroData.level)
			{
				UD_HeroUpLv uData = UD_HeroUpLv.NewFromPool().SyncUpLeve(heroData, lvInit, list);
				OpenUI<UIHeroUpdatePop>(uData);
			}
			else
			{
				ListPool<int>.Put(list);
			}
			if (lvMax <= heroData.level)
			{
				(parentNode as UIN_HeroUpdate)?.ViewDefault();
			}
			else
			{
				ViewShow();
			}
		}
	}

	private void ViewShow()
	{
		ViewOriginal();
		bool flag = lvMax <= lvCurr;
		ui.maxLv.SetActive(flag);
		ui.needRoot.SetActive(!flag);
	}

	private void ViewOriginal()
	{
		if (heroData != null)
		{
			lvInit = heroData.level;
			lvCurr = lvInit;
			lvMax = heroData.maxLv;
			expInit = heroData.exp;
			expCurr = expInit;
			expNext = heroData.cfgLv.NextEXP;
			upLvCostMoney = 0;
			expAddTotal = 0;
			itemCost.Clear();
			ViewLv(lvCurr);
			ui.btnAwake.text = APIUIHeroInfo.GetAwakenLevelTitle(heroData.awakenLevel);
			ui.textAwakeLv.text = APIUIHeroInfo.ConvertRoman1To5(heroData.awakenLevel);
			costMoney.Hide();
			costItems.RefillCells(cntItemCost);
		}
	}

	private void ViewLv(int lv)
	{
		ui.textLv.text = lv.ToString();
	}

	private bool CalcPreview(ref int toLv)
	{
		bool result = false;
		IReadOnlyList<int> upLvCostItems = APIUIHeroInfo.UpLvCostItems;
		int num = 0;
		for (int i = lvInit; i < toLv; i++)
		{
			CfgHeroLevel cfgHeroLevel = TableCenter.heroLevel.Get(i);
			if (cfgHeroLevel != null)
			{
				num += cfgHeroLevel.NextEXP;
			}
		}
		num -= expInit + expAddTotal;
		int num2 = Singleton<ItemModule>.Instance.GetNum(APIUIHeroInfo.UpLvCostMoney.get_Item(0)) / APIUIHeroInfo.UpLvCostMoney.get_Item(1) - expAddTotal;
		int num3 = (cntItemCost - 1) * APIUIHeroInfo.OneUpHeroLvCostCount;
		if (num <= 0 || num3 < 0 || num2 <= 0)
		{
			return false;
		}
		for (int j = 0; j < upLvCostItems.Count; j += 2)
		{
			int num4 = upLvCostItems.get_Item(j);
			itemExp.TryGetValue(num4, out var value);
			if (value <= 0)
			{
				continue;
			}
			int num5 = Singleton<ItemModule>.Instance.GetNum(num4);
			itemCost.TryGetValue(num4, out var value2);
			int num6 = Math.Min(num5 - value2, num2 / value);
			if (num6 > 0)
			{
				int num7 = num / value;
				if (num - num7 * value > 0)
				{
					num7++;
				}
				if (num7 <= num6)
				{
					AddItemCost(num4, num7);
					int num8 = num7 * value;
					num -= num8;
					num2 -= num8;
					result = true;
					break;
				}
				AddItemCost(num4, num6);
				int num9 = num6 * value;
				num -= num9;
				num2 -= num9;
				result = true;
			}
		}
		if (num <= 0)
		{
			expCurr = num * -1;
			expNext = TableCenter.heroLevel.Get(toLv)?.NextEXP ?? 0;
			while (expNext > 0 && expCurr >= expNext && toLv <= lvMax)
			{
				int num10 = toLv + 1;
				if (num10 > lvMax)
				{
					break;
				}
				toLv = num10;
				expCurr -= expNext;
				CfgHeroLevel cfgHeroLevel2 = TableCenter.heroLevel.Get(toLv);
				if (cfgHeroLevel2 != null)
				{
					expNext = cfgHeroLevel2.NextEXP;
				}
			}
		}
		else
		{
			int num11 = expInit + expAddTotal;
			int num12 = lvInit;
			do
			{
				expNext = TableCenter.heroLevel.Get(num12)?.NextEXP ?? 0;
				if (num11 >= expNext)
				{
					num11 -= expNext;
					num12++;
				}
			}
			while (expNext > 0 && num11 >= expNext && num12 != toLv);
			toLv = num12;
			expCurr = num11;
		}
		return result;
	}

	private void AddItemCost(int itemId, int changeNum)
	{
		itemCost.TryAdd(itemId, 0);
		itemCost.get_Item(itemId) += changeNum;
		RefreshExpAddTotal();
	}

	private void SetItemCost(int itemId, int num)
	{
		itemCost.set_Item(itemId, num);
		RefreshExpAddTotal();
	}

	private void RefreshExpAddTotal()
	{
		expAddTotal = 0;
		foreach (KeyValuePair<int, int> item in itemCost)
		{
			itemExp.TryGetValue(item.Key, out var value);
			expAddTotal += item.Value * value;
		}
	}

	private void CalcPreviewCostMoney()
	{
		upLvCostMoney = 0;
		if (expAddTotal > 0)
		{
			IReadOnlyList<int> readOnlyList = APIUIHeroInfo.UpLvCostMoney;
			upLvCostMoney = readOnlyList.get_Item(1) * expAddTotal;
		}
	}

	private void ViewUpPreview()
	{
		costItems.RefillCells(cntItemCost);
		CalcPreviewCostMoney();
		if (upLvCostMoney > 0)
		{
			costMoney.Show(APIUIHeroInfo.UpLvCostMoney.get_Item(0), upLvCostMoney);
		}
		else
		{
			costMoney.Hide();
		}
		ViewLv(lvCurr);
	}

	private void OnCostItemChanged(UIN_HeroUpItem item, int index)
	{
		int index2 = APIUIHeroInfo.OneUpHeroLvCostCount * index;
		int num = APIUIHeroInfo.UpLvCostItems.get_Item(index2);
		itemCost.TryGetValue(num, out var value);
		item.Show(num, value);
	}
}
