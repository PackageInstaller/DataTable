using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LDropZone))]
public class LDropZoneBinder : BinderBase
{
	public enum AttributeType
	{
		onDrop = 10103
	}

	public override void SetActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		base.SetActionInt32(mono, linkerType, action);
		if (!(mono == null))
		{
			LDropZone lDropZone = mono as LDropZone;
			if (linkerType == 10103)
			{
				lDropZone.onDrop.AddListener(action);
			}
		}
	}

	public override void RemoveActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		if (!(mono == null))
		{
			LDropZone lDropZone = mono as LDropZone;
			if (linkerType == 10103)
			{
				lDropZone.onDrop.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LDropZone).onDrop.RemoveAllListeners();
		}
	}
}
