using System;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public class NodePlatformRule
{
	public Transform root;

	public int activePlatformsMask = MultiPlatformNodeRuleUtility.DefaultMask;
}
