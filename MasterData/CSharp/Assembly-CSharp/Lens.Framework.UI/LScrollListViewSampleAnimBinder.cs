using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LScrollListViewSampleAnim))]
public class LScrollListViewSampleAnimBinder : BinderBase
{
	public enum AttributeType
	{
		bindScrollList = 10011,
		onSelectCallBack = 20103,
		selectIndex = 30004,
		initIndex = 40004,
		needUpdateScrollListData = 50003
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LScrollListViewSampleAnim lScrollListViewSampleAnim = mono as LScrollListViewSampleAnim;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.selectIndex:
				lScrollListViewSampleAnim.SetIndex(value);
				break;
			case AttributeType.initIndex:
				lScrollListViewSampleAnim.InitWithIndex(value);
				break;
			}
		}
	}

	public override void SetActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		base.SetActionInt32(mono, linkerType, action);
		if (!(mono == null))
		{
			LScrollListViewSampleAnim lScrollListViewSampleAnim = mono as LScrollListViewSampleAnim;
			if (linkerType == 20103)
			{
				lScrollListViewSampleAnim.OnSelectCallback.AddListener(action);
			}
		}
	}

	public override void RemoveActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		if (!(mono == null))
		{
			LScrollListViewSampleAnim lScrollListViewSampleAnim = mono as LScrollListViewSampleAnim;
			if (linkerType == 20103)
			{
				lScrollListViewSampleAnim.OnSelectCallback.RemoveListener(action);
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LScrollListViewSampleAnim lScrollListViewSampleAnim = mono as LScrollListViewSampleAnim;
			if (linkerType == 50003 && value)
			{
				lScrollListViewSampleAnim.UpdateScrollListData();
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LScrollListViewSampleAnim).OnSelectCallback.RemoveAllListeners();
		}
	}
}
