using System;
using Azur.Gameplay.Core.Extension;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.RotatePlate;

[Serializable]
public class RotatePlateFlowPerformControl : MonoBehaviour
{
	private static readonly int UVFlowValue = Shader.PropertyToID("_UVFlowValue");

	private static readonly int UVReverse = Shader.PropertyToID("_UVReverse");

	public float flowDuration;

	public bool isCenter;

	public bool defaultFlipFlow;

	public Action onFlowFinish;

	private bool m_IsFlowing;

	private float m_FlowTimer;

	private bool m_IsReverse;

	private MaterialPropertyBlock m_Mpb;

	private MeshRenderer[] m_MeshRenderers;

	private Transform m_VfxTransform;

	private float m_IsReverseFloat
	{
		get
		{
			if (!m_IsReverse)
			{
				return 0f;
			}
			return 1f;
		}
	}

	private void Start()
	{
		CollectRenderersAndEffect();
	}

	public void StartFlow(bool isReverse, bool restart = false)
	{
		if (!m_IsFlowing || restart)
		{
			m_IsFlowing = true;
			m_FlowTimer = flowDuration;
			m_IsReverse = isReverse ^ defaultFlipFlow;
		}
	}

	public void SetFlowPerformShow(bool isShow)
	{
		RefreshFlowPerform(isShow ? 1f : 0f);
		ResetFlowData();
	}

	public void UpdateFlow(float deltaTime)
	{
		if (m_IsFlowing)
		{
			float progress = 1f;
			if (flowDuration > 0f)
			{
				progress = (flowDuration - m_FlowTimer) / flowDuration;
			}
			RefreshFlowPerform(progress);
			m_FlowTimer -= deltaTime;
			if (m_FlowTimer <= 0f)
			{
				onFlowFinish?.Invoke();
				RefreshFlowPerform(1f);
				ResetFlowData();
			}
		}
	}

	private void RefreshFlowPerform(float progress)
	{
		if (isCenter)
		{
			if ((bool)m_VfxTransform)
			{
				if (progress <= 0f && m_VfxTransform.gameObject.activeSelf)
				{
					m_VfxTransform.gameObject.SetActive(value: false);
				}
				if (progress > 0f && !m_VfxTransform.gameObject.activeSelf)
				{
					m_VfxTransform.gameObject.SetActive(value: true);
				}
			}
			return;
		}
		MeshRenderer[] meshRenderers = m_MeshRenderers;
		if (meshRenderers != null && meshRenderers.Length > 0)
		{
			if (m_Mpb == null)
			{
				m_Mpb = new MaterialPropertyBlock();
			}
			m_Mpb.SetFloat(UVReverse, m_IsReverseFloat);
			m_Mpb.SetFloat(UVFlowValue, progress);
			meshRenderers = m_MeshRenderers;
			for (int i = 0; i < meshRenderers.Length; i++)
			{
				meshRenderers[i].AZSetPropertyBlock("PlayableRotatePlateEffect", m_Mpb);
			}
		}
		if (progress > 0.45f && (bool)m_VfxTransform && !m_VfxTransform.gameObject.activeInHierarchy)
		{
			m_VfxTransform.gameObject.SetActive(value: true);
		}
		if (progress < 0.1f && (bool)m_VfxTransform && m_VfxTransform.gameObject.activeSelf)
		{
			m_VfxTransform.gameObject.SetActive(value: false);
		}
	}

	private void ResetFlowData()
	{
		m_IsFlowing = false;
		m_FlowTimer = 0f;
		m_IsReverse = false;
		onFlowFinish = null;
	}

	public void CollectRenderersAndEffect()
	{
		if (!m_VfxTransform)
		{
			m_VfxTransform = transform.FindChildRecursive("VFX");
		}
		if (!isCenter && (m_MeshRenderers == null || m_MeshRenderers.Length == 0))
		{
			m_MeshRenderers = GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		}
	}
}
