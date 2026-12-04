using System;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[Serializable]
public class ViewCullNodeItem : VFXExtensionItemBase
{
	public GameObject node;

	public bool RingBack(bool active)
	{
		if (node == null)
		{
			return false;
		}
		if (node.activeSelf != active)
		{
			node.SetActive(active);
			if (active)
			{
				return true;
			}
		}
		return false;
	}
}
