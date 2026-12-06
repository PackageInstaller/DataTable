using System;
using System.Collections.Generic;
using UnityEngine;

namespace SkillTimeline;

[Serializable]
public struct BuffTierCondition
{
	[SerializeField]
	public bool Enable;

	public MMOHJBOCFCE BuffOwnerFilter;

	public IAMFJCPHAJN CompareOperator;

	public int TotalTier;

	public List<int> BuffGroup;

	public bool IncludePreAddBuffs;
}
