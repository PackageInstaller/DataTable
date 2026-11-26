using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class AdditionSerializeData
{
	public List<Transform> effectNodes = new List<Transform>();

	public AdditionAsset additionAsset;
}
