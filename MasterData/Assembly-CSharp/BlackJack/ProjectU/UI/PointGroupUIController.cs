using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PointGroupUIController : UIControllerBase
{
	private readonly List<CommonUIStateController> m_points = new List<CommonUIStateController>();

	[AutoBind("./PointItem", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_pointItem;

	public void Initialize(int p1, int p2)
	{
		if (m_points.Count != p1)
		{
			while (p1-- > 0)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_pointItem, transform);
				if (gameObject != null)
				{
					gameObject.SetActiveSafely(p2: true);
					CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
					m_points.Add(component);
				}
			}
		}
		UpdatePointGroup(m_points.Count, p2);
	}

	public override void Clear()
	{
		base.Clear();
		m_points.Clear();
	}

	public void UpdatePointGroup(int p1, int p2)
	{
		for (int i = 0; i < p1; i++)
		{
			if (m_points.Count > i)
			{
				string p3 = ((i == p2) ? "Normal" : "Grey");
				m_points.get_Item(i).SetToUIStateExtra(p3);
			}
		}
	}
}
