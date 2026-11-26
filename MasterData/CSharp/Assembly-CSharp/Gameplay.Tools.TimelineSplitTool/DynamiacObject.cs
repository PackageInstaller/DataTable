using System;
using UnityEngine;

namespace Gameplay.Tools.TimelineSplitTool;

[Serializable]
public class DynamiacObject
{
	public DynamiacObjectType type = DynamiacObjectType.Actor;

	public DynamiacObjectSlot slot = DynamiacObjectSlot.Actor;

	public string path;

	public string assetPath;

	public GameObject prefabInstanceRef;
}
