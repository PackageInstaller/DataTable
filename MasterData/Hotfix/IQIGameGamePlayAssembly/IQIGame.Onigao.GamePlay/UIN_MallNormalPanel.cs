using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MallNormalPanel : UIBaseNode
{
	protected class UIB_UIN_MallNormalPanel
	{
		public GameObject leftToggle { get; protected set; }

		public ExLoopHorizontalScrollRect mallItemLoopListShort { get; protected set; }

		public ExLoopHorizontalScrollRect mallItemLoopListLong { get; protected set; }

		public RectTransform itemArea { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("leftToggle", out var value);
			leftToggle = value;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("mallItemLoopListShort", out var value2);
			mallItemLoopListShort = value2;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("mallItemLoopListLong", out var value3);
			mallItemLoopListLong = value3;
			__binding.TryGetVariableValue<RectTransform>("itemArea", out var value4);
			itemArea = value4;
		}
	}

	private LoopScrollAdapter<UIN_MallItemCellShort> shortItems;

	private LoopScrollAdapter<UIN_MallItemCellLong> longItems;

	private CfgMallType cfgMallType;

	private List<int> mallItemCidList;

	protected UIB_UIN_MallNormalPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MallNormalPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		mallItemCidList = ListPool<int>.Get();
		shortItems = InitLoopScroll<UIN_MallItemCellShort>(ui.mallItemLoopListShort, OnShortItemChanged);
		longItems = InitLoopScroll<UIN_MallItemCellLong>(ui.mallItemLoopListLong, OnLongItemChanged);
		shortItems.InitUnitUpdate();
		longItems.InitUnitUpdate();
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
		shortItems = null;
		longItems = null;
		cfgMallType = null;
		ListPool<int>.Put(mallItemCidList);
	}

	public void Show(CfgMallType cfgMallType, bool isShowSubType)
	{
		this.cfgMallType = cfgMallType;
		InitDataList(cfgMallType.Id);
		Show();
		ShowLeftReturnIsChanged(isShowSubType);
		ShowListView();
	}

	private bool ShowLeftReturnIsChanged(bool isActive)
	{
		bool flag = ui.leftToggle.activeSelf != isActive;
		if (flag)
		{
			ui.leftToggle.SetActive(isActive);
		}
		return flag;
	}

	private void InitDataList(int mallTypeCid)
	{
		IReadOnlyList<int> readOnlyList = TableCenter.mallItem.MallItemMap.get_Item(mallTypeCid);
		mallItemCidList.Clear();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			int num = readOnlyList.get_Item(i);
			if (Singleton<MallModule>.Instance.CheckMallItemIsCanShow(num))
			{
				mallItemCidList.Add(num);
			}
		}
	}

	private void ShowListView()
	{
		switch (cfgMallType.ShowType)
		{
		case MallShowType.ShortCell:
			longItems.SetActive(isActive: false);
			shortItems.RefillCells(mallItemCidList.Count, -1);
			break;
		case MallShowType.LongCell:
			shortItems.SetActive(isActive: false);
			longItems.RefillCells(mallItemCidList.Count, -1);
			break;
		}
	}

	private void OnShortItemChanged(UIN_MallItemCellShort item, int index)
	{
		item.Show(mallItemCidList.get_Item(index));
	}

	private void OnLongItemChanged(UIN_MallItemCellLong item, int index)
	{
		item.Show(mallItemCidList.get_Item(index));
	}
}
