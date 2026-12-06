using System;
using UnityEngine;

namespace GameLogic.UI;

[Serializable]
public sealed class StatePanel : UIStateController.IState
{
	[SerializeField]
	private UIPanel _panel;

	public Vector3 localPosition = Vector3.zero;

	public Vector2 offset = Vector2.zero;

	public Vector2 center = Vector2.zero;

	public Vector2 size = Vector2.zero;

	public UIPanel panel
	{
		get
		{
			return _panel;
		}
		set
		{
			if (value != _panel)
			{
				_panel = value;
				CopyComToData();
			}
		}
	}

	public override Component CopyComToData()
	{
		if ((bool)panel)
		{
			localPosition = panel.transform.localPosition;
			offset = panel.clipOffset;
			center = new Vector2(panel.baseClipRegion.x, panel.baseClipRegion.y);
			size = new Vector2(panel.baseClipRegion.z, panel.baseClipRegion.w);
		}
		return panel;
	}

	public override Component CopyDataToCom()
	{
		if ((bool)panel)
		{
			panel.gameObject.SetActive(enable);
			if (enable)
			{
				panel.transform.localPosition = localPosition;
				panel.clipOffset = offset;
				panel.baseClipRegion = new Vector4(center.x, center.y, size.x, size.y);
			}
		}
		return panel;
	}

	public override Component DefauleHide()
	{
		if (panel != null)
		{
			panel.gameObject.SetActive(value: false);
		}
		return panel;
	}

	public override Component GetComponent()
	{
		return panel;
	}
}
