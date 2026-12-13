using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianCaseNoteUIController : UIControllerBase
{
	private List<BaoQingTianCaseItemUIController> m_caseItemList = new List<BaoQingTianCaseItemUIController>();

	private GameObjectPool<BaoQingTianCaseDescItemController> m_caseDescItemPool = new GameObjectPool<BaoQingTianCaseDescItemController>();

	[AutoBind("./ScrollRight/ViewPort/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_caseDescItemObj;

	[AutoBind("./ScrollRight/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_caseDescItemRoot;

	[AutoBind("./Left/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_caseItemRoot;

	public event Action<int> EventOnCaseDescRecallButtonClick;

	public event Action<int> EventOnCaseItemClick;

	protected override void OnBindFiledsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<BaoQingTianCaseDescItemController>(m_caseDescItemObj);
		m_caseDescItemPool.Setup(m_caseDescItemObj, m_caseDescItemRoot);
		m_caseDescItemObj.SetActiveSafely(_1: false);
	}

	public void InitCaseList(List<int> _1)
	{
		m_caseItemList.Clear();
		List<GameObject> list = new List<GameObject>(m_caseItemRoot.GetChildren());
		for (int i = 0; i < Enumerable.Count(list); i++)
		{
			if (_1.Count > i)
			{
				list.get_Item(i).SetActiveSafely(_1: true);
				BaoQingTianCaseItemUIController baoQingTianCaseItemUIController = GameObjectUtility.AddControllerToGameObject<BaoQingTianCaseItemUIController>(list.get_Item(i));
				baoQingTianCaseItemUIController.InitItem(_1.get_Item(i), OnCaseItemClick);
				m_caseItemList.Add(baoQingTianCaseItemUIController);
			}
			else
			{
				list.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}

	public void UpdatePanel(int _1, List<int> _1)
	{
		foreach (BaoQingTianCaseItemUIController caseItem in m_caseItemList)
		{
			caseItem.UpdateItem(_1);
		}
		m_caseDescItemPool.Deactive();
		foreach (int item in _1)
		{
			BaoQingTianCaseDescItemController baoQingTianCaseDescItemController = m_caseDescItemPool.Allocate(out var _2);
			if (_2)
			{
				baoQingTianCaseDescItemController.InitItem(OnCaseDescRecallButtonClick);
			}
			baoQingTianCaseDescItemController.UpdateItem(item);
		}
		m_caseDescItemRoot.transform.localPosition = Vector3.zero;
	}

	private void OnCaseDescRecallButtonClick(int _1)
	{
		if (EventOnCaseDescRecallButtonClick != null)
		{
			EventOnCaseDescRecallButtonClick(_1);
		}
	}

	private void OnCaseItemClick(int _1)
	{
		if (EventOnCaseItemClick != null)
		{
			EventOnCaseItemClick(_1);
		}
	}
}
