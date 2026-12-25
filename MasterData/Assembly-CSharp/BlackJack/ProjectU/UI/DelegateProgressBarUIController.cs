using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class DelegateProgressBarUIController : UIControllerBase
{
	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_item;

	private List<CommonUIStateController> m_stateList = new List<CommonUIStateController>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		List<GameObject> list = new List<GameObject>();
		list.Add(m_item.gameObject);
		for (int i = 1; i < DelegateUIUtility.GetStashMissionSlotMaxCount(); i++)
		{
			list.Add(Object.Instantiate(m_item.gameObject, transform));
		}
		for (int j = 0; j < list.Count; j++)
		{
			CommonUIStateController component = list.get_Item(j).GetComponent<CommonUIStateController>();
			if (component != null)
			{
				m_stateList.Add(component);
			}
		}
	}

	public void UpdateView()
	{
		int p = GameStaticVar.gamePlayer._0024urD();
		int stashMissionSlotCount = DelegateUIUtility.GetStashMissionSlotCount();
		UpdateView(p, stashMissionSlotCount);
	}

	public void UpdateView(int p1, int p2)
	{
		int p3 = 0;
		int num = Mathf.Min(p1, m_stateList.Count);
		SetStateListState(p3, num, "Green");
		p3 = num;
		num = Mathf.Min(p2, m_stateList.Count);
		SetStateListState(p3, num, "White");
		p3 = num;
		num = m_stateList.Count;
		SetStateListState(p3, num, "Gray");
	}

	private void SetStateListState(int p1, int p2, string p3)
	{
		for (int i = p1; i < p2; i++)
		{
			CommonUIStateController commonUIStateController = m_stateList.get_Item(i);
			if (string.IsNullOrEmpty(p3))
			{
				commonUIStateController.SetActiveSafely(p2: false);
				continue;
			}
			commonUIStateController.SetActiveSafely(p2: true);
			commonUIStateController.SetToUIStateExtra(p3);
		}
	}
}
