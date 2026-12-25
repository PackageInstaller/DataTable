using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ProjectU.Scene;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SpineActor : FlatActor
{
	private enum ELayer
	{
		Body,
		Eye,
		Mouth
	}

	[Serializable]
	public class SpineEmotionInfo
	{
		public string emotionName = string.Empty;

		public string eyeIdle = string.Empty;

		public string eyePlay = string.Empty;

		public string mouthIdle = string.Empty;

		public string mouthPlay = string.Empty;
	}

	private SkeletonGraphic m_sGraphic;

	private string m_defaultAnimName = "idle_Normal";

	private const string m_inverseAnimNameFormat = "{0}_Inverse";

	private bool m_isWatingPlayAnimEnd;

	private Action m_actionOnEnd;

	private float m_curWatingTime;

	private string m_curMotionName = string.Empty;

	private SpineEmotionInfo m_curEmotionInfo;

	private List<SpineEmotionInfo> m_emotionInfoList = new List<SpineEmotionInfo>();

	private Material m_mat;

	private ActorSoundChecker m_soundChecker = new ActorSoundChecker();

	private int m_fIndex;

	private bool m_isMouthStarted;

	private bool m_ignoreSound;

	private bool m_isLooping;

	private List<ParticleSystem> m_particleSystems = new List<ParticleSystem>();

	protected virtual string defaultAnimName
	{
		get
		{
			if (!(m_sGraphic != null))
			{
				return "None";
			}
			return m_sGraphic.startingAnimation;
		}
	}

	protected override bool canPlayEyeAnim => true;

	protected override bool canPlayMouthAnim => true;

	public override bool isWatingPlayAnimEnd => m_isWatingPlayAnimEnd;

	public override bool isLooping
	{
		get
		{
			if (m_sGraphic != null && m_sGraphic.AnimationState != null)
			{
				try
				{
					TrackEntry current = m_sGraphic.AnimationState.GetCurrent(0);
					if (current != null)
					{
						return current.Loop;
					}
				}
				catch
				{
				}
			}
			return false;
		}
	}

	protected override void OnInit(object p1)
	{
		base.OnInit(p1);
		m_soundChecker.Init(OnPlayMouthAnimBySoundChecker);
		m_sGraphic = GetComponentInChildren<SkeletonGraphic>();
		m_mat = m_sGraphic.material;
		m_particleSystems = GetComponentsInChildren<ParticleSystem>().ToList();
		try
		{
			m_sGraphic.Initialize(overwrite: false);
		}
		catch
		{
		}
		m_eyeBlinkInterval = 7f;
	}

	protected override void OnClear()
	{
		Blur(p1: false);
		m_sGraphic.Clear();
		m_emotionInfoList.Clear();
		m_sGraphic = null;
	}

	public override void SetColor(Color p1)
	{
		try
		{
			m_sGraphic.color = p1;
		}
		catch
		{
		}
	}

	public override void Play(string p1, string p2, float p3, bool p4)
	{
		SpineEmotionInfo spineEmotionInfo = null;
		for (int i = 0; i < m_emotionInfoList.Count; i++)
		{
			if (m_emotionInfoList.get_Item(i).emotionName == p2)
			{
				spineEmotionInfo = m_emotionInfoList.get_Item(i);
				break;
			}
		}
		if (spineEmotionInfo == null)
		{
			spineEmotionInfo = new SpineEmotionInfo();
			spineEmotionInfo.emotionName = p2;
			spineEmotionInfo.eyeIdle = p2 + "_eye_still";
			spineEmotionInfo.eyePlay = p2 + "_eye";
			spineEmotionInfo.mouthIdle = p2 + "_mouth_still";
			spineEmotionInfo.mouthPlay = p2 + "_mouth";
			m_emotionInfoList.Add(spineEmotionInfo);
		}
		if (spineEmotionInfo == m_curEmotionInfo && m_curMotionName == p1)
		{
			return;
		}
		m_curEmotionInfo = spineEmotionInfo;
		m_curMotionName = p1;
		PlayInternal(p1, p2: true, 0, p3, p5: true);
		PlayInternal(spineEmotionInfo.eyeIdle, p2: true, 1, p3, p5: true);
		PlayInternal(spineEmotionInfo.mouthIdle, p2: true, 2, p3, p5: true);
		try
		{
			m_sGraphic.Update();
		}
		catch
		{
		}
	}

	public override void Play(string p1, float p2, bool p3, Action p4 = null)
	{
		if (defaultAnimName == p1)
		{
			PlayInternal(p1, p2: true, 0, p2, p5: true);
		}
		else if (p4 != null)
		{
			PlayInternal(p1, p3, 0, p2, p5: false, p4);
		}
		else
		{
			PlayInternal(p1, p3, 0, p2, p5: false, () =>
			{
				Stop(0f);
			});
		}
		try
		{
			m_sGraphic.Update();
		}
		catch
		{
		}
	}

	public override void Stop(float p1)
	{
		StopEyeBlink();
		StopMouthOpenClose();
		PlayInternal(defaultAnimName, p2: true, 0, p1, p5: true);
		m_curMotionName = string.Empty;
		m_curEmotionInfo = null;
		try
		{
			if (m_sGraphic != null)
			{
				m_sGraphic.AnimationState.SetEmptyAnimation(1, p1);
				m_sGraphic.AnimationState.SetEmptyAnimation(2, p1);
				m_sGraphic.Update();
			}
		}
		catch
		{
		}
		m_isWatingPlayAnimEnd = false;
	}

	public bool PlayInternal(string p1, bool p2, int p3, float p4, bool p5, Action p6 = null)
	{
		if (m_sGraphic == null || string.IsNullOrEmpty(p1))
		{
			p6?.Invoke();
			return false;
		}
		AnimationStateData animationStateData = null;
		try
		{
			animationStateData = m_sGraphic.AnimationState.Data;
		}
		catch (Exception ex)
		{
			Debug.LogError(gameObject.name + "的Spine有错误(trycatch)");
			Debug.LogError(ex.Message + ex.StackTrace);
		}
		Spine.Animation animation = GetAnimation(animationStateData, p1);
		if (animation != null)
		{
			TrackEntry trackEntry = null;
			try
			{
				trackEntry = m_sGraphic.AnimationState.GetCurrent(p3);
			}
			catch
			{
			}
			if ((trackEntry != null && trackEntry.Animation == animation) & p5)
			{
				p6?.Invoke();
				return false;
			}
			TrackEntry trackEntry2 = null;
			if (trackEntry != null)
			{
				try
				{
					animationStateData.SetMix(trackEntry.Animation.Name, animation.Name, p4);
				}
				catch
				{
				}
			}
			try
			{
				trackEntry2 = m_sGraphic.AnimationState.SetAnimation(p3, animation, p2);
			}
			catch
			{
			}
			if (trackEntry2 != null)
			{
				trackEntry2.TimeScale = 1f;
			}
			if (p6 != null && trackEntry2 != null)
			{
				m_isWatingPlayAnimEnd = true;
				m_actionOnEnd = p6;
				m_curWatingTime = trackEntry2.AnimationEnd;
			}
			else
			{
				m_isWatingPlayAnimEnd = false;
				m_curWatingTime = 0f;
			}
			return true;
		}
		p6?.Invoke();
		return false;
	}

	public void PauseTrack(int p1)
	{
		SetTimeScale(p1, 0f);
	}

	public void ResumeTrack(int p1)
	{
		SetTimeScale(p1, 1f);
	}

	public override void SetParticleActive(bool p1)
	{
		if (!m_particleSystems.Any())
		{
			return;
		}
		foreach (ParticleSystem particleSystem in m_particleSystems)
		{
			particleSystem.SetActiveSafely(p1);
		}
	}

	private void SetTimeScale(int p1, float p2)
	{
		if (!(m_sGraphic == null))
		{
			TrackEntry trackEntry = null;
			try
			{
				trackEntry = m_sGraphic.AnimationState.GetCurrent(p1);
			}
			catch
			{
			}
			if (trackEntry != null)
			{
				trackEntry.TimeScale = p2;
			}
		}
	}

	public override void StopEyeBlink()
	{
		if (m_curEmotionInfo != null)
		{
			PlayInternal(m_curEmotionInfo.eyeIdle, p2: true, 1, 0f, p5: true);
		}
		base.StopEyeBlink();
	}

	protected override void PlayEyeBlink()
	{
		if (m_curEmotionInfo != null)
		{
			PlayInternal(m_curEmotionInfo.eyePlay, p2: false, 1, 0f, p5: false);
		}
	}

	public override void StartMouthOpenClose(float p1, float p2, float p3, float p4, bool p5)
	{
		m_ignoreSound = p5;
		m_isMouthOpenCloseAnimPlaying = true;
		StartMounthAnim(p1: true);
		if (!m_ignoreSound)
		{
			m_soundChecker.Start();
		}
	}

	public override void StopMouthOpenClose()
	{
		m_isMouthOpenCloseAnimPlaying = false;
		m_soundChecker.Stop();
		m_fIndex = 0;
		StartMounthAnim(p1: false);
	}

	protected override void Update()
	{
		base.Update();
		if (m_isWatingPlayAnimEnd)
		{
			m_curWatingTime -= Time.deltaTime;
			if (m_curWatingTime < 0f && m_actionOnEnd != null)
			{
				m_actionOnEnd();
			}
		}
		m_soundChecker.Tick(Time.deltaTime);
	}

	private void StartMounthAnim(bool p1)
	{
		if (m_isMouthStarted != p1)
		{
			m_isMouthStarted = p1;
			if (m_curEmotionInfo != null)
			{
				PlayInternal(p1 ? m_curEmotionInfo.mouthPlay : m_curEmotionInfo.mouthIdle, p2: true, 2, 0f, p5: true);
			}
		}
	}

	private void OnPlayMouthAnimBySoundChecker(bool p1)
	{
		if (p1)
		{
			ResumeTrack(2);
		}
		else
		{
			PauseTrack(2);
		}
	}

	public override void Pause()
	{
		m_sGraphic.freeze = true;
	}

	public override void Resume()
	{
		m_sGraphic.freeze = false;
	}

	public void Blur(bool p1)
	{
		if (m_sGraphic != null)
		{
			m_sGraphic.material.SetFloat("_MipLevel", p1 ? 3 : 0);
		}
	}

	private Spine.Animation GetAnimation(AnimationStateData p1, string p2)
	{
		if (p1 == null)
		{
			return null;
		}
		Spine.Animation animation = null;
		if (!string.IsNullOrEmpty(p2))
		{
			if (transform.lossyScale.x < 0f)
			{
				string animationName = $"{p2}_Inverse";
				animation = p1.SkeletonData.FindAnimation(animationName);
			}
			if (animation == null)
			{
				animation = p1.SkeletonData.FindAnimation(p2);
			}
		}
		return animation;
	}
}
