using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct LPhotoRawImageBinderWrapColor
{
	public BindDataComponent.BindData BindData;

	private Color _value;

	public Color Value
	{
		get
		{
			return _value;
		}
		set
		{
			BinderBase linker = UIBinding.GetLinker(BindData.binderType);
			if (BindData.linkId == 80007)
			{
				linker.SetColor(BindData.obj, BindData.linkId, value);
			}
			_value = value;
		}
	}

	public LPhotoRawImageBinderWrapColor(string nodeName, BindDataComponent bind)
	{
		bind.GetBinder(nodeName, out BindData);
		_value = default;
	}
}
