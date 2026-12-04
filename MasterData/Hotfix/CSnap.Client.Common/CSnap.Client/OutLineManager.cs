#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.Universal.Internal;
using UnityEngine.Rendering.Universal.Internal.XRay;

namespace CSnap.Client;

public class OutLineManager : MonoSingleton<OutLineManager>
{
	public OutLineConfig OutLineConfig;

	private bool m_EnemyXRayDebug;

	private Dictionary<EOutlineState, EX_XRayBlockRenderPass> m_ActiveXRayBlockPass;

	private Dictionary<EOutlineState, EX_XRayOutLineRenderPass> m_ActiveXRayOutlinePass;

	private EX_XRayBlit m_Blit;

	private bool m_UseOutLine;

	private bool m_HasInitConfig;

	public bool EnemyXRayDebug
	{
		get
		{
			return m_EnemyXRayDebug;
		}
		set
		{
			m_EnemyXRayDebug = value;
			Log.Publish($"Switch EnemyXRayDebug = {m_EnemyXRayDebug}");
		}
	}

	protected override void Init()
	{
		if (m_HasInitConfig)
		{
			return;
		}
		OutLineConfig = AssetFacade4Battle.LoadAsset<OutLineConfig>("OutLineConfig");
		if (OutLineConfig == null)
		{
			m_HasInitConfig = true;
			return;
		}
		m_UseOutLine = EX_Utils.IsPC() && OutLineConfig.EnableOutLine;
		if (m_UseOutLine)
		{
			RenderPipelineManager.beginCameraRendering += EnqueueXRayOutline;
			m_ActiveXRayOutlinePass = new Dictionary<EOutlineState, EX_XRayOutLineRenderPass>();
		}
		else
		{
			RenderPipelineManager.beginCameraRendering += EnqueueXRayBlock;
			m_ActiveXRayBlockPass = new Dictionary<EOutlineState, EX_XRayBlockRenderPass>();
		}
		m_HasInitConfig = true;
	}

	public void RegisterOutLine(EOutlineState state)
	{
		if (state == EOutlineState.Disable)
		{
			return;
		}
		Init();
		if (OutLineConfig == null)
		{
			return;
		}
		if (m_UseOutLine)
		{
			if (!m_ActiveXRayOutlinePass.ContainsKey(state) && state != EOutlineState.Disable)
			{
				EX_XRayOutLineRenderPass eX_XRayOutLineRenderPass = new EX_XRayOutLineRenderPass();
				switch (state)
				{
				case EOutlineState.Friend:
					eX_XRayOutLineRenderPass.SetUp(OutLineConfig.FriendOutLineColor, OutLineConfig.FriendOutLineMask, (uint)(1 << (int)state));
					break;
				case EOutlineState.KillerRemind:
					eX_XRayOutLineRenderPass.SetUp(OutLineConfig.DetectedEnemyOutLineColor, OutLineConfig.DetectedEnemyOutLineMask, (uint)(1 << (int)state));
					break;
				case EOutlineState.PayloadCar:
					eX_XRayOutLineRenderPass.SetUp(OutLineConfig.PayloadCarOutLineColor, OutLineConfig.PayloadCarOutLineMask, (uint)(1 << (int)state));
					break;
				}
				m_ActiveXRayOutlinePass.Add(state, eX_XRayOutLineRenderPass);
			}
		}
		else if (!m_ActiveXRayBlockPass.ContainsKey(state) && state != EOutlineState.Disable)
		{
			EX_XRayBlockRenderPass eX_XRayBlockRenderPass = new EX_XRayBlockRenderPass();
			switch (state)
			{
			case EOutlineState.Friend:
				eX_XRayBlockRenderPass.SetUp(OutLineConfig.FriendOutLineColor, OutLineConfig.FriendOutLineMask, (uint)(1 << (int)state));
				break;
			case EOutlineState.KillerRemind:
				eX_XRayBlockRenderPass.SetUp(OutLineConfig.DetectedEnemyOutLineColor, OutLineConfig.DetectedEnemyOutLineMask, (uint)(1 << (int)state));
				break;
			case EOutlineState.PayloadCar:
				eX_XRayBlockRenderPass.SetUp(OutLineConfig.PayloadCarOutLineColor, OutLineConfig.PayloadCarOutLineMask, (uint)(1 << (int)state));
				break;
			}
			m_ActiveXRayBlockPass.Add(state, eX_XRayBlockRenderPass);
		}
	}

	private void EnqueueXRayOutline(ScriptableRenderContext context, Camera camera)
	{
		if (m_ActiveXRayOutlinePass.Count == 0)
		{
			return;
		}
		if (m_Blit == null)
		{
			m_Blit = new EX_XRayBlit();
		}
		if (camera.cameraType != CameraType.SceneView && camera.cameraType != CameraType.Game)
		{
			return;
		}
		if (!camera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
		{
			component = camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
		}
		if (component.ex_RenderType != EX_CameraRenderType.Scene)
		{
			return;
		}
		ScriptableRenderer scriptableRenderer = component.scriptableRenderer;
		foreach (KeyValuePair<EOutlineState, EX_XRayOutLineRenderPass> item in m_ActiveXRayOutlinePass)
		{
			scriptableRenderer.EnqueuePass(item.Value);
			scriptableRenderer.EnqueuePass(m_Blit);
		}
	}

	private void EnqueueXRayBlock(ScriptableRenderContext context, Camera camera)
	{
		if (m_ActiveXRayBlockPass.Count == 0 || (camera.cameraType != CameraType.SceneView && camera.cameraType != CameraType.Game))
		{
			return;
		}
		if (!camera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
		{
			component = camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
		}
		if (component.ex_RenderType != EX_CameraRenderType.Scene)
		{
			return;
		}
		ScriptableRenderer scriptableRenderer = component.scriptableRenderer;
		foreach (KeyValuePair<EOutlineState, EX_XRayBlockRenderPass> item in m_ActiveXRayBlockPass)
		{
			scriptableRenderer.EnqueuePass(item.Value);
		}
	}

	public void ShutDown()
	{
		Dispose();
	}

	protected override void Dispose()
	{
		OutLineConfig = null;
		m_HasInitConfig = false;
		if (m_UseOutLine)
		{
			RenderPipelineManager.beginCameraRendering -= EnqueueXRayOutline;
			m_ActiveXRayOutlinePass?.Clear();
		}
		else
		{
			RenderPipelineManager.beginCameraRendering -= EnqueueXRayBlock;
			m_ActiveXRayBlockPass?.Clear();
		}
	}
}
