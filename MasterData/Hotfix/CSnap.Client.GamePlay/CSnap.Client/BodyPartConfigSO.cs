using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
[CreateAssetMenu(menuName = "BodyPart/BodyPartConfig")]
public class BodyPartConfigSO : ScriptableObject
{
	[SerializeField]
	public List<FBodyPartConfig> BodyPartConfigs = new List<FBodyPartConfig>();
}
