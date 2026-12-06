using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace SkillTimeline;

public class MultiProjectileAsset : ProjectileAsset
{
	public bool ImpactResultEnabled;

	public int ImpactResultStartDelay;

	protected override bool _ShowImpactResults => true;

	public override IReadOnlyList<ResultConfig> ImpactResults
	{
		get
		{
			if (ImpactResultEnabled)
			{
				return new ResultConfig[1]
				{
					new ResultConfig
					{
						StartDelay = ImpactResultStartDelay,
						ResultType = PJMGLJMCBAL.BatchResult
					}
				};
			}
			return Array.Empty<ResultConfig>();
		}
	}

	protected override Playable PBCFINABGEM(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		return ScriptPlayable<MPAHBPDHDPA>.Create(AGPJGJBJACB);
	}

	public MultiProjectileAsset()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
