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

	protected override void OnInit(object _1)
	{
		base.OnInit(_1);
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
		Blur(_1: false);
		m_sGraphic.Clear();
		m_emotionInfoList.Clear();
		m_sGraphic = null;
	}

	public override void SetColor(Color _1)
	{
		try
		{
			m_sGraphic.color = _1;
		}
		catch
		{
		}
	}

	public override void Play(string _1, string _1, float _1, bool _1)
	{
		SpineEmotionInfo spineEmotionInfo = null;
		for (int i = 0; i < m_emotionInfoList.Count; i++)
		{
			if (m_emotionInfoList.get_Item(i).emotionName == _1)
			{
				spineEmotionInfo = m_emotionInfoList.get_Item(i);
				break;
			}
		}
		if (spineEmotionInfo == null)
		{
			spineEmotionInfo = new SpineEmotionInfo();
			spineEmotionInfo.emotionName = _1;
			spineEmotionInfo.eyeIdle = _1 + "_eye_still";
			spineEmotionInfo.eyePlay = _1 + "_eye";
			spineEmotionInfo.mouthIdle = _1 + "_mouth_still";
			spineEmotionInfo.mouthPlay = _1 + "_mouth";
			m_emotionInfoList.Add(spineEmotionInfo);
		}
		if (spineEmotionInfo == m_curEmotionInfo && m_curMotionName == _1)
		{
			return;
		}
		m_curEmotionInfo = spineEmotionInfo;
		m_curMotionName = _1;
		PlayInternal(_1, true, 0, _1, true);
		PlayInternal(spineEmotionInfo.eyeIdle, true, 1, _1, true);
		PlayInternal(spineEmotionInfo.mouthIdle, true, 2, _1, true);
		try
		{
			m_sGraphic.Update();
		}
		catch
		{
		}
	}

	public override void Play(string _1, float _1, bool _1, Action _1 = null)
	{
		if (defaultAnimName == _1)
		{
			PlayInternal(_1, true, 0, _1, true);
		}
		else if (_1 != null)
		{
			PlayInternal(_1, _1, 0, _1, _1: false, _1);
		}
		else
		{
			PlayInternal(_1, _1, 0, _1, _1: false, () =>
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

	public override void Stop(float _1)
	{
		StopEyeBlink();
		StopMouthOpenClose();
		PlayInternal(defaultAnimName, true, 0, _1, true);
		m_curMotionName = string.Empty;
		m_curEmotionInfo = null;
		try
		{
			if (m_sGraphic != null)
			{
				m_sGraphic.AnimationState.SetEmptyAnimation(1, _1);
				m_sGraphic.AnimationState.SetEmptyAnimation(2, _1);
				m_sGraphic.Update();
			}
		}
		catch
		{
		}
		m_isWatingPlayAnimEnd = false;
	}

	public bool PlayInternal(string _1, bool _1, int _1, float _1, bool _1, Action _1 = null)
	{
		if (m_sGraphic == null || string.IsNullOrEmpty(_1))
		{
			_1?.Invoke();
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
		Spine.Animation animation = GetAnimation(animationStateData, _1);
		if (animation != null)
		{
			TrackEntry trackEntry = null;
			try
			{
				trackEntry = m_sGraphic.AnimationState.GetCurrent(_1);
			}
			catch
			{
			}
			if ((trackEntry != null && trackEntry.Animation == animation) & _1)
			{
				_1?.Invoke();
				return false;
			}
			TrackEntry trackEntry2 = null;
			if (trackEntry != null)
			{
				try
				{
					animationStateData.SetMix(trackEntry.Animation.Name, animation.Name, _1);
				}
				catch
				{
				}
			}
			try
			{
				trackEntry2 = m_sGraphic.AnimationState.SetAnimation(_1, animation, _1);
			}
			catch
			{
			}
			if (trackEntry2 != null)
			{
				trackEntry2.TimeScale = 1f;
			}
			if (_1 != null && trackEntry2 != null)
			{
				m_isWatingPlayAnimEnd = true;
				m_actionOnEnd = _1;
				m_curWatingTime = trackEntry2.AnimationEnd;
			}
			else
			{
				m_isWatingPlayAnimEnd = false;
				m_curWatingTime = 0f;
			}
			return true;
		}
		_1?.Invoke();
		return false;
	}

	public void PauseTrack(int _1)
	{
		SetTimeScale(_1, 0f);
	}

	public void ResumeTrack(int _1)
	{
		SetTimeScale(_1, 1f);
	}

	public override void SetParticleActive(bool _1)
	{
		if (!m_particleSystems.Any())
		{
			return;
		}
		foreach (ParticleSystem particleSystem in m_particleSystems)
		{
			particleSystem.SetActiveSafely(_1);
		}
	}

	private void SetTimeScale(int _1, float _1)
	{
		if (!(m_sGraphic == null))
		{
			TrackEntry trackEntry = null;
			try
			{
				trackEntry = m_sGraphic.AnimationState.GetCurrent(_1);
			}
			catch
			{
			}
			if (trackEntry != null)
			{
				trackEntry.TimeScale = _1;
			}
		}
	}

	public override void StopEyeBlink()
	{
		if (m_curEmotionInfo != null)
		{
			PlayInternal(m_curEmotionInfo.eyeIdle, true, 1, 0f, true);
		}
		base.StopEyeBlink();
	}

	protected override void PlayEyeBlink()
	{
		if (m_curEmotionInfo != null)
		{
			PlayInternal(m_curEmotionInfo.eyePlay, false, 1, 0f, false);
		}
	}

	public override void StartMouthOpenClose(float _1, float _1, float _1, float _1, bool _1)
	{
		m_ignoreSound = _1;
		m_isMouthOpenCloseAnimPlaying = true;
		StartMounthAnim(_1: true);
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
		StartMounthAnim(_1: false);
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

	private void StartMounthAnim(bool _1)
	{
		if (m_isMouthStarted != _1)
		{
			m_isMouthStarted = _1;
			if (m_curEmotionInfo != null)
			{
				PlayInternal(_1 ? m_curEmotionInfo.mouthPlay : m_curEmotionInfo.mouthIdle, true, 2, 0f, true);
			}
		}
	}

	private void OnPlayMouthAnimBySoundChecker(bool _1)
	{
		if (_1)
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

	public void Blur(bool _1)
	{
		if (m_sGraphic != null)
		{
			m_sGraphic.material.SetFloat("_MipLevel", _1 ? 3 : 0);
		}
	}

	private Spine.Animation GetAnimation(AnimationStateData _1, string _1)
	{
		if (_1 == null)
		{
			return null;
		}
		Spine.Animation animation = null;
		if (!string.IsNullOrEmpty(_1))
		{
			if (transform.lossyScale.x < 0f)
			{
				string animationName = $"{_1}_Inverse";
				animation = _1.SkeletonData.FindAnimation(animationName);
			}
			if (animation == null)
			{
				animation = _1.SkeletonData.FindAnimation(_1);
			}
		}
		return animation;
	}
}
