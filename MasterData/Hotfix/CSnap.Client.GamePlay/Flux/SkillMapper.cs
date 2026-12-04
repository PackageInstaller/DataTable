using System.Collections.Generic;
using UnityEngine;

namespace Flux;

public class SkillMapper : ScriptableObject
{
	[SerializeField]
	public List<SkillMapperInfo> hash2Name = new List<SkillMapperInfo>();
}
