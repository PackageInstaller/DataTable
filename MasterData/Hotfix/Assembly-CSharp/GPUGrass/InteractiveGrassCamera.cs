using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GPUGrass;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class InteractiveGrassCamera : MonoBehaviour
{
	public Transform followTarget;

	public float cameraSize = 18f;

	public LayerMask layerMask = 8388608;

	public float grassWindStrength = 0.2f;

	public float grassWindFrequency = 0.03f;

	public bool enableInteractiveGrassOnAwake;

	public const int INTERACITVE_GRASS_QUAD_MASK = 8388608;

	private Camera IGDNDKGPKKB;

	private RenderTexture BKEHGBPFIBB;

	public static readonly int _InteractiveGrassRTPropId = Shader.PropertyToID("_InteractiveGrassRT");

	public static readonly int _InteractiveGrassCameraParamsPropId = Shader.PropertyToID("_InteractiveGrassCameraParams");

	public static readonly int _InteractiveGrassCameraEnabledPropId = Shader.PropertyToID("_InteractiveGrassCameraEnabled");

	public static readonly int _InteractiveGrassWindStrengthPropId = Shader.PropertyToID("_InteractiveGrassWindStrength");

	public static readonly int _InteractiveGrassWindFrequencyPropId = Shader.PropertyToID("_InteractiveGrassWindFrequency");

	public void NMBHDNFJGPC(bool DOPNDNCHIAB)
	{
		if (IGDNDKGPKKB != null)
		{
			IGDNDKGPKKB.enabled = DOPNDNCHIAB;
		}
		Shader.SetGlobalFloat(_InteractiveGrassCameraEnabledPropId, DOPNDNCHIAB ? 1 : 0);
	}

	private void NBJNFGFPOKO()
	{
		if (BKEHGBPFIBB != null)
		{
			if (IGDNDKGPKKB != null)
			{
				IGDNDKGPKKB.targetTexture = null;
			}
			RenderTexture.ReleaseTemporary(BKEHGBPFIBB);
		}
	}

	private void Awake()
	{
		IGDNDKGPKKB = GetComponent<Camera>();
		EANLPELADMO();
	}

	public void EANLPELADMO()
	{
		IGDNDKGPKKB.backgroundColor = new Color(0f, 0f, 0f, 0f).gamma;
		IGDNDKGPKKB.clearFlags = CameraClearFlags.Color;
		IGDNDKGPKKB.orthographic = true;
		IGDNDKGPKKB.orthographicSize = cameraSize;
		IGDNDKGPKKB.transform.up = Vector3.forward;
		IGDNDKGPKKB.aspect = 1f;
		IGDNDKGPKKB.depthTextureMode = DepthTextureMode.None;
		IGDNDKGPKKB.useOcclusionCulling = false;
		IGDNDKGPKKB.nearClipPlane = 0.1f;
		IGDNDKGPKKB.farClipPlane = cameraSize * 4f;
		IGDNDKGPKKB.allowHDR = false;
		IGDNDKGPKKB.allowMSAA = false;
		IGDNDKGPKKB.depth = -20f;
		IGDNDKGPKKB.cullingMask = layerMask;
		UniversalAdditionalCameraData universalAdditionalCameraData = IGDNDKGPKKB.GetUniversalAdditionalCameraData();
		if (universalAdditionalCameraData != null)
		{
			universalAdditionalCameraData.renderShadows = false;
			universalAdditionalCameraData.SetRenderer(10);
			universalAdditionalCameraData.requiresDepthTexture = false;
			universalAdditionalCameraData.requiresColorTexture = false;
		}
		NBJNFGFPOKO();
		BKEHGBPFIBB = RenderTexture.GetTemporary(256, 256, 0, RenderTextureFormat.ARGB32);
		BKEHGBPFIBB.filterMode = FilterMode.Bilinear;
		BKEHGBPFIBB.name = "_InteractiveGrassRT";
		IGDNDKGPKKB.targetTexture = BKEHGBPFIBB;
		Shader.SetGlobalTexture(_InteractiveGrassRTPropId, BKEHGBPFIBB);
		NMBHDNFJGPC(PDCFIGGCOMI.IMEHFOJFKKB.FPJGNJCNGGO() || enableInteractiveGrassOnAwake);
	}

	private void OnDestroy()
	{
		NMBHDNFJGPC(DOPNDNCHIAB: false);
		NBJNFGFPOKO();
	}

	private void Update()
	{
		if (followTarget != null)
		{
			Vector3 position = followTarget.transform.position;
			position.y += cameraSize * 2f;
			transform.position = position;
		}
		Shader.SetGlobalVector(_InteractiveGrassCameraParamsPropId, new Vector3(transform.position.x, cameraSize, transform.position.z));
		Shader.SetGlobalFloat(_InteractiveGrassWindStrengthPropId, grassWindStrength);
		Shader.SetGlobalFloat(_InteractiveGrassWindFrequencyPropId, grassWindFrequency);
	}
}
