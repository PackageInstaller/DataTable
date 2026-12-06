using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PlayerCharacterShadowFeature : ScriptableRendererFeature
{
	[Serializable]
	public class Settings
	{
		public bool enable = true;

		public RenderPassEvent passEvent = RenderPassEvent.BeforeRenderingShadows;

		public int defaultResolution = 512;

		public int depthBufferBits = 16;

		public FilterMode filterMode = FilterMode.Bilinear;

		public bool logMissingController;
	}

	private sealed class FEGIHLACDIL : ScriptableRenderPass
	{
		private const string APKOIGNLOCN = "ShadowCaster";

		private static readonly int CKFPEAPOLGH = Shader.PropertyToID("_GF_PlayerShadowDepth");

		private static readonly int FDDNLICPFKP = Shader.PropertyToID("_GF_PlayerShadowWorldToShadow");

		private static readonly int EPFFIMCJPDB = Shader.PropertyToID("_GF_PlayerShadowParams");

		private static readonly int PNNBHHJDBOM = Shader.PropertyToID("_GF_PlayerShadowParams2");

		private static readonly int JMHPPFLDMHN = Shader.PropertyToID("_GF_PlayerShadowTexelSize");

		private static readonly int NDOCMPGPMMN = Shader.PropertyToID("_GF_PlayerShadowCenterWS");

		private static readonly int DLMFHLEABFP = Shader.PropertyToID("_GF_PlayerShadowFadeParams");

		private static readonly int AGELGMDABFJ = Shader.PropertyToID("_GF_PlayerShadowLightDirWS");

		private static readonly int FBKIEGEBFDM = Shader.PropertyToID("_GF_PlayerShadowSoftParams");

		private static readonly int OJENHDLJLGM = Shader.PropertyToID("_GF_PlayerShadowSoftParams2");

		private static readonly int CLDCIANGPCE = Shader.PropertyToID("_GF_PlayerShadowContactWS");

		private static readonly int OLFOMNECOEC = Shader.PropertyToID("_GF_PlayerShadowCastDirWS");

		private static readonly int GBOPJJELHNK = Shader.PropertyToID("_GF_PlayerShadowEnabled");

		private static readonly int JEAGGKAIADN = Shader.PropertyToID("_LightDirection");

		private static readonly int MCOCHHAHGDC = Shader.PropertyToID("_ShadowBias");

		private RenderTargetHandle ABFHMDOINJL;

		private Settings BCMOPKBMPMH;

		private bool PDHHDFJGGDN;

		private int KJOBMLENIIL;

		private static Vector3 MFCHAMBBPKH(Vector3 OEKBDIEELED, Quaternion LLKOLAIIBDB, float NDPHJMJJDFA, int OLPFNENJJLB)
		{
			float num = NDPHJMJJDFA / (float)Mathf.Max(1, OLPFNENJJLB);
			Vector3 vector = LLKOLAIIBDB * Vector3.right;
			Vector3 vector2 = LLKOLAIIBDB * Vector3.up;
			float num2 = Vector3.Dot(OEKBDIEELED, vector);
			float num3 = Vector3.Dot(OEKBDIEELED, vector2);
			float num4 = Mathf.Round(num2 / num) * num;
			float num5 = Mathf.Round(num3 / num) * num;
			return OEKBDIEELED + vector * (num4 - num2) + vector2 * (num5 - num3);
		}

		private static Matrix4x4 LBGEGBKJMMJ(Matrix4x4 MPKPBCHKGBA, Matrix4x4 CPKMFAHJPCG)
		{
			if (SystemInfo.usesReversedZBuffer)
			{
				MPKPBCHKGBA.m20 = 0f - MPKPBCHKGBA.m20;
				MPKPBCHKGBA.m21 = 0f - MPKPBCHKGBA.m21;
				MPKPBCHKGBA.m22 = 0f - MPKPBCHKGBA.m22;
				MPKPBCHKGBA.m23 = 0f - MPKPBCHKGBA.m23;
			}
			Matrix4x4 matrix4x = MPKPBCHKGBA * CPKMFAHJPCG;
			Matrix4x4 identity = Matrix4x4.identity;
			identity.m00 = 0.5f;
			identity.m11 = 0.5f;
			identity.m22 = 0.5f;
			identity.m03 = 0.5f;
			identity.m13 = 0.5f;
			identity.m23 = 0.5f;
			return identity * matrix4x;
		}

		private static Quaternion EMAIODAHJFA(Vector3 KJHBGFCCFCE)
		{
			if (KJHBGFCCFCE.sqrMagnitude < 0.0001f)
			{
				KJHBGFCCFCE = Vector3.down;
			}
			Vector3 upwards = ((Mathf.Abs(Vector3.Dot(KJHBGFCCFCE.normalized, Vector3.up)) > 0.95f) ? Vector3.forward : Vector3.up);
			return Quaternion.LookRotation(KJHBGFCCFCE.normalized, upwards);
		}

		public override void Configure(CommandBuffer FJIJPJEHALB, RenderTextureDescriptor DMJNMCJOIGK)
		{
			KFKHCPIIIEG();
			PDHHDFJGGDN = false;
			PlayerCharacterShadowController playerCharacterShadowController = PlayerCharacterShadowController.CLMHKIKNFKA;
			if (MDJHNFDFDJD(playerCharacterShadowController))
			{
				KJOBMLENIIL = playerCharacterShadowController.BEHJOOJPIML((BCMOPKBMPMH != null) ? BCMOPKBMPMH.defaultResolution : 512);
				RenderTextureDescriptor desc = new RenderTextureDescriptor(KJOBMLENIIL, KJOBMLENIIL, RenderTextureFormat.Shadowmap, Mathf.Max(16, (BCMOPKBMPMH != null) ? BCMOPKBMPMH.depthBufferBits : 16));
				desc.msaaSamples = 1;
				desc.bindMS = false;
				desc.useMipMap = false;
				desc.autoGenerateMips = false;
				desc.sRGB = false;
				FJIJPJEHALB.GetTemporaryRT(ABFHMDOINJL.id, desc, (BCMOPKBMPMH == null) ? FilterMode.Bilinear : BCMOPKBMPMH.filterMode);
				ConfigureTarget(ABFHMDOINJL.Identifier());
				ConfigureClear(ClearFlag.Depth, Color.clear);
				PDHHDFJGGDN = true;
			}
		}

		private static void LCMBAPMKNNO(CommandBuffer FJIJPJEHALB)
		{
			PJOGGEJNJEP.EDFMDLNEBIJ();
			FJIJPJEHALB.SetGlobalFloat(GBOPJJELHNK, 0f);
			FJIJPJEHALB.SetGlobalVector(EPFFIMCJPDB, Vector4.zero);
			FJIJPJEHALB.SetGlobalVector(FBKIEGEBFDM, Vector4.zero);
			FJIJPJEHALB.SetGlobalVector(OJENHDLJLGM, Vector4.zero);
			FJIJPJEHALB.SetGlobalVector(CLDCIANGPCE, Vector4.zero);
			FJIJPJEHALB.SetGlobalVector(OLFOMNECOEC, Vector4.zero);
			FJIJPJEHALB.SetGlobalVector(PJOGGEJNJEP.NDJFAIHNGOH, new Vector4(0f, 1f, 0f, 0f));
		}

		private void GGOIBKEHPOL(CommandBuffer FJIJPJEHALB, PlayerCharacterShadowController OINGEAGOEFI, Matrix4x4 DEMKBMBBCAC, Bounds MINHAFJMILO, Vector3 BPEEOHDBHCJ, Vector3 DBMADDMEECD)
		{
			float num = ((KJOBMLENIIL > 0) ? (1f / (float)KJOBMLENIIL) : 1f);
			float num2 = Mathf.Max(0f, OINGEAGOEFI.fadeStartDistance);
			float num3 = Mathf.Max(num2 + 0.001f, OINGEAGOEFI.fadeEndDistance);
			float num4 = Mathf.Max(0.001f, OINGEAGOEFI.softnessDistance);
			float w = 1f / num4;
			float num5 = Mathf.Max(0f, OINGEAGOEFI.contactPcfRadius);
			float y = Mathf.Max(num5, OINGEAGOEFI.farPcfRadius);
			float y2 = ((OINGEAGOEFI.pcfMode >= OCCKHJKOBMP.Poisson8) ? 1f : 0f);
			Vector3 debugSoftShadowContactWS = OINGEAGOEFI.BBJBBNCIICK(MINHAFJMILO);
			Vector3 debugSoftShadowCastDirWS = OINGEAGOEFI.KPDJFEKFEII(DBMADDMEECD);
			float z = ((debugSoftShadowCastDirWS.sqrMagnitude > 0.0001f) ? 1f : 0f);
			OINGEAGOEFI.debugSoftShadowContactWS = debugSoftShadowContactWS;
			OINGEAGOEFI.debugSoftShadowCastDirWS = debugSoftShadowCastDirWS;
			OINGEAGOEFI.debugSoftShadowParams = new Vector4(num5, y, num4, 0f);
			FJIJPJEHALB.SetGlobalFloat(GBOPJJELHNK, 1f);
			FJIJPJEHALB.SetGlobalTexture(CKFPEAPOLGH, ABFHMDOINJL.Identifier());
			FJIJPJEHALB.SetGlobalMatrix(FDDNLICPFKP, DEMKBMBBCAC);
			FJIJPJEHALB.SetGlobalVector(EPFFIMCJPDB, new Vector4(1f, (float)OINGEAGOEFI.pcfMode, OINGEAGOEFI.CLBJHLMKCFK, Mathf.Max(0f, OINGEAGOEFI.depthBias)));
			FJIJPJEHALB.SetGlobalVector(PNNBHHJDBOM, new Vector4(Mathf.Max(0f, OINGEAGOEFI.normalBias), Mathf.Max(0f, OINGEAGOEFI.pcfRadius), (float)OINGEAGOEFI.projectionMode, Mathf.Max(0f, OINGEAGOEFI.maxShadowDistance)));
			FJIJPJEHALB.SetGlobalVector(FBKIEGEBFDM, new Vector4(num5, y, 0f, w));
			FJIJPJEHALB.SetGlobalVector(OJENHDLJLGM, new Vector4(0f, y2, z, (float)OINGEAGOEFI.poissonRotationMode));
			FJIJPJEHALB.SetGlobalVector(CLDCIANGPCE, new Vector4(debugSoftShadowContactWS.x, debugSoftShadowContactWS.y, debugSoftShadowContactWS.z, 0f));
			FJIJPJEHALB.SetGlobalVector(OLFOMNECOEC, new Vector4(debugSoftShadowCastDirWS.x, debugSoftShadowCastDirWS.y, debugSoftShadowCastDirWS.z, 0f));
			FJIJPJEHALB.SetGlobalVector(JMHPPFLDMHN, new Vector4(num, num, KJOBMLENIIL, KJOBMLENIIL));
			FJIJPJEHALB.SetGlobalVector(NDOCMPGPMMN, new Vector4(BPEEOHDBHCJ.x, BPEEOHDBHCJ.y, BPEEOHDBHCJ.z, 0f));
			FJIJPJEHALB.SetGlobalVector(DLMFHLEABFP, new Vector4(num2, num3, 1f / (num3 - num2), 0f));
			FJIJPJEHALB.SetGlobalVector(AGELGMDABFJ, new Vector4(DBMADDMEECD.x, DBMADDMEECD.y, DBMADDMEECD.z, 0f));
			FJIJPJEHALB.SetGlobalVector(PJOGGEJNJEP.NDJFAIHNGOH, new Vector4(Mathf.Clamp01(OINGEAGOEFI.AAOKNCBCKDF), 1f - OINGEAGOEFI.LGLPKNNEANO, 0f, 0f));
		}

		public void NKNEIOMHCII(Settings JLGHAFBMMJN)
		{
			BCMOPKBMPMH = JLGHAFBMMJN;
		}

		private void LCBELFIKCKK(CommandBuffer FJIJPJEHALB, PlayerCharacterShadowController OINGEAGOEFI)
		{
			IReadOnlyList<Renderer> readOnlyList = OINGEAGOEFI.KOGDDPLFAPL;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				Renderer renderer = readOnlyList.get_Item(i);
				if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy)
				{
					continue;
				}
				Material[] sharedMaterials = renderer.sharedMaterials;
				if (sharedMaterials == null)
				{
					continue;
				}
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					Material material = sharedMaterials[j];
					if (!(material == null))
					{
						int num = material.FindPass("ShadowCaster");
						if (num >= 0)
						{
							FJIJPJEHALB.DrawRenderer(renderer, material, j, num);
						}
					}
				}
			}
		}

		public override void FrameCleanup(CommandBuffer FJIJPJEHALB)
		{
			if (PDHHDFJGGDN)
			{
				FJIJPJEHALB.ReleaseTemporaryRT(ABFHMDOINJL.id);
			}
			PDHHDFJGGDN = false;
			KFKHCPIIIEG();
		}

		public override void Execute(ScriptableRenderContext LBAGFFMFJLC, ref RenderingData GJCEDKMLBNI)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get("PlayerCharacterShadow");
			PlayerCharacterShadowController playerCharacterShadowController = PlayerCharacterShadowController.CLMHKIKNFKA;
			if (!PDHHDFJGGDN || !MDJHNFDFDJD(playerCharacterShadowController))
			{
				LCMBAPMKNNO(commandBuffer);
				LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
				CommandBufferPool.Release(commandBuffer);
				return;
			}
			Camera camera = GJCEDKMLBNI.cameraData.camera;
			JOEAOPCEJKE(playerCharacterShadowController, camera, out var CPKMFAHJPCG, out var MPKPBCHKGBA, out var DEMKBMBBCAC, out var MINHAFJMILO, out var BPEEOHDBHCJ, out var DBMADDMEECD);
			commandBuffer.SetRenderTarget(ABFHMDOINJL.Identifier());
			commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: false, Color.clear);
			commandBuffer.SetViewProjectionMatrices(CPKMFAHJPCG, MPKPBCHKGBA);
			Vector3 vector = -DBMADDMEECD;
			commandBuffer.SetGlobalVector(JEAGGKAIADN, new Vector4(vector.x, vector.y, vector.z, 0f));
			commandBuffer.SetGlobalVector(MCOCHHAHGDC, new Vector4(playerCharacterShadowController.depthBias, playerCharacterShadowController.normalBias, 0f, 0f));
			LCBELFIKCKK(commandBuffer, playerCharacterShadowController);
			commandBuffer.SetGlobalVector(JEAGGKAIADN, Vector4.zero);
			commandBuffer.SetGlobalVector(MCOCHHAHGDC, Vector4.zero);
			if (camera != null)
			{
				commandBuffer.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
			}
			GGOIBKEHPOL(commandBuffer, playerCharacterShadowController, DEMKBMBBCAC, MINHAFJMILO, BPEEOHDBHCJ, DBMADDMEECD);
			LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		private void JOEAOPCEJKE(PlayerCharacterShadowController OINGEAGOEFI, Camera NBKOHMKKJII, out Matrix4x4 CPKMFAHJPCG, out Matrix4x4 MPKPBCHKGBA, out Matrix4x4 DEMKBMBBCAC, out Bounds MINHAFJMILO, out Vector3 BPEEOHDBHCJ, out Vector3 DBMADDMEECD)
		{
			MINHAFJMILO = OINGEAGOEFI.IEKGGNINELK();
			BPEEOHDBHCJ = MINHAFJMILO.center;
			if (OINGEAGOEFI.projectionMode == LIAIHHNALDJ.PerspectivePointLike)
			{
				Vector3 vector = OINGEAGOEFI.IAMBLNBIIGL(BPEEOHDBHCJ);
				Vector3 vector2 = OINGEAGOEFI.IGNGGPLPPGA(BPEEOHDBHCJ);
				DBMADDMEECD = (((vector2 - vector).sqrMagnitude > 0.0001f) ? (vector2 - vector).normalized : OINGEAGOEFI.JCGGGOMCLJP(NBKOHMKKJII));
				Quaternion q = EMAIODAHJFA(DBMADDMEECD);
				float num = Mathf.Max(0.01f, OINGEAGOEFI.perspectiveNear);
				float zFar = Mathf.Max(num + 0.1f, Mathf.Min(OINGEAGOEFI.perspectiveFar, OINGEAGOEFI.maxShadowDistance));
				CPKMFAHJPCG = Matrix4x4.TRS(vector, q, new Vector3(1f, 1f, -1f)).inverse;
				MPKPBCHKGBA = Matrix4x4.Perspective(Mathf.Clamp(OINGEAGOEFI.perspectiveFov, 1f, 170f), 1f, num, zFar);
			}
			else
			{
				DBMADDMEECD = OINGEAGOEFI.JCGGGOMCLJP(NBKOHMKKJII);
				Quaternion quaternion = EMAIODAHJFA(DBMADDMEECD);
				float num2 = Mathf.Max(0.1f, OINGEAGOEFI.orthoSize);
				float num3 = Mathf.Max(0.1f, OINGEAGOEFI.orthoDepthRange);
				BPEEOHDBHCJ = MFCHAMBBPKH(BPEEOHDBHCJ, quaternion, num2, Mathf.Max(1, KJOBMLENIIL));
				Vector3 pos = BPEEOHDBHCJ - DBMADDMEECD * (num3 * 0.5f);
				CPKMFAHJPCG = Matrix4x4.TRS(pos, quaternion, new Vector3(1f, 1f, -1f)).inverse;
				float num4 = num2 * 0.5f;
				MPKPBCHKGBA = Matrix4x4.Ortho(0f - num4, num4, 0f - num4, num4, 0.01f, num3);
			}
			DEMKBMBBCAC = LBGEGBKJMMJ(MPKPBCHKGBA, CPKMFAHJPCG);
		}

		private void KFKHCPIIIEG()
		{
			m_ColorAttachments[0] = BuiltinRenderTextureType.CameraTarget;
			for (int i = 1; i < m_ColorAttachments.Length; i++)
			{
				m_ColorAttachments[i] = 0;
			}
			m_DepthAttachment = BuiltinRenderTextureType.CameraTarget;
			ConfigureClear(ClearFlag.None, Color.black);
		}

		public FEGIHLACDIL()
		{
			ABFHMDOINJL.Init("_GF_PlayerShadowDepth");
		}

		private bool MDJHNFDFDJD(PlayerCharacterShadowController OINGEAGOEFI)
		{
			if (BCMOPKBMPMH == null || !BCMOPKBMPMH.enable)
			{
				return false;
			}
			if (OINGEAGOEFI == null || !OINGEAGOEFI.enablePlayerShadow || !OINGEAGOEFI.PDKLHCAMKDK)
			{
				if (BCMOPKBMPMH.logMissingController && OINGEAGOEFI == null)
				{
					Debug.LogWarning("[PlayerCharacterShadowFeature] No active PlayerCharacterShadowController.");
				}
				return false;
			}
			return true;
		}
	}

	public Settings settings = new Settings();

	private static readonly int GlobalPlayerShadowDepthId = Shader.PropertyToID("_GF_PlayerShadowDepth");

	private static readonly int GlobalPlayerShadowWorldToShadowId = Shader.PropertyToID("_GF_PlayerShadowWorldToShadow");

	private static readonly int GlobalPlayerShadowParamsId = Shader.PropertyToID("_GF_PlayerShadowParams");

	private static readonly int GlobalPlayerShadowParams2Id = Shader.PropertyToID("_GF_PlayerShadowParams2");

	private static readonly int GlobalPlayerShadowTexelSizeId = Shader.PropertyToID("_GF_PlayerShadowTexelSize");

	private static readonly int GlobalPlayerShadowCenterWSId = Shader.PropertyToID("_GF_PlayerShadowCenterWS");

	private static readonly int GlobalPlayerShadowFadeParamsId = Shader.PropertyToID("_GF_PlayerShadowFadeParams");

	private static readonly int GlobalPlayerShadowLightDirWSId = Shader.PropertyToID("_GF_PlayerShadowLightDirWS");

	private static readonly int GlobalPlayerShadowSoftParamsId = Shader.PropertyToID("_GF_PlayerShadowSoftParams");

	private static readonly int GlobalPlayerShadowSoftParams2Id = Shader.PropertyToID("_GF_PlayerShadowSoftParams2");

	private static readonly int GlobalPlayerShadowContactWSId = Shader.PropertyToID("_GF_PlayerShadowContactWS");

	private static readonly int GlobalPlayerShadowCastDirWSId = Shader.PropertyToID("_GF_PlayerShadowCastDirWS");

	private static readonly int GlobalPlayerShadowEnabledId = Shader.PropertyToID("_GF_PlayerShadowEnabled");

	private FEGIHLACDIL _pass;

	public static void ECCBPDGFKOE()
	{
		Shader.SetGlobalFloat(GlobalPlayerShadowEnabledId, 0f);
		Shader.SetGlobalTexture(GlobalPlayerShadowDepthId, Texture2D.blackTexture);
		Shader.SetGlobalMatrix(GlobalPlayerShadowWorldToShadowId, Matrix4x4.identity);
		Shader.SetGlobalVector(GlobalPlayerShadowParamsId, Vector4.zero);
		Shader.SetGlobalVector(GlobalPlayerShadowParams2Id, Vector4.zero);
		Shader.SetGlobalVector(GlobalPlayerShadowTexelSizeId, Vector4.zero);
		Shader.SetGlobalVector(GlobalPlayerShadowCenterWSId, Vector4.zero);
		Shader.SetGlobalVector(GlobalPlayerShadowFadeParamsId, Vector4.zero);
		Shader.SetGlobalVector(GlobalPlayerShadowLightDirWSId, Vector4.zero);
		Shader.SetGlobalVector(GlobalPlayerShadowSoftParamsId, Vector4.zero);
		Shader.SetGlobalVector(GlobalPlayerShadowSoftParams2Id, Vector4.zero);
		Shader.SetGlobalVector(GlobalPlayerShadowContactWSId, Vector4.zero);
		Shader.SetGlobalVector(GlobalPlayerShadowCastDirWSId, Vector4.zero);
		PJOGGEJNJEP.EDFMDLNEBIJ();
	}

	public void ICGIODECPKP(bool ECACABAAFDJ)
	{
		if (settings == null)
		{
			settings = new Settings();
		}
		settings.enable = ECACABAAFDJ;
		SetActive(ECACABAAFDJ);
		if (!ECACABAAFDJ)
		{
			ECCBPDGFKOE();
		}
	}

	public override void AddRenderPasses(ScriptableRenderer PIKMELFJMGI, ref RenderingData GJCEDKMLBNI)
	{
		if (_pass == null)
		{
			Create();
		}
		_pass.NKNEIOMHCII(settings);
		_pass.renderPassEvent = settings.passEvent;
		PIKMELFJMGI.EnqueuePass(_pass);
	}

	public override void Create()
	{
		_pass = new FEGIHLACDIL();
		_pass.renderPassEvent = settings.passEvent;
	}

	public static bool DMHGNMMOILF(out PlayerCharacterShadowFeature JCBPLPAGNLE)
	{
		JCBPLPAGNLE = null;
		UniversalRenderPipelineAsset universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
		if (universalRenderPipelineAsset == null)
		{
			universalRenderPipelineAsset = GraphicsSettings.renderPipelineAsset as UniversalRenderPipelineAsset;
		}
		if (universalRenderPipelineAsset == null || universalRenderPipelineAsset.scriptableRenderer == null || universalRenderPipelineAsset.scriptableRenderer.rendererFeatures == null)
		{
			return false;
		}
		List<ScriptableRendererFeature> rendererFeatures = universalRenderPipelineAsset.scriptableRenderer.rendererFeatures;
		for (int i = 0; i < rendererFeatures.Count; i++)
		{
			JCBPLPAGNLE = rendererFeatures.get_Item(i) as PlayerCharacterShadowFeature;
			if (JCBPLPAGNLE != null)
			{
				return true;
			}
		}
		return false;
	}
}
