using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Serialization;

namespace VLB;

[HelpURL("http://saladgamer.com/vlb-doc/config/")]
public class Config : ScriptableObject
{
	public bool geometryOverrideLayer = true;

	public int geometryLayerID = 1;

	public string geometryTag = "Untagged";

	public int geometryRenderQueue = 3000;

	public GLLPAKFNDAG renderPipeline;

	[Obsolete("Use 'renderingMode' instead")]
	public bool forceSinglePass;

	public KJJJHADPOKE renderingMode;

	[LCGKBPBDANI]
	[SerializeField]
	private Shader beamShader1Pass;

	[SerializeField]
	[FormerlySerializedAs("beamShader")]
	[FormerlySerializedAs("BeamShader")]
	[LCGKBPBDANI]
	private Shader beamShader2Pass;

	[SerializeField]
	[LCGKBPBDANI]
	private Shader beamShaderSRP;

	public int sharedMeshSides = 24;

	public int sharedMeshSegments = 5;

	[Range(0.01f, 2f)]
	public float globalNoiseScale = 0.5f;

	public Vector3 globalNoiseVelocity = CMMJLJNNANI.AEHCBMMDLHN;

	public string fadeOutCameraTag = "MainCamera";

	[LCGKBPBDANI]
	public TextAsset noise3DData;

	public int noise3DSize = 64;

	[LCGKBPBDANI]
	public ParticleSystem dustParticlesPrefab;

	[SerializeField]
	private int pluginVersion = -1;

	private Transform m_CachedFadeOutCamera;

	private const string kAssetName = "Config";

	private static Config m_Instance;

	public static ConfigOverride foundOverride;

	public KJJJHADPOKE actualRenderingMode
	{
		get
		{
			_ = renderingMode;
			_ = 2;
			return renderingMode;
		}
	}

	public bool useSinglePassShader => actualRenderingMode != KJJJHADPOKE.MultiPass;

	public Shader beamShader
	{
		get
		{
			if (BHAIONDDFJA(renderPipeline))
			{
				return beamShaderSRP;
			}
			if (!useSinglePassShader)
			{
				return beamShader2Pass;
			}
			return beamShader1Pass;
		}
	}

	public Vector4 globalNoiseParam => new Vector4(globalNoiseVelocity.x, globalNoiseVelocity.y, globalNoiseVelocity.z, globalNoiseScale);

	public Transform fadeOutCameraTransform
	{
		get
		{
			if (m_CachedFadeOutCamera == null)
			{
				IBAHNCFEFPO();
			}
			return m_CachedFadeOutCamera;
		}
	}

	public static Config Instance => EEHDNOKMDPB(NGAHNPPFIHB: true);

	public void IBAHNCFEFPO()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag(fadeOutCameraTag);
		if ((bool)gameObject)
		{
			m_CachedFadeOutCamera = gameObject.transform;
		}
	}

	public void IJPHCOHABDC()
	{
		beamShader1Pass = Shader.Find("Hidden/VolumetricLightBeam1Pass");
		beamShader2Pass = Shader.Find("Hidden/VolumetricLightBeam2Pass");
		beamShaderSRP = Shader.Find("Hidden/VolumetricLightBeamSRP");
		noise3DData = Singleton<JIHMNDGPNMF>.Instance.AAIMHEABHJA<TextAsset>("Noise3D_64x64x64.bytes");
		noise3DSize = 64;
		dustParticlesPrefab = Singleton<JIHMNDGPNMF>.Instance.AAIMHEABHJA<ParticleSystem>("DustParticles.prefab");
	}

	public ParticleSystem GELMJOOFDFP()
	{
		if (!dustParticlesPrefab)
		{
			if (Application.isPlaying)
			{
				Debug.LogError("Failed to instantiate VolumetricDustParticles prefab.");
			}
			return null;
		}
		ParticleSystem particleSystem = UnityEngine.Object.Instantiate(dustParticlesPrefab);
		particleSystem.useAutoRandomSeed = false;
		particleSystem.name = "Dust Particles";
		particleSystem.gameObject.hideFlags = CMMJLJNNANI.BKNPEPNPAHK;
		particleSystem.gameObject.SetActive(value: true);
		return particleSystem;
	}

	private void OnEnable()
	{
		AGIIOFEPJJB(pluginVersion, 1764);
		pluginVersion = 1764;
	}

	private void AGIIOFEPJJB(int GMPDMMDLPFK, int HLBGOCDNLKC)
	{
		if (GMPDMMDLPFK != HLBGOCDNLKC)
		{
			if (GMPDMMDLPFK < 1600)
			{
				renderingMode = (forceSinglePass ? KJJJHADPOKE.SinglePass : KJJJHADPOKE.MultiPass);
			}
			if (GMPDMMDLPFK < 1760)
			{
				beamShaderSRP = Shader.Find("Hidden/VolumetricLightBeamSRP");
			}
			FFEBOCDKDKG.OILLNKOEMEJ(this);
		}
	}

	[RuntimeInitializeOnLoadMethod]
	private static void OnStartup()
	{
		Instance.m_CachedFadeOutCamera = null;
		LIBGHMNFHAE(Instance.renderPipeline);
	}

	public static void LIBGHMNFHAE(GLLPAKFNDAG NJGEJMNDNJG)
	{
		bool dOPNDNCHIAB = BHAIONDDFJA(NJGEJMNDNJG);
		FFEBOCDKDKG.ECFNCCOFLDJ("VLB_SRP_API", dOPNDNCHIAB);
	}

	private static bool BHAIONDDFJA(GLLPAKFNDAG NJGEJMNDNJG)
	{
		if (BeamGeometry.MKEOFFKIOBN)
		{
			return NJGEJMNDNJG == GLLPAKFNDAG.SRP_4_0_0_or_higher;
		}
		return false;
	}

	private static Config EEHDNOKMDPB(bool NGAHNPPFIHB)
	{
		if (m_Instance == null)
		{
			if (foundOverride == null)
			{
				foundOverride = Singleton<JIHMNDGPNMF>.Instance.AAIMHEABHJA<ConfigOverride>("VLBConfigOverride.asset");
			}
			if ((bool)foundOverride)
			{
				m_Instance = foundOverride;
			}
			else
			{
				m_Instance = Singleton<JIHMNDGPNMF>.Instance.AAIMHEABHJA<Config>("Config.asset");
			}
		}
		return m_Instance;
	}

	public void GGMBBFPLMHH()
	{
		IJPHCOHABDC();
		geometryOverrideLayer = true;
		geometryLayerID = 1;
		geometryTag = "Untagged";
		geometryRenderQueue = 3000;
		sharedMeshSides = 24;
		sharedMeshSegments = 5;
		globalNoiseScale = 0.5f;
		globalNoiseVelocity = CMMJLJNNANI.AEHCBMMDLHN;
		renderPipeline = GLLPAKFNDAG.BuiltIn;
		renderingMode = KJJJHADPOKE.MultiPass;
	}
}
