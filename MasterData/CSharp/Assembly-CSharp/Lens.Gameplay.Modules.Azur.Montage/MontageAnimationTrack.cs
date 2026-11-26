using Lens.Framework.Animancer;
using Lens.Gameplay.Modules.Azur.Montage.Behaviours;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

[MontageBindMixerType(typeof(MontageAnimationMixer))]
public class MontageAnimationTrack : MontageTrack
{
	private const int AdditiveAnimLayerIndex = 3;

	private AnimancerComponent m_animancer;

	private AnimancerHelperBehaviour m_animancerHelper;

	public AnimancerHelperBehaviour AnimancerHelper => m_animancerHelper;

	public override void SetBinding(Object binding)
	{
		base.SetBinding(binding);
	}

	public override void OnUpdate(MontageFrameData frameData)
	{
		base.OnUpdate(frameData);
	}
}
