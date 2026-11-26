using System;
using Azur.Gameplay.World.Object;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Serializable]
public class CommonPropertyData
{
	public BBParameter<int> intBBValue;

	public BBParameter<float> floatBBValue;

	public BBParameter<bool> boolBBValue;

	public BBParameter<string> strBBValue;

	public BBParameter<Vector2> v2BBValue;

	public BBParameter<Vector3> v3BBValue;

	public string propertyName = string.Empty;

	public EPropertyValueType propertyValueType;

	public bool isCustomProperty;
}
