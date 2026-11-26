using System.Collections.Generic;
using UnityEngine;

namespace GPUSkinInstancing;

[ExecuteInEditMode]
[RequireComponent(typeof(GPUSkinInstancingMono))]
public class GPUSkinInstancingPreview : MonoBehaviour
{
	private const float kLodCullingPercent = 0.03f;

	[SerializeField]
	private List<MeshRenderer> m_MeshRenderers;

	[SerializeField]
	private List<AnimInfo> m_AnimInfoList;

	[SerializeField]
	private int m_TotalFrameCount;

	[SerializeField]
	private int m_AnimFrameRate;

	[SerializeField]
	private bool m_EnableAnimSmooth;

	[SerializeField]
	private bool m_PlayOnStart;

	private MaterialPropertyBlock m_PropertyBlock;

	private bool m_parametersDirty = true;

	[SerializeField]
	private int m_CurrentAnimIndex = -1;

	[SerializeField]
	[Range(-0.1f, 1f)]
	private float m_PreviewAnimTime;

	[SerializeField]
	[Range(0.1f, 10f)]
	private float m_PlaySpeed = 1f;

	private bool m_IsPause;

	private float m_PauseOffset;

	private float m_PlayStartTime;

	private int m_PreAnimIndex;

	private float m_PreAnimOffset;

	private float m_FadeTime;

	private bool m_IsValid;

	private bool m_PlayInvoked;

	public int CurrentAnimIndex => m_CurrentAnimIndex;

	public int AnimCount
	{
		get
		{
			if (m_AnimInfoList == null)
			{
				return -1;
			}
			return m_AnimInfoList.Count;
		}
	}

	public IReadOnlyList<AnimInfo> AnimInfos => m_AnimInfoList;

	public int FrameRate => m_AnimFrameRate;

	public int TotalFrameCount => m_TotalFrameCount;

	public IReadOnlyList<MeshRenderer> MeshRenderers => m_MeshRenderers;

	public bool PlayOnStart
	{
		get
		{
			return m_PlayOnStart;
		}
		set
		{
			m_PlayOnStart = value;
		}
	}

	private void OnEnable()
	{
		MarkAnimationInfoDirty();
	}

	private void Start()
	{
		if (m_PlayOnStart && !m_PlayInvoked)
		{
			Play();
		}
	}

	public void Play(float timeOffset = 0f)
	{
		if (CheckValid())
		{
			m_PlayInvoked = true;
			m_PreviewAnimTime = -0.1f;
			m_IsPause = false;
			m_PlayStartTime = Time.time;
			m_PauseOffset = timeOffset;
			MarkAnimationInfoDirty();
		}
	}

	public bool HasAnimation(string animName)
	{
		if (!CheckValid())
		{
			return false;
		}
		for (int i = 0; i < m_AnimInfoList.Count; i++)
		{
			if (m_AnimInfoList.get_Item(i).animName == animName)
			{
				return true;
			}
		}
		return false;
	}

	public bool PlayAnimation(string animName, float normalizeTime = 0f, float fadeTime = 0f)
	{
		if (!CheckValid())
		{
			return false;
		}
		int i;
		for (i = 0; i < m_AnimInfoList.Count && !(m_AnimInfoList.get_Item(i).animName == animName); i++)
		{
		}
		if (i == m_AnimInfoList.Count)
		{
			return false;
		}
		return PlayAnimationId(i, normalizeTime, fadeTime);
	}

	public bool PlayAnimationId(int animId, float normalizeTime = 0f, float fadeTime = 0f)
	{
		if (!CheckValid())
		{
			return false;
		}
		if (animId < 0 || animId >= m_AnimInfoList.Count)
		{
			return false;
		}
		m_FadeTime = fadeTime;
		m_PreAnimIndex = m_CurrentAnimIndex;
		m_PreAnimOffset = GetPlayTimeOffset();
		m_CurrentAnimIndex = animId;
		GetAnimInfo(m_CurrentAnimIndex, out var _, out var _, out var animTimeLength);
		float timeOffset = normalizeTime * animTimeLength;
		Play(timeOffset);
		return true;
	}

	public bool PlayAnimationFading(string currentAnim, float currentNormalizeTime, string nextAnim, float nextNormalizeTime, float fadeTime)
	{
		if (!CheckValid())
		{
			return false;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < m_AnimInfoList.Count; i++)
		{
			if (m_AnimInfoList.get_Item(i).animName == currentAnim)
			{
				num = i;
			}
			if (m_AnimInfoList.get_Item(i).animName == nextAnim)
			{
				num2 = i;
			}
		}
		if (num == -1 || num2 == -1)
		{
			return false;
		}
		return PlayAnimationIdFading(num, currentNormalizeTime, num2, nextNormalizeTime, fadeTime);
	}

	public bool PlayAnimationIdFading(int currentAnimId, float currentNormalizeTime, int nextAnimId, float nextNormalizeTime, float fadeTime)
	{
		if (!CheckValid())
		{
			return false;
		}
		if (currentAnimId < 0 || currentAnimId >= m_AnimInfoList.Count || nextAnimId < 0 || nextAnimId >= m_AnimInfoList.Count)
		{
			return false;
		}
		m_FadeTime = fadeTime;
		m_PreAnimIndex = currentAnimId;
		GetAnimInfo(m_PreAnimIndex, out var animName, out var isLoop, out var animTimeLength);
		m_PreAnimOffset = animTimeLength * currentNormalizeTime;
		m_CurrentAnimIndex = nextAnimId;
		GetAnimInfo(m_CurrentAnimIndex, out animName, out isLoop, out var animTimeLength2);
		float timeOffset = nextNormalizeTime * animTimeLength2;
		Play(timeOffset);
		return true;
	}

	public string GetCurrentAnimName()
	{
		if (m_CurrentAnimIndex >= 0 && m_CurrentAnimIndex < m_AnimInfoList.Count)
		{
			return m_AnimInfoList.get_Item(m_CurrentAnimIndex).animName;
		}
		return string.Empty;
	}

	public void SetPlaySpeed(float playSpeed)
	{
		if (CheckValid() && !m_PlaySpeed.Equals(playSpeed))
		{
			m_PauseOffset = GetPlayTimeOffset();
			m_PlayStartTime = Time.time;
			m_PlaySpeed = playSpeed;
			MarkAnimationInfoDirty();
		}
	}

	public void Pause(bool isPause)
	{
		if (CheckValid() && m_IsPause != isPause)
		{
			m_PreviewAnimTime = -0.1f;
			if (isPause)
			{
				m_PauseOffset = GetPlayTimeOffset();
			}
			m_IsPause = isPause;
			m_PlayStartTime = Time.time;
			MarkAnimationInfoDirty();
		}
	}

	public void ManualUpdate(float dt)
	{
		if (CheckValid())
		{
			if (!m_IsPause)
			{
				Pause(isPause: true);
			}
			if (dt != 0f)
			{
				m_PlayStartTime = Time.time;
				m_PauseOffset += dt;
				MarkAnimationInfoDirty();
			}
		}
	}

	public void LateUpdate()
	{
		if (m_parametersDirty && CheckValid())
		{
			UpdateAnimationInfo();
			m_parametersDirty = false;
		}
	}

	public void GetAnimationProcess(out string animName, out float normalizeProcess)
	{
		GetAnimInfo(m_CurrentAnimIndex, out animName, out var isLoop, out var animTimeLength);
		normalizeProcess = GetPlayTimeOffset();
		normalizeProcess /= animTimeLength;
		if (isLoop)
		{
			normalizeProcess -= Mathf.Floor(normalizeProcess);
		}
		else
		{
			normalizeProcess = Mathf.Clamp01(normalizeProcess);
		}
	}

	public void GetAnimInfo(int animIndex, out string animName, out bool isLoop, out float animTimeLength)
	{
		float num = 1f / (float)m_AnimFrameRate;
		if (animIndex >= 0 && animIndex < m_AnimInfoList.Count)
		{
			AnimInfo animInfo = m_AnimInfoList.get_Item(animIndex);
			animName = animInfo.animName;
			isLoop = animInfo.isLoop;
			animTimeLength = (float)(animInfo.frameRange.y - animInfo.frameRange.x + 1) * num;
		}
		else
		{
			animName = null;
			isLoop = true;
			animTimeLength = (float)m_TotalFrameCount * num;
		}
	}

	public float GetPlayTimeOffset()
	{
		if (m_IsPause)
		{
			return m_PauseOffset;
		}
		return (Time.time - m_PlayStartTime) * m_PlaySpeed + m_PauseOffset;
	}

	public float GetCurrentFrameTime()
	{
		int currentAnimIndex = m_CurrentAnimIndex;
		if (currentAnimIndex >= 0 && currentAnimIndex < m_AnimInfoList.Count)
		{
			AnimInfo animInfo = m_AnimInfoList.get_Item(currentAnimIndex);
			int num = animInfo.frameRange.y - animInfo.frameRange.x + 1;
			float num2 = GetPlayTimeOffset() * (float)m_AnimFrameRate;
			if (num2 >= (float)num)
			{
				num2 %= (float)num;
			}
			return num2;
		}
		return 0f;
	}

	private void UpdateAnimationInfo()
	{
		if (!CheckValid())
		{
			return;
		}
		if (m_PropertyBlock == null)
		{
			m_PropertyBlock = new MaterialPropertyBlock();
		}
		Vector4 value = new Vector4(0f, m_TotalFrameCount - 1, m_PauseOffset, 1f);
		if (m_CurrentAnimIndex >= 0 && m_CurrentAnimIndex < m_AnimInfoList.Count)
		{
			AnimInfo animInfo = m_AnimInfoList.get_Item(m_CurrentAnimIndex);
			value = new Vector4(animInfo.frameRange.x, animInfo.frameRange.y, m_PauseOffset, animInfo.isLoop ? 1 : 0);
		}
		float w = (value.y - value.x) * m_PreviewAnimTime;
		Vector4 value2 = new Vector4(m_PlayStartTime, m_AnimFrameRate, m_IsPause ? 0f : m_PlaySpeed, w);
		Vector4 value3 = new Vector4(0f, m_TotalFrameCount - 1, m_PreAnimOffset, 1f);
		if (m_EnableAnimSmooth)
		{
			if (m_PreAnimIndex == m_CurrentAnimIndex)
			{
				m_FadeTime = 0f;
			}
			if (m_PreAnimIndex >= 0 && m_PreAnimIndex < m_AnimInfoList.Count)
			{
				AnimInfo animInfo2 = m_AnimInfoList.get_Item(m_PreAnimIndex);
				value3 = new Vector4(animInfo2.frameRange.x, animInfo2.frameRange.y, m_PreAnimOffset, animInfo2.isLoop ? 1 : 0);
			}
			value3.w += m_FadeTime;
		}
		for (int i = 0; i < m_MeshRenderers.Count; i++)
		{
			MeshRenderer meshRenderer = m_MeshRenderers.get_Item(i);
			if (!(null == meshRenderer))
			{
				meshRenderer.GetPropertyBlock(m_PropertyBlock);
				m_PropertyBlock.SetVector(ShaderConstants._GPUSkinAnimClipParams, value);
				m_PropertyBlock.SetVector(ShaderConstants._GPUSkinAnimPlayInfo, value2);
				if (m_EnableAnimSmooth)
				{
					m_PropertyBlock.SetVector(ShaderConstants._GPUSkinAnimTransition, value3);
				}
				meshRenderer.SetPropertyBlock(m_PropertyBlock);
			}
		}
	}

	private void OnDestroy()
	{
		m_PropertyBlock?.Clear();
		m_PropertyBlock = null;
	}

	public void MarkAnimationInfoDirty()
	{
		m_parametersDirty = true;
	}

	private void OnValidate()
	{
		MarkAnimationInfoDirty();
	}

	private void OnDidApplyAnimationProperties()
	{
		MarkAnimationInfoDirty();
	}

	private bool CheckSerializeDataValid()
	{
		m_IsValid = false;
		if (m_AnimInfoList == null || m_AnimInfoList.Count == 0)
		{
			return false;
		}
		if (m_MeshRenderers == null || m_MeshRenderers.Count == 0)
		{
			return false;
		}
		m_IsValid = true;
		return true;
	}

	private bool CheckValid()
	{
		if (m_IsValid)
		{
			return true;
		}
		if (!CheckSerializeDataValid())
		{
			return false;
		}
		return m_IsValid;
	}
}
