using System.Collections.Generic;
using CSnap.UIFramework;
using cfg.common;

namespace CSnap.Client;

public class StoreVIPCardPrivilegePanelController : APanelController
{
	private MonoStoreVIPCardPrivilegePanelController monoData;

	private List<CommonTabData> _tabList = new List<CommonTabData>();

	private int _id;

	protected override void OnOpen()
	{
		monoData.transScrollDesc.GetComponent<ScrollView>().verticalNormalizedPosition = 1f;
		RefreshUI();
	}

	protected override void OnClose()
	{
	}

	private void RefreshUI()
	{
		RefreshScroll();
	}

	private void RefreshScroll()
	{
		_tabList.Clear();
		List<UserParam> dataList = PbConfigManager.GetTables().TbUserParam.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			_tabList.Add(new CommonTabData(dataList.get_Item(i).Id, (ulong)dataList.get_Item(i).Desc.Value, dataList.get_Item(i).Icon));
		}
		int num = 0;
		monoData.scrollTop.UpdateScrollView(_tabList, num);
		monoData.scrollTop.SetSelectChangeCallback(TopTabSelectChangeCallback);
		TopTabSelectChangeCallback(-1, num);
	}

	private void TopTabSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			RefreshTab(_tabList.get_Item(newIndex).index);
		}
	}

	private void RefreshTab(int id)
	{
		_id = id;
		UserParam userParam = PbConfigManager.GetTables().TbUserParam.Get(_id);
		monoData.txtPrivilegeTitle.SetTBText(userParam.Desc);
		monoData.txtDesc.SetTBText(userParam.Explain);
		UIUtils.SetImageAsync(userParam.IconContent, monoData.rawimgDesc);
		UIUtils.SetImageAsync(userParam.Icon, monoData.imgIcon);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoStoreVIPCardPrivilegePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
