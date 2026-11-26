using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LAnimation Chain Player", 11)]
public class LAnimationChainPlayer : MonoBehaviour
{
	private Coroutine m_playCoroutine;

	private Animation m_currentAnimation;

	private string m_currentAnimName;

	private readonly List<(Animation animation, string animName)> m_currentAnimationList = new List<(Animation, string)>();

	private readonly List<(AnimationState state, float speed)> m_pausedAnimationSpeeds = new List<(AnimationState, float)>();

	private Action m_onInterrupted;

	private bool m_isPaused;

	private string m_currentSegmentName;

	private uint m_playVersion;

	public void SetOnInterrupted(Action callback)
	{
		m_onInterrupted = callback;
	}

	public void ClearOnInterrupted()
	{
		m_onInterrupted = null;
	}

	private void OnDisable()
	{
		StopPlay();
	}

	public void PlayAnimChain(AnimPlay root, bool stopAnimFirst = true)
	{
		if (stopAnimFirst)
		{
			StopPlay();
		}
		if (root != null)
		{
			if (!isActiveAndEnabled || !gameObject.activeInHierarchy)
			{
				InvokeInterruptedCallback();
			}
			else if (HasCycle(root))
			{
				Debug.LogError("Chuyang [LAnimationChainPlayer] AnimPlay contains a cycle.", this);
			}
			else
			{
				m_playCoroutine = StartCoroutine(CoPlayAnimChain(root, ++m_playVersion));
			}
		}
	}

	public void PlayAnimList(AnimPlayList root, bool stopAnimFirst = true)
	{
		if (stopAnimFirst)
		{
			StopPlay();
		}
		if (root != null)
		{
			if (!isActiveAndEnabled || !gameObject.activeInHierarchy)
			{
				InvokeInterruptedCallback();
			}
			else if (HasCycle(root))
			{
				Debug.LogError("[LAnimationChainPlayer] AnimPlayList contains a cycle.", this);
			}
			else
			{
				m_playCoroutine = StartCoroutine(CoPlayAnimList(root, ++m_playVersion));
			}
		}
	}

	public void StopPlay()
	{
		m_playVersion++;
		bool flag = m_playCoroutine != null;
		RestorePausedAnimationSpeeds();
		if (m_playCoroutine != null)
		{
			StopCoroutine(m_playCoroutine);
			m_playCoroutine = null;
		}
		if (m_currentAnimation != null && !string.IsNullOrEmpty(m_currentAnimName))
		{
			m_currentAnimation.Stop(m_currentAnimName);
		}
		for (int i = 0; i < m_currentAnimationList.Count; i++)
		{
			(Animation, string) tuple = m_currentAnimationList.get_Item(i);
			if (tuple.Item1 != null && !string.IsNullOrEmpty(tuple.Item2))
			{
				tuple.Item1.Stop(tuple.Item2);
			}
		}
		m_currentAnimationList.Clear();
		m_currentAnimation = null;
		m_currentAnimName = null;
		m_isPaused = false;
		m_currentSegmentName = null;
		if (flag)
		{
			InvokeInterruptedCallback();
		}
	}

	private void InvokeInterruptedCallback()
	{
		if (m_onInterrupted == null)
		{
			return;
		}
		try
		{
			m_onInterrupted();
		}
		catch (Exception arg)
		{
			Debug.LogError($"[LAnimationChainPlayer] onInterrupted callback error: {arg}", this);
		}
	}

	public bool IsPlaying()
	{
		return m_playCoroutine != null;
	}

	public void PausePlay()
	{
		if (IsPlaying() && !m_isPaused)
		{
			m_isPaused = true;
			CaptureAndPauseAnimation(m_currentAnimation, m_currentAnimName);
			for (int i = 0; i < m_currentAnimationList.Count; i++)
			{
				(Animation, string) tuple = m_currentAnimationList.get_Item(i);
				CaptureAndPauseAnimation(tuple.Item1, tuple.Item2);
			}
		}
	}

	public string ResumePlay()
	{
		if (!m_isPaused)
		{
			return null;
		}
		string currentSegmentName = m_currentSegmentName;
		m_isPaused = false;
		RestorePausedAnimationSpeeds();
		return currentSegmentName;
	}

	private void RestorePausedAnimationSpeeds()
	{
		for (int i = 0; i < m_pausedAnimationSpeeds.Count; i++)
		{
			(AnimationState, float) tuple = m_pausedAnimationSpeeds.get_Item(i);
			if (tuple.Item1 != null)
			{
				tuple.Item1.speed = tuple.Item2;
			}
		}
		m_pausedAnimationSpeeds.Clear();
	}

	private void CaptureAndPauseAnimation(Animation animation, string animName)
	{
		if (animation == null || string.IsNullOrEmpty(animName))
		{
			return;
		}
		AnimationState animationState = animation.get_Item(animName);
		if (animationState == null)
		{
			return;
		}
		for (int i = 0; i < m_pausedAnimationSpeeds.Count; i++)
		{
			if ((object)m_pausedAnimationSpeeds.get_Item(i).Item1 == animationState)
			{
				return;
			}
		}
		m_pausedAnimationSpeeds.Add((animationState, animationState.speed));
		animationState.speed = 0f;
	}

	private IEnumerator CoPlayAnimChain(AnimPlay current, uint playVersion)
	{
		while (current != null)
		{
			if (playVersion != m_playVersion)
			{
				yield break;
			}
			m_currentSegmentName = current.animName;
			while (m_isPaused)
			{
				yield return null;
			}
			if (playVersion != m_playVersion)
			{
				yield break;
			}
			if (PlayAnimation(current.animation, current.animName))
			{
				yield return WaitForAnimationFinished(current.animation, current.animName);
				if (playVersion != m_playVersion)
				{
					yield break;
				}
			}
			float num = Mathf.Max(0f, current.delaytime);
			if (num > 0f)
			{
				yield return WaitForDelay(num);
				if (playVersion != m_playVersion)
				{
					yield break;
				}
			}
			while (m_isPaused)
			{
				yield return null;
			}
			if (playVersion != m_playVersion)
			{
				yield break;
			}
			current.callback?.Invoke();
			if (playVersion != m_playVersion)
			{
				yield break;
			}
			current = current.next;
		}
		if (playVersion == m_playVersion)
		{
			m_playCoroutine = null;
			m_currentAnimation = null;
			m_currentAnimName = null;
			m_currentSegmentName = null;
		}
	}

	private IEnumerator CoPlayAnimList(AnimPlayList current, uint playVersion)
	{
		while (current != null)
		{
			if (playVersion != m_playVersion)
			{
				yield break;
			}
			m_currentSegmentName = BuildSegmentName(current.anim2Name);
			while (m_isPaused)
			{
				yield return null;
			}
			if (playVersion != m_playVersion)
			{
				yield break;
			}
			m_currentAnimationList.Clear();
			if (current.anim2Name != null)
			{
				for (int i = 0; i < current.anim2Name.Count; i++)
				{
					(Animation, string) item = current.anim2Name.get_Item(i);
					if (PlayAnimation(item.Item1, item.Item2))
					{
						m_currentAnimationList.Add(item);
					}
				}
			}
			yield return WaitForAnimationsFinished(m_currentAnimationList);
			if (playVersion != m_playVersion)
			{
				yield break;
			}
			m_currentAnimationList.Clear();
			float num = Mathf.Max(0f, current.delaytime);
			if (num > 0f)
			{
				yield return WaitForDelay(num);
				if (playVersion != m_playVersion)
				{
					yield break;
				}
			}
			while (m_isPaused)
			{
				yield return null;
			}
			if (playVersion != m_playVersion)
			{
				yield break;
			}
			current.callback?.Invoke();
			if (playVersion != m_playVersion)
			{
				yield break;
			}
			current = current.next;
		}
		if (playVersion == m_playVersion)
		{
			m_playCoroutine = null;
			m_currentAnimation = null;
			m_currentAnimName = null;
			m_currentAnimationList.Clear();
			m_currentSegmentName = null;
		}
	}

	private static string BuildSegmentName(List<(Animation animation, string animName)> animations)
	{
		if (animations == null || animations.Count == 0)
		{
			return "<empty>";
		}
		string text = string.Empty;
		for (int i = 0; i < animations.Count; i++)
		{
			if (i > 0)
			{
				text += ",";
			}
			text += animations.get_Item(i).Item2;
		}
		return text;
	}

	private bool PlayAnimation(Animation animation, string animName)
	{
		if (string.IsNullOrEmpty(animName))
		{
			Debug.LogError("[LAnimationChainPlayer] animName is null or empty.", this);
			return false;
		}
		if (animation == null)
		{
			Debug.LogError("[LAnimationChainPlayer] Animation is null.", this);
			return false;
		}
		if (animation.get_Item(animName) == null)
		{
			Debug.LogError("[LAnimationChainPlayer] Failed to find animation state '" + animName + "'.", this);
			return false;
		}
		m_currentAnimation = animation;
		m_currentAnimName = animName;
		animation.Play(animName);
		return true;
	}

	private IEnumerator WaitForAnimationFinished(Animation animation, string animName)
	{
		if (animation == null || string.IsNullOrEmpty(animName))
		{
			yield break;
		}
		while (animation.IsPlaying(animName))
		{
			while (m_isPaused)
			{
				yield return null;
			}
			yield return null;
		}
	}

	private IEnumerator WaitForDelay(float delay)
	{
		float elapsed = 0f;
		while (elapsed < delay)
		{
			while (m_isPaused)
			{
				yield return null;
			}
			elapsed += Time.deltaTime;
			yield return null;
		}
	}

	private static IEnumerator WaitForAnimationsFinished(List<(Animation animation, string animName)> animations)
	{
		while (true)
		{
			bool flag = false;
			for (int i = 0; i < animations.Count; i++)
			{
				(Animation, string) tuple = animations.get_Item(i);
				if (tuple.Item1 != null && !string.IsNullOrEmpty(tuple.Item2) && tuple.Item1.IsPlaying(tuple.Item2))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
			yield return null;
		}
	}

	private static bool HasCycle(AnimPlay root)
	{
		AnimPlay animPlay = root;
		AnimPlay animPlay2 = root;
		while (animPlay2 != null && animPlay2.next != null)
		{
			animPlay = animPlay.next;
			animPlay2 = animPlay2.next.next;
			if (animPlay == animPlay2)
			{
				return true;
			}
		}
		return false;
	}

	private static bool HasCycle(AnimPlayList root)
	{
		AnimPlayList animPlayList = root;
		AnimPlayList animPlayList2 = root;
		while (animPlayList2 != null && animPlayList2.next != null)
		{
			animPlayList = animPlayList.next;
			animPlayList2 = animPlayList2.next.next;
			if (animPlayList == animPlayList2)
			{
				return true;
			}
		}
		return false;
	}
}
