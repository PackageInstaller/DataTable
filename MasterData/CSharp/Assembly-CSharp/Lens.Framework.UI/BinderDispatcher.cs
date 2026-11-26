using System;
using System.Runtime.CompilerServices;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Framework.UI;

internal static class BinderDispatcher<T>
{
	public static void CheckType(in BindDataComponent.BindData bindData)
	{
		if (!string.IsNullOrEmpty(bindData.binderType))
		{
			switch (bindData.linkType)
			{
			case ELinkerType.Vector2:
			case ELinkerType.Vector3:
			case ELinkerType.Quaternion:
			case ELinkerType.Boolean:
			case ELinkerType.Int32:
			case ELinkerType.String:
			case ELinkerType.Single:
			case ELinkerType.Color:
			case ELinkerType.Sprite:
			case ELinkerType.Char:
			case ELinkerType.Rect:
			case ELinkerType.Object:
			case ELinkerType.RectTransform:
			case ELinkerType.ListBinding:
				return;
			}
			throw new InvalidOperationException();
		}
	}

	public static void SetValue(in BindDataComponent.BindData bindData, T value)
	{
		if (string.IsNullOrEmpty(bindData.binderType))
		{
			return;
		}
		BinderBase linker = UIBinding.GetLinker(bindData.binderType);
		if (linker is IBinder<T> binder)
		{
			binder.SetValue(bindData.obj, bindData.linkId, value);
			return;
		}
		switch (bindData.linkType)
		{
		case ELinkerType.Vector2:
			linker.SetVector2(bindData.obj, bindData.linkId, Unsafe.As<T, Vector2>(ref value));
			break;
		case ELinkerType.Vector3:
			linker.SetVector3(bindData.obj, bindData.linkId, Unsafe.As<T, Vector3>(ref value));
			break;
		case ELinkerType.Quaternion:
			linker.SetQuaternion(bindData.obj, bindData.linkId, Unsafe.As<T, Quaternion>(ref value));
			break;
		case ELinkerType.Boolean:
			linker.SetBoolean(bindData.obj, bindData.linkId, Unsafe.As<T, bool>(ref value));
			break;
		case ELinkerType.Int32:
			linker.SetInt32(bindData.obj, bindData.linkId, Unsafe.As<T, int>(ref value));
			break;
		case ELinkerType.String:
			linker.SetString(bindData.obj, bindData.linkId, value as string);
			break;
		case ELinkerType.Single:
			linker.SetSingle(bindData.obj, bindData.linkId, Unsafe.As<T, float>(ref value));
			break;
		case ELinkerType.Color:
			linker.SetColor(bindData.obj, bindData.linkId, Unsafe.As<T, Color>(ref value));
			break;
		case ELinkerType.Sprite:
			linker.SetSprite(bindData.obj, bindData.linkId, value as Sprite);
			break;
		case ELinkerType.Char:
			linker.SetChar(bindData.obj, bindData.linkId, Unsafe.As<T, char>(ref value));
			break;
		case ELinkerType.Rect:
			linker.SetRect(bindData.obj, bindData.linkId, Unsafe.As<T, Rect>(ref value));
			break;
		case ELinkerType.Object:
			linker.SetSystemObject(bindData.obj, bindData.linkId, value);
			break;
		case ELinkerType.ListBinding:
			linker.SetSystemObject(bindData.obj, bindData.linkId, value);
			break;
		}
	}
}
