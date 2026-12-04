#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using cfg.client;

namespace CSnap.Client;

public class GuidePanelController : APanelController
{
	private MonoGuidePanelController monoData;

	private List<InfoHintWindow> _guideList;

	protected override void OnOpen()
	{
		Signals.Get<InfoHintGuideSignal>().AddListener(ApplyData);
		_guideList = CollectionPool<List<InfoHintWindow>, InfoHintWindow>.Get();
	}

	protected override void OnReset()
	{
		if (Data != null)
		{
			int infoHintId = ((InfoHintGuide)Data).infoHintId;
			ApplyData(infoHintId);
		}
	}

	protected override void OnClose()
	{
		Signals.Get<InfoHintGuideSignal>().RemoveListener(ApplyData);
		CollectionPool<List<InfoHintWindow>, InfoHintWindow>.Release(_guideList);
	}

	protected void ApplyData(int infoHintId)
	{
		InfoHintWindow infoHintWindow = PbConfigManager.GetTables().TbInfoHintWindow.Get(infoHintId);
		_guideList.Clear();
		if (infoHintWindow == null)
		{
			UIUtils.SetActive(monoData.btnClose.gameObject, flag: true);
			CSnapLogInstance.Error("出现了意外情况， TbInfo is null");
			return;
		}
		_guideList.Add(infoHintWindow);
		int num = _guideList.get_Item(_guideList.Count - 1).Next;
		int num2 = 0;
		while (num > 0)
		{
			InfoHintWindow infoHintWindow2 = PbConfigManager.GetTables().TbInfoHintWindow.Get(num);
			if (infoHintWindow2 != null)
			{
				_guideList.Add(infoHintWindow2);
				num = _guideList.get_Item(_guideList.Count - 1).Next;
			}
			else
			{
				num = -1;
			}
			num2++;
			if (num2 > 100)
			{
				break;
			}
		}
		RefreshInfoList();
	}

	private void RefreshInfoList()
	{
		monoData.listGuideTrainingDescItem.Clear();
		for (int i = 0; i < _guideList.Count; i++)
		{
			GuideTrainingDescItem component = monoData.listGuideTrainingDescItem.AddListItem().GetComponent<GuideTrainingDescItem>();
			if (component != null)
			{
				component.SetData(_guideList.get_Item(i).Id, i);
			}
		}
	}

	private void OnBtnCloseClick()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoGuidePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
