using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class NEHGHDKGBHM : ScriptableRenderPass
{
	private float CFFHLJJNCAM;

	private string NPKCJGLOBCL;

	private Vector4[] JEHPLEMMIKJ = new Vector4[4];

	private Vector4[] KNOKEBKJBNO = new Vector4[4];

	public FBLGOECNBDG.AJCBCAJMDHC NALCMKCFLKB;

	public FBLGOECNBDG.AJCBCAJMDHC KOBONANKGPD;

	private Material LJPOFIHFDFK;

	private EKDILKKOIAF GDKOPBHFLGP = new EKDILKKOIAF();

	private const string JKLCJNMFIIP = "Assets/ShaderLab/GF2URP/WaterSystem/URP/KW_WaterVolumetricLighting_URP.shader";

	private int HHJKAHMLHAM = Shader.PropertyToID("KW_VolumetricLight");

	private Vector4 BELEGCJHJNO(float BMHEKDFOLFG)
	{
		return new Vector4(1f - BMHEKDFOLFG * BMHEKDFOLFG, 1f + BMHEKDFOLFG * BMHEKDFOLFG, 2f * BMHEKDFOLFG, 1f / (4f * (float)Math.PI));
	}

	public void EKAFLOPAEEJ()
	{
		WaterSystem waterSystem = LGAKJCFHAAN.DBDKDPLJKEF();
		CFFHLJJNCAM = waterSystem.VolumetricLightResolutionScale;
		if (LJPOFIHFDFK == null)
		{
			LJPOFIHFDFK = FBLGOECNBDG.GKGLLNJPEDM("Assets/ShaderLab/GF2URP/WaterSystem/URP/KW_WaterVolumetricLighting_URP.shader");
		}
		if (!waterSystem.waterSharedMaterials.Contains(LJPOFIHFDFK))
		{
			waterSystem.waterSharedMaterials.Add(LJPOFIHFDFK);
		}
	}

	public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
	{
		WaterSystem waterSystem = LGAKJCFHAAN.DBDKDPLJKEF();
		CommandBuffer commandBuffer = CommandBufferPool.Get(NPKCJGLOBCL);
		commandBuffer.Clear();
		HAEMLILFFLE(waterSystem, GJCEDKMLBNI.cameraData.camera, NALCMKCFLKB.PIJAIFNMPPK.width, NALCMKCFLKB.PIJAIFNMPPK.height, GJCEDKMLBNI.lightData.additionalLightsCount);
		ConfigureTarget(NALCMKCFLKB.MNNBGKPBAKA);
		commandBuffer.Blit(null, NALCMKCFLKB.MNNBGKPBAKA, LJPOFIHFDFK);
		if (GDKOPBHFLGP == null)
		{
			GDKOPBHFLGP = new EKDILKKOIAF();
		}
		GDKOPBHFLGP.FPMFNIFLCJH(waterSystem.VolumetricLightBlurRadius, NALCMKCFLKB, KOBONANKGPD, commandBuffer);
		commandBuffer.SetGlobalTexture(HHJKAHMLHAM, KOBONANKGPD.MNNBGKPBAKA);
		LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}

	private void HAEMLILFFLE(WaterSystem DEKKIBKMMJJ, Camera FIDKFDAAMKD, int FGCMPAFPBJP, int KLCPEBDGJAM, int POJDCFMIDGJ)
	{
		Vector4 value = BELEGCJHJNO(0.05f);
		float b = Mathf.Max(0.3f, DEKKIBKMMJJ.Transparent * 3f);
		b = Mathf.Min(40f, b);
		float value2 = Mathf.Clamp01(Mathf.Exp(-1f * (DEKKIBKMMJJ.transform.position.y - FIDKFDAAMKD.transform.position.y) / DEKKIBKMMJJ.Transparent));
		LJPOFIHFDFK.SetFloat("KW_lightsCount", POJDCFMIDGJ);
		LJPOFIHFDFK.SetVector("KW_LightAnisotropy", value);
		LJPOFIHFDFK.SetFloat("KW_VolumeDepthFade", value2);
		LJPOFIHFDFK.SetFloat("KW_VolumeLightMaxDistance", b);
		LJPOFIHFDFK.SetFloat("KW_RayMarchSteps", DEKKIBKMMJJ.VolumetricLightIteration);
		LJPOFIHFDFK.SetVector("KW_DitherSceenScale", new Vector2(FGCMPAFPBJP, KLCPEBDGJAM));
		LJPOFIHFDFK.BDOENEBHOOK("KW_POINT_SHADOWS_SUPPORTED", DFFCCHNFBJK());
		JEHPLEMMIKJ[0] = FIDKFDAAMKD.ViewportToWorldPoint(new Vector3(0f, 0f, FIDKFDAAMKD.farClipPlane));
		JEHPLEMMIKJ[1] = FIDKFDAAMKD.ViewportToWorldPoint(new Vector3(1f, 0f, FIDKFDAAMKD.farClipPlane));
		JEHPLEMMIKJ[2] = FIDKFDAAMKD.ViewportToWorldPoint(new Vector3(0f, 1f, FIDKFDAAMKD.farClipPlane));
		JEHPLEMMIKJ[3] = FIDKFDAAMKD.ViewportToWorldPoint(new Vector3(1f, 1f, FIDKFDAAMKD.farClipPlane));
		LJPOFIHFDFK.SetVectorArray("KW_Frustum", JEHPLEMMIKJ);
		KNOKEBKJBNO[0] = FIDKFDAAMKD.ViewportToWorldPoint(new Vector3(0f, 0f, FIDKFDAAMKD.nearClipPlane));
		KNOKEBKJBNO[1] = FIDKFDAAMKD.ViewportToWorldPoint(new Vector3(1f, 0f, FIDKFDAAMKD.nearClipPlane));
		KNOKEBKJBNO[2] = FIDKFDAAMKD.ViewportToWorldPoint(new Vector3(0f, 1f, FIDKFDAAMKD.nearClipPlane));
		KNOKEBKJBNO[3] = FIDKFDAAMKD.ViewportToWorldPoint(new Vector3(1f, 1f, FIDKFDAAMKD.nearClipPlane));
		LJPOFIHFDFK.SetVectorArray("KW_UV_World", KNOKEBKJBNO);
	}

	public NEHGHDKGBHM(string NPKCJGLOBCL, RenderPassEvent MGLCICBAKGH)
	{
		this.NPKCJGLOBCL = NPKCJGLOBCL;
		renderPassEvent = MGLCICBAKGH;
	}

	public void GCOIBHGFMOC()
	{
		if (GDKOPBHFLGP != null)
		{
			GDKOPBHFLGP.GCOIBHGFMOC();
		}
		FBLGOECNBDG.NCEJJOPECAA(LJPOFIHFDFK);
	}

	private bool DFFCCHNFBJK()
	{
		if (Application.unityVersion.Contains("2020.3"))
		{
			return false;
		}
		return true;
	}

	public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
	{
		FJIJPJEHALB.ReleaseTemporaryRT(NALCMKCFLKB.IHCHOJFOAAJ);
		FJIJPJEHALB.ReleaseTemporaryRT(KOBONANKGPD.IHCHOJFOAAJ);
	}

	public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
	{
		int fGCMPAFPBJP = (int)((float)DMJNMCJOIGK.width * CFFHLJJNCAM);
		int kLCPEBDGJAM = (int)((float)DMJNMCJOIGK.height * CFFHLJJNCAM);
		NALCMKCFLKB = new FBLGOECNBDG.AJCBCAJMDHC(FJIJPJEHALB, "KW_VolumetricLightingRenderPass._volumeLightRT", fGCMPAFPBJP, kLCPEBDGJAM, 0, RenderTextureFormat.ARGBHalf);
		KOBONANKGPD = new FBLGOECNBDG.AJCBCAJMDHC(FJIJPJEHALB, "KW_VolumetricLightingRenderPass._volumeLightRT_blured", fGCMPAFPBJP, kLCPEBDGJAM, 0, RenderTextureFormat.ARGBHalf);
	}
}
