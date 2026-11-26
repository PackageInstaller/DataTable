using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class ConditionElement
{
	public EElementTriggerConditionType ConditionType;

	public List<Vector3Int> ConditionList = new List<Vector3Int>();

	public List<TElementParams> Elements = new List<TElementParams>();

	public List<TElementParams> NoDelElements = new List<TElementParams>();
}
