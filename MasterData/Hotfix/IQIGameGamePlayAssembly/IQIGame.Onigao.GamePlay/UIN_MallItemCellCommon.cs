using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MallItemCellCommon : UIBaseNode
{
	protected class UIB_UIN_MallItemCellCommon
	{
		public GameObject leftTimesGo { get; protected set; }

		public ExText textLeftTimesValue { get; protected set; }

		public GameObject tagInfoGo { get; protected set; }

		public ExImage tagIcon { get; protected set; }

		public ExText tagInfo { get; protected set; }

		public ExImage qualityLine { get; protected set; }

		public ExText textItemName { get; protected set; }

		public ExImage icon { get; protected set; }

		public ExRawImage rawIcon { get; protected set; }

		public ExText textLimitCount { get; protected set; }

		public GameObject priceSortRoot { get; protected set; }

		public GameObject buyConditionGo { get; protected set; }

		public ExText textBuyCondition { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("leftTimesGo", out var value);
			leftTimesGo = value;
			__binding.TryGetVariableValue<ExText>("textLeftTimesValue", out var value2);
			textLeftTimesValue = value2;
			__binding.TryGetVariableValue<GameObject>("tagInfoGo", out var value3);
			tagInfoGo = value3;
			__binding.TryGetVariableValue<ExImage>("tagIcon", out var value4);
			tagIcon = value4;
			__binding.TryGetVariableValue<ExText>("tagInfo", out var value5);
			tagInfo = value5;
			__binding.TryGetVariableValue<ExImage>("qualityLine", out var value6);
			qualityLine = value6;
			__binding.TryGetVariableValue<ExText>("textItemName", out var value7);
			textItemName = value7;
			__binding.TryGetVariableValue<ExImage>("icon", out var value8);
			icon = value8;
			__binding.TryGetVariableValue<ExRawImage>("rawIcon", out var value9);
			rawIcon = value9;
			__binding.TryGetVariableValue<ExText>("textLimitCount", out var value10);
			textLimitCount = value10;
			__binding.TryGetVariableValue<GameObject>("priceSortRoot", out var value11);
			priceSortRoot = value11;
			__binding.TryGetVariableValue<GameObject>("buyConditionGo", out var value12);
			buyConditionGo = value12;
			__binding.TryGetVariableValue<ExText>("textBuyCondition", out var value13);
			textBuyCondition = value13;
		}
	}

	private UIN_MallItemPrice mallItemPrice;

	private CfgMallItem cfgMallItem;

	private bool isUpdateTimeLimit;

	protected UIB_UIN_MallItemCellCommon ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MallItemCellCommon();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		mallItemPrice = InitChildNode<UIN_MallItemPrice>(ui.priceSortRoot);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		mallItemPrice = null;
		cfgMallItem = null;
		isUpdateTimeLimit = false;
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		if (isUpdateTimeLimit)
		{
			RefreshTimeLimitView();
		}
	}

	public void Show(CfgMallItem cfgMallItem)
	{
		Show();
		this.cfgMallItem = cfgMallItem;
		ui.textItemName.text = this.cfgMallItem.Name;
		mallItemPrice.Show(this.cfgMallItem);
		ShowIcon();
		ShowTagInfo();
		ShowTimeLimit();
		ShowBuyCondition();
		ShowLimitBuyCount();
		int num = 0;
		for (int i = 0; i < cfgMallItem.Item.Count; i++)
		{
			CfgItem cfgItem = TableCenter.item.Get(cfgMallItem.Item.get_Item(i));
			num = Math.Max(num, cfgItem.Quality);
		}
		SetImageSprite(ui.qualityLine, APIUIMall.GetImgQualityLinePath(num));
	}

	private void ShowIcon()
	{
		bool flag = cfgMallItem.ShowItem == MallShowItemType.SingleItem;
		string iconAssetPath = GetIconAssetPath(flag);
		ui.icon.SetActive(flag);
		ui.rawIcon.SetActive(!flag);
		if (flag)
		{
			SetImageSprite(ui.icon, iconAssetPath);
		}
		else
		{
			SetRawImageTexture(ui.rawIcon, iconAssetPath);
		}
	}

	private void ShowTagInfo()
	{
		MallItemTag tag = cfgMallItem.Tag;
		bool flag = tag != MallItemTag.None;
		ui.tagInfoGo.SetActive(flag);
		if (flag)
		{
			SetImageSprite(ui.tagIcon, APIUIMall.GetMailItemTagIconPath((int)tag));
			ui.tagInfo.text = APIUIMall.GetMallItemTagName(tag);
		}
	}

	private void ShowLimitBuyCount()
	{
		bool flag = cfgMallItem.LimitType != MallLimitBuyCountType.None;
		if (flag)
		{
			int buyCount = Singleton<MallModule>.Instance.GetBuyCount(cfgMallItem.Id);
			ui.textLimitCount.text = APIUIMall.GetStrMallLimitBuyCount(cfgMallItem.LimitType, cfgMallItem.LimitTimes, buyCount);
		}
		ui.textLimitCount.SetActive(flag);
	}

	private void ShowBuyCondition()
	{
		bool flag = Singleton<MallModule>.Instance.CheckConditionIsCanBuy(cfgMallItem);
		ui.buyConditionGo.SetActive(!flag);
		if (!flag)
		{
			CfgCondition cfgCondition = TableCenter.condition.Get(cfgMallItem.ConditionId);
			ui.textBuyCondition.text = cfgCondition.FailDesc;
		}
	}

	private void ShowTimeLimit()
	{
		bool flag = false;
		if (cfgMallItem.TimeLimitType != MallTimeLimitType.None)
		{
			flag = Singleton<MallModule>.Instance.GetMallLimitSeconds(cfgMallItem) > 0;
		}
		isUpdateTimeLimit = flag;
		RefreshTimeLimitView();
	}

	private void RefreshTimeLimitView()
	{
		if (isUpdateTimeLimit)
		{
			int mallLimitSeconds = Singleton<MallModule>.Instance.GetMallLimitSeconds(cfgMallItem);
			ui.textLeftTimesValue.text = APICommon.GetDayHoursOrHourMinuteSeconds(mallLimitSeconds);
			isUpdateTimeLimit = mallLimitSeconds > 0;
		}
		ui.leftTimesGo.SetActive(isUpdateTimeLimit);
	}

	private string GetIconAssetPath(bool isSingleItem)
	{
		if (isSingleItem)
		{
			if (cfgMallItem.Item.Count <= 0)
			{
				return string.Empty;
			}
			return TableCenter.item.Get(cfgMallItem.Item.get_Item(0))?.Icon_fullPath;
		}
		return cfgMallItem.BG_fullPath;
	}
}
