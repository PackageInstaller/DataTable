using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LScrollFold))]
public class LScrollFoldBinder : BinderBase
{
	public enum AttributeType
	{
		bindFold = 10201,
		prefab = 20011,
		totalCount = 30004,
		tail = 40012,
		viewport = 50012,
		audioFold = 60005,
		audioUnFold = 70005,
		foldAnimProgress = 80006,
		animTotalTime = 90006,
		enabled = 100003,
		scrollToIndex = 110004,
		reloadData = 120003
	}

	public override void SetSystemObject(UnityEngine.Object mono, int linkerType, object value, bool ignoreRefresh = false)
	{
		base.SetSystemObject(mono, linkerType, value, ignoreRefresh);
		if (!(mono == null))
		{
			LScrollFold lScrollFold = mono as LScrollFold;
			if (linkerType == 20011)
			{
				lScrollFold.prefab = value as GameObject;
			}
		}
	}

	public override void SetInt32(UnityEngine.Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LScrollFold lScrollFold = mono as LScrollFold;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.totalCount:
				lScrollFold.totalCount = value;
				break;
			case AttributeType.scrollToIndex:
				lScrollFold.ScrollToIndex(value);
				break;
			}
		}
	}

	public override void SetBoolean(UnityEngine.Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (mono == null)
		{
			return;
		}
		LScrollFold lScrollFold = mono as LScrollFold;
		switch ((AttributeType)linkerType)
		{
		case AttributeType.enabled:
			lScrollFold.enabled = value;
			break;
		case AttributeType.reloadData:
			if (value)
			{
				lScrollFold.ReloadData();
			}
			break;
		}
	}

	public override void SetSingle(UnityEngine.Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LScrollFold lScrollFold = mono as LScrollFold;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.foldAnimProgress:
				lScrollFold.foldAnimProgress = value;
				break;
			case AttributeType.animTotalTime:
				lScrollFold.animTotalTime = value;
				break;
			}
		}
	}

	public override void SetString(UnityEngine.Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LScrollFold lScrollFold = mono as LScrollFold;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.audioFold:
				lScrollFold.AudioFold = value;
				break;
			case AttributeType.audioUnFold:
				lScrollFold.AudioUnFold = value;
				break;
			}
		}
	}

	public override void SetRectTransform(UnityEngine.Object mono, int linkerType, RectTransform value)
	{
		base.SetRectTransform(mono, linkerType, value);
		if (!(mono == null))
		{
			LScrollFold lScrollFold = mono as LScrollFold;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.tail:
				lScrollFold.tail = value;
				break;
			case AttributeType.viewport:
				lScrollFold.viewport = value;
				break;
			}
		}
	}

	public override void SetListOnAddAction(UnityEngine.Object mono, int linkerType, Action<GameObject, int, bool> action)
	{
		if (mono == null || action == null)
		{
			return;
		}
		LScrollFold lScrollFold = mono as LScrollFold;
		if (!(lScrollFold == null) && linkerType == 10201)
		{
			Action<GameObject, int, bool> b = (GameObject go, int index, bool isReload) =>
			{
				action(go, index, isReload);
			};
			lScrollFold.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lScrollFold.onAddHandler, b);
		}
	}

	public override void SetListOnDeleteAction(UnityEngine.Object mono, int linkerType, Action<GameObject, int, bool> action)
	{
		if (!(mono == null) && action != null)
		{
			LScrollFold lScrollFold = mono as LScrollFold;
			if (!(lScrollFold == null) && linkerType == 10201)
			{
				lScrollFold.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(lScrollFold.onDeleteHandler, action);
			}
		}
	}

	public override int GetListCount(UnityEngine.Object mono, int linkerType)
	{
		if (mono == null)
		{
			return 0;
		}
		LScrollFold lScrollFold = mono as LScrollFold;
		if (lScrollFold == null)
		{
			return 0;
		}
		if (linkerType == 10201)
		{
			return lScrollFold.totalCount;
		}
		return 0;
	}

	public override void SetListCount(UnityEngine.Object mono, int linkerType, int value)
	{
		if (!(mono == null))
		{
			LScrollFold lScrollFold = mono as LScrollFold;
			if (!(lScrollFold == null) && linkerType == 10201)
			{
				lScrollFold.totalCount = value;
				lScrollFold.ReloadData();
			}
		}
	}

	public override void SetListItemModule(UnityEngine.Object mono, int linkerType, bool isAdd, int index, UIModule module)
	{
		if (!(mono == null))
		{
			LScrollFold lScrollFold = mono as LScrollFold;
			if (!(lScrollFold == null) && linkerType == 10201)
			{
				lScrollFold.SetTableComponent(isAdd, index, module);
			}
		}
	}

	public override void RemoveAllAction(UnityEngine.Object mono)
	{
		if (!(mono == null))
		{
			LScrollFold lScrollFold = mono as LScrollFold;
			if (!(lScrollFold == null))
			{
				lScrollFold.onAddHandler = null;
				lScrollFold.onDeleteHandler = null;
			}
		}
	}
}
