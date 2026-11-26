using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

[Binder(typeof(LHyperText))]
public class LHyperTextBinder : LTextMeshProUGUIBinder
{
	public new enum AttributeType
	{
		imgClick = 500104,
		linkClick = 600104
	}

	public override void SetActionString(Object mono, int linkerType, UnityAction<string> action)
	{
		base.SetActionString(mono, linkerType, action);
		if (!(mono == null))
		{
			LHyperText lHyperText = mono as LHyperText;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.imgClick:
				lHyperText.SetImageClickCallback(action);
				break;
			case AttributeType.linkClick:
				lHyperText.SetLinkClickCallback(action);
				break;
			}
		}
	}
}
