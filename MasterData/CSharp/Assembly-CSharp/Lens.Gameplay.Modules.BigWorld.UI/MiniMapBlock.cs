using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class MiniMapBlock : MonoBehaviour, IBlock
{
	public Transform arrowNode;

	public MiniMapArrow miniMapArrow;

	private Queue<MiniMapArrow> m_miniMapArrowPool = new Queue<MiniMapArrow>(64);

	private Dictionary<int, MiniMapArrow> m_miniMapArrowMap = new Dictionary<int, MiniMapArrow>(64);

	private bool inited;

	private bool useInstancing;

	private Vector2 centerHeroCenter;

	void IBlock.Initialize()
	{
		InitCustomArrowPool();
	}

	public void OnStart()
	{
		ClearAll();
		inited = true;
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	public void OnReset()
	{
		DestroyAll();
	}

	void IBlock.Dispose()
	{
	}

	public void UpdateCustomEntity(Entity entity, int playerEntityId)
	{
	}

	private void ClearAll()
	{
		foreach (KeyValuePair<int, MiniMapArrow> item in m_miniMapArrowMap)
		{
			ReturnArrowToPool(item.Value);
		}
		m_miniMapArrowMap.Clear();
	}

	private void DestroyAll()
	{
		while (m_miniMapArrowPool.Count > 0)
		{
			Object.Destroy(m_miniMapArrowPool.Dequeue().gameObject);
		}
		m_miniMapArrowPool.Clear();
	}

	private void InitCustomArrowPool()
	{
		int num = (useInstancing ? 16 : 128);
		for (int i = 0; i < num; i++)
		{
			MiniMapArrow component = AzurAssets.Instantiate(miniMapArrow.gameObject, isAsync: false, arrowNode).Result.GetComponent<MiniMapArrow>();
			component.Hide();
			component.DeActive();
		}
	}

	private MiniMapArrow GetArrowFromPool()
	{
		if (m_miniMapArrowPool.Count > 0)
		{
			MiniMapArrow miniMapArrow = m_miniMapArrowPool.Dequeue();
			miniMapArrow.DeActive();
			return miniMapArrow;
		}
		MiniMapArrow component = AzurAssets.Instantiate(this.miniMapArrow.gameObject, isAsync: false, arrowNode).Result.GetComponent<MiniMapArrow>();
		component.DeActive();
		return component;
	}

	private void ReturnArrowToPool(MiniMapArrow arrow)
	{
		arrow.Hide();
		arrow.DeActive();
		m_miniMapArrowPool.Enqueue(arrow);
	}
}
