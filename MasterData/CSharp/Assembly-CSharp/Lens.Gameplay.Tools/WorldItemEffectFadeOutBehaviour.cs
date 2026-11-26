using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

public class WorldItemEffectFadeOutBehaviour : PlayableBehaviour
{
	private GameObject m_BoundObject;

	private bool m_MissingControlLogged;

	public WorldItemEffectFadeOutClip clipAsset { get; set; }

	public override void OnGraphStop(Playable playable)
	{
		m_MissingControlLogged = false;
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		m_MissingControlLogged = false;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		ProcessFadeOutFrame(playable, info, playerData);
	}

	public void ProcessFrameFromTrack(Playable playable, FrameData info, object playerData)
	{
		if (!(clipAsset == null) && !Mathf.Approximately(info.weight, 0f))
		{
			ProcessFadeOutFrame(playable, info, playerData);
		}
	}

	public void CompensateToClipEnd(Playable playable, object playerData)
	{
		if (!(clipAsset == null))
		{
			GameObject gameObject = ResolveBoundObject(playerData);
			if (m_BoundObject != gameObject)
			{
				m_BoundObject = gameObject;
				m_MissingControlLogged = false;
			}
			if (!(m_BoundObject == null))
			{
				float num = Mathf.Max(1f / 60f, (float)playable.GetDuration());
				TryPlayFadeOut(m_BoundObject, num, num);
			}
		}
	}

	private void ProcessFadeOutFrame(Playable playable, FrameData info, object playerData)
	{
		if (!(clipAsset == null) && !Mathf.Approximately(info.weight, 0f))
		{
			GameObject gameObject = ResolveBoundObject(playerData);
			if (m_BoundObject != gameObject)
			{
				m_BoundObject = gameObject;
				m_MissingControlLogged = false;
			}
			if (!(m_BoundObject == null))
			{
				float num = Mathf.Max(1f / 60f, (float)playable.GetDuration());
				float fadeElapsedSeconds = Mathf.Clamp((float)playable.GetTime(), 0f, num);
				TryPlayFadeOut(m_BoundObject, num, fadeElapsedSeconds);
			}
		}
	}

	private static GameObject ResolveBoundObject(object playerData)
	{
		if (playerData is GameObject result)
		{
			return result;
		}
		if (playerData is Component component)
		{
			return component.gameObject;
		}
		return null;
	}

	private bool TryPlayFadeOut(GameObject bindObject, float fadeSeconds, float fadeElapsedSeconds)
	{
		ItemEffectControl component = bindObject.GetComponent<ItemEffectControl>();
		if ((bool)component)
		{
			return component.PlayFadeOut(fadeSeconds, fadeElapsedSeconds);
		}
		EffectControl component2 = bindObject.GetComponent<EffectControl>();
		if ((bool)component2)
		{
			component2.PlayFadeOut(fadeSeconds, fadeElapsedSeconds);
			return true;
		}
		if (!m_MissingControlLogged)
		{
			MJLog.LogError("物件特效渐出: 没有找到EffectControl或ItemEffectControl组件, bindObject: {0}", bindObject.name, ELogModule.WorldItem);
			m_MissingControlLogged = true;
		}
		return false;
	}
}
