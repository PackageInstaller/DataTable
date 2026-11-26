using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public abstract class RangeItemContainerBase : ITransformWrap, IClass
{
	protected List<IRangeItem> m_Items;

	protected Action<RangeDetectorBase> m_OnDetectorEnter;

	protected Action<RangeDetectorBase> m_OnDetectorExit;

	protected Action<RangeDetectorBase> m_OnDetectorStay;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int sid { get; private set; }

	public abstract bool isValid { get; }

	public abstract Transform transform { get; }

	public virtual string typeName => GetType().ToString();

	public IEnumerable<IRangeItem> items => m_Items;

	internal Action<RangeDetectorBase> onDetectorEnter => m_OnDetectorEnter;

	internal Action<RangeDetectorBase> onDetectorExit => m_OnDetectorExit;

	internal Action<RangeDetectorBase> onDetectorStay => m_OnDetectorStay;

	public override string ToString()
	{
		string text = $"{typeName}: sid:{sid}-items:";
		if (m_Items != null && m_Items.Count > 0)
		{
			foreach (IRangeItem item in m_Items)
			{
				text += $"\n{item}";
			}
		}
		else
		{
			text += "NONE";
		}
		return text;
	}

	public virtual void OnReset()
	{
		if (m_Items != null)
		{
			m_Items.Clear();
			AzurCollectionPool<List<IRangeItem>, IRangeItem>.Release(m_Items);
			m_Items = null;
		}
		sid = 0;
		m_OnDetectorEnter = null;
		m_OnDetectorExit = null;
		m_OnDetectorStay = null;
	}

	public bool Init(ItemContainerInitDataBase data)
	{
		if (data == null || data.itemDatas.Count == 0)
		{
			return false;
		}
		m_Items = AzurCollectionPool<List<IRangeItem>, IRangeItem>.Get();
		foreach (RangeItemInitDataBase itemData in data.itemDatas)
		{
			IRangeItem rangeItem = Singleton<PhysicsSimulationManager>.Instance.GetRangeItem(this, itemData);
			if (rangeItem != null)
			{
				m_Items.Add(rangeItem);
			}
		}
		if (m_Items.Count == 0)
		{
			return false;
		}
		sid = Singleton<PhysicsSimulationManager>.Instance.GetItemContainerSid();
		m_OnDetectorEnter = data.onDetectorEnter;
		m_OnDetectorExit = data.onDetectorExit;
		m_OnDetectorStay = data.onDetectorStay;
		return OnInit(data);
	}

	protected abstract bool OnInit(ItemContainerInitDataBase data);

	public void SetActive(bool active)
	{
		foreach (IRangeItem item in m_Items)
		{
			item.SetActive(active);
		}
	}
}
