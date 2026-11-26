using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LPhotoRawImageBinderWrapBool
{
	public BindDataComponent.BindData BindData;

	private bool _value;

	public bool Value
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
			case LPhotoRawImageBinderWrapAttributeType.CullNoneSprite:
			case LPhotoRawImageBinderWrapAttributeType.Maskable:
			case LPhotoRawImageBinderWrapAttributeType.IsMaskingGraphic:
			case LPhotoRawImageBinderWrapAttributeType.RaycastTarget:
			case LPhotoRawImageBinderWrapAttributeType.Enabled:
			case LPhotoRawImageBinderWrapAttributeType.Desaturate:
				linker.SetBoolean(BindData.obj, BindData.linkId, value);
				break;
			}
			_value = value;
		}
	}

	public LPhotoRawImageBinderWrapBool(string nodeName, BindDataComponent bind)
	{
		bind.GetBinder(nodeName, out BindData);
		_value = false;
	}
}
