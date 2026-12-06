using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
public class PlayerCharacterShadowController : MonoBehaviour
{
	[CompilerGenerated]
	private static PlayerCharacterShadowController KFKIOLNFPPE__BackingField;

	[Header("Runtime")]
	public bool enablePlayerShadow = true;

	public bool removeFromMainLightShadowMap = true;

	[Tooltip("Deprecated compatibility data. DarKov no longer creates a runtime Unity Light.")]
	public BFMFMLOHCKO darKovRuntimeLightType;

	[Tooltip("Deprecated compatibility data. DarKov no longer creates a runtime Unity Light.")]
	[Min(0f)]
	public float darKovLightMaxRadius = 6f;

	[Min(0f)]
	[Tooltip("Deprecated compatibility data. DarKov no longer creates a runtime Unity Light.")]
	public float darKovLightHeightOffset = 2f;

	[Min(0f)]
	[Tooltip("Deprecated compatibility data. DarKov no longer creates a runtime Unity Light.")]
	public float darKovSpotLightHorizontalOffset = 1f;

	[Tooltip("Deprecated compatibility data. DarKov no longer creates a runtime Unity Light.")]
	public float darKovSpotLightVerticalOffset = 4f;

	[Range(1f, 89f)]
	[Tooltip("Deprecated compatibility data. DarKov no longer creates a runtime Unity Light.")]
	public float darKovSpotLightPitch = 45f;

	[Tooltip("Follow the independent Player Lighting Region state. Enabled by default.")]
	[FormerlySerializedAs("enableIndoorOcclusionFollow")]
	[FormerlySerializedAs("enableIndoorDetection")]
	public bool enableIndoorRegionFollow = true;

	[Header("Indoor Shadow")]
	public Vector3 outdoorShadowDirection = new Vector3(-0.35f, -1f, -0.35f);

	[Range(1f, 89f)]
	public float indoorShadowPitch = 35f;

	[HideInInspector]
	[Range(0f, 1f)]
	public float indoorMinAtten = 0.8f;

	[Header("Player Local Brightness")]
	public bool enableLocalBrightness = true;

	public Vector3 localBrightnessCenterOffset = new Vector3(0f, 0f, 2f);

	[Min(0f)]
	public float localBrightnessRadius = 3.5f;

	[Min(0f)]
	public float localBrightnessEdgeFeather = 4f;

	[Range(-4f, 4f)]
	public float localBrightnessExposure = 1.68f;

	[ColorUsage(false, true)]
	public Color localBrightnessTint = Color.white;

	[Range(0f, 1f)]
	public float localBrightnessHighlightProtection = 0.5f;

	[Header("Projection")]
	public LIAIHHNALDJ projectionMode;

	public NLCBCOBAPED directionSource = NLCBCOBAPED.PointLikeDirection;

	public Vector3 manualDirection = new Vector3(-0.35f, -1f, -0.35f);

	public Transform directionTransform;

	public Transform lightTransform;

	public Transform lookAtTarget;

	public Vector3 targetOffset = Vector3.zero;

	public Vector3 shadowCenterOffset = Vector3.zero;

	[Header("Directional Ortho")]
	[Min(0.1f)]
	public float orthoSize = 2.5f;

	[Min(0.1f)]
	public float orthoDepthRange = 10f;

	[Header("Perspective Point-Like")]
	[Range(1f, 170f)]
	public float perspectiveFov = 55f;

	[Min(0.01f)]
	public float perspectiveNear = 0.05f;

	[Min(0.1f)]
	public float perspectiveFar = 12f;

	[Min(0.1f)]
	public float maxShadowDistance = 12f;

	[Header("Shadow Quality")]
	public int shadowResolution = 512;

	public OCCKHJKOBMP pcfMode = OCCKHJKOBMP.Poisson12;

	[Min(0f)]
	public float pcfRadius = 1f;

	public BBGMCJBCBMG poissonRotationMode = BBGMCJBCBMG.Random;

	[FormerlySerializedAs("nearPcfRadius")]
	[Min(0f)]
	public float contactPcfRadius = 1f;

	[Min(0f)]
	public float farPcfRadius = 15f;

	[FormerlySerializedAs("softEndDistance")]
	[Min(0.001f)]
	public float softnessDistance = 1f;

	public Transform softShadowAnchor;

	public Vector3 softShadowAnchorOffset = Vector3.zero;

	[FormerlySerializedAs("attenuationStrength")]
	[FormerlySerializedAs("outdoorStrength")]
	[Range(0f, 1f)]
	public float playerShadowStrength = 1f;

	[Min(0f)]
	public float depthBias = 0.001f;

	[Min(0f)]
	public float normalBias = 0.001f;

	[Min(0f)]
	public float fadeStartDistance = 8f;

	[Min(0f)]
	public float fadeEndDistance = 12f;

	[Header("Renderer Collection")]
	public bool autoCollectRenderers = true;

	public LayerMask rendererLayerMask = -1;

	public List<Renderer> includeRenderers = new List<Renderer>();

	public List<Renderer> excludeRenderers = new List<Renderer>();

	[Min(0f)]
	public float rendererRefreshInterval = 0.5f;

	[Header("Debug")]
	public bool logCollection;

	public List<Renderer> debugCollectedRenderers = new List<Renderer>();

	public Vector3 debugSoftShadowContactWS;

	public Vector3 debugSoftShadowCastDirWS;

	public Vector4 debugSoftShadowParams;

	[Range(0f, 1f)]
	public float debugIndoorWeight;

	[FormerlySerializedAs("debugIndoorOcclusionTriggered")]
	[FormerlySerializedAs("debugIndoorRayHit")]
	public bool debugIndoorRegionActive;

	public Vector3 debugLocalBrightnessCenterWS;

	public Vector4 debugLocalBrightnessParams;

	private readonly List<Renderer> BKALDFGNOGO = new List<Renderer>();

	private readonly Dictionary<Renderer, ShadowCastingMode> NGBHOLDKHPA = new Dictionary<Renderer, ShadowCastingMode>();

	private bool KLMOFGMKOOD = true;

	private float CBAKCOENHBJ;

	private readonly HashSet<Renderer> IIANPMCADNF = new HashSet<Renderer>();

	private readonly List<Renderer> ONMKNELIKPB = new List<Renderer>();

	private readonly List<Material> BPHBOPKPFNF = new List<Material>();

	private readonly Dictionary<Material, bool> NOCOLGAGIKI = new Dictionary<Material, bool>();

	private readonly HashSet<Renderer> KENOACJMPCJ = new HashSet<Renderer>();

	private readonly List<Renderer> AGHBLOEFLMN = new List<Renderer>();

	private NOOABDAJFFL JCGBOGLBMHH;

	private float KEILIOPMFDH;

	private float FCKKJAOEFEA;

	private float LBPLDJLLLNJ;

	private float BHMEDGIPBIN;

	private float HBMLGLKKBNA;

	private float PBCPFPJHOOJ;

	private bool BJJACOMOGEF;

	private bool CLNNJJBFOHA;

	private NOOABDAJFFL HPDEEOBNKDC;

	private uint LICDDBHCKKP;

	private string GLINHCKLGPH = string.Empty;

	public static PlayerCharacterShadowController CLMHKIKNFKA
	{
		[CompilerGenerated]
		get
		{
			return KFKIOLNFPPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFKIOLNFPPE__BackingField = value;
		}
	}

	public IReadOnlyList<Renderer> KOGDDPLFAPL => BKALDFGNOGO;

	public float AAOKNCBCKDF => FCKKJAOEFEA;

	public bool PPHBBFIHKGJ => CLNNJJBFOHA;

	public float CLBJHLMKCFK => Mathf.Clamp01(playerShadowStrength);

	public float LGLPKNNEANO => 1f - Mathf.Clamp01(indoorMinAtten);

	public float AMONJKEMKKC
	{
		get
		{
			return CLBJHLMKCFK;
		}
		set
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5;
			/*Error near IL_0003: Not a type handle*/;
		}
	}

	public float FBMOKCCGOPJ
	{
		get
		{
			return CLBJHLMKCFK;
		}
		set
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5;
			/*Error near IL_0003: Not a type handle*/;
		}
	}

	public float HGPPLGMOEPF
	{
		get
		{
			return LGLPKNNEANO;
		}
		set
		{
			indoorMinAtten = 1f - Mathf.Clamp01(value);
		}
	}

	public float CMDGNPPMFPG => CLBJHLMKCFK;

	public float EBCFMBKJNOJ => Mathf.Clamp01(indoorMinAtten);

	public string POPGCILMOEN => GLINHCKLGPH;

	public bool FOPMHGIFDLM
	{
		get
		{
			if (enableIndoorRegionFollow)
			{
				return KEILIOPMFDH > 0.5f;
			}
			return false;
		}
	}

	public bool PDKLHCAMKDK
	{
		get
		{
			for (int i = 0; i < BKALDFGNOGO.Count; i++)
			{
				if (PHPMCFPNNOP(BKALDFGNOGO.get_Item(i)))
				{
					return true;
				}
			}
			return false;
		}
	}

	public void NGLNMLDDDPF()
	{
		KLMOFGMKOOD = false;
		CBAKCOENHBJ = rendererRefreshInterval;
		BKALDFGNOGO.Clear();
		IIANPMCADNF.Clear();
		if (autoCollectRenderers)
		{
			GetComponentsInChildren(includeInactive: true, ONMKNELIKPB);
			for (int i = 0; i < ONMKNELIKPB.Count; i++)
			{
				HMCDDMJAOIL(ONMKNELIKPB.get_Item(i), IIANPMCADNF);
			}
			ONMKNELIKPB.Clear();
		}
		for (int j = 0; j < includeRenderers.Count; j++)
		{
			HMCDDMJAOIL(includeRenderers.get_Item(j), IIANPMCADNF);
		}
		if (logCollection)
		{
			Debug.LogFormat("[PlayerCharacterShadowController] Collected {0} renderers.", BKALDFGNOGO.Count);
		}
	}

	public void BMNKHHIKGFB()
	{
		debugLocalBrightnessCenterWS = Vector3.zero;
		debugLocalBrightnessParams = Vector4.zero;
	}

	public void PGKFLIACLPL()
	{
		KLMOFGMKOOD = true;
	}

	private void HMCDDMJAOIL(Renderer PIKMELFJMGI, HashSet<Renderer> LGIDOBOFPCG)
	{
		if (KEEBCJMFJDE(PIKMELFJMGI) && LGIDOBOFPCG.Add(PIKMELFJMGI))
		{
			BKALDFGNOGO.Add(PIKMELFJMGI);
		}
	}

	private static bool PHPMCFPNNOP(Renderer PIKMELFJMGI)
	{
		if (PIKMELFJMGI != null && PIKMELFJMGI.enabled)
		{
			return PIKMELFJMGI.gameObject.activeInHierarchy;
		}
		return false;
	}

	public Vector3 KPDJFEKFEII(Vector3 DBMADDMEECD)
	{
		Vector3 vector = Vector3.ProjectOnPlane(DBMADDMEECD, Vector3.up);
		if (vector.sqrMagnitude < 0.0001f)
		{
			return Vector3.zero;
		}
		return vector.normalized;
	}

	private void NIPDFLOJFHC(NOOABDAJFFL.BMGNBCBJJJM DCNCKLOKFJM)
	{
		CLNNJJBFOHA = DCNCKLOKFJM.PPHBBFIHKGJ;
		if (DCNCKLOKFJM.PPHBBFIHKGJ && (HPDEEOBNKDC != JCGBOGLBMHH || LICDDBHCKKP != DCNCKLOKFJM.IFCICHLHMAA))
		{
			playerShadowStrength = Mathf.Clamp01(DCNCKLOKFJM.CLBJHLMKCFK);
			HGPPLGMOEPF = DCNCKLOKFJM.LGLPKNNEANO;
			HPDEEOBNKDC = JCGBOGLBMHH;
			LICDDBHCKKP = DCNCKLOKFJM.IFCICHLHMAA;
		}
		if (!enableIndoorRegionFollow)
		{
			GLINHCKLGPH = string.Empty;
			debugIndoorRegionActive = false;
			return;
		}
		BJJACOMOGEF = true;
		GLINHCKLGPH = (DCNCKLOKFJM.IHLCCMBBFPN ? (DCNCKLOKFJM.JMDOGCNAFMP ?? string.Empty) : string.Empty);
		debugIndoorRegionActive = DCNCKLOKFJM.IHLCCMBBFPN;
		if (DCNCKLOKFJM.IHLCCMBBFPN)
		{
			PBCPFPJHOOJ = DCNCKLOKFJM.KMHNBKJCNOP;
		}
		float num = (DCNCKLOKFJM.IHLCCMBBFPN ? 1f : 0f);
		if (!(Mathf.Abs(KEILIOPMFDH - num) <= 0.0001f))
		{
			float hJMKCLFPFAO = (DCNCKLOKFJM.IHLCCMBBFPN ? DCNCKLOKFJM.KMHNBKJCNOP : PBCPFPJHOOJ);
			OIIHAJEPNNF(DCNCKLOKFJM.IHLCCMBBFPN, hJMKCLFPFAO);
		}
	}

	public void CKIBPKBPLAF(Transform AKGFJPOGHIF, Transform MAFGBGEHLBJ, Transform IEELGIJIDAL)
	{
		enablePlayerShadow = true;
		removeFromMainLightShadowMap = true;
		projectionMode = LIAIHHNALDJ.DirectionalOrtho;
		directionSource = NLCBCOBAPED.TransformForward;
		directionTransform = MAFGBGEHLBJ;
		lightTransform = AKGFJPOGHIF;
		lookAtTarget = IEELGIJIDAL;
		targetOffset = Vector3.zero;
		shadowCenterOffset = Vector3.zero;
		autoCollectRenderers = true;
		NGLNMLDDDPF();
		IJEILGEBNFG();
		if (isActiveAndEnabled)
		{
			CLMHKIKNFKA = this;
		}
	}

	private void LateUpdate()
	{
		if (CLMHKIKNFKA != this)
		{
			CLMHKIKNFKA = this;
		}
		PFJPGHNMEEN(Time.deltaTime);
		CBAKCOENHBJ -= Time.deltaTime;
		if (KLMOFGMKOOD || CBAKCOENHBJ <= 0f)
		{
			NGLNMLDDDPF();
		}
		IJEILGEBNFG();
	}

	private void OIIHAJEPNNF(bool JMJDDDKCOBL, float HJMKCLFPFAO)
	{
		LBPLDJLLLNJ = FCKKJAOEFEA;
		KEILIOPMFDH = (JMJDDDKCOBL ? 1f : 0f);
		BHMEDGIPBIN = 0f;
		HBMLGLKKBNA = Mathf.Max(0f, HJMKCLFPFAO);
		if (HBMLGLKKBNA <= 0.0001f)
		{
			FCKKJAOEFEA = KEILIOPMFDH;
		}
	}

	private void FLMLIEFLNOF(bool OHBHKELOHJF)
	{
		NOOABDAJFFL nOOABDAJFFL = (OHBHKELOHJF ? DMAIBPDOCDD.IIGOBJPAPDM : null);
		if (JCGBOGLBMHH == nOOABDAJFFL)
		{
			return;
		}
		if (JCGBOGLBMHH != null)
		{
			JCGBOGLBMHH.BOMKOAJCDLG -= NIPDFLOJFHC;
		}
		JCGBOGLBMHH = nOOABDAJFFL;
		if (JCGBOGLBMHH != null)
		{
			JCGBOGLBMHH.BOMKOAJCDLG += NIPDFLOJFHC;
			NIPDFLOJFHC(JCGBOGLBMHH.MOJLONEHDOB);
			return;
		}
		CLNNJJBFOHA = false;
		if (OHBHKELOHJF && KEILIOPMFDH > 0f)
		{
			debugIndoorRegionActive = false;
			OIIHAJEPNNF(JMJDDDKCOBL: false, PBCPFPJHOOJ);
		}
	}

	public Vector3 BBJBBNCIICK(Bounds MINHAFJMILO)
	{
		if (softShadowAnchor != null)
		{
			return softShadowAnchor.position + softShadowAnchorOffset;
		}
		Vector3 center = MINHAFJMILO.center;
		center.y = MINHAFJMILO.min.y;
		return center + softShadowAnchorOffset;
	}

	private void DCLJMDEFDFB()
	{
		if (NGBHOLDKHPA.Count == 0)
		{
			return;
		}
		AGHBLOEFLMN.Clear();
		foreach (KeyValuePair<Renderer, ShadowCastingMode> item in NGBHOLDKHPA)
		{
			AGHBLOEFLMN.Add(item.Key);
		}
		for (int i = 0; i < AGHBLOEFLMN.Count; i++)
		{
			CMLLHNBAHFG(AGHBLOEFLMN.get_Item(i));
		}
		NGBHOLDKHPA.Clear();
	}

	public Vector3 JGMPGNNEJCI()
	{
		return IEKGGNINELK().center;
	}

	private bool KEEBCJMFJDE(Renderer PIKMELFJMGI)
	{
		if (PIKMELFJMGI == null)
		{
			return false;
		}
		if (!(PIKMELFJMGI is SkinnedMeshRenderer) && !(PIKMELFJMGI is MeshRenderer))
		{
			return false;
		}
		if (excludeRenderers.Contains(PIKMELFJMGI))
		{
			return false;
		}
		int num = 1 << PIKMELFJMGI.gameObject.layer;
		if ((rendererLayerMask.value & num) == 0)
		{
			return false;
		}
		if (!FGPLDNPBNEA(PIKMELFJMGI))
		{
			return false;
		}
		return true;
	}

	public int BEHJOOJPIML(int HHENFOPAKGD)
	{
		int num = ((shadowResolution > 0) ? shadowResolution : HHENFOPAKGD);
		if (num <= 256)
		{
			return 256;
		}
		if (num <= 512)
		{
			return 512;
		}
		return 1024;
	}

	private void OnEnable()
	{
		CLMHKIKNFKA = this;
		CODNNHOOOKF();
		PFJPGHNMEEN(0f);
		NGLNMLDDDPF();
	}

	public Vector3 IGNGGPLPPGA(Vector3 OEKBDIEELED)
	{
		if (lookAtTarget != null)
		{
			return lookAtTarget.position + targetOffset;
		}
		return OEKBDIEELED + targetOffset;
	}

	private bool FGPLDNPBNEA(Renderer PIKMELFJMGI)
	{
		PIKMELFJMGI.GetSharedMaterials(BPHBOPKPFNF);
		for (int i = 0; i < BPHBOPKPFNF.Count; i++)
		{
			Material material = BPHBOPKPFNF.get_Item(i);
			if (!(material == null))
			{
				if (!NOCOLGAGIKI.TryGetValue(material, out var value))
				{
					value = material.FindPass("ShadowCaster") >= 0;
					NOCOLGAGIKI.set_Item(material, value);
				}
				if (value)
				{
					BPHBOPKPFNF.Clear();
					return true;
				}
			}
		}
		BPHBOPKPFNF.Clear();
		return false;
	}

	public Vector3 IAMBLNBIIGL(Vector3 OEKBDIEELED)
	{
		if (lightTransform != null)
		{
			return lightTransform.position;
		}
		Vector3 vector = JCGGGOMCLJP(null);
		float num = Mathf.Max(0.1f, Mathf.Min(perspectiveFar * 0.5f, maxShadowDistance * 0.5f));
		return OEKBDIEELED - vector * num;
	}

	public void CFMFIIMIMOG(Transform AKGFJPOGHIF, Transform MAFGBGEHLBJ, Transform IEELGIJIDAL)
	{
		if (lightTransform == AKGFJPOGHIF)
		{
			lightTransform = null;
		}
		if (directionTransform == MAFGBGEHLBJ)
		{
			directionTransform = null;
		}
		if (lookAtTarget == IEELGIJIDAL)
		{
			lookAtTarget = null;
		}
	}

	private void OnDisable()
	{
		if (CLMHKIKNFKA == this)
		{
			CLMHKIKNFKA = null;
			PlayerCharacterShadowFeature.ECCBPDGFKOE();
		}
		DCLJMDEFDFB();
		CODNNHOOOKF();
		BMNKHHIKGFB();
		BKALDFGNOGO.Clear();
		debugCollectedRenderers.Clear();
	}

	public void CODNNHOOOKF()
	{
		FLMLIEFLNOF(OHBHKELOHJF: false);
		CLNNJJBFOHA = false;
		FFOOHFPFJJG();
	}

	private void FFOOHFPFJJG()
	{
		BJJACOMOGEF = false;
		KEILIOPMFDH = 0f;
		FCKKJAOEFEA = 0f;
		LBPLDJLLLNJ = 0f;
		BHMEDGIPBIN = 0f;
		HBMLGLKKBNA = 0f;
		PBCPFPJHOOJ = 0f;
		GLINHCKLGPH = string.Empty;
		debugIndoorWeight = 0f;
		debugIndoorRegionActive = false;
	}

	private void PFJPGHNMEEN(float PHLIBECGKMO)
	{
		FLMLIEFLNOF(OHBHKELOHJF: true);
		if (!enableIndoorRegionFollow)
		{
			FFOOHFPFJJG();
			return;
		}
		if (!BJJACOMOGEF && JCGBOGLBMHH != null)
		{
			NIPDFLOJFHC(JCGBOGLBMHH.MOJLONEHDOB);
		}
		if (Mathf.Abs(FCKKJAOEFEA - KEILIOPMFDH) <= 0.0001f)
		{
			FCKKJAOEFEA = KEILIOPMFDH;
			BHMEDGIPBIN = HBMLGLKKBNA;
		}
		else if (HBMLGLKKBNA <= 0.0001f)
		{
			FCKKJAOEFEA = KEILIOPMFDH;
			BHMEDGIPBIN = HBMLGLKKBNA;
		}
		else
		{
			BHMEDGIPBIN += Mathf.Max(0f, PHLIBECGKMO);
			float num = Mathf.Clamp01(BHMEDGIPBIN / HBMLGLKKBNA);
			float t = Mathf.SmoothStep(0f, 1f, num);
			FCKKJAOEFEA = Mathf.Lerp(LBPLDJLLLNJ, KEILIOPMFDH, t);
			if (num >= 1f)
			{
				FCKKJAOEFEA = KEILIOPMFDH;
			}
		}
		FCKKJAOEFEA = Mathf.Clamp01(FCKKJAOEFEA);
		debugIndoorWeight = FCKKJAOEFEA;
	}

	public Bounds IEKGGNINELK()
	{
		bool flag = false;
		Bounds result = new Bounds(transform.position, Vector3.one);
		for (int i = 0; i < BKALDFGNOGO.Count; i++)
		{
			Renderer renderer = BKALDFGNOGO.get_Item(i);
			if (PHPMCFPNNOP(renderer))
			{
				if (!flag)
				{
					result = renderer.bounds;
					flag = true;
				}
				else
				{
					result.Encapsulate(renderer.bounds);
				}
			}
		}
		if (!flag)
		{
			result = new Bounds(transform.position, Vector3.one);
		}
		result.center += shadowCenterOffset;
		return result;
	}

	private void CMLLHNBAHFG(Renderer PIKMELFJMGI)
	{
		if (PIKMELFJMGI != null && NGBHOLDKHPA.TryGetValue(PIKMELFJMGI, out var value))
		{
			PIKMELFJMGI.shadowCastingMode = value;
		}
		if (PIKMELFJMGI != null)
		{
			NGBHOLDKHPA.Remove(PIKMELFJMGI);
		}
	}

	public Vector3 JCGGGOMCLJP(Camera NBKOHMKKJII)
	{
		Vector3 vector = JGMPGNNEJCI();
		Vector3 vector2 = manualDirection;
		switch (directionSource)
		{
		case NLCBCOBAPED.TransformForward:
			if (directionTransform != null)
			{
				vector2 = directionTransform.forward;
			}
			break;
		case NLCBCOBAPED.PointLikeDirection:
			if (lightTransform != null)
			{
				vector2 = vector - lightTransform.position;
			}
			break;
		case NLCBCOBAPED.CameraRelative:
			if (NBKOHMKKJII != null)
			{
				vector2 = NBKOHMKKJII.transform.rotation * manualDirection;
			}
			break;
		}
		if (vector2.sqrMagnitude < 0.0001f)
		{
			vector2 = Vector3.down;
		}
		return vector2.normalized;
	}

	private void IJEILGEBNFG()
	{
		if (!removeFromMainLightShadowMap || !enablePlayerShadow)
		{
			DCLJMDEFDFB();
			return;
		}
		KENOACJMPCJ.Clear();
		for (int i = 0; i < BKALDFGNOGO.Count; i++)
		{
			if (BKALDFGNOGO.get_Item(i) != null)
			{
				KENOACJMPCJ.Add(BKALDFGNOGO.get_Item(i));
			}
		}
		AGHBLOEFLMN.Clear();
		foreach (KeyValuePair<Renderer, ShadowCastingMode> item in NGBHOLDKHPA)
		{
			if (item.Key == null || !KENOACJMPCJ.Contains(item.Key))
			{
				AGHBLOEFLMN.Add(item.Key);
			}
		}
		for (int j = 0; j < AGHBLOEFLMN.Count; j++)
		{
			CMLLHNBAHFG(AGHBLOEFLMN.get_Item(j));
		}
		for (int k = 0; k < BKALDFGNOGO.Count; k++)
		{
			Renderer renderer = BKALDFGNOGO.get_Item(k);
			if (!(renderer == null))
			{
				if (!NGBHOLDKHPA.ContainsKey(renderer))
				{
					NGBHOLDKHPA.Add(renderer, renderer.shadowCastingMode);
				}
				if (renderer.shadowCastingMode != ShadowCastingMode.Off)
				{
					renderer.shadowCastingMode = ShadowCastingMode.Off;
				}
			}
		}
	}

	public void AHJILFGCABC()
	{
		DCLJMDEFDFB();
	}
}
