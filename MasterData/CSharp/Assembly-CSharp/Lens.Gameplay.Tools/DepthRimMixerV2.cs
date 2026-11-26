using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

public class DepthRimMixerV2 : PlayableBehaviour, IStoryFragmentLifecycle
{
	private static class ShaderConstants
	{
		public static readonly int _Timeline_DepthRimParams1 = Shader.PropertyToID("_Timeline_DepthRimParams1");

		public static readonly int _Timeline_DepthRimParams2 = Shader.PropertyToID("_Timeline_DepthRimParams2");

		public static readonly int _Timeline_DepthRimParams3 = Shader.PropertyToID("_Timeline_DepthRimParams3");

		public static readonly int _Timeline_DepthRimParams4 = Shader.PropertyToID("_Timeline_DepthRimParams4");
	}

	private DepthRim depthRim;

	private float frontWidth;

	private float backWidth;

	private Color frontColor = Color.black;

	private Color backColor = Color.black;

	private Vector2 brightParams = Vector2.zero;

	private Vector4 fadeParams = Vector4.zero;

	private bool hairMaskFlag;

	private float totalWeight;

	protected VolumeProfile m_volumeProfile;

	protected int m_ProfileHandle;

	private AssetOperation handle;

	private bool isFragmentRegister;

	public override void PrepareFrame(Playable playable, FrameData info)
	{
		int inputCount = playable.GetInputCount();
		Reset();
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			DepthRimBehaviourV2 behaviour = ((ScriptPlayable<DepthRimBehaviourV2>)playable.GetInput(i)).GetBehaviour();
			if (inputWeight > 0f)
			{
				frontWidth += (behaviour.frontWidth_Enabled ? behaviour.frontWidth : (depthRim?.thickness.value ?? 0.0035f)) * inputWeight;
				backWidth += (behaviour.backWidth_Enabled ? behaviour.backWidth : (depthRim?.thicknessDark.value ?? 0.0015f)) * inputWeight;
				frontColor += (behaviour.frontColor_Enabled ? behaviour.frontColor : (depthRim?.frontRimColor.value ?? Color.white)) * inputWeight;
				backColor += (behaviour.backColor_Enabled ? behaviour.backColor : (depthRim?.backRimColor.value ?? Color.white)) * inputWeight;
				brightParams += (behaviour.brightParams_Enabled ? behaviour.brightParams : (depthRim?.brightParams.value ?? new Vector2(1.5f, 0.02f))) * inputWeight;
				fadeParams += new Vector4((behaviour.fadeStart_Enabled ? behaviour.fadeStart : (depthRim?.fadeStart.value ?? 6f)) * inputWeight, (behaviour.fadeDistance_Enabled ? behaviour.fadeDistance : (depthRim?.fadeDistance.value ?? 19f)) * inputWeight, (behaviour.minDistance_Enabled ? behaviour.minDistance : (depthRim?.minDistance.value ?? 2f)) * inputWeight, (behaviour.fovAdjust_Enabled ? behaviour.fovAdjust : (depthRim?.thicknessFovAdjust.value ?? 2f)) * inputWeight);
				hairMaskFlag |= behaviour.hairRim;
				totalWeight += inputWeight;
			}
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (totalWeight > 0f)
		{
			Shader.SetGlobalVector(ShaderConstants._Timeline_DepthRimParams1, new Vector4(brightParams.x, brightParams.y, hairMaskFlag ? 1f : 0f, 1f));
			Shader.SetGlobalVector(ShaderConstants._Timeline_DepthRimParams2, new Vector4(frontColor.r, frontColor.g, frontColor.b, frontWidth));
			Shader.SetGlobalVector(ShaderConstants._Timeline_DepthRimParams3, new Vector4(backColor.r, backColor.g, backColor.b, backWidth));
			Shader.SetGlobalVector(ShaderConstants._Timeline_DepthRimParams4, fadeParams);
		}
		else
		{
			Shader.SetGlobalVector(ShaderConstants._Timeline_DepthRimParams1, new Vector4(0f, 0f, 0f, 0f));
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		DepthRim component;
		if (m_volumeProfile == null)
		{
			PlayableDirector playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
			MJLog.LogError("{0} lost DepthRimV2 Binding", TrackUtility.GetHierarchyPath(playableDirector.transform));
		}
		else if (m_volumeProfile.TryGet<DepthRim>(out component))
		{
			depthRim = component;
		}
	}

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

	public override void OnPlayableCreate(Playable playable)
	{
		if (!(m_volumeProfile == null))
		{
			m_ProfileHandle = VolumeProfileManager.Add(m_volumeProfile, TrackUtility.CheckVolumeType(m_volumeProfile));
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		if (!isFragmentRegister)
		{
			ReleaseDepthRim();
		}
		else if (!Application.isPlaying)
		{
			ReleaseDepthRim();
		}
	}

	private void ReleaseDepthRim()
	{
		Shader.SetGlobalVector(ShaderConstants._Timeline_DepthRimParams1, new Vector4(0f, 0f, 0f, 0f));
		if (m_ProfileHandle != 0)
		{
			VolumeProfileManager.Remove(m_ProfileHandle);
			m_ProfileHandle = 0;
		}
		if (handle.Success)
		{
			handle.Dispose();
			handle = default;
		}
	}

	public void SetVolumeProfile(VolumeProfile profile)
	{
		if (profile == null)
		{
			if (AssetManager.Instance.HasAsset("Assets/ResourcesAssets/Program/Battle/Scene/Volume/ast_story_volume.asset"))
			{
				handle = AssetManager.Instance.LoadAssetSync<VolumeProfile>("Assets/ResourcesAssets/Program/Battle/Scene/Volume/ast_story_volume.asset", EAssetOperationModule.Story);
				if (handle.Success)
				{
					m_volumeProfile = handle.GetAsset<VolumeProfile>();
				}
			}
		}
		else
		{
			m_volumeProfile = profile;
		}
	}

	public void Reset()
	{
		frontWidth = 0f;
		backWidth = 0f;
		frontColor = Color.black;
		backColor = Color.black;
		brightParams = Vector2.zero;
		fadeParams = Vector4.zero;
		hairMaskFlag = false;
		totalWeight = 0f;
	}

	void IStoryFragmentLifecycle.OnFragmentEnd(StoryFragment fragment)
	{
		ReleaseDepthRim();
	}
}
