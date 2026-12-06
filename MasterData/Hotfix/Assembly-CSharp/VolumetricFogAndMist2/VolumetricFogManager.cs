using UnityEngine;

namespace VolumetricFogAndMist2;

[ExecuteInEditMode]
public class VolumetricFogManager : MonoBehaviour, KPCJLHENEFD
{
	private static PointLightManager NBGMPCAPJNC;

	private static FogVoidManager GCLDLFMCMKA;

	private static VolumetricFogManager HIBKCGELMJI;

	public Camera mainCamera;

	public Light sun;

	[Tooltip("Layer to be used for fog elements. This layer will be excluded from the depth pre-pass.")]
	public int fogLayer = 1;

	[Tooltip("Flip depth texture. Use only as a workaround to a bug in URP if the depth shows inverted in GameView. Alternatively you can enable MSAA or HDR instead of using this option.")]
	public bool flipDepthTexture;

	[Tooltip("Optionally specify which transparent layers must be included in the depth prepass. Use only to avoid fog clipping with certain transparent objects.")]
	public LayerMask includeTransparent;

	private const string DKILNKANANA = "VF2_FLIP_DEPTH_TEXTURE";

	public string PDDJFJDOAEA => "Volumetric Fog Manager";

	public static VolumetricFogManager BJNGHCLFJAL
	{
		get
		{
			if (HIBKCGELMJI == null)
			{
				HIBKCGELMJI = KHGGJBKEJJI.CKANIEMCLPM();
			}
			return HIBKCGELMJI;
		}
	}

	public static PointLightManager MKOOGLFHKDA
	{
		get
		{
			KHGGJBKEJJI.OCJFCPJKBLE(ref NBGMPCAPJNC);
			return NBGMPCAPJNC;
		}
	}

	public static FogVoidManager MCIEHMMMABF
	{
		get
		{
			KHGGJBKEJJI.OCJFCPJKBLE(ref GCLDLFMCMKA);
			return GCLDLFMCMKA;
		}
	}

	public static GameObject CLCBMCFOOHG(string LOFOELMBDBM)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load<GameObject>("Prefabs/FogVolume2D"));
		gameObject.name = LOFOELMBDBM;
		return gameObject;
	}

	private void OnEnable()
	{
		KFHJEPCOLHP();
		IPOBOKFDCAP();
		GNHCGFHNAKF();
		KHGGJBKEJJI.OCJFCPJKBLE(ref NBGMPCAPJNC);
		KHGGJBKEJJI.OCJFCPJKBLE(ref GCLDLFMCMKA);
	}

	private void GNHCGFHNAKF()
	{
		Shader.SetGlobalInt("VF2_FLIP_DEPTH_TEXTURE", flipDepthTexture ? 1 : 0);
		DepthRenderPrePassFeature.HLKFFOOBNMD.BJEEFAMCJLI = (int)includeTransparent & ~(1 << fogLayer);
	}

	private void IPOBOKFDCAP()
	{
		Light[] array = Object.FindObjectsOfType<Light>();
		foreach (Light light in array)
		{
			if (light.type == LightType.Directional)
			{
				if (sun == null)
				{
					sun = light;
				}
				break;
			}
		}
	}

	private void KFHJEPCOLHP()
	{
		KHGGJBKEJJI.IKPGOGHDLEI(ref mainCamera);
		if (mainCamera != null)
		{
			mainCamera.depthTextureMode |= DepthTextureMode.Depth;
		}
	}

	public static GameObject FKDGLAHOANL(string LOFOELMBDBM)
	{
		return new GameObject(LOFOELMBDBM, typeof(FogVoid));
	}

	private void OnValidate()
	{
		GNHCGFHNAKF();
	}
}
