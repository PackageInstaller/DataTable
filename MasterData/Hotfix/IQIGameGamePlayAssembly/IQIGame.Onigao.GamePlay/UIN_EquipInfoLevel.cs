using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipInfoLevel : UIBaseNode
{
	protected class UIB_UIN_EquipInfoLevel
	{
		public ExButton buttonRight { get; protected set; }

		public ExButton buttonLeft { get; protected set; }

		public GameObject previewLv { get; protected set; }

		public ExText textPreLv { get; protected set; }

		public ExText textPreLv2 { get; protected set; }

		public ExText textLv { get; protected set; }

		public ExProgressBar expBar { get; protected set; }

		public GameObject attributeMould { get; protected set; }

		public ExButton btnMax { get; protected set; }

		public ExButton btnClear { get; protected set; }

		public ExButton btnNext { get; protected set; }

		public ExText textLimitLv { get; protected set; }

		public ExButton btnUpdate { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public GameObject lvMax { get; protected set; }

		public GameObject costItem { get; protected set; }

		public GameObject previewBtnRoot { get; protected set; }

		public GameObject equipBody { get; protected set; }

		public GameObject preLv2 { get; protected set; }

		public GameObject bodyStar { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("buttonRight", out var value);
			buttonRight = value;
			__binding.TryGetVariableValue<ExButton>("buttonLeft", out var value2);
			buttonLeft = value2;
			__binding.TryGetVariableValue<GameObject>("previewLv", out var value3);
			previewLv = value3;
			__binding.TryGetVariableValue<ExText>("textPreLv", out var value4);
			textPreLv = value4;
			__binding.TryGetVariableValue<ExText>("textPreLv2", out var value5);
			textPreLv2 = value5;
			__binding.TryGetVariableValue<ExText>("textLv", out var value6);
			textLv = value6;
			__binding.TryGetVariableValue<ExProgressBar>("expBar", out var value7);
			expBar = value7;
			__binding.TryGetVariableValue<GameObject>("attributeMould", out var value8);
			attributeMould = value8;
			__binding.TryGetVariableValue<ExButton>("btnMax", out var value9);
			btnMax = value9;
			__binding.TryGetVariableValue<ExButton>("btnClear", out var value10);
			btnClear = value10;
			__binding.TryGetVariableValue<ExButton>("btnNext", out var value11);
			btnNext = value11;
			__binding.TryGetVariableValue<ExText>("textLimitLv", out var value12);
			textLimitLv = value12;
			__binding.TryGetVariableValue<ExButton>("btnUpdate", out var value13);
			btnUpdate = value13;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value14);
			costMoney = value14;
			__binding.TryGetVariableValue<GameObject>("lvMax", out var value15);
			lvMax = value15;
			__binding.TryGetVariableValue<GameObject>("costItem", out var value16);
			costItem = value16;
			__binding.TryGetVariableValue<GameObject>("previewBtnRoot", out var value17);
			previewBtnRoot = value17;
			__binding.TryGetVariableValue<GameObject>("equipBody", out var value18);
			equipBody = value18;
			__binding.TryGetVariableValue<GameObject>("preLv2", out var value19);
			preLv2 = value19;
			__binding.TryGetVariableValue<GameObject>("bodyStar", out var value20);
			bodyStar = value20;
		}
	}

	private UIN_EquipBody _equipBody;

	private ListScrollAdapter<UIN_EquipInfoLevelAttribute> attrs;

	private UIN_CostMoney costMoney;

	private ListScrollAdapter<UIN_CommonCostItemReduce> costItems;

	private UD_EquipInfo udEquip;

	private int equipCount;

	private int equipIndex;

	private bool isLvChg;

	private int lvInit;

	private int lvCurr;

	private int lvMax;

	private bool isMaxLvInit;

	private int expInit;

	private int expCurr;

	private int expNext;

	private float expRateInit;

	private int upLvCostMoney;

	private int addAllExp;

	private Dictionary<int, int> upLvCost = new Dictionary<int, int>();

	private int cntItemCost;

	protected UIB_UIN_EquipInfoLevel ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipInfoLevel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.buttonRight.onClick.AddListener(OnClickRight);
		ui.buttonLeft.onClick.AddListener(OnClickLeft);
		ui.btnClear.onClick.AddListener(OnClickBtnClear);
		ui.btnMax.onClick.AddListener(OnClickBtnMaxLv);
		ui.btnNext.onClick.AddListener(OnClickBtnNextLv);
		ui.btnUpdate.onClick.AddListener(OnClickUp);
		_equipBody = InitChildNode<UIN_EquipBody>(ui.equipBody);
		_equipBody.InitStarDisplay(ui.bodyStar);
		_equipBody.SetCallClickView(OnClickEquipView);
		attrs = InitListScroll<UIN_EquipInfoLevelAttribute>(ui.attributeMould, OnAttrChanged);
		costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		costItems = InitListScroll<UIN_CommonCostItemReduce>(ui.costItem, OnCostItemChanged);
		costItems.InitUnitUpdate();
		cntItemCost = APIUIEquip.UpLvCostItems.Count / APIUIEquip.OneCostItemCount;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnClickRight()
	{
		GetBelongUI()?.ChangeEquip(isNext: true);
	}

	private UIEquipInfo GetBelongUI()
	{
		return belongWindow as UIEquipInfo;
	}

	private void OnClickLeft()
	{
		GetBelongUI()?.ChangeEquip(isNext: false);
	}

	private void OnClickEquipView()
	{
		GetBelongUI()?.ShowEquipPicture();
	}

	private void OnClickBtnClear()
	{
		Refresh();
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
			lvCurr = toLv;
			isLvChg = lvCurr != lvInit;
			ViewUpPreview();
		}
	}

	private void OnClickBtnNextLv()
	{
		int toLv = Math.Min(lvCurr + 1, lvMax);
		if (lvCurr != toLv && CalcPreview(ref toLv))
		{
			lvCurr = toLv;
			isLvChg = lvCurr != lvInit;
			ViewUpPreview();
		}
	}

	private void OnClickUp()
	{
		if (upLvCost == null || upLvCost.Count == 0)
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
		foreach (KeyValuePair<int, int> item in upLvCost)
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
		ItemEquipmentData equipItem = udEquip.equipItem;
		CNetEquip.UpLevelResultData upLevelResultData = await EquipmentModule.NetCore.CS_upLevel(equipItem.id, allCost);
		DictionaryPool<int, int>.Put(allCost);
		if (upLevelResultData.IsSuccess)
		{
			NoticeModule.ShowUIItemGet(upLevelResultData.returnItems);
			(parentNode as UIEquipInfo)?.Refresh();
			Singleton<EquipmentModule>.Instance.RefreshEquipmentRedDot();
		}
	}

	protected override void OnDispose()
	{
		_equipBody = null;
		attrs = null;
		costMoney = null;
		costItems = null;
		udEquip = null;
		equipIndex = 0;
		equipCount = 0;
	}

	public void Show(UD_EquipInfo udEquip)
	{
		Show();
		this.udEquip = udEquip;
		equipCount = udEquip.equipCount;
		equipIndex = udEquip.equipIndex;
		Refresh();
	}

	private void Refresh(ItemEquipmentData equipItem = null)
	{
		equipItem = ((equipItem == null) ? udEquip.equipItem : equipItem);
		udEquip.ChangeEquip(equipItem);
		RefreshData();
		_equipBody.Refresh(equipItem);
		ViewBtn();
		ViewPreLv();
		ViewExpBar(expCurr, expNext);
		ViewLv(lvCurr);
		ViewLimitLv();
		ViewMax();
		ViewAttribute();
		ViewCostMoney();
		ViewCostItem();
	}

	private void RefreshData()
	{
		ItemEquipmentData equipItem = udEquip.equipItem;
		lvInit = equipItem.level;
		lvCurr = lvInit;
		lvMax = equipItem.maxLv;
		isMaxLvInit = lvMax <= lvInit;
		expInit = equipItem.exp;
		expCurr = expInit;
		expNext = equipItem.cfgLv.NextExp;
		expRateInit = ((expNext > 0) ? ((float)expInit / (float)expNext) : 0f);
		isLvChg = false;
		upLvCostMoney = 0;
		addAllExp = 0;
		upLvCost.Clear();
	}

	private void ViewBtn()
	{
		ui.buttonRight.SetActive(equipIndex < equipCount - 1);
		ui.buttonLeft.SetActive(equipIndex > 0);
		ui.btnUpdate.SetActive(!isMaxLvInit);
		ui.previewBtnRoot.SetActive(!isMaxLvInit);
	}

	private void ViewPreLv()
	{
		ui.previewLv.SetActive(isLvChg);
		ui.preLv2.SetActive(isLvChg);
		if (isLvChg)
		{
			string text = "+" + (lvCurr - lvInit);
			ui.textPreLv.text = text;
			ui.textPreLv2.text = text;
		}
	}

	private void ViewExpBar(int expCurr, int expNext)
	{
		bool flag = lvCurr >= lvMax;
		int num;
		int num2;
		if (flag)
		{
			num = ((lvInit != lvCurr) ? 1 : 0);
			if (num != 0)
			{
				num2 = 0;
				goto IL_0034;
			}
		}
		else
		{
			num = 0;
		}
		num2 = expInit;
		goto IL_0034;
		IL_0034:
		int num3 = num2;
		int num4 = ((num == 0) ? expCurr : 0);
		ui.expBar.SetValue(num3, expNext).SetPreviewValue(num4);
		ExImage progressBar = ui.expBar.progressBar;
		if (progressBar != null)
		{
			progressBar.SetActive(!isLvChg);
		}
		num3 = ((!flag) ? expCurr : 0);
		expNext = ((!flag) ? expNext : 0);
		ui.expBar.text = APIUIEquip.GetNextExpStr(num3, expNext);
	}

	private void ViewLv(int lv)
	{
		ui.textLv.text = lv.ToString();
	}

	private void ViewLimitLv()
	{
		ui.textLimitLv.text = $"{lvInit}/{lvMax}";
	}

	private void ViewAttribute()
	{
		int count = udEquip.allAttributeCids.Count;
		attrs.RefillCells(count);
	}

	private void OnAttrChanged(UIN_EquipInfoLevelAttribute item, int index)
	{
		int num = udEquip.allAttributeCids.get_Item(index);
		float attributeValue = udEquip.GetAttributeValue(num);
		float num2 = ((!isLvChg) ? 0f : ((float)(lvCurr - lvInit) * udEquip.GetLevelAttributeGrowth(num)));
		item.Show(num, attributeValue, attributeValue + num2);
	}

	private void ViewMax()
	{
		ui.lvMax.SetActive(isMaxLvInit);
	}

	private void ViewCostMoney()
	{
		if (upLvCostMoney > 0)
		{
			costMoney.Show(APIUIEquip.UpLvCostMoney.get_Item(0), upLvCostMoney);
		}
		else
		{
			costMoney.Hide();
		}
	}

	private void ViewCostItem()
	{
		costItems.RefillCells(cntItemCost);
	}

	private void OnCostItemChanged(UIN_CommonCostItemReduce item, int index)
	{
		int index2 = APIUIEquip.OneCostItemCount * index;
		int num = APIUIEquip.UpLvCostItems.get_Item(index2);
		int value = 0;
		upLvCost.TryGetValue(num, out value);
		item.Show(num, value);
		item.SetCallOnCountChanged(OnCostCountChanged);
	}

	private bool CalcPreview(ref int toLv)
	{
		addAllExp = 0;
		upLvCost.Clear();
		if (cntItemCost <= 0)
		{
			return false;
		}
		int num = 0;
		for (int i = lvInit; i < toLv; i++)
		{
			CfgEquipLevel cfgEquipLevel = TableCenter.equipLevel.Get(i);
			if (cfgEquipLevel != null)
			{
				num += cfgEquipLevel.NextExp;
			}
		}
		num -= expInit;
		int num2 = 0;
		if (num <= 0)
		{
			return false;
		}
		IReadOnlyList<int> upLvCostItems = APIUIEquip.UpLvCostItems;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		List<int> list = ListPool<int>.Get();
		int num7 = upLvCostItems.Count - APIUIEquip.OneCostItemCount;
		while (num > 0 && num2 <= num7)
		{
			num3 = upLvCostItems.get_Item(num2);
			num6 = Singleton<ItemModule>.Instance.GetNum(num3);
			if (num6 > 0)
			{
				if (!list.Contains(num2))
				{
					list.Add(num2);
				}
				num4 = upLvCostItems.get_Item(num2 + 1);
				if (num > num4)
				{
					bool flag = upLvCost.TryGetValue(num3, out var value);
					if (value < num6)
					{
						num5 += num4;
						value++;
						if (flag)
						{
							upLvCost.set_Item(num3, value);
						}
						else
						{
							upLvCost.Add(num3, value);
						}
						num -= num4;
						continue;
					}
				}
			}
			num2 += APIUIEquip.OneCostItemCount;
		}
		int num8 = -1;
		if (list.Count > 0)
		{
			num8 = list.get_Item(0);
			list.Remove(num8);
		}
		while (num > 0 && num8 >= 0)
		{
			num3 = upLvCostItems.get_Item(num8);
			num6 = Singleton<ItemModule>.Instance.GetNum(num3);
			if (num6 <= 0)
			{
				continue;
			}
			bool flag2 = upLvCost.TryGetValue(num3, out var value2);
			if (value2 < num6)
			{
				num4 = upLvCostItems.get_Item(num8 + 1);
				num5 += num4;
				value2++;
				if (flag2)
				{
					upLvCost.set_Item(num3, value2);
				}
				else
				{
					upLvCost.Add(num3, value2);
				}
				num -= num4;
			}
			else if (list.Count > 0)
			{
				num8 = list.get_Item(0);
				list.Remove(num8);
			}
			else
			{
				num8 = -1;
			}
		}
		ListPool<int>.Put(list);
		if (num <= 0)
		{
			expCurr = num * -1;
			expNext = TableCenter.equipLevel.Get(toLv)?.NextExp ?? 0;
			while (expNext > 0 && expCurr >= expNext && toLv <= lvMax)
			{
				int num9 = toLv + 1;
				if (num9 > lvMax)
				{
					break;
				}
				toLv = num9;
				expCurr -= expNext;
				CfgEquipLevel cfgEquipLevel2 = TableCenter.equipLevel.Get(toLv);
				if (cfgEquipLevel2 != null)
				{
					expNext = cfgEquipLevel2.NextExp;
				}
			}
		}
		else
		{
			int num10 = expInit + num5;
			int num11 = lvInit;
			do
			{
				expNext = TableCenter.equipLevel.Get(num11)?.NextExp ?? 0;
				if (num10 >= expNext)
				{
					num10 -= expNext;
					num11++;
				}
			}
			while (expNext > 0 && num10 >= expNext && num11 != toLv);
			toLv = num11;
			expCurr = num10;
			expNext = TableCenter.equipLevel.Get(toLv)?.NextExp ?? 0;
		}
		addAllExp = ((num5 > 0) ? num5 : 0);
		return upLvCost.Count > 0;
	}

	private void CalcPreviewCostMoney()
	{
		upLvCostMoney = 0;
		if (addAllExp > 0)
		{
			IReadOnlyList<int> readOnlyList = APIUIEquip.UpLvCostMoney;
			upLvCostMoney = readOnlyList.get_Item(1) * addAllExp;
		}
	}

	private void ViewUpPreview()
	{
		ViewPreLv();
		ViewAttribute();
		CalcPreviewCostMoney();
		ViewCostMoney();
		ViewCostItem();
		ViewLv(lvCurr);
		ViewExpBar(expCurr, expNext);
	}

	private void OnCostCountChanged(int itemCid, int costNum)
	{
		if (costNum > 0)
		{
			upLvCost.set_Item(itemCid, costNum);
		}
		else
		{
			upLvCost.Remove(itemCid);
		}
		RecalculatePreviewBySelectedCost();
	}

	private void RecalculatePreviewBySelectedCost()
	{
		addAllExp = 0;
		foreach (KeyValuePair<int, int> item in upLvCost)
		{
			int costItemExp = GetCostItemExp(item.Key);
			addAllExp += costItemExp * item.Value;
		}
		lvCurr = lvInit;
		expCurr = expInit + addAllExp;
		expNext = TableCenter.equipLevel.Get(lvCurr)?.NextExp ?? 0;
		while (lvCurr < lvMax && expNext > 0 && expCurr >= expNext)
		{
			expCurr -= expNext;
			lvCurr++;
			expNext = TableCenter.equipLevel.Get(lvCurr)?.NextExp ?? 0;
		}
		isLvChg = lvCurr > lvInit;
		ViewUpPreview();
	}

	private int GetCostItemExp(int itemCid)
	{
		for (int i = 0; i < cntItemCost; i++)
		{
			int num = i * APIUIEquip.OneCostItemCount;
			if (APIUIEquip.UpLvCostItems.get_Item(num) == itemCid)
			{
				return APIUIEquip.UpLvCostItems.get_Item(num + 1);
			}
		}
		return 0;
	}
}
