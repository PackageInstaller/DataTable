using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace SkillTimeline;

public class ProjectileAsset : TimerRootAssets, KFNPBPBEDDL, GGKONDPPILA
{
	[SerializeField]
	private BuffTierCondition m_BuffTierCondition;

	[SerializeField]
	private ProjectileEffectConfig m_Config;

	[SerializeField]
	private ImpactEffectConfig[] m_ImpactEffectConfigs;

	[SerializeField]
	private ResultConfig[] m_ImpactResults;

	[SerializeField]
	private bool m_AutoCameraMsg;

	[SerializeField]
	private int m_CameraActiveDelay;

	[SerializeField]
	private bool m_CameraActive;

	public BuffTierCondition BuffTierCondition => m_BuffTierCondition;

	public ProjectileEffectConfig Projectile => m_Config;

	public IReadOnlyList<ImpactEffectConfig> ImpactEffectConfigs => m_ImpactEffectConfigs;

	protected virtual bool _ShowImpactResults => true;

	public virtual IReadOnlyList<ResultConfig> ImpactResults => m_ImpactResults;

	public Tuple<bool, int, bool> AutoCameraMsg => new Tuple<bool, int, bool>(m_AutoCameraMsg, m_CameraActiveDelay, m_CameraActive);

	public IEnumerable<string> Effects
	{
		get
		{
			List<string> list = new List<string>();
			if (m_Config.PathMode == DDCPHGEJJEK.Single && !string.IsNullOrEmpty(m_Config.EffectPath))
			{
				list.Add(m_Config.EffectPath);
			}
			if (m_Config.ExtraRouteConfig != null)
			{
				ProjectileEffectExtraConfig[] extraRouteConfig = m_Config.ExtraRouteConfig;
				foreach (ProjectileEffectExtraConfig projectileEffectExtraConfig in extraRouteConfig)
				{
					if (projectileEffectExtraConfig.PathMode == DDCPHGEJJEK.Single && !string.IsNullOrEmpty(projectileEffectExtraConfig.EffectPath))
					{
						list.Add(projectileEffectExtraConfig.EffectPath);
					}
				}
			}
			ImpactEffectConfig[] impactEffectConfigs = m_ImpactEffectConfigs;
			for (int i = 0; i < impactEffectConfigs.Length; i++)
			{
				ImpactEffectConfig impactEffectConfig = impactEffectConfigs[i];
				if (impactEffectConfig.PathMode == DDCPHGEJJEK.Single && !string.IsNullOrEmpty(impactEffectConfig.RecipientEffectPath))
				{
					list.Add(impactEffectConfig.RecipientEffectPath);
				}
			}
			return list;
		}
	}

	public ProjectileAsset()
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

	protected override Playable PBCFINABGEM(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		return ScriptPlayable<DALMDAMCFGP>.Create(AGPJGJBJACB);
	}
}
