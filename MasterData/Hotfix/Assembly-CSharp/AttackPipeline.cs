using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "DarkZone/ScriptableObject/AttackPipeline")]
public class AttackPipeline : ScriptableObject
{
	public List<PipelineEvent> Events = new List<PipelineEvent>();
}
