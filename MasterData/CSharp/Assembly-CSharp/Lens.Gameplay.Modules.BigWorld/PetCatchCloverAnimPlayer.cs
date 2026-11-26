using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchCloverAnimPlayer : MonoBehaviour
{
	[Header("Animation配置")]
	public Animation animTotal;

	public Animation animGroup;

	public Animation animLeaf1;

	public Animation animLeaf2;

	public Animation animLeaf3;

	public Animation animLeaf4;

	public ParticleSystem par;

	private readonly List<Animation> m_animLeaves = new List<Animation>();

	[Header("延迟配置（秒）")]
	[Range(0f, 2f)]
	public float initDelay = 0.7833f;

	[Range(0f, 2f)]
	public float leavesAnimDelay = 1f;

	[Range(0f, 2f)]
	public float rotationDelay = 0.5667f;

	[Range(0f, 2f)]
	public float parDelay = 0.3617f;

	private const int MAX_JUMP_TIMES = 4;

	private int m_maxJumpTimes;

	private int m_initLeaves;

	private bool m_willSuccess;

	private bool m_isInitialized;

	private bool m_isPausedState;

	private Coroutine m_totalCoroutine;

	private Coroutine m_groupCoroutine;

	public bool PageOpening;

	public void Init()
	{
		m_animLeaves.Clear();
		m_animLeaves.Add(animLeaf1);
		m_animLeaves.Add(animLeaf2);
		m_animLeaves.Add(animLeaf3);
		m_animLeaves.Add(animLeaf4);
		m_isInitialized = true;
	}

	public void Clear()
	{
		Stop();
		m_isInitialized = false;
	}

	public void SetData(int initActiveLeaves, bool willSuccess, int maxJump)
	{
		if (!m_isInitialized)
		{
			MJLog.LogError("[PetCatchCloverAnimPlayer] Not initialized. Call Init() first.");
			return;
		}
		Stop();
		m_willSuccess = willSuccess;
		m_maxJumpTimes = maxJump;
		m_initLeaves = initActiveLeaves;
		if ((bool)par && (bool)par.gameObject)
		{
			par.gameObject.SetActive(value: false);
		}
		m_totalCoroutine = StartCoroutine(PlayTotalSequence());
		m_groupCoroutine = StartCoroutine(PlayGroupSequence());
	}

	public void Stop()
	{
		if (m_totalCoroutine != null)
		{
			StopCoroutine(m_totalCoroutine);
			m_totalCoroutine = null;
		}
		if (m_groupCoroutine != null)
		{
			StopCoroutine(m_groupCoroutine);
			m_groupCoroutine = null;
		}
		m_isPausedState = false;
		ResetAnimationToStart(animTotal);
		ResetAnimationToStart(animGroup);
		foreach (Animation animLeaf in m_animLeaves)
		{
			ResetAnimationToStart(animLeaf);
		}
	}

	private void ResetAnimationToStart(Animation anim)
	{
		if (!anim)
		{
			return;
		}
		anim.Stop();
		foreach (AnimationState item in anim)
		{
			item.time = 0f;
		}
		anim.Sample();
	}

	private IEnumerator WaitForSecondsWithPause(float duration)
	{
		float elapsed = 0f;
		while (elapsed < duration)
		{
			if (PageOpening)
			{
				if (!m_isPausedState)
				{
					m_isPausedState = true;
					PauseAllAnimations();
				}
				yield return null;
				continue;
			}
			if (m_isPausedState)
			{
				m_isPausedState = false;
				ResumeAllAnimations();
			}
			elapsed += Time.deltaTime;
			yield return null;
		}
	}

	private void PauseAllAnimations()
	{
		SetAnimationSpeed(animTotal, 0f);
		SetAnimationSpeed(animGroup, 0f);
		foreach (Animation animLeaf in m_animLeaves)
		{
			SetAnimationSpeed(animLeaf, 0f);
		}
		if (par != null && par.gameObject != null && par.gameObject.activeSelf)
		{
			par.Pause();
		}
	}

	private void ResumeAllAnimations()
	{
		SetAnimationSpeed(animTotal, 1f);
		SetAnimationSpeed(animGroup, 1f);
		foreach (Animation animLeaf in m_animLeaves)
		{
			SetAnimationSpeed(animLeaf, 1f);
		}
		if (par != null && par.gameObject != null && par.gameObject.activeSelf)
		{
			par.Play();
		}
	}

	private void SetAnimationSpeed(Animation anim, float speed)
	{
		if (!anim)
		{
			return;
		}
		foreach (AnimationState item in anim)
		{
			item.speed = speed;
		}
	}

	private IEnumerator PlayTotalSequence()
	{
		int index = 1;
		animTotal.Play("anim_starlink_hud_in");
		GameAudioManager.PlaySound(AzurWorld.PetCatchManagerMgr.CloverAppearSound);
		yield return WaitForSecondsWithPause(initDelay + rotationDelay);
		for (; index < m_maxJumpTimes; index++)
		{
			animTotal.Play("anim_starlink_hud_rotate_" + index);
			yield return WaitForSecondsWithPause(leavesAnimDelay);
		}
		animTotal.Play(m_willSuccess ? "anim_starlink_hud_success" : "anim_starlink_hud_failed");
	}

	private IEnumerator PlayGroupSequence()
	{
		float crossfadeLength = Mathf.Max(animGroup.get_Item("anim_starlink_leaves_feedback1").length - leavesAnimDelay, 0f);
		int index = 1;
		animGroup.Play("anim_starlink_leaves_init");
		for (int i = 0; i < 4; i++)
		{
			m_animLeaves.get_Item(i).Play((i < 4 - m_initLeaves) ? "anim_starlink_leaf_init" : "anim_starlink_leaf_growth");
		}
		if (m_initLeaves > 0)
		{
			GameAudioManager.PlaySound(AzurWorld.PetCatchManagerMgr.CloverFillSuccessSound);
		}
		yield return WaitForSecondsWithPause(initDelay);
		for (; index < m_maxJumpTimes; index++)
		{
			animGroup.Stop();
			animGroup.CrossFade("anim_starlink_leaves_feedback1", crossfadeLength);
			m_animLeaves.get_Item(index - 1).Play("anim_starlink_leaf_growth");
			GameAudioManager.PlaySound(AzurWorld.PetCatchManagerMgr.CloverFillSuccessSound);
			yield return WaitForSecondsWithPause(leavesAnimDelay);
		}
		animGroup.Stop();
		animGroup.Play(m_willSuccess ? "anim_starlink_leaves_feedback1" : "anim_starlink_leaves_feedback2");
		m_animLeaves.get_Item(m_maxJumpTimes - 1).Play(m_willSuccess ? "anim_starlink_leaf_growth" : "anim_starlink_leaf_failed");
		GameAudioManager.PlaySound(m_willSuccess ? AzurWorld.PetCatchManagerMgr.CloverFillSuccessSound : AzurWorld.PetCatchManagerMgr.CloverFillFailSound);
		if (m_willSuccess)
		{
			yield return WaitForSecondsWithPause(parDelay);
			par.gameObject.SetActive(value: true);
			GameAudioManager.PlaySound(AzurWorld.PetCatchManagerMgr.CloverFillFullSound);
		}
	}
}
