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

	public void Initialize(int _1, int _1)
	{
		if (m_points.Count != _1)
		{
			while (_1-- > 0)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_pointItem, transform);
				if (gameObject != null)
				{
					gameObject.SetActiveSafely(_1: true);
					CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
					m_points.Add(component);
				}
			}
		}
		UpdatePointGroup(m_points.Count, _1);
	}

	public override void Clear()
	{
		base.Clear();
		m_points.Clear();
	}

	public void UpdatePointGroup(int _1, int _1)
	{
		for (int i = 0; i < _1; i++)
		{
			if (m_points.Count > i)
			{
				string text = ((i == _1) ? "Normal" : "Grey");
				m_points.get_Item(i).SetToUIStateExtra(text);
			}
		}
	}
}
