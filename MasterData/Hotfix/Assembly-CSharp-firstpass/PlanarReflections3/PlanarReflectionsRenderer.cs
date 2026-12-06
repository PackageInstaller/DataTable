using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PlanarReflections3;

[ExecuteAlways]
public class PlanarReflectionsRenderer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class EBMJHOOCCGH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlanarReflectionsRenderer _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public EBMJHOOCCGH(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			PlanarReflectionsRenderer planarReflectionsRenderer = _003C_003E4__this;
			if (num != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			Camera[] array = Resources.FindObjectsOfTypeAll<Camera>();
			Camera[] array2 = array;
			foreach (Camera camera in array2)
			{
				if (camera.name.Contains("PLANAR3_") && !planarReflectionsRenderer.SRPMode)
				{
					RenderTexture.ReleaseTemporary(camera.targetTexture);
					camera.targetTexture = null;
					UnityEngine.Object.DestroyImmediate(camera.gameObject);
				}
			}
			if (GraphicsSettings.renderPipelineAsset != null)
			{
				planarReflectionsRenderer.SRPMode = true;
			}
			else
			{
				planarReflectionsRenderer.SRPMode = false;
			}
			if (planarReflectionsRenderer.SRPMode)
			{
				array2 = array;
				foreach (Camera camera2 in array2)
				{
					if (camera2.name.Contains("PLANAR3_"))
					{
						camera2.targetTexture = null;
						UnityEngine.Object.DestroyImmediate(camera2.gameObject);
					}
				}
				RenderPipelineManager.beginCameraRendering -= planarReflectionsRenderer.ADGGPGMAGBL;
				RenderPipelineManager.beginCameraRendering += planarReflectionsRenderer.ADGGPGMAGBL;
				RenderPipelineManager.endFrameRendering -= planarReflectionsRenderer.ACIJPDOKMFH;
				RenderPipelineManager.endFrameRendering += planarReflectionsRenderer.ACIJPDOKMFH;
			}
			else
			{
				Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(planarReflectionsRenderer.GCABLDMIGOC));
				Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(planarReflectionsRenderer.GCABLDMIGOC));
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private string CIKJEHLNBCI = "3.7.2";

	private float NICMADNFDJB;

	protected static ReflectionSettings CHPOAIEIDOK = new ReflectionSettings();

	[SerializeField]
	protected ReflectionSettings settings = new ReflectionSettings();

	[SerializeField]
	protected RenderTexture externalReflectionTex;

	[SerializeField]
	protected RenderTexture externalReflectionDepth;

	protected RenderTexture OMICFDPEDHC;

	protected RenderTexture AIFGNJFOFMG;

	[SerializeField]
	protected bool SRPMode;

	public Shader internalDepthShader;

	public bool castersActive;

	public Dictionary<Camera, InternalReflectionRenderer> gameReflectors = new Dictionary<Camera, InternalReflectionRenderer>();

	public InternalReflectionRenderer sceneViewReflector = new InternalReflectionRenderer();

	[SerializeField]
	protected List<RenderTexture> releasables = new List<RenderTexture>();

	private static bool KPEDJDKPLLA = true;

	private List<RenderTexture> BNFEMEIIJBN = new List<RenderTexture>();

	private Vector2 MGDELBAGOEP;

	public string IAFJDOGNNLM => CIKJEHLNBCI;

	public ReflectionSettings KOMIBNDFPPM => CHPOAIEIDOK;

	public ReflectionSettings OOHBLBIMLHK => settings;

	public RenderTexture ADOBPNLHACN
	{
		get
		{
			if (!externalReflectionTex)
			{
				return OMICFDPEDHC;
			}
			return externalReflectionTex;
		}
	}

	public RenderTexture FJFJNCKBDHI
	{
		get
		{
			if (!externalReflectionDepth)
			{
				return AIFGNJFOFMG;
			}
			return externalReflectionDepth;
		}
	}

	public bool KEFCKEOANLF => SRPMode;

	public void DIGECMBNAOP(ScriptableRenderContext LBAGFFMFJLC, Camera MJLGDEDMFMM)
	{
		for (int i = 0; i < releasables.Count; i++)
		{
			if (releasables.get_Item(i) != null)
			{
				RenderTexture.ReleaseTemporary(releasables.get_Item(i));
				releasables.RemoveAt(i);
				if (i > 0)
				{
					i--;
				}
			}
		}
	}

	[IteratorStateMachine(typeof(EBMJHOOCCGH))]
	private IEnumerator Start()
	{
		//yield-return decompiler failed: Could not find currentField
		return new EBMJHOOCCGH(0)
		{
			_003C_003E4__this = this
		};
	}

	private Vector4 KEHLIIPGBBI(Camera DEFDEOIDDPC, Vector3 GPDIEFJBJLB, Vector3 NEJOGHFLELD)
	{
		Matrix4x4 worldToCameraMatrix = DEFDEOIDDPC.worldToCameraMatrix;
		Vector3 lhs = worldToCameraMatrix.MultiplyPoint(GPDIEFJBJLB);
		Vector3 rhs = worldToCameraMatrix.MultiplyVector(NEJOGHFLELD).normalized * 1f;
		return new Vector4(rhs.x, rhs.y, rhs.z, 0f - Vector3.Dot(lhs, rhs));
	}

	public void OnEnable()
	{
		UnityEngine.Debug.Log("Planar Reflection: PlanarReflectionsRenderer is enabled!");
		MGDELBAGOEP = OOHBLBIMLHK.explicitResolution;
		Camera[] array = Resources.FindObjectsOfTypeAll<Camera>();
		Camera[] array2 = array;
		foreach (Camera camera in array2)
		{
			if (camera.name.Contains("PLANAR3_") && !SRPMode)
			{
				if (camera.targetTexture != externalReflectionTex)
				{
					RenderTexture.ReleaseTemporary(camera.targetTexture);
				}
				camera.targetTexture = null;
			}
		}
		if (GraphicsSettings.renderPipelineAsset != null)
		{
			SRPMode = true;
		}
		else
		{
			SRPMode = false;
		}
		if (settings.targetFramerate == 0)
		{
			settings.targetFramerate = Application.targetFrameRate;
		}
		if (SRPMode)
		{
			UnityEngine.Debug.Log("Planar Reflection: UNITY_2019_1_OR_NEWER || PLANAR3_PRO || PLANAR3_URP is enabled!");
			array2 = array;
			foreach (Camera camera2 in array2)
			{
				if (camera2.name.Contains("PLANAR3_"))
				{
					camera2.targetTexture = null;
					if (!Application.isPlaying)
					{
						UnityEngine.Object.DestroyImmediate(camera2.gameObject);
					}
					else
					{
						UnityEngine.Object.Destroy(camera2.gameObject);
					}
				}
			}
			RenderPipelineManager.beginCameraRendering -= ADGGPGMAGBL;
			RenderPipelineManager.beginCameraRendering += ADGGPGMAGBL;
			RenderPipelineManager.endFrameRendering -= ACIJPDOKMFH;
			RenderPipelineManager.endFrameRendering += ACIJPDOKMFH;
			RenderPipelineManager.beginCameraRendering -= DIGECMBNAOP;
			RenderPipelineManager.beginCameraRendering += DIGECMBNAOP;
		}
		else
		{
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(GCABLDMIGOC));
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(GCABLDMIGOC));
		}
	}

	public void LateUpdate()
	{
		castersActive = false;
		Camera[] array = new Camera[gameReflectors.Keys.Count];
		gameReflectors.Keys.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				Vector3 forward = array[i].transform.forward;
				Vector3 up = array[i].transform.up;
				Vector3 position = array[i].transform.position;
				Vector3 direction = transform.InverseTransformDirection(forward);
				Vector3 direction2 = transform.InverseTransformDirection(up);
				Vector3 position2 = transform.InverseTransformPoint(position);
				direction.y *= -1f;
				direction2.y *= -1f;
				position2.y *= -1f;
				forward = transform.TransformDirection(direction);
				up = transform.TransformDirection(direction2);
				position = transform.TransformPoint(position2);
				if (!gameReflectors.get_Item(array[i]).refCamera)
				{
					continue;
				}
				gameReflectors.get_Item(array[i]).refCamera.transform.position = position;
				gameReflectors.get_Item(array[i]).refCamera.transform.LookAt(position + forward, up);
				if (!OOHBLBIMLHK.useCustomComponents)
				{
					continue;
				}
				List<string> list = new List<string>(OOHBLBIMLHK.customComponentNames);
				Component[] components = gameObject.GetComponents(typeof(Component));
				foreach (Component component in components)
				{
					if (!list.Contains(component.GetType().Name))
					{
						continue;
					}
					if (!gameReflectors.get_Item(array[i]).refCamera.GetComponent(component.GetType()))
					{
						Component obj = gameReflectors.get_Item(array[i]).refCamera.gameObject.AddComponent(component.GetType());
						FieldInfo[] fields = component.GetType().GetFields();
						foreach (FieldInfo fieldInfo in fields)
						{
							fieldInfo.SetValue(obj, fieldInfo.GetValue(component));
						}
					}
					else if (OOHBLBIMLHK.autoSynchComponents)
					{
						Component obj2 = gameReflectors.get_Item(array[i]).refCamera.gameObject.AddComponent(component.GetType());
						FieldInfo[] fields = component.GetType().GetFields();
						foreach (FieldInfo fieldInfo2 in fields)
						{
							fieldInfo2.SetValue(obj2, fieldInfo2.GetValue(component));
						}
					}
				}
			}
			else
			{
				gameReflectors.Remove(array[i]);
			}
		}
	}

	public void ADGGPGMAGBL(ScriptableRenderContext LBAGFFMFJLC, Camera MJLGDEDMFMM)
	{
		if ((OOHBLBIMLHK.updateOnCastOnly && !castersActive && Application.isPlaying) || (OOHBLBIMLHK.trackCamerasWithTag && MJLGDEDMFMM.tag != OOHBLBIMLHK.CamerasTag && MJLGDEDMFMM.cameraType != CameraType.SceneView) || MJLGDEDMFMM.cameraType == CameraType.Reflection || (MJLGDEDMFMM.cameraType == CameraType.Game && MJLGDEDMFMM.gameObject.hideFlags != HideFlags.None))
		{
			return;
		}
		InternalReflectionRenderer internalReflectionRenderer = null;
		if (MJLGDEDMFMM.cameraType == CameraType.SceneView)
		{
			if (Application.isPlaying && SRPMode)
			{
				if ((bool)sceneViewReflector.refCamera)
				{
					sceneViewReflector.refCamera.enabled = false;
				}
				return;
			}
			if (!sceneViewReflector.refCamera)
			{
				sceneViewReflector.refCamera = new GameObject("PLANAR3_SCENEVIEW", typeof(Camera)).GetComponent<Camera>();
				GameObject gameObject = sceneViewReflector.refCamera.gameObject;
				HideFlags hideFlags = (sceneViewReflector.refCamera.hideFlags = HideFlags.HideAndDontSave);
				gameObject.hideFlags = hideFlags;
			}
			internalReflectionRenderer = sceneViewReflector;
		}
		else if (MJLGDEDMFMM.cameraType == CameraType.Game)
		{
			if (MJLGDEDMFMM.GetUniversalAdditionalCameraData().renderType == CameraRenderType.CustomUILinear || MJLGDEDMFMM.GetUniversalAdditionalCameraData().renderType == CameraRenderType.CustomUIGamma)
			{
				return;
			}
			if (!gameReflectors.ContainsKey(MJLGDEDMFMM))
			{
				gameReflectors.Add(MJLGDEDMFMM, new InternalReflectionRenderer());
			}
			else if (gameReflectors.get_Item(MJLGDEDMFMM) == null)
			{
				gameReflectors.set_Item(MJLGDEDMFMM, new InternalReflectionRenderer());
			}
			if (!gameReflectors.get_Item(MJLGDEDMFMM).refCamera)
			{
				gameReflectors.get_Item(MJLGDEDMFMM).refCamera = new GameObject("PLANAR3_GAMECAM_" + MJLGDEDMFMM.GetInstanceID(), typeof(Camera)).GetComponent<Camera>();
				GameObject gameObject2 = gameReflectors.get_Item(MJLGDEDMFMM).refCamera.gameObject;
				HideFlags hideFlags = (gameReflectors.get_Item(MJLGDEDMFMM).refCamera.hideFlags = HideFlags.DontSave);
				gameObject2.hideFlags = hideFlags;
			}
			else
			{
				GameObject gameObject3 = gameReflectors.get_Item(MJLGDEDMFMM).refCamera.gameObject;
				HideFlags hideFlags = (gameReflectors.get_Item(MJLGDEDMFMM).refCamera.hideFlags = HideFlags.DontSave);
				gameObject3.hideFlags = hideFlags;
			}
			internalReflectionRenderer = gameReflectors.get_Item(MJLGDEDMFMM);
		}
		if (internalReflectionRenderer == null)
		{
			return;
		}
		internalReflectionRenderer.refCamera.CopyFrom(MJLGDEDMFMM);
		internalReflectionRenderer.refCamera.cameraType = CameraType.Game;
		internalReflectionRenderer.refCamera.GetUniversalAdditionalCameraData().volumeLayerMask = LayerMask.GetMask("Water");
		internalReflectionRenderer.refCamera.GetUniversalAdditionalCameraData().requiresColorTexture = false;
		internalReflectionRenderer.refCamera.GetUniversalAdditionalCameraData().requiresDepthTexture = true;
		if (internalReflectionRenderer.refCamera.clearFlags == CameraClearFlags.Nothing || internalReflectionRenderer.refCamera.clearFlags == CameraClearFlags.Depth)
		{
			internalReflectionRenderer.refCamera.clearFlags = CameraClearFlags.Color;
		}
		if (!internalReflectionRenderer.assignedTexture)
		{
			int width = (int)(((OOHBLBIMLHK.resolutionMode == HDFCBGBKJED.ExplicitValue) ? MGDELBAGOEP.x : ((float)MJLGDEDMFMM.pixelWidth)) * OOHBLBIMLHK.resolutionDownscale);
			int height = (int)(((OOHBLBIMLHK.resolutionMode == HDFCBGBKJED.ExplicitValue) ? MGDELBAGOEP.y : ((float)MJLGDEDMFMM.pixelHeight)) * OOHBLBIMLHK.resolutionDownscale);
			if (settings.forceFloatOutput && settings.usePostFX)
			{
				OMICFDPEDHC = RenderTexture.GetTemporary(new RenderTextureDescriptor(width, height, RenderTextureFormat.ARGBFloat, 24));
			}
			else
			{
				OMICFDPEDHC = RenderTexture.GetTemporary(new RenderTextureDescriptor(width, height, RenderTextureFormat.Default, 24));
			}
			OMICFDPEDHC.name = "PIDI_REFTEX" + ((MJLGDEDMFMM.cameraType == CameraType.SceneView) ? "SCENE" : "GAME");
			if (!BNFEMEIIJBN.Contains(OMICFDPEDHC))
			{
				BNFEMEIIJBN.Add(OMICFDPEDHC);
			}
			if (!OMICFDPEDHC.IsCreated())
			{
				OMICFDPEDHC.useMipMap = OOHBLBIMLHK.useMipMaps;
				OMICFDPEDHC.antiAliasing = ((!OOHBLBIMLHK.useAntialiasing) ? 1 : 4);
			}
			OMICFDPEDHC.Create();
			internalReflectionRenderer.assignedTexture = OMICFDPEDHC;
		}
		else
		{
			int num = (int)(((OOHBLBIMLHK.resolutionMode == HDFCBGBKJED.ExplicitValue) ? MGDELBAGOEP.x : ((float)MJLGDEDMFMM.pixelWidth)) * OOHBLBIMLHK.resolutionDownscale);
			int num2 = (int)(((OOHBLBIMLHK.resolutionMode == HDFCBGBKJED.ExplicitValue) ? MGDELBAGOEP.y : ((float)MJLGDEDMFMM.pixelHeight)) * OOHBLBIMLHK.resolutionDownscale);
			if (!internalReflectionRenderer.assignedTexture || internalReflectionRenderer.assignedTexture.width != num || internalReflectionRenderer.assignedTexture.height != num2)
			{
				if (internalReflectionRenderer.assignedTexture != null && !releasables.Contains(internalReflectionRenderer.assignedTexture))
				{
					releasables.Add(internalReflectionRenderer.assignedTexture);
				}
				internalReflectionRenderer.refCamera.targetTexture = null;
				if (settings.forceFloatOutput && settings.usePostFX)
				{
					OMICFDPEDHC = RenderTexture.GetTemporary(new RenderTextureDescriptor(num, num2, RenderTextureFormat.ARGBFloat, 24));
					OMICFDPEDHC.name = "PIDI_REFTEX" + ((MJLGDEDMFMM.cameraType == CameraType.SceneView) ? "SCENE" : "GAME");
					if (!BNFEMEIIJBN.Contains(OMICFDPEDHC))
					{
						BNFEMEIIJBN.Add(OMICFDPEDHC);
					}
					if (!OMICFDPEDHC.IsCreated())
					{
						OMICFDPEDHC.useMipMap = OOHBLBIMLHK.useMipMaps;
						OMICFDPEDHC.antiAliasing = ((!OOHBLBIMLHK.useAntialiasing) ? 1 : 4);
						OMICFDPEDHC.Create();
					}
					internalReflectionRenderer.assignedTexture = OMICFDPEDHC;
				}
				else
				{
					OMICFDPEDHC = RenderTexture.GetTemporary(new RenderTextureDescriptor(num, num2, RenderTextureFormat.Default, 24));
					OMICFDPEDHC.name = "PIDI_REFTEX" + ((MJLGDEDMFMM.cameraType == CameraType.SceneView) ? "SCENE" : "GAME");
					if (!BNFEMEIIJBN.Contains(OMICFDPEDHC))
					{
						BNFEMEIIJBN.Add(OMICFDPEDHC);
					}
					if (!OMICFDPEDHC.IsCreated())
					{
						OMICFDPEDHC.useMipMap = OOHBLBIMLHK.useMipMaps;
						OMICFDPEDHC.antiAliasing = ((!OOHBLBIMLHK.useAntialiasing) ? 1 : 4);
						OMICFDPEDHC.Create();
					}
					internalReflectionRenderer.assignedTexture = OMICFDPEDHC;
				}
			}
			OMICFDPEDHC = internalReflectionRenderer.assignedTexture;
		}
		OMICFDPEDHC.filterMode = FilterMode.Bilinear;
		float shadowDistance = QualitySettings.shadowDistance;
		if (!SRPMode && OOHBLBIMLHK.customShadowDistance)
		{
			QualitySettings.shadowDistance = OOHBLBIMLHK.shadowDistance;
		}
		else if (OOHBLBIMLHK.shadowDistance < 1f && (bool)internalReflectionRenderer.camData)
		{
			internalReflectionRenderer.camData.renderShadows = false;
		}
		internalReflectionRenderer.refCamera.targetTexture = ADOBPNLHACN;
		internalReflectionRenderer.refCamera.aspect = MJLGDEDMFMM.aspect;
		internalReflectionRenderer.refCamera.rect = new Rect(0f, 0f, 1f, 1f);
		Vector3 forward = MJLGDEDMFMM.transform.forward;
		Vector3 up = MJLGDEDMFMM.transform.up;
		Vector3 position = MJLGDEDMFMM.transform.position;
		Vector3 direction = transform.InverseTransformDirection(forward);
		Vector3 direction2 = transform.InverseTransformDirection(up);
		Vector3 position2 = transform.InverseTransformPoint(position);
		direction.y *= -1f;
		direction2.y *= -1f;
		position2.y *= -1f;
		forward = transform.TransformDirection(direction);
		up = transform.TransformDirection(direction2);
		position = transform.TransformPoint(position2);
		internalReflectionRenderer.refCamera.transform.position = position;
		internalReflectionRenderer.refCamera.transform.LookAt(position + forward, up);
		internalReflectionRenderer.refCamera.nearClipPlane = OOHBLBIMLHK.nearClipDistance;
		internalReflectionRenderer.refCamera.farClipPlane = OOHBLBIMLHK.farClipDistance;
		internalReflectionRenderer.refCamera.renderingPath = OOHBLBIMLHK.renderingPath;
		internalReflectionRenderer.refCamera.cullingMask = OOHBLBIMLHK.reflectLayers;
		internalReflectionRenderer.refCamera.useOcclusionCulling = OOHBLBIMLHK.occlusionCulling;
		if (OOHBLBIMLHK.usePostFX)
		{
			UniversalAdditionalCameraData universalAdditionalCameraData = ((OOHBLBIMLHK.PostFXSettingsMode == IJPICJKCFMM.CustomSettings) ? internalReflectionRenderer.camData : MJLGDEDMFMM.GetComponent<UniversalAdditionalCameraData>());
			if ((bool)universalAdditionalCameraData)
			{
				UniversalAdditionalCameraData universalAdditionalCameraData2 = internalReflectionRenderer.camData;
				if ((bool)universalAdditionalCameraData2)
				{
					universalAdditionalCameraData2.volumeTrigger = internalReflectionRenderer.refCamera.transform;
					universalAdditionalCameraData2.volumeLayerMask = universalAdditionalCameraData.volumeLayerMask;
					universalAdditionalCameraData2.antialiasing = ((universalAdditionalCameraData.antialiasing != AntialiasingMode.None) ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.None);
				}
				else
				{
					universalAdditionalCameraData2 = (internalReflectionRenderer.camData = internalReflectionRenderer.refCamera.GetUniversalAdditionalCameraData());
					universalAdditionalCameraData2.renderPostProcessing = true;
					universalAdditionalCameraData2.volumeTrigger = internalReflectionRenderer.refCamera.transform;
					universalAdditionalCameraData2.volumeLayerMask = universalAdditionalCameraData.volumeLayerMask;
					universalAdditionalCameraData2.antialiasing = ((universalAdditionalCameraData.antialiasing != AntialiasingMode.None) ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.None);
				}
				universalAdditionalCameraData2.renderPostProcessing = false;
			}
		}
		internalReflectionRenderer.refCamera.enabled = false;
		internalReflectionRenderer.refCamera.transform.Rotate(0.01f, 0.01f, 0.01f);
		internalReflectionRenderer.refCamera.transform.Translate(0.002f, 0.002f, 0.002f);
		if (settings.reflectionClipMode == NGKEBMJKIGD.AccurateClipping)
		{
			internalReflectionRenderer.refCamera.projectionMatrix = internalReflectionRenderer.refCamera.CalculateObliqueMatrix(KEHLIIPGBBI(internalReflectionRenderer.refCamera, transform.position, transform.up));
		}
		Shader.SetGlobalFloat("GlobalCharOutlineZBias", 3f);
		if (!Application.isPlaying || OOHBLBIMLHK.targetFramerate == 0)
		{
			if (!internalReflectionRenderer.camData)
			{
				internalReflectionRenderer.camData = internalReflectionRenderer.refCamera.GetUniversalAdditionalCameraData();
				if (settings.useCustomRenderer)
				{
					internalReflectionRenderer.camData.SetRenderer(settings.customRendererIndex);
				}
			}
			UniversalRenderPipeline.RenderSingleCamera(LBAGFFMFJLC, internalReflectionRenderer.refCamera);
		}
		else if (Time.realtimeSinceStartup > NICMADNFDJB || settings.everyFrameUpdate)
		{
			UniversalRenderPipeline.RenderSingleCamera(LBAGFFMFJLC, internalReflectionRenderer.refCamera);
			NICMADNFDJB = Time.realtimeSinceStartup + 1f / (float)OOHBLBIMLHK.targetFramerate;
			if (!internalReflectionRenderer.camData)
			{
				internalReflectionRenderer.camData = internalReflectionRenderer.refCamera.GetUniversalAdditionalCameraData();
				if (settings.useCustomRenderer)
				{
					internalReflectionRenderer.camData.SetRenderer(settings.customRendererIndex);
				}
			}
			internalReflectionRenderer.camData.requiresDepthOption = CameraOverrideOption.Off;
			internalReflectionRenderer.camData.requiresColorOption = CameraOverrideOption.Off;
			internalReflectionRenderer.camData.renderShadows = OOHBLBIMLHK.shadowDistance > 0f;
		}
		else
		{
			internalReflectionRenderer.refCamera.enabled = false;
			internalReflectionRenderer.refCamera.allowMSAA = false;
			if (!internalReflectionRenderer.camData)
			{
				internalReflectionRenderer.camData = internalReflectionRenderer.refCamera.GetUniversalAdditionalCameraData();
				if (settings.useCustomRenderer)
				{
					internalReflectionRenderer.camData.SetRenderer(settings.customRendererIndex);
				}
			}
			internalReflectionRenderer.camData.requiresDepthOption = CameraOverrideOption.Off;
			internalReflectionRenderer.camData.requiresColorOption = CameraOverrideOption.Off;
			internalReflectionRenderer.camData.renderShadows = OOHBLBIMLHK.shadowDistance > 0f;
		}
		internalReflectionRenderer.refCamera.depth = -999f;
		Shader.SetGlobalFloat("GlobalCharOutlineZBias", 0f);
		if (OOHBLBIMLHK.useDepth && (bool)internalDepthShader && !SRPMode)
		{
			if (!externalReflectionDepth)
			{
				int num3 = (int)(((OOHBLBIMLHK.resolutionMode == HDFCBGBKJED.ExplicitValue) ? MGDELBAGOEP.x : ((float)MJLGDEDMFMM.pixelWidth)) * OOHBLBIMLHK.resolutionDownscale);
				int num4 = (int)(((OOHBLBIMLHK.resolutionMode == HDFCBGBKJED.ExplicitValue) ? MGDELBAGOEP.y : ((float)MJLGDEDMFMM.pixelHeight)) * OOHBLBIMLHK.resolutionDownscale);
				if ((bool)AIFGNJFOFMG && (AIFGNJFOFMG.width != num3 || AIFGNJFOFMG.height != num4))
				{
					RenderTexture.ReleaseTemporary(AIFGNJFOFMG);
					AIFGNJFOFMG = RenderTexture.GetTemporary(num3, num4, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
					AIFGNJFOFMG.name = "PIDI_REFDEPTH" + ((MJLGDEDMFMM.cameraType == CameraType.SceneView) ? "SCENE" : "GAME");
					if (!BNFEMEIIJBN.Contains(AIFGNJFOFMG))
					{
						BNFEMEIIJBN.Add(AIFGNJFOFMG);
					}
				}
				else if (!AIFGNJFOFMG)
				{
					AIFGNJFOFMG = RenderTexture.GetTemporary(num3, num4, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
					AIFGNJFOFMG.name = "PIDI_REFDEPTH" + ((MJLGDEDMFMM.cameraType == CameraType.SceneView) ? "SCENE" : "GAME");
					if (!BNFEMEIIJBN.Contains(AIFGNJFOFMG))
					{
						BNFEMEIIJBN.Add(AIFGNJFOFMG);
					}
				}
			}
			internalReflectionRenderer.refCamera.targetTexture = FJFJNCKBDHI;
			internalReflectionRenderer.refCamera.backgroundColor = Color.green;
			internalReflectionRenderer.refCamera.clearFlags = CameraClearFlags.Color;
			Shader.SetGlobalVector("_Planar3DepthPlaneOrigin", new Vector4(transform.position.x, transform.position.y, transform.position.z));
			Shader.SetGlobalVector("_Planar3DepthPlaneNormal", -new Vector4(transform.up.x, transform.up.y, transform.up.z));
			internalReflectionRenderer.refCamera.renderingPath = RenderingPath.Forward;
			internalReflectionRenderer.refCamera.RenderWithShader(internalDepthShader, "");
		}
		QualitySettings.shadowDistance = shadowDistance;
	}

	public void GCABLDMIGOC(Camera MJLGDEDMFMM)
	{
		if ((OOHBLBIMLHK.updateOnCastOnly && !castersActive && Application.isPlaying) || (MJLGDEDMFMM.cameraType != CameraType.SceneView && MJLGDEDMFMM.cameraType != CameraType.Game) || (MJLGDEDMFMM.cameraType == CameraType.Game && MJLGDEDMFMM.hideFlags != HideFlags.None) || (OOHBLBIMLHK.trackCamerasWithTag && MJLGDEDMFMM.tag != OOHBLBIMLHK.CamerasTag))
		{
			return;
		}
		InternalReflectionRenderer internalReflectionRenderer = null;
		if (MJLGDEDMFMM.depthTextureMode == DepthTextureMode.None)
		{
			MJLGDEDMFMM.depthTextureMode = DepthTextureMode.Depth;
		}
		if (MJLGDEDMFMM.cameraType == CameraType.SceneView)
		{
			if (Application.isPlaying && SRPMode)
			{
				if ((bool)sceneViewReflector.refCamera)
				{
					sceneViewReflector.refCamera.enabled = false;
				}
				return;
			}
			if (!sceneViewReflector.refCamera)
			{
				sceneViewReflector.refCamera = new GameObject("PLANAR3_SCENEVIEW", typeof(Camera)).GetComponent<Camera>();
				GameObject gameObject = sceneViewReflector.refCamera.gameObject;
				HideFlags hideFlags = (sceneViewReflector.refCamera.hideFlags = HideFlags.HideAndDontSave);
				gameObject.hideFlags = hideFlags;
			}
			internalReflectionRenderer = sceneViewReflector;
		}
		else if (MJLGDEDMFMM.cameraType == CameraType.Game)
		{
			if (!gameReflectors.ContainsKey(MJLGDEDMFMM) || gameReflectors.get_Item(MJLGDEDMFMM) == null)
			{
				gameReflectors.Add(MJLGDEDMFMM, new InternalReflectionRenderer());
			}
			if (!gameReflectors.get_Item(MJLGDEDMFMM).refCamera)
			{
				gameReflectors.get_Item(MJLGDEDMFMM).refCamera = new GameObject("PLANAR3_GAMECAM_" + MJLGDEDMFMM.GetInstanceID(), typeof(Camera)).GetComponent<Camera>();
				GameObject gameObject2 = gameReflectors.get_Item(MJLGDEDMFMM).refCamera.gameObject;
				HideFlags hideFlags = (gameReflectors.get_Item(MJLGDEDMFMM).refCamera.hideFlags = HideFlags.HideAndDontSave);
				gameObject2.hideFlags = hideFlags;
			}
			else
			{
				GameObject gameObject3 = gameReflectors.get_Item(MJLGDEDMFMM).refCamera.gameObject;
				HideFlags hideFlags = (gameReflectors.get_Item(MJLGDEDMFMM).refCamera.hideFlags = HideFlags.HideAndDontSave);
				gameObject3.hideFlags = hideFlags;
			}
			internalReflectionRenderer = gameReflectors.get_Item(MJLGDEDMFMM);
		}
		if (internalReflectionRenderer == null)
		{
			return;
		}
		internalReflectionRenderer.refCamera.CopyFrom(MJLGDEDMFMM);
		internalReflectionRenderer.refCamera.enabled = false;
		internalReflectionRenderer.refCamera.cameraType = CameraType.Reflection;
		if (internalReflectionRenderer.refCamera.clearFlags == CameraClearFlags.Nothing || internalReflectionRenderer.refCamera.clearFlags == CameraClearFlags.Depth)
		{
			internalReflectionRenderer.refCamera.clearFlags = CameraClearFlags.Color;
		}
		if (!externalReflectionTex)
		{
			if (!Application.isPlaying || OOHBLBIMLHK.targetFramerate == 0 || Time.realtimeSinceStartup > NICMADNFDJB)
			{
				int num = (int)(((OOHBLBIMLHK.resolutionMode == HDFCBGBKJED.ExplicitValue) ? MGDELBAGOEP.x : ((float)MJLGDEDMFMM.pixelWidth)) * OOHBLBIMLHK.resolutionDownscale);
				int num2 = (int)(((OOHBLBIMLHK.resolutionMode == HDFCBGBKJED.ExplicitValue) ? MGDELBAGOEP.y : ((float)MJLGDEDMFMM.pixelHeight)) * OOHBLBIMLHK.resolutionDownscale);
				if ((bool)OMICFDPEDHC && (OMICFDPEDHC.width != num || OMICFDPEDHC.height != num2))
				{
					internalReflectionRenderer.assignedTexture = null;
					RenderTexture.ReleaseTemporary(OMICFDPEDHC);
					if (settings.forceFloatOutput && settings.usePostFX)
					{
						OMICFDPEDHC = RenderTexture.GetTemporary(new RenderTextureDescriptor(num, num2, RenderTextureFormat.ARGBFloat, 24));
					}
					else
					{
						OMICFDPEDHC = RenderTexture.GetTemporary(new RenderTextureDescriptor(num, num2, RenderTextureFormat.Default, 24));
					}
					OMICFDPEDHC.name = "PIDI_REFTEX" + ((MJLGDEDMFMM.cameraType == CameraType.SceneView) ? "SCENE" : "GAME");
					if (!BNFEMEIIJBN.Contains(OMICFDPEDHC))
					{
						BNFEMEIIJBN.Add(OMICFDPEDHC);
					}
					if (!OMICFDPEDHC.IsCreated())
					{
						OMICFDPEDHC.useMipMap = OOHBLBIMLHK.useMipMaps;
						OMICFDPEDHC.antiAliasing = ((!OOHBLBIMLHK.useAntialiasing) ? 1 : 4);
						OMICFDPEDHC.Create();
					}
				}
				else if (!OMICFDPEDHC)
				{
					if (settings.forceFloatOutput && settings.usePostFX)
					{
						OMICFDPEDHC = RenderTexture.GetTemporary(new RenderTextureDescriptor(num, num2, RenderTextureFormat.ARGBFloat, 24));
					}
					else
					{
						OMICFDPEDHC = RenderTexture.GetTemporary(new RenderTextureDescriptor(num, num2, RenderTextureFormat.Default, 24));
					}
					OMICFDPEDHC.name = "PIDI_REFTEX" + ((MJLGDEDMFMM.cameraType == CameraType.SceneView) ? "SCENE" : "GAME");
					if (!BNFEMEIIJBN.Contains(OMICFDPEDHC))
					{
						BNFEMEIIJBN.Add(OMICFDPEDHC);
					}
					if (!OMICFDPEDHC.IsCreated())
					{
						OMICFDPEDHC.useMipMap = OOHBLBIMLHK.useMipMaps;
						OMICFDPEDHC.antiAliasing = ((!OOHBLBIMLHK.useAntialiasing) ? 1 : 4);
						OMICFDPEDHC.Create();
					}
				}
				internalReflectionRenderer.assignedTexture = OMICFDPEDHC;
			}
			OMICFDPEDHC.filterMode = FilterMode.Bilinear;
		}
		float shadowDistance = QualitySettings.shadowDistance;
		if (!SRPMode && OOHBLBIMLHK.customShadowDistance)
		{
			QualitySettings.shadowDistance = OOHBLBIMLHK.shadowDistance;
		}
		else if (OOHBLBIMLHK.shadowDistance < 1f && (bool)internalReflectionRenderer.camData)
		{
			internalReflectionRenderer.camData.renderShadows = false;
		}
		internalReflectionRenderer.refCamera.targetTexture = ADOBPNLHACN;
		internalReflectionRenderer.refCamera.aspect = MJLGDEDMFMM.aspect;
		internalReflectionRenderer.refCamera.rect = new Rect(0f, 0f, 1f, 1f);
		Vector3 forward = MJLGDEDMFMM.transform.forward;
		Vector3 up = MJLGDEDMFMM.transform.up;
		Vector3 position = MJLGDEDMFMM.transform.position;
		Vector3 direction = transform.InverseTransformDirection(forward);
		Vector3 direction2 = transform.InverseTransformDirection(up);
		Vector3 position2 = transform.InverseTransformPoint(position);
		direction.y *= -1f;
		direction2.y *= -1f;
		position2.y *= -1f;
		forward = transform.TransformDirection(direction);
		up = transform.TransformDirection(direction2);
		position = transform.TransformPoint(position2);
		internalReflectionRenderer.refCamera.transform.position = position;
		internalReflectionRenderer.refCamera.transform.LookAt(position + forward, up);
		internalReflectionRenderer.refCamera.nearClipPlane = OOHBLBIMLHK.nearClipDistance;
		internalReflectionRenderer.refCamera.farClipPlane = OOHBLBIMLHK.farClipDistance;
		internalReflectionRenderer.refCamera.renderingPath = OOHBLBIMLHK.renderingPath;
		internalReflectionRenderer.refCamera.cullingMask = OOHBLBIMLHK.reflectLayers;
		internalReflectionRenderer.refCamera.useOcclusionCulling = OOHBLBIMLHK.occlusionCulling;
		if (SRPMode && OOHBLBIMLHK.usePostFX)
		{
			UniversalAdditionalCameraData universalAdditionalCameraData = ((OOHBLBIMLHK.PostFXSettingsMode == IJPICJKCFMM.CustomSettings) ? internalReflectionRenderer.camData : MJLGDEDMFMM.GetComponent<UniversalAdditionalCameraData>());
			if ((bool)universalAdditionalCameraData)
			{
				UniversalAdditionalCameraData camData = internalReflectionRenderer.camData;
				if ((bool)camData)
				{
					camData.volumeTrigger = internalReflectionRenderer.refCamera.transform;
					camData.volumeLayerMask = universalAdditionalCameraData.volumeLayerMask;
					camData.antialiasing = ((universalAdditionalCameraData.antialiasing != AntialiasingMode.None) ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.None);
				}
				else
				{
					camData = (internalReflectionRenderer.camData = internalReflectionRenderer.refCamera.GetUniversalAdditionalCameraData());
					camData.renderPostProcessing = true;
					camData.volumeTrigger = internalReflectionRenderer.refCamera.transform;
					camData.volumeLayerMask = universalAdditionalCameraData.volumeLayerMask;
					camData.antialiasing = ((universalAdditionalCameraData.antialiasing != AntialiasingMode.None) ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.None);
				}
			}
		}
		internalReflectionRenderer.refCamera.transform.Rotate(0.01f, 0.01f, 0.01f);
		internalReflectionRenderer.refCamera.transform.Translate(0.002f, 0.002f, 0.002f);
		if (settings.reflectionClipMode == NGKEBMJKIGD.AccurateClipping)
		{
			internalReflectionRenderer.refCamera.projectionMatrix = internalReflectionRenderer.refCamera.CalculateObliqueMatrix(KEHLIIPGBBI(internalReflectionRenderer.refCamera, transform.position, transform.up));
		}
		if (!SRPMode)
		{
			if (!Application.isPlaying || OOHBLBIMLHK.targetFramerate == 0)
			{
				internalReflectionRenderer.refCamera.Render();
			}
			else if (MJLGDEDMFMM.cameraType != CameraType.SceneView && Application.isPlaying && Time.realtimeSinceStartup > NICMADNFDJB)
			{
				NICMADNFDJB = Time.realtimeSinceStartup + 1f / (float)OOHBLBIMLHK.targetFramerate;
				internalReflectionRenderer.refCamera.Render();
			}
		}
		else
		{
			if (!Application.isPlaying || OOHBLBIMLHK.targetFramerate == 0)
			{
				internalReflectionRenderer.refCamera.enabled = true;
				if (!internalReflectionRenderer.camData)
				{
					internalReflectionRenderer.camData = internalReflectionRenderer.refCamera.GetUniversalAdditionalCameraData();
				}
			}
			else if (Time.realtimeSinceStartup > NICMADNFDJB)
			{
				NICMADNFDJB = Time.realtimeSinceStartup + 1f / (float)OOHBLBIMLHK.targetFramerate;
				internalReflectionRenderer.refCamera.enabled = true;
				if (!internalReflectionRenderer.camData)
				{
					internalReflectionRenderer.camData = internalReflectionRenderer.refCamera.GetUniversalAdditionalCameraData();
				}
				internalReflectionRenderer.camData.requiresDepthOption = CameraOverrideOption.Off;
				internalReflectionRenderer.camData.requiresColorOption = CameraOverrideOption.Off;
				internalReflectionRenderer.camData.renderShadows = OOHBLBIMLHK.shadowDistance > 0f;
			}
			else
			{
				internalReflectionRenderer.refCamera.enabled = false;
				internalReflectionRenderer.refCamera.allowMSAA = false;
				if (!internalReflectionRenderer.camData)
				{
					internalReflectionRenderer.camData = internalReflectionRenderer.refCamera.GetUniversalAdditionalCameraData();
				}
			}
			internalReflectionRenderer.refCamera.depth = -999f;
		}
		if (OOHBLBIMLHK.useDepth && (bool)internalDepthShader && !SRPMode)
		{
			if (!externalReflectionDepth)
			{
				int num3 = (int)(((OOHBLBIMLHK.resolutionMode == HDFCBGBKJED.ExplicitValue) ? MGDELBAGOEP.x : ((float)MJLGDEDMFMM.pixelWidth)) * OOHBLBIMLHK.resolutionDownscale);
				int num4 = (int)(((OOHBLBIMLHK.resolutionMode == HDFCBGBKJED.ExplicitValue) ? MGDELBAGOEP.y : ((float)MJLGDEDMFMM.pixelHeight)) * OOHBLBIMLHK.resolutionDownscale);
				if ((bool)AIFGNJFOFMG && (AIFGNJFOFMG.width != num3 || AIFGNJFOFMG.height != num4))
				{
					RenderTexture.ReleaseTemporary(AIFGNJFOFMG);
					AIFGNJFOFMG = RenderTexture.GetTemporary(num3, num4, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
					AIFGNJFOFMG.name = "PIDI_REFDEPTH" + ((MJLGDEDMFMM.cameraType == CameraType.SceneView) ? "SCENE" : "GAME");
					if (!BNFEMEIIJBN.Contains(AIFGNJFOFMG))
					{
						BNFEMEIIJBN.Add(AIFGNJFOFMG);
					}
				}
				else if (!AIFGNJFOFMG)
				{
					AIFGNJFOFMG = RenderTexture.GetTemporary(num3, num4, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
					AIFGNJFOFMG.name = "PIDI_REFDEPTH" + ((MJLGDEDMFMM.cameraType == CameraType.SceneView) ? "SCENE" : "GAME");
					if (!BNFEMEIIJBN.Contains(AIFGNJFOFMG))
					{
						BNFEMEIIJBN.Add(AIFGNJFOFMG);
					}
				}
			}
			internalReflectionRenderer.refCamera.targetTexture = FJFJNCKBDHI;
			internalReflectionRenderer.refCamera.backgroundColor = Color.green;
			internalReflectionRenderer.refCamera.clearFlags = CameraClearFlags.Color;
			Shader.SetGlobalVector("_Planar3DepthPlaneOrigin", new Vector4(transform.position.x, transform.position.y, transform.position.z));
			Shader.SetGlobalVector("_Planar3DepthPlaneNormal", -new Vector4(transform.up.x, transform.up.y, transform.up.z));
			internalReflectionRenderer.refCamera.renderingPath = RenderingPath.Forward;
			internalReflectionRenderer.refCamera.RenderWithShader(internalDepthShader, "");
		}
		QualitySettings.shadowDistance = shadowDistance;
	}

	public void ACIJPDOKMFH(ScriptableRenderContext BAKPPOEFBLM, Camera[] DANLNLLHHCE)
	{
		castersActive = false;
	}

	public void OnDisable()
	{
		foreach (RenderTexture item in BNFEMEIIJBN)
		{
			RenderTexture.ReleaseTemporary(item);
		}
		if (SRPMode)
		{
			RenderPipelineManager.beginCameraRendering -= ADGGPGMAGBL;
			RenderPipelineManager.beginCameraRendering -= DIGECMBNAOP;
			RenderPipelineManager.endFrameRendering -= ACIJPDOKMFH;
		}
		else
		{
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(GCABLDMIGOC));
		}
		Camera[] array = Resources.FindObjectsOfTypeAll<Camera>();
		foreach (Camera camera in array)
		{
			if (camera.name.Contains("PLANAR3_"))
			{
				if ((bool)camera.targetTexture && BNFEMEIIJBN.Contains(camera.targetTexture))
				{
					RenderTexture.ReleaseTemporary(camera.targetTexture);
				}
				UnityEngine.Object.DestroyImmediate(camera.gameObject);
			}
		}
		gameReflectors.Clear();
	}
}
