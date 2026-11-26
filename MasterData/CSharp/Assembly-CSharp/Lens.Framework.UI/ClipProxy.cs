using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class ClipProxy : MaskableGraphic
{
	private List<MaskableGraphic> _maskableList;

	protected ClipProxy()
	{
		useLegacyMeshGeneration = false;
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		toFill.Clear();
	}

	protected override void Awake()
	{
		base.Awake();
		_maskableList = new List<MaskableGraphic>();
		GetComponentsInChildren(includeInactive: true, _maskableList);
	}

	public override void Cull(Rect clipRect, bool validRect)
	{
		if (_maskableList == null)
		{
			return;
		}
		for (int i = 0; i < _maskableList.Count; i++)
		{
			MaskableGraphic maskableGraphic = _maskableList.get_Item(i);
			if (null != maskableGraphic && maskableGraphic != this)
			{
				maskableGraphic.Cull(clipRect, validRect);
			}
		}
	}

	public override void SetClipRect(Rect value, bool validRect)
	{
		if (_maskableList == null)
		{
			return;
		}
		for (int i = 0; i < _maskableList.Count; i++)
		{
			MaskableGraphic maskableGraphic = _maskableList.get_Item(i);
			if (null != maskableGraphic && maskableGraphic != this)
			{
				maskableGraphic.SetClipRect(value, validRect);
			}
		}
	}

	public override void SetClipSoftness(Vector2 clipSoftness)
	{
		if (_maskableList == null)
		{
			return;
		}
		for (int i = 0; i < _maskableList.Count; i++)
		{
			MaskableGraphic maskableGraphic = _maskableList.get_Item(i);
			if (null != maskableGraphic && maskableGraphic != this)
			{
				maskableGraphic.SetClipSoftness(clipSoftness);
			}
		}
	}
}
