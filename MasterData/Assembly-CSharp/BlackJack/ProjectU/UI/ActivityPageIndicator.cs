using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ActivityPageIndicator : UIControllerBase
{
	private int m_oldIndex;

	private List<CommonUIStateController> m_pointCtrls = new List<CommonUIStateController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject root;

	[AutoBind("./PointItem", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_pointItem;

	public void Reset(int p1)
	{
		m_pointCtrls.Clear();
		int childCount = root.transform.childCount;
		int num = p1 - childCount;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				GameObjectInstanteUtil.Instantiate(m_pointItem, root.transform);
			}
		}
		else if (num < 0)
		{
			int num2 = -num;
			for (int j = 0; j < num2; j++)
			{
				Object.Destroy(root.transform.GetChild(childCount - 1 - j).gameObject);
			}
		}
		int num3 = childCount + num;
		for (int k = 0; k < num3; k++)
		{
			Transform child = root.transform.GetChild(k);
			m_pointCtrls.Add(child.GetComponent<CommonUIStateController>());
		}
	}

	public void SetOn(int p1)
	{
		if (m_pointCtrls.Count <= p1)
		{
			return;
		}
		foreach (CommonUIStateController pointCtrl in m_pointCtrls)
		{
			pointCtrl.SetToUIStateExtra("Unselect", p2: true);
		}
		m_pointCtrls.get_Item(p1).SetToUIStateExtra("Select", p2: true);
		m_oldIndex = p1;
	}

	public void RefreshState()
	{
		SetOn(m_oldIndex);
	}
}
