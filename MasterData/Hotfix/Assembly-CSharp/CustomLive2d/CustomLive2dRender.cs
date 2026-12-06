using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace CustomLive2d;

[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CustomLive2dRender : MonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	private int _localSortingOrder;

	[SerializeField]
	[HideInInspector]
	private Color _color = Color.white;

	[HideInInspector]
	[SerializeField]
	private Texture2D _mainTexture;

	[CompilerGenerated]
	private Mesh GFOMHENPFKE__BackingField;

	private MeshFilter FJFJAOFCPHN;

	private MeshRenderer KHGBLHKHELF;

	[SerializeField]
	public int RenderIndex;

	[SerializeField]
	private BPMNBNLGEMC _sortingMode;

	[HideInInspector]
	[SerializeField]
	private int _sortingOrder;

	[SerializeField]
	[HideInInspector]
	private int _renderOrder;

	[SerializeField]
	[HideInInspector]
	private float _depthOffset = 1E-05f;

	[SerializeField]
	[HideInInspector]
	private float _opacity;

	[CompilerGenerated]
	private Color[] BKHPNDLPAMI__BackingField;

	private Material PIPFJNEBDHM;

	private Material IGOMIBMHPKG;

	private static MaterialPropertyBlock POCNIKEPPFG;

	private bool KONGEAJOOLH;

	private bool GHCNAPHHFJE;

	private GKKGDDHLDJD LCBDBNNDPCJ;

	private GKKGDDHLDJD OBILDGHDIPB;

	private GKKGDDHLDJD LPAJKKMCOBI;

	private GKKGDDHLDJD FKJBDPPGEHF;

	private bool ELIDOCPCJOP;

	private float LKENKNGLMFH;

	private Vector2[] KONGFJNMAPA;

	private Vector2[] NFOAFFFJHKI;

	private Vector2[] ODHMKFHHBAD;

	private Vector2[] KBMDLNHAFAM;

	[NonSerialized]
	private Vector3[] HDEOFKLMKAJ;

	private bool FPHOEIEJAKH;

	public int ALCLLEKKDJD
	{
		get
		{
			return _localSortingOrder;
		}
		set
		{
			if (value != _localSortingOrder)
			{
				_localSortingOrder = value;
				HFHCFIBHBEI();
			}
		}
	}

	public Color LFPLAOOIIHC
	{
		get
		{
			return _color;
		}
		set
		{
			if (!(value == _color))
			{
				_color = value;
				BGMHFACEPII();
			}
		}
	}

	public Material IEDCOHHHLFK
	{
		get
		{
			return BGPKOKAPLMK.material;
		}
		set
		{
			BGPKOKAPLMK.material = value;
		}
	}

	public Texture2D LIOBPLBCILC
	{
		get
		{
			return _mainTexture;
		}
		set
		{
			if (!(value == _mainTexture) || !(_mainTexture != null))
			{
				_mainTexture = ((value != null) ? value : Texture2D.whiteTexture);
				EKIGDNDOMHF();
			}
		}
	}

	public Mesh CKLOPAMBPEE
	{
		[CompilerGenerated]
		get
		{
			return GFOMHENPFKE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GFOMHENPFKE__BackingField = value;
		}
	}

	public MeshFilter AOLKAHKOOFG => FJFJAOFCPHN;

	public MeshRenderer BGPKOKAPLMK
	{
		get
		{
			if (KHGBLHKHELF == null)
			{
				KHGBLHKHELF = GetComponent<MeshRenderer>();
			}
			return KHGBLHKHELF;
		}
	}

	public BPMNBNLGEMC NOFLGMNDGJN
	{
		get
		{
			return _sortingMode;
		}
		set
		{
			_sortingMode = value;
		}
	}

	private int GGGMNGFNPJH
	{
		get
		{
			return _sortingOrder;
		}
		set
		{
			_sortingOrder = value;
		}
	}

	public int DGCDJNJGJAC
	{
		get
		{
			return _renderOrder;
		}
		set
		{
			_renderOrder = value;
		}
	}

	private float ELAHPNLBCDO
	{
		get
		{
			return _depthOffset;
		}
		set
		{
			_depthOffset = value;
		}
	}

	public float KMMKDFGCGLI
	{
		get
		{
			return _opacity;
		}
		set
		{
			_opacity = value;
		}
	}

	private Color[] JLFOLAAPCIE
	{
		[CompilerGenerated]
		get
		{
			return BKHPNDLPAMI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BKHPNDLPAMI__BackingField = value;
		}
	}

	public Material DPHIKGKJNNJ
	{
		get
		{
			return PIPFJNEBDHM;
		}
		set
		{
			PIPFJNEBDHM = value;
		}
	}

	public Material LLLKIGCDFOA
	{
		get
		{
			return IGOMIBMHPKG;
		}
		set
		{
			IGOMIBMHPKG = value;
		}
	}

	private static MaterialPropertyBlock MHCMFHHCFIA
	{
		get
		{
			if (POCNIKEPPFG == null)
			{
				POCNIKEPPFG = new MaterialPropertyBlock();
			}
			return POCNIKEPPFG;
		}
	}

	private static void PJPBCLPBHOB(UnityEngine.Object DHFDLIIJLKP)
	{
		if (!(DHFDLIIJLKP == null))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(DHFDLIIJLKP);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(DHFDLIIJLKP);
			}
		}
	}

	private void BGAFKHABJPN(Vector2[] OGJPBPCGEEF)
	{
		if (OGJPBPCGEEF != null)
		{
			Vector3[] array = JPIIHKDAFHH(OGJPBPCGEEF.Length);
			bool flag = !FPHOEIEJAKH;
			for (int i = 0; i < array.Length; i++)
			{
				flag |= array[i].x != OGJPBPCGEEF[i].x || array[i].y != OGJPBPCGEEF[i].y || array[i].z != 0f;
				array[i] = new Vector3(OGJPBPCGEEF[i].x, OGJPBPCGEEF[i].y, 0f);
			}
			if (flag)
			{
				CKLOPAMBPEE.vertices = array;
				CKLOPAMBPEE.RecalculateBounds();
				FPHOEIEJAKH = true;
			}
		}
	}

	public void AJCOJCMIPFJ(CustomLive2dDrawableData FKALKIMBPKK)
	{
		if (FKALKIMBPKK.IsVisibilityDirty)
		{
			BGPKOKAPLMK.enabled = FKALKIMBPKK.IsVisible;
		}
		if (FKALKIMBPKK.IsOpacityDirty)
		{
			KMMKDFGCGLI = FKALKIMBPKK.Opacity;
			BGMHFACEPII();
		}
		if (FKALKIMBPKK.AreVertexPositionsDirty)
		{
			BGAFKHABJPN(FKALKIMBPKK.VertexPositions);
		}
		if (FKALKIMBPKK.IsRenderOrderDirty)
		{
			DGCDJNJGJAC = FKALKIMBPKK.RenderOrder;
			HFHCFIBHBEI();
		}
	}

	public void NCAILFMGFEB(GKKGDDHLDJD NHLLDNKMFMG, GKKGDDHLDJD JOCLPKEJGPM, float DEFOAMHMDLH)
	{
		PNFKKIENHJN();
		FKJBDPPGEHF = NHLLDNKMFMG;
		LPAJKKMCOBI = JOCLPKEJGPM;
		LKENKNGLMFH = Mathf.Clamp01(DEFOAMHMDLH);
		ELIDOCPCJOP = true;
		JJOHEOPCDAI();
	}

	public void HALHFMIAHED(CustomLive2dDrawableData FKALKIMBPKK)
	{
		if (!KONGEAJOOLH)
		{
			BGPKOKAPLMK.enabled = FKALKIMBPKK.IsVisible;
			KMMKDFGCGLI = FKALKIMBPKK.Opacity;
			BGMHFACEPII();
		}
	}

	private GKKGDDHLDJD MHIFIFDFDEG(GKKGDDHLDJD DHHCEHOOIHH, GKKGDDHLDJD OCMDNBHCBEH)
	{
		if (!OCMDNBHCBEH.AFFJPPPMDLD)
		{
			return DHHCEHOOIHH;
		}
		GKKGDDHLDJD result = DHHCEHOOIHH;
		CPIGPENGBFA cPIGPENGBFA = LHBMBLNLNOK(OCMDNBHCBEH);
		CPIGPENGBFA cPIGPENGBFA2 = LHBMBLNLNOK(OBILDGHDIPB);
		if ((cPIGPENGBFA & CPIGPENGBFA.Vertices) != 0)
		{
			result.NILBILDENEF = OCMDNBHCBEH.NILBILDENEF ?? LCBDBNNDPCJ.NILBILDENEF;
		}
		if ((cPIGPENGBFA & CPIGPENGBFA.RenderOrder) != 0)
		{
			result.DGCDJNJGJAC = OCMDNBHCBEH.DGCDJNJGJAC;
		}
		if (!KONGEAJOOLH && (cPIGPENGBFA2 & CPIGPENGBFA.Opacity) == 0)
		{
			result.KMMKDFGCGLI = OCMDNBHCBEH.KMMKDFGCGLI;
		}
		if (!KONGEAJOOLH && (cPIGPENGBFA2 & CPIGPENGBFA.Visibility) == 0)
		{
			result.NFPCBJLKFBL = OCMDNBHCBEH.NFPCBJLKFBL;
		}
		return result;
	}

	public void OEBNCOAHIOO(bool HAMJCPFIONN)
	{
		KONGEAJOOLH = HAMJCPFIONN;
	}

	private void LIJAHNFBMIG()
	{
		Mesh mesh = CKLOPAMBPEE;
		JLFOLAAPCIE = new Color[mesh.vertexCount];
		for (int i = 0; i < JLFOLAAPCIE.Length; i++)
		{
			JLFOLAAPCIE[i] = LFPLAOOIIHC;
			JLFOLAAPCIE[i].a *= KMMKDFGCGLI;
		}
		mesh.colors = JLFOLAAPCIE;
	}

	private static void GBGEGMJHEGI(GKKGDDHLDJD AEPJJGGOCLM, GKKGDDHLDJD GCJPMPHCKAN, float DEFOAMHMDLH, out float LOJOMIEPHMC, out bool KGLHBNLBMMA)
	{
		if (DEFOAMHMDLH <= 0f)
		{
			LOJOMIEPHMC = AEPJJGGOCLM.KMMKDFGCGLI;
			KGLHBNLBMMA = AEPJJGGOCLM.NFPCBJLKFBL;
		}
		else if (DEFOAMHMDLH >= 1f)
		{
			LOJOMIEPHMC = GCJPMPHCKAN.KMMKDFGCGLI;
			KGLHBNLBMMA = GCJPMPHCKAN.NFPCBJLKFBL;
		}
		else
		{
			LOJOMIEPHMC = Mathf.Lerp(AEPJJGGOCLM.NFPCBJLKFBL ? AEPJJGGOCLM.KMMKDFGCGLI : 0f, GCJPMPHCKAN.NFPCBJLKFBL ? GCJPMPHCKAN.KMMKDFGCGLI : 0f, DEFOAMHMDLH);
			KGLHBNLBMMA = AEPJJGGOCLM.NFPCBJLKFBL || GCJPMPHCKAN.NFPCBJLKFBL;
		}
	}

	public void OMEPNNEFDNO(GKKGDDHLDJD DCNCKLOKFJM, bool KFILEJLMNAD)
	{
		PNFKKIENHJN();
		OBILDGHDIPB = DCNCKLOKFJM;
		KONGEAJOOLH = (DCNCKLOKFJM.AFFJPPPMDLD & KFILEJLMNAD) && ((DCNCKLOKFJM.EIGMDIBNKID & CPIGPENGBFA.Visibility) == 0 || DCNCKLOKFJM.NFPCBJLKFBL != LCBDBNNDPCJ.NFPCBJLKFBL);
		JJOHEOPCDAI();
	}

	private void EKIGDNDOMHF()
	{
		BGPKOKAPLMK.GetPropertyBlock(MHCMFHHCFIA);
		MHCMFHHCFIA.SetTexture("_MainTex", LIOBPLBCILC);
		BGPKOKAPLMK.SetPropertyBlock(MHCMFHHCFIA);
	}

	private void OnDestroy()
	{
		EEPECMOFBOG();
		PJPBCLPBHOB(PIPFJNEBDHM);
		PIPFJNEBDHM = null;
		IGOMIBMHPKG = null;
	}

	private static GKKGDDHLDJD GDNLELBMIHB(GKKGDDHLDJD DHHCEHOOIHH, CustomLive2dLipSynchData.AHFFMCLPLPP? DCMKMAKLBDF, ref Vector2[] JDEPPHKMMHG)
	{
		DHHCEHOOIHH.KHHBDHEBPDJ = CPIGPENGBFA.None;
		if (!DCMKMAKLBDF.HasValue)
		{
			return DHHCEHOOIHH;
		}
		CustomLive2dLipSynchData.AHFFMCLPLPP value = DCMKMAKLBDF.Value;
		GKKGDDHLDJD gKKGDDHLDJD = GAPDCMNJLKA(DHHCEHOOIHH, value.POCODBPIKJM);
		GKKGDDHLDJD gKKGDDHLDJD2 = GAPDCMNJLKA(DHHCEHOOIHH, value.MCHDLFOLIFB);
		float num = Mathf.Clamp01(value.NAEJIDJEDKH);
		GKKGDDHLDJD result = ((num <= 0f) ? gKKGDDHLDJD : gKKGDDHLDJD2);
		result.KHHBDHEBPDJ = gKKGDDHLDJD.KHHBDHEBPDJ | gKKGDDHLDJD2.KHHBDHEBPDJ;
		if ((result.KHHBDHEBPDJ & CPIGPENGBFA.Vertices) != 0 && num > 0f && num < 1f)
		{
			Vector2[] nILBILDENEF = gKKGDDHLDJD.NILBILDENEF;
			Vector2[] nILBILDENEF2 = gKKGDDHLDJD2.NILBILDENEF;
			if (nILBILDENEF != null && nILBILDENEF2 != null && nILBILDENEF.Length == nILBILDENEF2.Length && nILBILDENEF != nILBILDENEF2)
			{
				if (JDEPPHKMMHG == null || JDEPPHKMMHG.Length != nILBILDENEF2.Length)
				{
					JDEPPHKMMHG = new Vector2[nILBILDENEF2.Length];
				}
				for (int i = 0; i < JDEPPHKMMHG.Length; i++)
				{
					JDEPPHKMMHG[i] = Vector2.Lerp(nILBILDENEF[i], nILBILDENEF2[i], num);
				}
				result.NILBILDENEF = JDEPPHKMMHG;
			}
		}
		if ((result.KHHBDHEBPDJ & (CPIGPENGBFA.Opacity | CPIGPENGBFA.Visibility)) != 0)
		{
			GBGEGMJHEGI(gKKGDDHLDJD, gKKGDDHLDJD2, num, out result.KMMKDFGCGLI, out result.NFPCBJLKFBL);
		}
		return result;
	}

	public void PFCKGINGOMP(CustomLive2dEyesBlinkData.EyesFrameData? NHLLDNKMFMG, CustomLive2dEyesBlinkData.EyesFrameData? JOCLPKEJGPM)
	{
		if (!ELIDOCPCJOP)
		{
			if (JOCLPKEJGPM.HasValue)
			{
				PFCKGINGOMP(JOCLPKEJGPM.Value);
			}
			return;
		}
		GKKGDDHLDJD dHHCEHOOIHH = ACHLCBBFCFL();
		Vector2[] array = (NHLLDNKMFMG.HasValue ? NHLLDNKMFMG.Value.Vertices : MHIFIFDFDEG(dHHCEHOOIHH, FKJBDPPGEHF).NILBILDENEF);
		Vector2[] array2 = (JOCLPKEJGPM.HasValue ? JOCLPKEJGPM.Value.Vertices : MHIFIFDFDEG(dHHCEHOOIHH, LPAJKKMCOBI).NILBILDENEF);
		KONGFJNMAPA = array;
		NFOAFFFJHKI = array2;
		BGAFKHABJPN(array, array2, LKENKNGLMFH);
	}

	private static GKKGDDHLDJD GAPDCMNJLKA(GKKGDDHLDJD DHHCEHOOIHH, CustomLive2dLipSynchData.MouthFrameData PMPFKPHJBBP)
	{
		GKKGDDHLDJD result = DHHCEHOOIHH;
		result.KHHBDHEBPDJ = CPIGPENGBFA.None;
		if (PMPFKPHJBBP.IsVeritcesDirty && PMPFKPHJBBP.Vertices != null && PMPFKPHJBBP.Vertices.Length != 0)
		{
			result.NILBILDENEF = PMPFKPHJBBP.Vertices;
			result.KHHBDHEBPDJ |= CPIGPENGBFA.Vertices;
		}
		if (PMPFKPHJBBP.IsOpacityDirty)
		{
			result.KMMKDFGCGLI = PMPFKPHJBBP.Opacity;
			result.KHHBDHEBPDJ |= CPIGPENGBFA.Opacity;
		}
		if (PMPFKPHJBBP.IsVisibleDirty)
		{
			result.NFPCBJLKFBL = PMPFKPHJBBP.IsVisible;
			result.KHHBDHEBPDJ |= CPIGPENGBFA.Visibility;
		}
		return result;
	}

	public void HFHCFIBHBEI()
	{
		if (NOFLGMNDGJN.GPCHOOCFEFP())
		{
			BGPKOKAPLMK.sortingOrder = GGGMNGFNPJH + ((NOFLGMNDGJN == BPMNBNLGEMC.BackToFrontOrder) ? (DGCDJNJGJAC + ALCLLEKKDJD) : (-(DGCDJNJGJAC + ALCLLEKKDJD)));
			transform.localPosition = Vector3.zero;
		}
		else
		{
			float num = ((NOFLGMNDGJN == BPMNBNLGEMC.BackToFrontZ) ? (0f - ELAHPNLBCDO) : ELAHPNLBCDO);
			BGPKOKAPLMK.sortingOrder = GGGMNGFNPJH + ALCLLEKKDJD;
			transform.localPosition = new Vector3(0f, 0f, (float)DGCDJNJGJAC * num);
		}
	}

	private void LCPMDBENBDD()
	{
		if (CKLOPAMBPEE != null && CKLOPAMBPEE.vertexCount > 0)
		{
			return;
		}
		EEPECMOFBOG();
		CustomLive2dDrawable component = GetComponent<CustomLive2dDrawable>();
		CKLOPAMBPEE = new Mesh();
		try
		{
			CKLOPAMBPEE.name = component.name;
			CKLOPAMBPEE.vertices = component.VertexPositions;
			CKLOPAMBPEE.uv = component.VertexUvs;
			CKLOPAMBPEE.triangles = component.Indices;
			CKLOPAMBPEE.MarkDynamic();
			CKLOPAMBPEE.RecalculateBounds();
			AOLKAHKOOFG.sharedMesh = CKLOPAMBPEE;
			FPHOEIEJAKH = false;
		}
		catch
		{
			EEPECMOFBOG();
			throw;
		}
	}

	private void EEPECMOFBOG()
	{
		Mesh mesh = CKLOPAMBPEE;
		CKLOPAMBPEE = null;
		if (FJFJAOFCPHN != null && FJFJAOFCPHN.sharedMesh == mesh)
		{
			FJFJAOFCPHN.sharedMesh = null;
		}
		PJPBCLPBHOB(mesh);
		HDEOFKLMKAJ = null;
		KONGFJNMAPA = null;
		NFOAFFFJHKI = null;
		ODHMKFHHBAD = null;
		KBMDLNHAFAM = null;
		FPHOEIEJAKH = false;
	}

	private void JJOHEOPCDAI()
	{
		KONGFJNMAPA = null;
		NFOAFFFJHKI = null;
		GKKGDDHLDJD dHHCEHOOIHH = ACHLCBBFCFL();
		GKKGDDHLDJD gCJPMPHCKAN = MHIFIFDFDEG(dHHCEHOOIHH, LPAJKKMCOBI);
		if (ELIDOCPCJOP)
		{
			GKKGDDHLDJD aEPJJGGOCLM = MHIFIFDFDEG(dHHCEHOOIHH, FKJBDPPGEHF);
			BGAFKHABJPN(aEPJJGGOCLM.NILBILDENEF, gCJPMPHCKAN.NILBILDENEF, LKENKNGLMFH);
			GBGEGMJHEGI(aEPJJGGOCLM, gCJPMPHCKAN, LKENKNGLMFH, out gCJPMPHCKAN.KMMKDFGCGLI, out gCJPMPHCKAN.NFPCBJLKFBL);
		}
		else
		{
			BGAFKHABJPN(gCJPMPHCKAN.NILBILDENEF);
		}
		if (BGPKOKAPLMK.enabled != gCJPMPHCKAN.NFPCBJLKFBL)
		{
			BGPKOKAPLMK.enabled = gCJPMPHCKAN.NFPCBJLKFBL;
		}
		if (KMMKDFGCGLI != gCJPMPHCKAN.KMMKDFGCGLI)
		{
			KMMKDFGCGLI = gCJPMPHCKAN.KMMKDFGCGLI;
			BGMHFACEPII();
		}
		if (DGCDJNJGJAC != gCJPMPHCKAN.DGCDJNJGJAC)
		{
			DGCDJNJGJAC = gCJPMPHCKAN.DGCDJNJGJAC;
			HFHCFIBHBEI();
		}
	}

	private void BMCMICNHOBF()
	{
		if (LIOBPLBCILC == null)
		{
			LIOBPLBCILC = null;
		}
		EKIGDNDOMHF();
	}

	private void IOCCJACMBJE()
	{
		if (KHGBLHKHELF == null)
		{
			KHGBLHKHELF = GetComponent<MeshRenderer>();
			if (KHGBLHKHELF == null)
			{
				KHGBLHKHELF = gameObject.AddComponent<MeshRenderer>();
				KHGBLHKHELF.hideFlags = HideFlags.HideInInspector;
				KHGBLHKHELF.receiveShadows = false;
				KHGBLHKHELF.shadowCastingMode = ShadowCastingMode.Off;
				KHGBLHKHELF.lightProbeUsage = LightProbeUsage.BlendProbes;
			}
		}
	}

	private Vector3[] JPIIHKDAFHH(int OJAAAOJMKJA)
	{
		if (HDEOFKLMKAJ == null || HDEOFKLMKAJ.Length != OJAAAOJMKJA)
		{
			HDEOFKLMKAJ = new Vector3[OJAAAOJMKJA];
			FPHOEIEJAKH = false;
		}
		return HDEOFKLMKAJ;
	}

	public void AJCOJCMIPFJ(CustomLive2dDrawableData[] NLANDHAGBKN)
	{
		CustomLive2dDrawableData[] array = NLANDHAGBKN;
		foreach (CustomLive2dDrawableData customLive2dDrawableData in array)
		{
			if (customLive2dDrawableData.IsVisibilityDirty)
			{
				BGPKOKAPLMK.enabled = customLive2dDrawableData.IsVisible;
			}
		}
		array = NLANDHAGBKN;
		foreach (CustomLive2dDrawableData customLive2dDrawableData2 in array)
		{
			if (customLive2dDrawableData2.IsOpacityDirty)
			{
				KMMKDFGCGLI = customLive2dDrawableData2.Opacity;
				BGMHFACEPII();
			}
		}
		array = NLANDHAGBKN;
		foreach (CustomLive2dDrawableData customLive2dDrawableData3 in array)
		{
			if (customLive2dDrawableData3.AreVertexPositionsDirty)
			{
				BGAFKHABJPN(customLive2dDrawableData3.VertexPositions);
			}
		}
		array = NLANDHAGBKN;
		foreach (CustomLive2dDrawableData customLive2dDrawableData4 in array)
		{
			if (customLive2dDrawableData4.IsRenderOrderDirty)
			{
				DGCDJNJGJAC = customLive2dDrawableData4.RenderOrder;
				HFHCFIBHBEI();
			}
		}
	}

	public void OCDGOIFKCNJ(CustomLive2dDrawableData NHLLDNKMFMG, CustomLive2dDrawableData[] HONFEKHGOJA, float JPMGPIAJCLC)
	{
		CustomLive2dDrawableData[] array = HONFEKHGOJA;
		foreach (CustomLive2dDrawableData customLive2dDrawableData in array)
		{
			if (customLive2dDrawableData.IsVisibilityDirty)
			{
				BGPKOKAPLMK.enabled = customLive2dDrawableData.IsVisible;
			}
		}
		CustomLive2dDrawableData customLive2dDrawableData2 = HONFEKHGOJA[HONFEKHGOJA.Length - 1];
		if (customLive2dDrawableData2.AreVertexPositionsDirty && NHLLDNKMFMG.AreVertexPositionsDirty)
		{
			BGAFKHABJPN(NHLLDNKMFMG.VertexPositions, customLive2dDrawableData2.VertexPositions, JPMGPIAJCLC);
		}
		array = HONFEKHGOJA;
		foreach (CustomLive2dDrawableData customLive2dDrawableData3 in array)
		{
			if (customLive2dDrawableData3.IsOpacityDirty)
			{
				KMMKDFGCGLI = customLive2dDrawableData3.Opacity;
				BGMHFACEPII();
			}
		}
	}

	private void BFFJMDPNBIC()
	{
		if (FJFJAOFCPHN == null)
		{
			FJFJAOFCPHN = GetComponent<MeshFilter>();
			if (FJFJAOFCPHN == null)
			{
				FJFJAOFCPHN = gameObject.AddComponent<MeshFilter>();
				FJFJAOFCPHN.hideFlags = HideFlags.HideInInspector;
			}
		}
	}

	public void DEGFHNBJCNJ(GKKGDDHLDJD DCNCKLOKFJM)
	{
		PNFKKIENHJN();
		LPAJKKMCOBI = DCNCKLOKFJM;
		FKJBDPPGEHF = default;
		ELIDOCPCJOP = false;
		JJOHEOPCDAI();
	}

	public void PFCKGINGOMP(CustomLive2dEyesBlinkData.EyesFrameData IKJAJAGAAOA)
	{
		KONGFJNMAPA = null;
		NFOAFFFJHKI = IKJAJAGAAOA.Vertices;
		BGAFKHABJPN(IKJAJAGAAOA.Vertices);
	}

	private void PNFKKIENHJN()
	{
		if (!GHCNAPHHFJE || CKLOPAMBPEE == null)
		{
			AODPJCLNLKF();
		}
	}

	public void DNGJCMIHIAH()
	{
		LPAJKKMCOBI = default;
		FKJBDPPGEHF = default;
		ELIDOCPCJOP = false;
		if (GHCNAPHHFJE && CKLOPAMBPEE != null)
		{
			JJOHEOPCDAI();
		}
	}

	internal void LNNEPMEBDJG(float IBOOLBDHCFJ)
	{
		KHGBLHKHELF.GetPropertyBlock(MHCMFHHCFIA);
		MHCMFHHCFIA.SetFloat("cubism_ModelOpacity", IBOOLBDHCFJ);
		BGPKOKAPLMK.SetPropertyBlock(MHCMFHHCFIA);
	}

	private GKKGDDHLDJD ACHLCBBFCFL()
	{
		GKKGDDHLDJD lCBDBNNDPCJ = LCBDBNNDPCJ;
		CPIGPENGBFA cPIGPENGBFA = LHBMBLNLNOK(OBILDGHDIPB);
		if ((cPIGPENGBFA & CPIGPENGBFA.Vertices) != 0)
		{
			lCBDBNNDPCJ.NILBILDENEF = OBILDGHDIPB.NILBILDENEF ?? LCBDBNNDPCJ.NILBILDENEF;
		}
		if ((cPIGPENGBFA & CPIGPENGBFA.Opacity) != 0 || KONGEAJOOLH)
		{
			lCBDBNNDPCJ.KMMKDFGCGLI = OBILDGHDIPB.KMMKDFGCGLI;
		}
		if ((cPIGPENGBFA & CPIGPENGBFA.Visibility) != 0 || KONGEAJOOLH)
		{
			lCBDBNNDPCJ.NFPCBJLKFBL = OBILDGHDIPB.NFPCBJLKFBL;
		}
		if ((cPIGPENGBFA & CPIGPENGBFA.RenderOrder) != 0)
		{
			lCBDBNNDPCJ.DGCDJNJGJAC = OBILDGHDIPB.DGCDJNJGJAC;
		}
		return lCBDBNNDPCJ;
	}

	public void AODPJCLNLKF()
	{
		IOCCJACMBJE();
		BFFJMDPNBIC();
		LCPMDBENBDD();
		LIJAHNFBMIG();
		BMCMICNHOBF();
		HFHCFIBHBEI();
		IGOMIBMHPKG = BGPKOKAPLMK.sharedMaterial;
		ILKJAKIFGED();
	}

	public void FPIKEKIJMDM(JLCDDENKJKH APJLKPNBDBA)
	{
		BGPKOKAPLMK.GetPropertyBlock(MHCMFHHCFIA);
		MHCMFHHCFIA.SetTexture("cubism_MaskTexture", CustomLive2dMaskTexture.MEKONCAOKFG(APJLKPNBDBA.IOLKFCPJKBE));
		MHCMFHHCFIA.SetVector("cubism_MaskTile", BLGNPFKCDEM.MEKONCAOKFG(APJLKPNBDBA.ABNEJIKFFJB));
		MHCMFHHCFIA.SetVector("cubism_MaskTransform", HFLHONHCIPM.MEKONCAOKFG(APJLKPNBDBA.EEICGDNBCHC));
		BGPKOKAPLMK.SetPropertyBlock(MHCMFHHCFIA);
	}

	public void CHJNLPALMIA()
	{
		OBILDGHDIPB = default;
		KONGEAJOOLH = false;
		if (GHCNAPHHFJE && CKLOPAMBPEE != null)
		{
			JJOHEOPCDAI();
		}
	}

	private CPIGPENGBFA LHBMBLNLNOK(GKKGDDHLDJD DCNCKLOKFJM)
	{
		if (!DCNCKLOKFJM.AFFJPPPMDLD)
		{
			return CPIGPENGBFA.None;
		}
		CPIGPENGBFA cPIGPENGBFA = DCNCKLOKFJM.KHHBDHEBPDJ;
		if (DCNCKLOKFJM.BELJGFGIKEL && DCNCKLOKFJM.NILBILDENEF != null && IFMJIDOHILA.IGPDPMJOEKC(DCNCKLOKFJM.NILBILDENEF, LCBDBNNDPCJ.NILBILDENEF))
		{
			cPIGPENGBFA &= ~CPIGPENGBFA.Vertices;
		}
		if ((DCNCKLOKFJM.EIGMDIBNKID & CPIGPENGBFA.Opacity) != 0 && DCNCKLOKFJM.KMMKDFGCGLI == LCBDBNNDPCJ.KMMKDFGCGLI)
		{
			cPIGPENGBFA &= ~CPIGPENGBFA.Opacity;
		}
		if ((DCNCKLOKFJM.EIGMDIBNKID & CPIGPENGBFA.Visibility) != 0 && DCNCKLOKFJM.NFPCBJLKFBL == LCBDBNNDPCJ.NFPCBJLKFBL)
		{
			cPIGPENGBFA &= ~CPIGPENGBFA.Visibility;
		}
		if ((DCNCKLOKFJM.EIGMDIBNKID & CPIGPENGBFA.RenderOrder) != 0 && DCNCKLOKFJM.DGCDJNJGJAC == LCBDBNNDPCJ.DGCDJNJGJAC)
		{
			cPIGPENGBFA &= ~CPIGPENGBFA.RenderOrder;
		}
		if ((cPIGPENGBFA & CPIGPENGBFA.Opacity) != 0)
		{
			cPIGPENGBFA |= CPIGPENGBFA.Visibility;
		}
		return cPIGPENGBFA;
	}

	public void BGMHFACEPII()
	{
		Color[] array = JLFOLAAPCIE;
		Color color = LFPLAOOIIHC;
		color.a *= KMMKDFGCGLI;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = color;
		}
		CKLOPAMBPEE.colors = array;
	}

	private void ILKJAKIFGED()
	{
		if (!GHCNAPHHFJE)
		{
			CustomLive2dDrawable component = GetComponent<CustomLive2dDrawable>();
			LCBDBNNDPCJ = new GKKGDDHLDJD
			{
				AFFJPPPMDLD = true,
				NILBILDENEF = IGAJMMDJDLK.EOHCBHCNLCP(component.VertexPositions),
				NFPCBJLKFBL = BGPKOKAPLMK.enabled,
				KMMKDFGCGLI = KMMKDFGCGLI,
				DGCDJNJGJAC = DGCDJNJGJAC
			};
			GHCNAPHHFJE = true;
		}
	}

	public void OCDGOIFKCNJ(CustomLive2dDrawableData NHLLDNKMFMG, CustomLive2dDrawableData JOCLPKEJGPM, float JPMGPIAJCLC)
	{
		if (JOCLPKEJGPM.IsVisibilityDirty)
		{
			BGPKOKAPLMK.enabled = JOCLPKEJGPM.IsVisible;
		}
		if (JOCLPKEJGPM.AreVertexPositionsDirty && NHLLDNKMFMG.AreVertexPositionsDirty)
		{
			BGAFKHABJPN(NHLLDNKMFMG.VertexPositions, JOCLPKEJGPM.VertexPositions, JPMGPIAJCLC);
		}
		if (JOCLPKEJGPM.IsOpacityDirty)
		{
			KMMKDFGCGLI = JOCLPKEJGPM.Opacity;
			BGMHFACEPII();
		}
	}

	public void IBGNEINFAMC(CustomLive2dDrawableData FKALKIMBPKK, bool KFILEJLMNAD)
	{
		KONGEAJOOLH = KFILEJLMNAD;
		if (FKALKIMBPKK.IsVisibilityDirty)
		{
			BGPKOKAPLMK.enabled = FKALKIMBPKK.IsVisible;
		}
		if (FKALKIMBPKK.IsOpacityDirty)
		{
			KMMKDFGCGLI = FKALKIMBPKK.Opacity;
			BGMHFACEPII();
		}
		if (FKALKIMBPKK.AreVertexPositionsDirty)
		{
			BGAFKHABJPN(FKALKIMBPKK.VertexPositions);
		}
		if (FKALKIMBPKK.IsRenderOrderDirty)
		{
			DGCDJNJGJAC = FKALKIMBPKK.RenderOrder;
			HFHCFIBHBEI();
		}
	}

	private void BGAFKHABJPN(Vector2[] NHLLDNKMFMG, Vector2[] JOCLPKEJGPM, float DEFOAMHMDLH)
	{
		if (NHLLDNKMFMG == null || JOCLPKEJGPM == null || NHLLDNKMFMG.Length != JOCLPKEJGPM.Length)
		{
			BGAFKHABJPN((DEFOAMHMDLH <= 0f) ? NHLLDNKMFMG : JOCLPKEJGPM);
			return;
		}
		Vector3[] array = JPIIHKDAFHH(JOCLPKEJGPM.Length);
		bool flag = !FPHOEIEJAKH;
		for (int i = 0; i < array.Length; i++)
		{
			Vector2 vector = Vector2.Lerp(NHLLDNKMFMG[i], JOCLPKEJGPM[i], DEFOAMHMDLH);
			flag |= array[i].x != vector.x || array[i].y != vector.y || array[i].z != 0f;
			array[i] = new Vector3(vector.x, vector.y, 0f);
		}
		if (flag)
		{
			CKLOPAMBPEE.vertices = array;
			CKLOPAMBPEE.RecalculateBounds();
			FPHOEIEJAKH = true;
		}
	}

	public void PPCAOBJPFOG(CustomLive2dLipSynchData.AHFFMCLPLPP? JDKECNKNEHE, CustomLive2dLipSynchData.AHFFMCLPLPP? NABLGHAAJAN)
	{
		PNFKKIENHJN();
		GKKGDDHLDJD dHHCEHOOIHH = ACHLCBBFCFL();
		GKKGDDHLDJD dHHCEHOOIHH2 = MHIFIFDFDEG(dHHCEHOOIHH, LPAJKKMCOBI);
		if (NFOAFFFJHKI != null)
		{
			dHHCEHOOIHH2.NILBILDENEF = NFOAFFFJHKI;
		}
		GKKGDDHLDJD gKKGDDHLDJD = GDNLELBMIHB(dHHCEHOOIHH2, NABLGHAAJAN, ref KBMDLNHAFAM);
		CPIGPENGBFA cPIGPENGBFA = gKKGDDHLDJD.KHHBDHEBPDJ;
		GKKGDDHLDJD aEPJJGGOCLM = gKKGDDHLDJD;
		if (ELIDOCPCJOP)
		{
			GKKGDDHLDJD dHHCEHOOIHH3 = MHIFIFDFDEG(dHHCEHOOIHH, FKJBDPPGEHF);
			if (KONGFJNMAPA != null)
			{
				dHHCEHOOIHH3.NILBILDENEF = KONGFJNMAPA;
			}
			aEPJJGGOCLM = GDNLELBMIHB(dHHCEHOOIHH3, JDKECNKNEHE, ref ODHMKFHHBAD);
			cPIGPENGBFA |= aEPJJGGOCLM.KHHBDHEBPDJ;
		}
		if ((cPIGPENGBFA & CPIGPENGBFA.Vertices) != 0)
		{
			if (ELIDOCPCJOP)
			{
				BGAFKHABJPN(aEPJJGGOCLM.NILBILDENEF, gKKGDDHLDJD.NILBILDENEF, LKENKNGLMFH);
			}
			else
			{
				BGAFKHABJPN(gKKGDDHLDJD.NILBILDENEF);
			}
		}
		if ((cPIGPENGBFA & (CPIGPENGBFA.Opacity | CPIGPENGBFA.Visibility)) != 0)
		{
			float LOJOMIEPHMC = gKKGDDHLDJD.KMMKDFGCGLI;
			bool KGLHBNLBMMA = gKKGDDHLDJD.NFPCBJLKFBL;
			if (ELIDOCPCJOP)
			{
				GBGEGMJHEGI(aEPJJGGOCLM, gKKGDDHLDJD, LKENKNGLMFH, out LOJOMIEPHMC, out KGLHBNLBMMA);
			}
			if (KMMKDFGCGLI != LOJOMIEPHMC)
			{
				KMMKDFGCGLI = LOJOMIEPHMC;
				BGMHFACEPII();
			}
			if (BGPKOKAPLMK.enabled != KGLHBNLBMMA)
			{
				BGPKOKAPLMK.enabled = KGLHBNLBMMA;
			}
		}
	}

	public void PPCAOBJPFOG(CustomLive2dLipSynchData.MouthFrameData IKJAJAGAAOA)
	{
		if (IKJAJAGAAOA.IsVeritcesDirty)
		{
			BGAFKHABJPN(IKJAJAGAAOA.Vertices);
		}
		if (IKJAJAGAAOA.IsOpacityDirty)
		{
			KMMKDFGCGLI = IKJAJAGAAOA.Opacity;
			BGMHFACEPII();
		}
		if (IKJAJAGAAOA.IsVisibleDirty)
		{
			BGPKOKAPLMK.enabled = IKJAJAGAAOA.IsVisible;
		}
	}
}
