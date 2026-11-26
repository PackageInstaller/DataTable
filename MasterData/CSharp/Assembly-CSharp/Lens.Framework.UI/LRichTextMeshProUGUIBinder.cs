using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LRichTextMeshProUGUI))]
public class LRichTextMeshProUGUIBinder : LTextMeshProUGUIBinder
{
	public new enum AttributeType
	{
		richText = 500005,
		onClickHref = 510104
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LRichTextMeshProUGUI lRichTextMeshProUGUI = mono as LRichTextMeshProUGUI;
			if (linkerType == 500005)
			{
				lRichTextMeshProUGUI.richText = value;
			}
		}
	}

	public override void SetActionString(Object mono, int linkerType, UnityAction<string> action)
	{
		base.SetActionString(mono, linkerType, action);
		if (!(mono == null))
		{
			LRichTextMeshProUGUI lRichTextMeshProUGUI = mono as LRichTextMeshProUGUI;
			if (linkerType == 510104)
			{
				lRichTextMeshProUGUI.onClick.AddListener(action);
			}
		}
	}

	public override void RemoveActionString(Object mono, int linkerType, UnityAction<string> action)
	{
		base.RemoveActionString(mono, linkerType, action);
		if (!(mono == null))
		{
			LRichTextMeshProUGUI lRichTextMeshProUGUI = mono as LRichTextMeshProUGUI;
			if (linkerType == 510104)
			{
				lRichTextMeshProUGUI.onClick.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		base.RemoveAllAction(mono);
		if (!(mono == null))
		{
			(mono as LRichTextMeshProUGUI).onClick.RemoveAllListeners();
		}
	}
}
