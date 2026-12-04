using System;
using System.Collections.Generic;
using UnityEngine;

namespace JL.Tools.Runtime;

[Serializable]
public class ManifestGroups
{
	public int proxyKey;

	public List<Renderer> renderers;

	public LinkedListNode<ManifestGroups> registerNode;
}
