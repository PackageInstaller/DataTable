using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LTextTypeWriter))]
public class LTextTypeWriterBinder : BinderBase
{
	public enum AttributeType
	{
		cmd = 10004,
		timeInterval = 20006,
		text = 30005,
		playText = 40005,
		onPlayComplete = 50100
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (mono == null)
		{
			return;
		}
		LTextTypeWriter lTextTypeWriter = mono as LTextTypeWriter;
		if (linkerType == 10004)
		{
			switch (value)
			{
			case 2:
				lTextTypeWriter.Stop();
				break;
			case 3:
				lTextTypeWriter.ClearText();
				break;
			case 4:
				lTextTypeWriter.ShowText();
				break;
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LTextTypeWriter lTextTypeWriter = mono as LTextTypeWriter;
			if (linkerType == 20006)
			{
				lTextTypeWriter.timeInterval = value;
			}
		}
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LTextTypeWriter lTextTypeWriter = mono as LTextTypeWriter;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.text:
				lTextTypeWriter.SetText(value);
				break;
			case AttributeType.playText:
				lTextTypeWriter.PlayText(value);
				break;
			}
		}
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LTextTypeWriter lTextTypeWriter = mono as LTextTypeWriter;
			if (linkerType == 50100)
			{
				lTextTypeWriter.onPlayComplete.AddListener(action);
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		if (!(mono == null))
		{
			LTextTypeWriter lTextTypeWriter = mono as LTextTypeWriter;
			if (linkerType == 50100)
			{
				lTextTypeWriter.onPlayComplete.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LTextTypeWriter).onPlayComplete.RemoveAllListeners();
		}
	}
}
