using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIMall : UIBaseWindow
{
	protected class UIB_UIMall
	{
		public ExLoopHorizontalScrollRect mallTypeTabLoopList { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public GameObject mallActivePanel { get; protected set; }

		public ExLoopVerticalScrollRect mallSubTypeTabLoopList { get; protected set; }

		public GameObject mallMonthCardPanel { get; protected set; }

		public GameObject mallRechargePanel { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public GameObject mallNormalPanel { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("mallTypeTabLoopList", out var value);
			mallTypeTabLoopList = value;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value2);
			topLeftBack = value2;
			__binding.TryGetVariableValue<GameObject>("mallActivePanel", out var value3);
			mallActivePanel = value3;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("mallSubTypeTabLoopList", out var value4);
			mallSubTypeTabLoopList = value4;
			__binding.TryGetVariableValue<GameObject>("mallMonthCardPanel", out var value5);
			mallMonthCardPanel = value5;
			__binding.TryGetVariableValue<GameObject>("mallRechargePanel", out var value6);
			mallRechargePanel = value6;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value7);
			assetBar = value7;
			__binding.TryGetVariableValue<GameObject>("mallNormalPanel", out var value8);
			mallNormalPanel = value8;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIMall",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	protected UIN_AssetBar _moneyPanel;

	protected LoopScrollAdapter<UIN_MallTypeTab> mallTypeTabs;

	protected LoopScrollAdapter<UIN_MallSubTypeTab> mallSubTypeTabs;

	protected List<int> mainTypeList = ListPool<int>.Get();

	protected List<int> subTypeCidList = ListPool<int>.Get();

	protected MallOriginalType originalType;

	private int mainTypeIndex;

	private int subTypeIndex;

	private int mallTypeCid;

	private bool isShowSubType;

	public override IUICreateConfig createConfig => _createConfig;

	protected UD_UIMall _ud => _data as UD_UIMall;

	protected UIB_UIMall ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIMall();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		_moneyPanel = InitChildNode<UIN_AssetBar>(ui.assetBar);
		mallTypeTabs = InitLoopScroll<UIN_MallTypeTab>(ui.mallTypeTabLoopList, OnMainTypeChanged);
		mallTypeTabs.InitSelector(UnitSelectType.ByExToggle, OnMainTypeSelected);
		mallSubTypeTabs = InitLoopScroll<UIN_MallSubTypeTab>(ui.mallSubTypeTabLoopList, OnSubTypeChanged);
		mallSubTypeTabs.InitSelector(UnitSelectType.ByExToggle, OnSubTypeSelected);
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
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
		uiMsgDispatcher.AddListener(MsgEventType.MallItemUpdateStartSellTime, OnMsgUpdateStartSellTime);
		uiMsgDispatcher.AddListener(MsgEventType.MallItemUpdateBuyCountRecords, OnMsgUpdateBuyCountRecords);
		uiMsgDispatcher.AddListener(MsgEventType.MallItemUpdatePayCount, OnMsgUpdatePayCount);
	}

	protected override void OnDispose()
	{
		mallTypeTabs = null;
		mallSubTypeTabs = null;
		if (mainTypeList != null)
		{
			ListPool<int>.Put(mainTypeList);
		}
		mainTypeList = null;
		if (subTypeCidList != null)
		{
			ListPool<int>.Put(subTypeCidList);
		}
		subTypeCidList = null;
	}

	protected void ShowMainTypeView()
	{
		mainTypeList.Clear();
		IReadOnlyList<int> mallMainTypes = TableCenter.mallType.GetMallMainTypes(originalType);
		int num = 0;
		int i = 0;
		for (int count = mallMainTypes.Count; i < count; i++)
		{
			num = mallMainTypes.get_Item(i);
			if (Singleton<MallModule>.Instance.CheckMallTypeIsOpen(originalType, num))
			{
				mainTypeList.Add(num);
			}
		}
		int defaultSelect = ((mainTypeIndex < mainTypeList.Count) ? mainTypeIndex : 0);
		if (_ud != null)
		{
			CfgMallType cfgMallType = TableCenter.mallType.Get(_ud.mallTypeCid);
			defaultSelect = mainTypeList.IndexOf(cfgMallType.Type);
			defaultSelect = ((defaultSelect >= 0) ? defaultSelect : 0);
		}
		mallTypeTabs.RefillCells(mainTypeList.Count, defaultSelect);
	}

	private void OnMainTypeChanged(UIN_MallTypeTab item, int index)
	{
		item.Show(originalType, mainTypeList.get_Item(index));
	}

	private void OnMainTypeSelected(int index, UIN_MallTypeTab item, bool isOn)
	{
		if (isOn)
		{
			mainTypeIndex = index;
			int mainType = mainTypeList.get_Item(index);
			ShowSubTypeView(mainType);
		}
	}

	private void ShowSubTypeView(int mainType)
	{
		ReInitSubTypeData(mainType);
		int count = subTypeCidList.Count;
		bool flag = true;
		if (originalType == MallOriginalType.Mall && mainType != 4)
		{
			flag = count > 1;
		}
		mallSubTypeTabs.SetActive(flag);
		if (flag)
		{
			int defaultSelect = ((subTypeIndex < count) ? subTypeIndex : 0);
			mallSubTypeTabs.RefillCells(count, defaultSelect);
		}
		else
		{
			_ShowCurrView(subTypeCidList.get_Item(0), flag);
		}
	}

	private void ReInitSubTypeData(int mainType)
	{
		subTypeCidList.Clear();
		foreach (int mallSubTypeCid in TableCenter.mallType.GetMallSubTypeCids(originalType, mainType))
		{
			if (Singleton<MallModule>.Instance.CheckMallTypeIsOpen(mallSubTypeCid))
			{
				subTypeCidList.Add(mallSubTypeCid);
			}
		}
		if (_ud != null)
		{
			subTypeIndex = subTypeCidList.IndexOf(_ud.mallTypeCid);
			subTypeIndex = ((subTypeIndex >= 0) ? subTypeIndex : 0);
		}
	}

	private void OnSubTypeChanged(UIN_MallSubTypeTab item, int index)
	{
		item.Show(subTypeCidList.get_Item(index));
	}

	private void OnSubTypeSelected(int index, UIN_MallSubTypeTab item, bool isOn)
	{
		if (isOn)
		{
			subTypeIndex = index;
			int num = subTypeCidList.get_Item(index);
			_ShowCurrView(num, isShowSubType: true);
		}
	}

	private void _ShowCurrView(int mallTypeCid, bool isShowSubType)
	{
		this.mallTypeCid = mallTypeCid;
		this.isShowSubType = isShowSubType;
		ShowCurrView(this.mallTypeCid, this.isShowSubType);
	}

	protected virtual void ShowCurrView(int mallTypeCid, bool isShowSubType)
	{
	}

	private void RefreshCurrView()
	{
		ShowCurrView(mallTypeCid, isShowSubType);
	}

	protected virtual void OnMsgUpdateStartSellTime()
	{
		ShowMainTypeView();
	}

	protected virtual void OnMsgUpdateBuyCountRecords()
	{
		RefreshCurrView();
	}

	protected virtual void OnMsgUpdatePayCount()
	{
		RefreshCurrView();
	}
}
