using System;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public class DialogWeightItem
{
	public int dialogId;

	[Range(0f, 100f)]
	public int weight;
}
