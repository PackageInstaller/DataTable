using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemEffectMultiColorBehaviour : WorldItemBehaviourBaseV2<WorldItemEffectMultiColorStateData>
{
	private readonly List<EffectMultiColor> m_EffectMultiColors = new List<EffectMultiColor>();

	public override void Init(WorldItemDataAggregate dataAggregate)
	{
		base.Init(dataAggregate);
		m_EffectMultiColors.Clear();
		GetComponentsInChildren(includeInactive: true, m_EffectMultiColors);
		_ = m_EffectMultiColors.Count;
	}

	protected override void OnPlay(WorldItemEffectMultiColorStateData state)
	{
		SetEnabled(state.enable);
		m_IsPlaying = false;
	}

	private void SetEnabled(bool enabled)
	{
		for (int i = 0; i < m_EffectMultiColors.Count; i++)
		{
			EffectMultiColor effectMultiColor = m_EffectMultiColors.get_Item(i);
			if (!(effectMultiColor == null) && effectMultiColor.enabled != enabled)
			{
				effectMultiColor.enabled = enabled;
			}
		}
	}

	public override void Pause()
	{
		m_IsPlaying = false;
	}

	public override void Resume()
	{
		if (!string.IsNullOrEmpty(m_CurrentPerformName))
		{
			m_IsPlaying = true;
		}
	}

	protected override void OnStop(string performName)
	{
		SetEnabled(enabled: false);
	}

	public override void StopAll()
	{
		SetEnabled(enabled: false);
		m_IsPlaying = false;
		m_CurrentPerformName = string.Empty;
	}

	public override void Dispose()
	{
		SetEnabled(enabled: false);
		m_EffectMultiColors.Clear();
		base.Dispose();
	}
}
