using System.Runtime.CompilerServices;
using UnityEngine;

namespace VLB;

[RequireComponent(typeof(VolumetricLightBeam))]
[HelpURL("http://saladgamer.com/vlb-doc/comp-dustparticles/")]
[ExecuteInEditMode]
[DisallowMultipleComponent]
public class VolumetricDustParticles : MonoBehaviour
{
	public enum GJOEMPLONPA
	{
		Beam,
		Random
	}

	[Range(0f, 1f)]
	public float alpha = 0.5f;

	[Range(0.0001f, 0.1f)]
	public float size = 0.01f;

	public GJOEMPLONPA direction = GJOEMPLONPA.Random;

	public float speed = 0.03f;

	public float density = 5f;

	[Range(0f, 1f)]
	public float spawnMinDistance;

	[Range(0f, 1f)]
	public float spawnMaxDistance = 0.7f;

	public bool cullingEnabled = true;

	public float cullingMaxDistance = 10f;

	[CompilerGenerated]
	private bool KMCGEBGKEGH__BackingField;

	public static bool isFeatureSupported = true;

	private ParticleSystem CECADHGKNCD;

	private ParticleSystemRenderer GAPKEDHOJMF;

	private static bool HPMNMPMKJAI = true;

	private static Camera EMLCLOKOBKL = null;

	private VolumetricLightBeam CPNPMCFGFCP;

	public bool KAFBFGCDGCD
	{
		[CompilerGenerated]
		get
		{
			return KMCGEBGKEGH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KMCGEBGKEGH__BackingField = value;
		}
	}

	public bool IEFBELCAAFI => CECADHGKNCD;

	public int DEGJJOIKHOP
	{
		get
		{
			if (!CECADHGKNCD)
			{
				return 0;
			}
			return CECADHGKNCD.particleCount;
		}
	}

	public int NIFEGHBKBGG
	{
		get
		{
			if (!CECADHGKNCD)
			{
				return 0;
			}
			return CECADHGKNCD.main.maxParticles;
		}
	}

	public Camera NKAPEHMHMDB
	{
		get
		{
			if (!EMLCLOKOBKL)
			{
				EMLCLOKOBKL = Camera.main;
				if (!EMLCLOKOBKL && !HPMNMPMKJAI)
				{
					Debug.LogErrorFormat(gameObject, "In order to use 'VolumetricDustParticles' culling, you must have a MainCamera defined in your scene.");
					HPMNMPMKJAI = true;
				}
			}
			return EMLCLOKOBKL;
		}
	}

	private void OnDestroy()
	{
		if ((bool)CECADHGKNCD)
		{
			Object.DestroyImmediate(CECADHGKNCD.gameObject);
		}
		CECADHGKNCD = null;
	}

	private void OnDisable()
	{
		if ((bool)CECADHGKNCD)
		{
			CECADHGKNCD.gameObject.SetActive(value: false);
		}
	}

	private void PHJDMDBPCPI()
	{
		if ((bool)CECADHGKNCD)
		{
			CECADHGKNCD.gameObject.SetActive(value: true);
			IKLCABPBAIN();
			CECADHGKNCD.Play(withChildren: true);
		}
	}

	private void AHMJKLPKKJM()
	{
		ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		for (int num = componentsInChildren.Length - 1; num >= 0; num--)
		{
			Object.DestroyImmediate(componentsInChildren[num].gameObject);
		}
		CECADHGKNCD = Config.Instance.GELMJOOFDFP();
		if ((bool)CECADHGKNCD)
		{
			CECADHGKNCD.transform.SetParent(transform, worldPositionStays: false);
			GAPKEDHOJMF = CECADHGKNCD.GetComponent<ParticleSystemRenderer>();
		}
	}

	private void Update()
	{
		if (Application.isPlaying)
		{
			AMOIDLJIAOB();
		}
		IKLCABPBAIN();
	}

	private void IKLCABPBAIN()
	{
		if (!CECADHGKNCD || !CECADHGKNCD.gameObject.activeSelf)
		{
			return;
		}
		float t = Mathf.Clamp01(1f - CPNPMCFGFCP.fresnelPow / 10f);
		if (spawnMinDistance > spawnMaxDistance)
		{
			FFEBOCDKDKG.DFJMDGNEMKD(ref spawnMinDistance, ref spawnMaxDistance);
		}
		float num = CPNPMCFGFCP.fallOffEnd * (spawnMaxDistance - spawnMinDistance);
		float num2 = num * density;
		int maxParticles = (int)(num2 * 4f);
		ParticleSystem.MainModule main = CECADHGKNCD.main;
		ParticleSystem.MinMaxCurve startLifetime = main.startLifetime;
		startLifetime.mode = ParticleSystemCurveMode.TwoConstants;
		startLifetime.constantMin = 4f;
		startLifetime.constantMax = 6f;
		main.startLifetime = startLifetime;
		ParticleSystem.MinMaxCurve startSize = main.startSize;
		startSize.mode = ParticleSystemCurveMode.TwoConstants;
		startSize.constantMin = size * 0.9f;
		startSize.constantMax = size * 1.1f;
		main.startSize = startSize;
		ParticleSystem.MinMaxGradient startColor = main.startColor;
		if (CPNPMCFGFCP.colorMode == GLKDBCEMKOD.Flat)
		{
			startColor.mode = ParticleSystemGradientMode.Color;
			Color color = CPNPMCFGFCP.color;
			color.a *= alpha;
			startColor.color = color;
		}
		else
		{
			startColor.mode = ParticleSystemGradientMode.Gradient;
			Gradient colorGradient = CPNPMCFGFCP.colorGradient;
			GradientColorKey[] colorKeys = colorGradient.colorKeys;
			GradientAlphaKey[] alphaKeys = colorGradient.alphaKeys;
			for (int i = 0; i < alphaKeys.Length; i++)
			{
				alphaKeys[i].alpha *= alpha;
			}
			Gradient gradient = new Gradient();
			gradient.SetKeys(colorKeys, alphaKeys);
			startColor.gradient = gradient;
		}
		main.startColor = startColor;
		ParticleSystem.MinMaxCurve startSpeed = main.startSpeed;
		startSpeed.constant = speed;
		main.startSpeed = startSpeed;
		main.maxParticles = maxParticles;
		ParticleSystem.ShapeModule shape = CECADHGKNCD.shape;
		shape.shapeType = ParticleSystemShapeType.ConeVolume;
		float num3 = CPNPMCFGFCP.HPIEDBKLIGL * Mathf.Lerp(0.7f, 1f, t);
		shape.angle = num3 * 0.5f;
		float a = CPNPMCFGFCP.coneRadiusStart * Mathf.Lerp(0.3f, 1f, t);
		float b = FFEBOCDKDKG.FFIDBBAMBID(CPNPMCFGFCP.fallOffEnd, num3);
		shape.radius = Mathf.Lerp(a, b, spawnMinDistance);
		shape.length = num;
		shape.position = new Vector3(0f, 0f, CPNPMCFGFCP.fallOffEnd * spawnMinDistance);
		shape.arc = 360f;
		shape.randomDirectionAmount = ((direction == GJOEMPLONPA.Random) ? 1f : 0f);
		ParticleSystem.EmissionModule emission = CECADHGKNCD.emission;
		ParticleSystem.MinMaxCurve rateOverTime = emission.rateOverTime;
		rateOverTime.constant = num2;
		emission.rateOverTime = rateOverTime;
		if ((bool)GAPKEDHOJMF)
		{
			GAPKEDHOJMF.sortingLayerID = CPNPMCFGFCP.NIKLIKPEOJH;
			GAPKEDHOJMF.sortingOrder = CPNPMCFGFCP.CJGPGBEDFBF;
		}
	}

	private void AMOIDLJIAOB()
	{
		if (!CECADHGKNCD)
		{
			return;
		}
		bool flag = true;
		if ((cullingEnabled || CPNPMCFGFCP.MFOMGEGLAJK) && CPNPMCFGFCP.JHOAKHIMBCE)
		{
			if ((bool)NKAPEHMHMDB)
			{
				float num = cullingMaxDistance;
				if (CPNPMCFGFCP.MFOMGEGLAJK)
				{
					num = Mathf.Min(num, CPNPMCFGFCP.FBBNLHOCPLF);
				}
				float num2 = num * num;
				flag = CPNPMCFGFCP.DFADCJIPDON.SqrDistance(NKAPEHMHMDB.transform.position) <= num2;
			}
			else
			{
				cullingEnabled = false;
			}
		}
		if (CECADHGKNCD.gameObject.activeSelf != flag)
		{
			CECADHGKNCD.gameObject.SetActive(flag);
			KAFBFGCDGCD = !flag;
		}
		if (flag && !CECADHGKNCD.isPlaying)
		{
			CECADHGKNCD.Play();
		}
	}

	private void Start()
	{
		KAFBFGCDGCD = false;
		CPNPMCFGFCP = GetComponent<VolumetricLightBeam>();
		AHMJKLPKKJM();
		PHJDMDBPCPI();
	}

	private void OnEnable()
	{
		PHJDMDBPCPI();
	}
}
