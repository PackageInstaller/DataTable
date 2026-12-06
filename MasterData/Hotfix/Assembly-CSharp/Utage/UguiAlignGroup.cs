using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[ExecuteInEditMode]
public abstract class UguiAlignGroup : UguiLayoutControllerBase, ILayoutController
{
	public bool isAutoResize;

	public float space;

	public void SetLayoutHorizontal()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0003: Stack underflow*/) != 7)
		{
			/*Error: Invalid branch target*/;
		}
		if (((sbyte[])/*Error near IL_0008: Stack underflow*/)[8] != 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Unknown opcode: 0xCF*/;
	}

	public void SetLayoutVertical()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((sbyte)/*Error near IL_0003: Stack underflow*/) != 7)
		{
			/*Error: Invalid branch target*/;
		}
		if (((sbyte[])/*Error near IL_0008: Stack underflow*/)[8] != 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Unknown opcode: 0xCF*/;
	}

	public List<GameObject> AddChildrenFromPrefab(int count, GameObject prefab, Action<GameObject, int> callcackCreateItem)
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = LHNGKALMHLN.JHJLOGNEDBN(CachedRectTransform, prefab);
			list.Add(gameObject);
			callcackCreateItem?.Invoke(gameObject, i);
		}
		return list;
	}

	public void DestroyAllChildren()
	{
		LHNGKALMHLN.FEGOPPKBHKH(CachedRectTransform);
	}

	public abstract void Reposition();
}
