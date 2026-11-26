using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class BoneAnimMonoPlayer : MonoBehaviour
{
	private const float DEFAULT_CROSSFADE_DURATION = 0.2f;

	[SerializeField]
	private Transform m_boneRoot;

	[SerializeField]
	private bool m_autoPlay = true;

	[SerializeField]
	private string m_defaultAnimName = "";

	[SerializeField]
	private bool m_loop = true;

	[SerializeField]
	[Range(0.1f, 3f)]
	private float m_playSpeed = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float m_defaultCrossFadeDuration = 0.2f;

	private BoneAnimPlayer m_player;

	private string m_currentAnimName;

	private float m_currentTime;

	private float m_animLength;

	private bool m_isPlaying;

	private bool m_isInitialized;

	private string m_fromAnimName;

	private float m_fromAnimTime;

	private float m_crossFadeDuration;

	private float m_crossFadeTimer;

	public string currentAnimName => m_currentAnimName;

	public float currentTime => m_currentTime;

	public bool isPlaying => m_isPlaying;

	public bool isCrossFading => m_crossFadeTimer > 0f;

	private void Awake()
	{
		Initialize();
	}

	private void Start()
	{
		m_player.Deserialize();
		if (m_autoPlay && !string.IsNullOrEmpty(m_defaultAnimName))
		{
			Play(m_defaultAnimName);
		}
	}

	private void Update()
	{
		if (m_isPlaying && m_isInitialized)
		{
			UpdateAnimation();
		}
	}

	private void OnDestroy()
	{
		m_player = null;
	}

	public void Initialize()
	{
		if (!m_isInitialized)
		{
			if (!m_boneRoot)
			{
				m_boneRoot = transform;
			}
			if (m_player == null)
			{
				m_player = new BoneAnimPlayer();
			}
			m_player.Initialize(m_player.boneAnimBytes, m_boneRoot);
			m_isInitialized = true;
		}
	}

	public void Play(string animName)
	{
		if (!m_isInitialized)
		{
			Initialize();
			if (!m_isInitialized)
			{
				return;
			}
		}
		BoneAnim firstBoneAnim = m_player.GetFirstBoneAnim(animName);
		if (firstBoneAnim == null)
		{
			MJLog.LogError("[BoneAnimMonoPlayer] Animation not found: {0}", animName);
			return;
		}
		m_currentAnimName = animName;
		m_currentTime = 0f;
		m_animLength = (float)firstBoneAnim.frameCount / m_player.sampleRate;
		m_isPlaying = true;
		m_crossFadeTimer = 0f;
		SetLoop(firstBoneAnim.isLoop);
		RefreshBonesInterpolated();
	}

	public void CrossFade(string animName, float crossFadeDuration = -1f)
	{
		if (!m_isInitialized)
		{
			Initialize();
			if (!m_isInitialized)
			{
				return;
			}
		}
		BoneAnim firstBoneAnim = m_player.GetFirstBoneAnim(animName);
		if (firstBoneAnim == null)
		{
			MJLog.LogError("[BoneAnimMonoPlayer] Animation not found: {0}", animName);
			return;
		}
		if (crossFadeDuration < 0f)
		{
			crossFadeDuration = m_defaultCrossFadeDuration;
		}
		if (!(animName == m_currentAnimName) || isCrossFading)
		{
			m_fromAnimName = m_currentAnimName;
			m_fromAnimTime = m_currentTime;
			m_crossFadeDuration = crossFadeDuration;
			m_crossFadeTimer = crossFadeDuration;
			m_currentAnimName = animName;
			m_currentTime = 0f;
			m_animLength = (float)firstBoneAnim.frameCount / m_player.sampleRate;
			m_isPlaying = true;
			SetLoop(firstBoneAnim.isLoop);
		}
	}

	public void Stop()
	{
		m_isPlaying = false;
		m_crossFadeTimer = 0f;
	}

	public void Pause()
	{
		m_isPlaying = false;
	}

	public void Resume()
	{
		if (!string.IsNullOrEmpty(m_currentAnimName))
		{
			m_isPlaying = true;
		}
	}

	public void SetPlaySpeed(float speed)
	{
		m_playSpeed = Mathf.Clamp(speed, 0.1f, 3f);
	}

	public void SetLoop(bool loop)
	{
		m_loop = loop;
	}

	private void UpdateAnimation()
	{
		float num = Time.deltaTime * m_playSpeed;
		m_currentTime += num;
		if (m_crossFadeTimer > 0f)
		{
			m_crossFadeTimer -= num;
			m_fromAnimTime += num;
			if (m_crossFadeTimer <= 0f)
			{
				m_crossFadeTimer = 0f;
				m_fromAnimName = null;
			}
		}
		if (m_currentTime >= m_animLength)
		{
			if (m_loop)
			{
				m_currentTime %= m_animLength;
			}
			else
			{
				m_currentTime = m_animLength;
				m_isPlaying = false;
			}
		}
		RefreshBonesInterpolated();
	}

	private void RefreshBonesInterpolated()
	{
		if (m_player != null && !string.IsNullOrEmpty(m_currentAnimName))
		{
			float num = m_currentTime * m_player.sampleRate;
			if (isCrossFading && !string.IsNullOrEmpty(m_fromAnimName))
			{
				float toWeight = 1f - m_crossFadeTimer / m_crossFadeDuration;
				float fromFrameTime = m_fromAnimTime * m_player.sampleRate;
				RefreshBonesCrossFade(m_fromAnimName, fromFrameTime, m_currentAnimName, num, toWeight);
			}
			else
			{
				m_player.RefreshAllBonesInterpolated(m_currentAnimName, num);
			}
		}
	}

	private void RefreshBonesCrossFade(string fromAnim, float fromFrameTime, string toAnim, float toFrameTime, float toWeight)
	{
		if (!m_player.isDeserialized)
		{
			return;
		}
		int animIndex = m_player.GetAnimIndex(fromAnim);
		int animIndex2 = m_player.GetAnimIndex(toAnim);
		if (animIndex < 0 || animIndex2 < 0)
		{
			return;
		}
		foreach (BoneAnimPlayer.BoneInfo boneInfo in m_player.GetBoneInfos())
		{
			BoneAnimPlayer.InterpolatedTransform interpolatedTransform = m_player.GetInterpolatedTransform(boneInfo.info.anims.get_Item(animIndex), fromFrameTime);
			BoneAnimPlayer.InterpolatedTransform interpolatedTransform2 = m_player.GetInterpolatedTransform(boneInfo.info.anims.get_Item(animIndex2), toFrameTime);
			Vector3 localPosition = Vector3.Lerp(interpolatedTransform.position, interpolatedTransform2.position, toWeight);
			Quaternion localRotation = Quaternion.Slerp(Quaternion.Euler(interpolatedTransform.rotation), Quaternion.Euler(interpolatedTransform2.rotation), toWeight);
			Vector3 localScale = Vector3.Lerp(interpolatedTransform.scale, interpolatedTransform2.scale, toWeight);
			boneInfo.trans.localPosition = localPosition;
			boneInfo.trans.localRotation = localRotation;
			boneInfo.trans.localScale = localScale;
		}
	}
}
