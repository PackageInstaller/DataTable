using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MallRechargePanel : UIBaseWindow
{
	protected class UIB_UIN_MallRechargePanel
	{
		public ExLoopHorizontalScrollRect mallRechargeLoopList { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("mallRechargeLoopList", out var value);
			mallRechargeLoopList = value;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIN_MallRechargePanel",
		layer = EUILayer.Normal
	};

	private CfgMallType cfgMallType;

	private List<int> mallItemCidList;

	private LoopScrollAdapter<UIN_MallRechargeCell> mallRecharges;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIN_MallRechargePanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MallRechargePanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		mallRecharges = InitLoopScroll<UIN_MallRechargeCell>(ui.mallRechargeLoopList, OnItemChanged);
		mallItemCidList = ListPool<int>.Get();
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
		mallItemCidList?.Clear();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		cfgMallType = null;
		if (mallItemCidList != null)
		{
			ListPool<int>.Put(mallItemCidList);
		}
		mallItemCidList = null;
		mallRecharges = null;
	}

	public void Show(CfgMallType cfgMallType)
	{
		this.cfgMallType = cfgMallType;
		Show();
		InitDataList();
		ShowList();
	}

	private void InitDataList()
	{
		mallItemCidList.Clear();
		if (!TableCenter.mallItem.MallItemMap.TryGetValue(cfgMallType.Id, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			int num = value.get_Item(i);
			if (Singleton<MallModule>.Instance.CheckMallItemIsCanShow(num))
			{
				mallItemCidList.Add(num);
			}
		}
	}

	private void ShowList()
	{
		mallRecharges.RefillCells(mallItemCidList.Count, -1);
	}

	private void OnItemChanged(UIN_MallRechargeCell item, int index)
	{
		item.Show(mallItemCidList.get_Item(index));
	}
}
