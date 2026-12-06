using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MultipleCamera;

public class CameraToRenderTexture : MonoBehaviour
{
	public bool useScreenSize = true;

	public int textureWidth;

	public int textureHeight;

	private RenderTexture ECFLLEGKDAC;

	private Camera IGDNDKGPKKB;

	public event Action IPJDJNNKNND;

	private void OnEnable()
	{
		MDIAOKNKLHN();
		HNHEJBIOLBE();
	}

	private void HNHEJBIOLBE()
	{
		if (IGDNDKGPKKB != null)
		{
			IGDNDKGPKKB.targetTexture = ECFLLEGKDAC;
			IPJDJNNKNND?.Invoke();
		}
	}

	private void OnDisable()
	{
		if (IGDNDKGPKKB != null)
		{
			IGDNDKGPKKB.targetTexture = null;
		}
		IPIDODFEBDD();
	}

	private void Awake()
	{
		IGDNDKGPKKB = GetComponent<Camera>();
	}

	private void IPIDODFEBDD()
	{
		if (ECFLLEGKDAC != null)
		{
			ECFLLEGKDAC.Release();
		}
	}

	private void MDIAOKNKLHN()
	{
		UniversalRenderPipelineAsset universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
		if (universalRenderPipelineAsset != null)
		{
			int num = (useScreenSize ? Screen.width : textureWidth);
			int num2 = (useScreenSize ? Screen.height : textureHeight);
			float num3 = Singleton<MBHDLHCPHHN>.Instance.COIDGLLAMHB();
			num = (int)((float)num * num3);
			num2 = (int)((float)num2 * num3);
			if (ECFLLEGKDAC == null || ECFLLEGKDAC.width != num || ECFLLEGKDAC.height != num2)
			{
				IPIDODFEBDD();
				ECFLLEGKDAC = new RenderTexture(num, num2, universalRenderPipelineAsset.depthBufferBits, RenderTextureFormat.RGB111110Float);
			}
		}
	}
}
