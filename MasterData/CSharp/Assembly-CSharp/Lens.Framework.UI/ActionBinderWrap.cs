using System.Runtime.CompilerServices;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Framework.UI;

public struct ActionBinderWrap
{
	public readonly BindDataComponent.BindData bindData;

	public ActionBinderWrap Add(UnityAction action)
	{
		if (string.IsNullOrEmpty(bindData.binderType))
		{
			return this;
		}
		BinderBase linker = UIBinding.GetLinker(bindData.binderType);
		if (linker is IActionBinder actionBinder)
		{
			actionBinder.AddAction(bindData.obj, bindData.linkId, action);
		}
		else
		{
			linker.SetAction(bindData.obj, bindData.linkId, action);
		}
		return this;
	}

	public ActionBinderWrap Remove(UnityAction action)
	{
		if (string.IsNullOrEmpty(bindData.binderType))
		{
			return this;
		}
		BinderBase linker = UIBinding.GetLinker(bindData.binderType);
		if (linker is IActionBinder actionBinder)
		{
			actionBinder.RemoveAction(bindData.obj, bindData.linkId, action);
		}
		else
		{
			linker.RemoveAction(bindData.obj, bindData.linkId, action);
		}
		return this;
	}

	public ActionBinderWrap Clear()
	{
		if (string.IsNullOrEmpty(bindData.binderType))
		{
			return this;
		}
		BinderBase linker = UIBinding.GetLinker(bindData.binderType);
		if (linker is IActionBinder actionBinder)
		{
			actionBinder.ClearAction(bindData.obj, bindData.linkId);
		}
		else
		{
			linker.RemoveAllAction(bindData.obj);
		}
		return this;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static ActionBinderWrap operator +(ActionBinderWrap wrap, UnityAction action)
	{
		return wrap.Add(action);
	}

	[MethodImpl((MethodImplOptions)256)]
	public static ActionBinderWrap operator -(ActionBinderWrap wrap, UnityAction action)
	{
		return wrap.Remove(action);
	}

	public ActionBinderWrap(string nodeName, BindDataComponent bind)
	{
		bind.GetBinder(nodeName, out bindData);
		string.IsNullOrEmpty(bindData.binderType);
	}
}
public struct ActionBinderWrap<T>
{
	public readonly BindDataComponent.BindData bindData;

	public ActionBinderWrap<T> Add(UnityAction<T> action)
	{
		ActionBinderDispatcher<T>.Add(in bindData, action);
		return this;
	}

	public ActionBinderWrap<T> Remove(UnityAction<T> action)
	{
		ActionBinderDispatcher<T>.Remove(in bindData, action);
		return this;
	}

	public ActionBinderWrap<T> Clear()
	{
		if (string.IsNullOrEmpty(bindData.binderType))
		{
			return this;
		}
		BinderBase linker = UIBinding.GetLinker(bindData.binderType);
		if (linker is IActionBinder<T> actionBinder)
		{
			actionBinder.ClearAction(bindData.obj, bindData.linkId);
		}
		else
		{
			linker.RemoveAllAction(bindData.obj);
		}
		return this;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static ActionBinderWrap<T> operator +(ActionBinderWrap<T> wrap, UnityAction<T> action)
	{
		return wrap.Add(action);
	}

	[MethodImpl((MethodImplOptions)256)]
	public static ActionBinderWrap<T> operator -(ActionBinderWrap<T> wrap, UnityAction<T> action)
	{
		return wrap.Remove(action);
	}

	public ActionBinderWrap(string nodeName, BindDataComponent bind)
	{
		bind.GetBinder(nodeName, out bindData);
		if (!string.IsNullOrEmpty(bindData.binderType))
		{
			ActionBinderDispatcher<T>.CheckType(in bindData);
		}
	}
}
