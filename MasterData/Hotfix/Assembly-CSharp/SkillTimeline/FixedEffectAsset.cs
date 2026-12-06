using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace SkillTimeline;

[Serializable]
public class FixedEffectAsset : TimerRootAssets, DAEAPCAOIMC, GGKONDPPILA
{
	[SerializeField]
	private bool initAtStart;

	[SerializeField]
	private BuffTierCondition m_BuffTierCondition;

	[SerializeField]
	private FixedEffectConfig m_Config;

	public bool InitAtStart => initAtStart;

	public BuffTierCondition BuffTierCondition => m_BuffTierCondition;

	public FixedEffectConfig Config => m_Config;

	public IEnumerable<string> Effects
	{
		get
		{
			List<string> list = new List<string>();
			if (m_Config.PathMode == DDCPHGEJJEK.Single && !string.IsNullOrEmpty(m_Config.EffectPath))
			{
				list.Add(m_Config.EffectPath);
			}
			FHIHNLMFJGE(list);
			return list;
		}
	}

	public FixedEffectAsset()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void FHIHNLMFJGE(List<string> PECHCGIGDGI)
	{
	}

	protected override Playable PBCFINABGEM(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		return ScriptPlayable<JIEABCKHKCH>.Create(AGPJGJBJACB);
	}
}
