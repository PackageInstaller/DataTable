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
		int num = GameStaticVar.gamePlayer._0024sqD();
		int stashMissionSlotCount = DelegateUIUtility.GetStashMissionSlotCount();
		UpdateView(num, stashMissionSlotCount);
	}

	public void UpdateView(int _1, int _1)
	{
		int num = 0;
		int num2 = Mathf.Min(_1, m_stateList.Count);
		SetStateListState(num, num2, "Green");
		num = num2;
		num2 = Mathf.Min(_1, m_stateList.Count);
		SetStateListState(num, num2, "White");
		num = num2;
		num2 = m_stateList.Count;
		SetStateListState(num, num2, "Gray");
	}

	private void SetStateListState(int _1, int _1, string _1)
	{
		for (int i = _1; i < _1; i++)
		{
			CommonUIStateController commonUIStateController = m_stateList.get_Item(i);
			if (string.IsNullOrEmpty(_1))
			{
				commonUIStateController.SetActiveSafely(_1: false);
				continue;
			}
			commonUIStateController.SetActiveSafely(_1: true);
			commonUIStateController.SetToUIStateExtra(_1);
		}
	}
}
