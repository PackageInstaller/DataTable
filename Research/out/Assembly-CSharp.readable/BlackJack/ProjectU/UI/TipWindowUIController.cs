using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal class TipWindowUIController : UIControllerBase
{
	private readonly int m_sameTimeLoopNum = 4;

	private Transform m_loopParent;

	private Queue<TipItemUIController> m_loopQueue = new Queue<TipItemUIController>(4);

	private TipItemUIController m_normalTipItemUIController;

	private int m_loopItemStateEndNum;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_loopParent = transform.GetChild(0);
		m_normalTipItemUIController = CreateTipItem(transform.GetChild(1));
	}

	public bool IsAnyLoopTipItemEmpty()
	{
		return m_loopParent.childCount < m_sameTimeLoopNum;
	}

	public void UpdateTipWindowInfo(string p1, TipWindowUITask.TipType p2)
	{
		if (p2 == TipWindowUITask.TipType.Loop)
		{
			if (m_loopQueue.Count < 1)
			{
				TipItemUIController item = CreateTipItem(m_loopParent);
				m_loopQueue.Enqueue(item);
			}
			TipItemUIController tipItemUIController = m_loopQueue.Dequeue();
			tipItemUIController.transform.SetParent(m_loopParent);
			tipItemUIController.UpdateView(p1, () =>
			{
				m_loopItemStateEndNum++;
				TryRecycleLoopTipItems();
			});
		}
		else
		{
			m_normalTipItemUIController.UpdateView(p1);
		}
	}

	private void TryRecycleLoopTipItems()
	{
		if (m_loopItemStateEndNum >= m_loopParent.childCount)
		{
			m_loopItemStateEndNum = 0;
			while (m_loopParent.childCount > 0)
			{
				TipItemUIController component = m_loopParent.GetChild(0).GetComponent<TipItemUIController>();
				component.SetActiveSafely(p2: false);
				component.transform.SetParent(m_loopParent.parent);
				m_loopQueue.Enqueue(component);
			}
		}
	}

	private TipItemUIController CreateTipItem(Transform p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("TipWindowTextItem"));
		gameObject.SetActive(value: false);
		gameObject.transform.SetParent(p1, worldPositionStays: false);
		return GameObjectUtility.AddControllerToGameObject<TipItemUIController>(gameObject);
	}
}
