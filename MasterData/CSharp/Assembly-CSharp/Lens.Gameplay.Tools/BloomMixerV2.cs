using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

public class BloomMixerV2 : PlayableBehaviour, IStoryFragmentLifecycle
{
	private Uber uber;

	private float intensity;

	private float threshold;

	private float scatter;

	private float clamp;

	private Color tint;

	protected VolumeProfile m_volumeProfile;

	protected int m_ProfileHandle;

	private AssetOperation handle;

	private float totalWeight;

	private bool isFragmentRegister;

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		StoryFragment storyFragment = AzurWorld.StoryMgr?.Section?.CurrentFragment;
		if ((bool)storyFragment)
		{
			storyFragment.RegisterLifecycle(this);
			isFragmentRegister = true;
		}
	}

	public override void PrepareFrame(Playable playable, FrameData info)
	{
		int inputCount = playable.GetInputCount();
		if (inputCount <= 0)
		{
			return;
		}
		Reset();
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			BloomBehaviourV2 behaviour = ((ScriptPlayable<BloomBehaviourV2>)playable.GetInput(i)).GetBehaviour();
			if (behaviour != null && !Mathf.Approximately(inputWeight, 0f))
			{
				intensity += behaviour.intensity * inputWeight;
				threshold += behaviour.threshold * inputWeight;
				scatter += behaviour.scatter * inputWeight;
				clamp += behaviour.clamp * inputWeight;
				tint += behaviour.tint * inputWeight;
				totalWeight += inputWeight;
			}
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!(uber == null) && totalWeight > 0f)
		{
			SetBloomOverrideState(state: true);
			uber.bloomIntensity.value = intensity;
			uber.bloomThreshold.value = threshold;
			uber.bloomScatter.value = scatter;
			uber.bloomClamp.value = clamp;
			uber.bloomTint.value = tint;
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (m_ProfileHandle <= 0 && !(m_volumeProfile == null))
		{
			m_ProfileHandle = VolumeProfileManager.Add(m_volumeProfile, TrackUtility.CheckVolumeType(m_volumeProfile));
			Volume volume = VolumeProfileManager.GetVolume(m_ProfileHandle);
			if (volume != null && volume.profile != null)
			{
				volume.profile.TryGet<Uber>(out uber);
			}
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		if (!isFragmentRegister)
		{
			ReleaseBloom();
		}
		else if (!Application.isPlaying)
		{
			ReleaseBloom();
		}
	}

	private void ReleaseBloom()
	{
		SetBloomOverrideState(state: false);
		if (m_ProfileHandle != 0)
		{
			VolumeProfileManager.Remove(m_ProfileHandle);
		}
		if (handle.Success)
		{
			handle.Dispose();
		}
	}

	public void SetVolumeProfile(VolumeProfile profile)
	{
		if (profile == null && AssetManager.Instance.HasAsset("Assets/ResourcesAssets/Program/Battle/Scene/Volume/ast_story_volume.asset"))
		{
			handle = AssetManager.Instance.LoadAssetSync<VolumeProfile>("Assets/ResourcesAssets/Program/Battle/Scene/Volume/ast_story_volume.asset", EAssetOperationModule.Story);
			if (handle.Success)
			{
				profile = handle.GetAsset<VolumeProfile>();
			}
		}
		uber = null;
		m_volumeProfile = profile;
	}

	private void Reset()
	{
		totalWeight = 0f;
		intensity = 0f;
		threshold = 0f;
		scatter = 0f;
		clamp = 0f;
		tint = Color.black;
	}

	private void SetBloomOverrideState(bool state)
	{
		if (!(uber == null))
		{
			uber.bloomEnable.overrideState = state;
			uber.bloomEnable.value = state;
			uber.bloomIntensity.overrideState = state;
			uber.bloomThreshold.overrideState = state;
			uber.bloomScatter.overrideState = state;
			uber.bloomClamp.overrideState = state;
			uber.bloomTint.overrideState = state;
		}
	}

	void IStoryFragmentLifecycle.OnFragmentEnd(StoryFragment fragment)
	{
		ReleaseBloom();
	}
}
