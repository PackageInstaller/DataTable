using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

public struct LPhotoRawImageBinderWrap<T> where T : class
{
	public BindDataComponent.BindData BindData;

	private T _value;

	public T Value
	{
		get
		{
			return _value;
		}
		set
		{
			BinderBase linker = UIBinding.GetLinker(BindData.binderType);
			switch ((LPhotoRawImageBinderWrapAttributeType)BindData.linkId)
			{
			case LPhotoRawImageBinderWrapAttributeType.TextureName:
			case LPhotoRawImageBinderWrapAttributeType.MaterialName:
			case LPhotoRawImageBinderWrapAttributeType.PhotoName:
				linker.SetString(BindData.obj, BindData.linkId, (string)(object)value);
				break;
			case LPhotoRawImageBinderWrapAttributeType.UvRect:
				linker.SetRect(BindData.obj, BindData.linkId, (Rect)(object)value);
				break;
			case LPhotoRawImageBinderWrapAttributeType.Texture:
				linker.SetSystemObject(BindData.obj, BindData.linkId, value);
				break;
			}
			_value = value;
		}
	}

	public T Add
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(BindData.binderType);
			if (value is UnityAction<bool>)
			{
				linker.SetActionBoolean(BindData.obj, BindData.linkId, value as UnityAction<bool>);
			}
		}
	}

	public T Remove
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(BindData.binderType);
			if (value is UnityAction<bool>)
			{
				linker.RemoveActionBoolean(BindData.obj, BindData.linkId, value as UnityAction<bool>);
			}
		}
	}

	public LPhotoRawImageBinderWrap(string nodeName, BindDataComponent bind)
	{
		bind.GetBinder(nodeName, out BindData);
		_value = null;
	}
}
