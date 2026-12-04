using System.Collections.Generic;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class UserCreditQueryPopPanelController : APanelController
{
	private MonoUserCreditQueryPopPanelController monoData;

	private ModelReputation modelReputation;

	private int _curPageIndex;

	private int _curScrollIndex;

	protected override void OnOpen()
	{
		if (modelReputation == null)
		{
			modelReputation = ModelFacade4Lobby.GetModel<ModelReputation>();
		}
		RefreshUI();
	}

	protected override void OnClose()
	{
		_curScrollIndex = 0;
		_curPageIndex = 0;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void ScrollCellUpdated(int index, AUILoopCell cell)
	{
		int num = index / 6;
		if (_curPageIndex < num)
		{
			_curScrollIndex = index;
			_curPageIndex = num;
			LoadPageInfo(_curPageIndex);
		}
	}

	private void LoadPageInfo(int curpageId)
	{
		int recordTotalCount = modelReputation.GetRecordTotalCount();
		int num = curpageId * 6;
		int num2 = (curpageId + 1) * 6;
		if (num < 0)
		{
			num = 0;
		}
		if (num2 > recordTotalCount - 1)
		{
			num2 = recordTotalCount - 1;
		}
		modelReputation.Req_QueryBehavior(num, num2);
	}

	private void RefreshUI()
	{
		monoData.scrollList.Clear();
		int recordTotalCount = modelReputation.GetRecordTotalCount();
		monoData.goEmpty.SetActive(recordTotalCount <= 0);
		monoData.goCreditChange.SetActive(recordTotalCount > 0);
		List<int> list = new List<int>();
		for (int i = 0; i < recordTotalCount; i++)
		{
			list.Add(i);
		}
		monoData.scrollList.SetUpdateFunc(ScrollCellUpdated);
		monoData.scrollList.UpdateScrollView(list);
		monoData.scrollList.ScrollTo(_curScrollIndex);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserCreditQueryPopPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
