using System;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

internal static class ActionBinderDispatcher<T>
{
	public static void CheckType(in BindDataComponent.BindData bindData)
	{
		if (!string.IsNullOrEmpty(bindData.binderType))
		{
			switch (bindData.linkType)
			{
			case ELinkerType.UnityAction_Boolean:
			case ELinkerType.UnityAction_Single:
			case ELinkerType.UnityAction_int32:
			case ELinkerType.UnityAction_String:
			case ELinkerType.UnityAction_Vector2:
				return;
			}
			throw new InvalidOperationException();
		}
	}

	public static void Add(in BindDataComponent.BindData bindData, UnityAction<T> action)
	{
		if (string.IsNullOrEmpty(bindData.binderType))
		{
			return;
		}
		BinderBase linker = UIBinding.GetLinker(bindData.binderType);
		if (linker is IActionBinder<T> actionBinder)
		{
			actionBinder.AddAction(bindData.obj, bindData.linkId, action);
			return;
		}
		switch (bindData.linkType)
		{
		case ELinkerType.UnityAction_Boolean:
			linker.SetActionBoolean(bindData.obj, bindData.linkId, action as UnityAction<bool>);
			break;
		case ELinkerType.UnityAction_Single:
			linker.SetActionSingle(bindData.obj, bindData.linkId, action as UnityAction<float>);
			break;
		case ELinkerType.UnityAction_int32:
			linker.SetActionInt32(bindData.obj, bindData.linkId, action as UnityAction<int>);
			break;
		case ELinkerType.UnityAction_String:
			linker.SetActionString(bindData.obj, bindData.linkId, action as UnityAction<string>);
			break;
		case ELinkerType.UnityAction_Vector2:
			linker.SetActionVector2(bindData.obj, bindData.linkId, action as UnityAction<Vector2>);
			break;
		}
	}

	public static void Remove(in BindDataComponent.BindData bindData, UnityAction<T> action)
	{
		if (string.IsNullOrEmpty(bindData.binderType))
		{
			return;
		}
		BinderBase linker = UIBinding.GetLinker(bindData.binderType);
		if (linker is IActionBinder<T> actionBinder)
		{
			actionBinder.RemoveAction(bindData.obj, bindData.linkId, action);
			return;
		}
		switch (bindData.linkType)
		{
		case ELinkerType.UnityAction_Boolean:
			linker.RemoveActionBoolean(bindData.obj, bindData.linkId, action as UnityAction<bool>);
			break;
		case ELinkerType.UnityAction_Single:
			linker.RemoveActionSingle(bindData.obj, bindData.linkId, action as UnityAction<float>);
			break;
		case ELinkerType.UnityAction_int32:
			linker.RemoveActionInt32(bindData.obj, bindData.linkId, action as UnityAction<int>);
			break;
		case ELinkerType.UnityAction_String:
			linker.RemoveActionString(bindData.obj, bindData.linkId, action as UnityAction<string>);
			break;
		case ELinkerType.UnityAction_Vector2:
			linker.RemoveActionVector2(bindData.obj, bindData.linkId, action as UnityAction<Vector2>);
			break;
		}
	}
}
