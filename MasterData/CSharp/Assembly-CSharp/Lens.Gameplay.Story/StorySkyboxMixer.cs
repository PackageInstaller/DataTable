using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Story;

public class StorySkyboxMixer : PlayableBehaviour, IStoryFragmentLifecycle, IStoryLifecycle
{
	private PlayableDirector m_Director;

	private RealWeatherController m_StoreWeather;

	private StorySkyboxBehaviour m_CurBehaviour;

	private SkyboxCubemapInput m_CurSkyboxCubemap;

	private AnimationCurve m_RotationCurve;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		m_Director = playable.GetGraph().GetResolver() as PlayableDirector;
		if (m_StoreWeather == null)
		{
			m_StoreWeather = AzurWorld.StoryMgr?.Section?.GetWorldWeather();
			if (m_StoreWeather == null)
			{
				m_StoreWeather = RealWeather.getCurrentWeatherController();
			}
		}
		if (m_Director == AzurWorld.StoryMgr?.Section?.controlDirector)
		{
			AzurWorld.StoryMgr?.Section?.RegisterLifecycle(this);
		}
		else
		{
			AzurWorld.StoryMgr?.Section?.CurrentFragment?.RegisterLifecycle(this);
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		if (!Application.isPlaying)
		{
			HideSkyBox();
			Clear();
		}
	}

	void IStoryFragmentLifecycle.OnFragmentEnd(StoryFragment fragment)
	{
		HideSkyBox();
		Clear();
	}

	void IStoryLifecycle.OnStoryEnd()
	{
		HideSkyBox();
		Clear();
	}

	private void Clear()
	{
		m_StoreWeather = null;
		m_CurBehaviour = null;
		m_CurSkyboxCubemap = null;
		m_Director = null;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (m_Director == null)
		{
			return;
		}
		int inputCount = playable.GetInputCount();
		if (inputCount <= 0)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < inputCount; i++)
		{
			if (!Mathf.Approximately(playable.GetInputWeight(i), 0f))
			{
				ScriptPlayable<StorySkyboxBehaviour> scriptPlayable = (ScriptPlayable<StorySkyboxBehaviour>)playable.GetInput(i);
				flag = false;
				ShowSkyBox(scriptPlayable.GetBehaviour());
				break;
			}
		}
		if (flag)
		{
			HideSkyBox();
		}
	}

	private AnimationCurve GetRotationCurve(float rotAngle)
	{
		if (m_RotationCurve == null)
		{
			m_RotationCurve = new AnimationCurve();
		}
		m_RotationCurve.ClearKeys();
		m_RotationCurve.AddKey(new Keyframe(0f, rotAngle));
		m_RotationCurve.AddKey(new Keyframe(1f, rotAngle));
		return m_RotationCurve;
	}

	private void UpdateSkyboxRotation(StorySkyboxBehaviour behaviour)
	{
		if (behaviour != null && behaviour == m_CurBehaviour && m_CurSkyboxCubemap != null)
		{
			m_CurSkyboxCubemap.rotation = GetRotationCurve(behaviour.rotateY);
		}
	}

	private void ShowSkyBox(StorySkyboxBehaviour behaviour)
	{
		if (m_Director == null || behaviour == null)
		{
			return;
		}
		if (m_CurBehaviour == behaviour)
		{
			if (behaviour.useCustomAnim)
			{
				UpdateSkyboxRotation(behaviour);
			}
			return;
		}
		GameObject gameObject = behaviour.skybox.Resolve(m_Director);
		if (gameObject == null)
		{
			return;
		}
		HideSkyBox(restore: false);
		m_CurBehaviour = behaviour;
		AzurWorld.visbleMgr?.SetWeatherActive(active: false, VisibleConst.EWeatherHideReason.Story);
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		RealWeatherController componentInChildren = gameObject.GetComponentInChildren<RealWeatherController>(includeInactive: true);
		if (!(componentInChildren != null))
		{
			return;
		}
		if (!componentInChildren.gameObject.activeSelf)
		{
			componentInChildren.gameObject.SetActive(value: true);
		}
		if (!componentInChildren.enabled)
		{
			componentInChildren.enabled = true;
		}
		if (componentInChildren.TryGetModule<WeatherSkyboxCubemap>(out var module) && module != null)
		{
			module.TryGetTheme(0, out var theme);
			if (theme != null && theme.input is SkyboxCubemapInput curSkyboxCubemap)
			{
				m_CurSkyboxCubemap = curSkyboxCubemap;
				UpdateSkyboxRotation(behaviour);
			}
		}
	}

	private void HideSkyBox(bool restore = true)
	{
		if (m_Director == null || m_CurBehaviour == null)
		{
			return;
		}
		GameObject gameObject = m_CurBehaviour.skybox.Resolve(m_Director);
		if (gameObject != null)
		{
			m_CurBehaviour = null;
			if (gameObject.activeSelf)
			{
				gameObject.SetActive(value: false);
			}
		}
		if (restore && Application.isPlaying)
		{
			AzurWorld.visbleMgr?.SetWeatherActive(active: true, VisibleConst.EWeatherHideReason.Story);
			AzurWorld.visbleMgr?.SetArtSceneVisible(visible: true, VisibleConst.EArtSceneHideReason.Story);
		}
	}
}
