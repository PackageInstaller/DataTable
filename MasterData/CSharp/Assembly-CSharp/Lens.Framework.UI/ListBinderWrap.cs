using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Framework.UI;

public struct ListBinderWrap<TC, TD> where TC : UIModule, IListCell<TD>
{
	private readonly ListBinderHelper<TC, TD> m_helper;

	public int count => m_helper.count;

	public ListBinderWrap(string nodeName, BindDataComponent bind)
	{
		bind.GetBinder(nodeName, out var bd);
		if (string.IsNullOrEmpty(bd.binderType))
		{
			m_helper = new ListBinderHelper<TC, TD>(bind.parent as UIEntity);
			return;
		}
		UnityEngine.Object obj = bd.obj;
		if (!(obj is LList list))
		{
			if (!(obj is LScrollRect scrollRect))
			{
				throw new InvalidOperationException();
			}
			m_helper = new LScrollRectBinderHelper<TC, TD>(bind.parent as UIEntity, scrollRect);
		}
		else
		{
			m_helper = new LListBinderHelper<TC, TD>(bind.parent as UIEntity, list);
		}
	}

	public bool TryGetCell(int index, out TC cell)
	{
		return m_helper.TryGetCell(index, out cell);
	}

	public TD GetData(int index)
	{
		return m_helper.GetData(index);
	}

	public void SetData(int index, in TD data)
	{
		m_helper.SetData(index, in data);
	}

	public void Insert(int index, in TD data)
	{
		m_helper.Insert(index, in data);
	}

	public void RemoveAt(int index)
	{
		m_helper.RemoveAt(index);
	}

	public void ClearAll()
	{
		m_helper.ClearAll();
	}

	public void Refresh(in IList<TD> dataList)
	{
		m_helper.Refresh(in dataList);
	}

	public void ReplacementRefresh(List<TD> dataList)
	{
		m_helper.ReplacementRefresh(dataList);
	}
}
