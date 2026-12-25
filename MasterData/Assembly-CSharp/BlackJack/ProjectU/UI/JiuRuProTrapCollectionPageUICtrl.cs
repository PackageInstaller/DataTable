using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuProTrapCollectionPageUICtrl : UIControllerBase
{
	[AutoBind("./ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_trapItemPrefab;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_trapParent;

	private GameObjectPool<JiuRuProTrapCollectionItemUICtrl> m_trapItemPool = new GameObjectPool<JiuRuProTrapCollectionItemUICtrl>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_trapItemPrefab.AddPrefabController<JiuRuProTrapCollectionItemUICtrl>();
		m_trapItemPrefab.SetActiveSafely(p2: false);
		m_trapItemPool.Setup(m_trapItemPrefab, m_trapParent);
	}

	public void UpdateView(List<int> p1)
	{
		p1.Sort();
		m_trapItemPool.Deactive();
		foreach (int item in p1)
		{
			m_trapItemPool.Allocate().UpdateTrapInfo(item);
		}
	}
}
