using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace SkillTimeline;

public class MultiFixedEffectAsset : FixedEffectAsset
{
	[SerializeField]
	private List<EffectEndAction> m_EndActions = new List<EffectEndAction>();

	public IReadOnlyList<EffectEndAction> EndActions => m_EndActions;

	private static void BJLMDHDJBOO(FixedEffectConfig OHOBGIGFMNL, List<string> PECHCGIGDGI)
	{
		if (OHOBGIGFMNL.PathMode == DDCPHGEJJEK.Single && !string.IsNullOrEmpty(OHOBGIGFMNL.EffectPath))
		{
			PECHCGIGDGI.Add(OHOBGIGFMNL.EffectPath);
		}
	}

	protected override void FHIHNLMFJGE(List<string> PECHCGIGDGI)
	{
		base.FHIHNLMFJGE(PECHCGIGDGI);
		if (PECHCGIGDGI == null)
		{
			return;
		}
		foreach (EffectEndAction endAction in m_EndActions)
		{
			if (endAction != null && endAction.Type == GFHDLMHFPFG.FixedEffect && endAction.FixedEffect != null)
			{
				BJLMDHDJBOO(endAction.FixedEffect.Config, PECHCGIGDGI);
			}
		}
	}

	protected override Playable PBCFINABGEM(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		return ScriptPlayable<BKKHHNKHDPN>.Create(AGPJGJBJACB);
	}
}
