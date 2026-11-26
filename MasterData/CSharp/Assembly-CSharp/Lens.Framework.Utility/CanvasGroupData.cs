using System;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class CanvasGroupData : CaptureData<CanvasGroup>, IEquatable<CanvasGroupData>
{
	public float alpha;

	public bool interactable;

	public bool blocksRaycasts;

	public bool ignoreParentGroups;

	public override void Capture(CanvasGroup c)
	{
		alpha = c.alpha;
		interactable = c.interactable;
		blocksRaycasts = c.blocksRaycasts;
		ignoreParentGroups = c.ignoreParentGroups;
	}

	public override void ApplyTo(CanvasGroup c)
	{
		c.alpha = alpha;
		c.interactable = interactable;
		c.blocksRaycasts = blocksRaycasts;
		c.ignoreParentGroups = ignoreParentGroups;
	}

	public bool Equals(CanvasGroupData o)
	{
		if (o == null)
		{
			return false;
		}
		if (alpha == o.alpha && interactable == o.interactable && blocksRaycasts == o.blocksRaycasts)
		{
			return ignoreParentGroups == o.ignoreParentGroups;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as CanvasGroupData);
	}
}
