using System.Collections.Generic;
using CSnap.UIFramework;
using cfg.client;

namespace CSnap.Client;

public class CommonFunctionDescribePanelController : APanelController
{
	private MonoCommonFunctionDescribePanelController monoData;

	private List<int> _infoHintList = new List<int>();

	private int _id;

	private const int MAX_ITERATIONS = 100;

	protected override void OnOpen()
	{
		if (Data != null)
		{
			_id = ((InfoHintParamData)Data).id;
		}
		RefreshData();
		monoData.transUIScrollView.GetComponent<ScrollView>().verticalNormalizedPosition = 1f;
	}

	protected override void OnClose()
	{
	}

	private void RefreshData()
	{
		if (_id <= 0)
		{
			return;
		}
		_infoHintList.Clear();
		int i = 0;
		int num = _id;
		for (; i < 100; i++)
		{
			if (num <= 0)
			{
				break;
			}
			InfoHintWindow infoHintWindow = PbConfigManager.GetTables().TbInfoHintWindow.Get(num);
			if (infoHintWindow == null)
			{
				break;
			}
			_infoHintList.Add(num);
			num = infoHintWindow.Next;
		}
		if (_infoHintList.Count > 1)
		{
			UIUtils.SetActive(monoData.goTopTab, flag: true);
			InitializeTopTab();
		}
		else
		{
			UIUtils.SetActive(monoData.goTopTab, flag: false);
			SelectTopTabChangeCallback(-1, 0);
		}
	}

	private void InitializeTopTab()
	{
		int num = 0;
		List<CommonTabData> list = new List<CommonTabData>();
		for (int i = 0; i < _infoHintList.Count; i++)
		{
			InfoHintWindow infoHintWindow = PbConfigManager.GetTables().TbInfoHintWindow.Get(_infoHintList.get_Item(i));
			list.Add(new CommonTabData(_infoHintList.get_Item(i), (ulong)infoHintWindow.SubTittle.Value));
		}
		monoData.scrollTopTab.UpdateScrollView(list, num);
		monoData.scrollTopTab.SetSelectChangeCallback(SelectTopTabChangeCallback);
		monoData.scrollTopTab.SetScrollTo(num);
		SelectTopTabChangeCallback(-1, num);
	}

	private void SelectTopTabChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			int key = _infoHintList.get_Item(newIndex);
			InfoHintWindow infoHintWindow = PbConfigManager.GetTables().TbInfoHintWindow.Get(key);
			monoData.txtContent.SetTBText(infoHintWindow.Content);
			monoData.txtTitle.SetTBText(infoHintWindow.Tittle);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCommonFunctionDescribePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
