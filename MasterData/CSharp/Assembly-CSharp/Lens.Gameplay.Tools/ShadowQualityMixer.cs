using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

public class ShadowQualityMixer : PlayableBehaviour
{
	internal VolumeProfile m_volumeProfile;

	internal int m_ProfileHandle;

	public void SetVolumeProfile(VolumeProfile volumeProfile)
	{
		m_volumeProfile = volumeProfile;
		m_ProfileHandle = VolumeProfileManager.Add(volumeProfile, TrackUtility.CheckVolumeType(volumeProfile));
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		if (m_ProfileHandle > 0)
		{
			VolumeProfileManager.Remove(m_ProfileHandle);
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (!AppConfigManager.IsMobilePlatform)
		{
			base.OnBehaviourPlay(playable, info);
			int inputCount = playable.GetInputCount();
			for (int i = 0; i < inputCount; i++)
			{
				playable.GetInputWeight(i);
				((ScriptPlayable<ShadowQualityBehaviour>)playable.GetInput(i)).GetBehaviour()?.SetVolumeProfile(m_volumeProfile);
			}
		}
	}
}
