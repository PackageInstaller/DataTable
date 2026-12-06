using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace CustomLive2d;

[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CustomLive2dRenderer : MonoBehaviour
{
	private struct BNIOMMGLFOO
	{
		[CompilerGenerated]
		private bool EHFJPEJOHNK__BackingField;

		[CompilerGenerated]
		private bool JFMKCELACOM__BackingField;

		[CompilerGenerated]
		private bool HIJGLEFNOLA__BackingField;

		[CompilerGenerated]
		private bool BCLIIALBPFH__BackingField;

		[CompilerGenerated]
		private bool IDBKAKCLCCN__BackingField;

		public bool JFOAFCDKBNN
		{
			[CompilerGenerated]
			get
			{
				return EHFJPEJOHNK__BackingField;
			}
			[CompilerGenerated]
			set
			{
				EHFJPEJOHNK__BackingField = value;
			}
		}

		public bool KEMJAGBHFOM
		{
			[CompilerGenerated]
			get
			{
				return JFMKCELACOM__BackingField;
			}
			[CompilerGenerated]
			set
			{
				JFMKCELACOM__BackingField = value;
			}
		}

		public bool DGFACNCMIJN
		{
			[CompilerGenerated]
			get
			{
				return HIJGLEFNOLA__BackingField;
			}
			[CompilerGenerated]
			set
			{
				HIJGLEFNOLA__BackingField = value;
			}
		}

		public bool EKNLCCBDJMK
		{
			[CompilerGenerated]
			get
			{
				return BCLIIALBPFH__BackingField;
			}
			[CompilerGenerated]
			set
			{
				BCLIIALBPFH__BackingField = value;
			}
		}

		public bool KEKMEBINHJL
		{
			[CompilerGenerated]
			get
			{
				return IDBKAKCLCCN__BackingField;
			}
			[CompilerGenerated]
			set
			{
				IDBKAKCLCCN__BackingField = value;
			}
		}
	}

	[HideInInspector]
	[SerializeField]
	private int _localSortingOrder;

	[SerializeField]
	[HideInInspector]
	private Color _color = Color.white;

	[SerializeField]
	[HideInInspector]
	private Texture2D _mainTexture;

	[CompilerGenerated]
	private Mesh[] LFEHMIJLICL__BackingField;

	[CompilerGenerated]
	private int ADJNDDDNEEF__BackingField;

	[CompilerGenerated]
	private int JIBOKLNJBKP__BackingField;

	[NonSerialized]
	private MeshFilter FJFJAOFCPHN;

	[NonSerialized]
	private MeshRenderer KHGBLHKHELF;

	[SerializeField]
	[HideInInspector]
	private BPMNBNLGEMC _sortingMode;

	[SerializeField]
	[HideInInspector]
	private int _sortingOrder;

	[SerializeField]
	[HideInInspector]
	private int _renderOrder;

	[HideInInspector]
	[SerializeField]
	private float _depthOffset = 1E-05f;

	[HideInInspector]
	[SerializeField]
	private float _opacity;

	[CompilerGenerated]
	private Color[] BKHPNDLPAMI__BackingField;

	[CompilerGenerated]
	private BNIOMMGLFOO MABEMDHBMDC__BackingField;

	[CompilerGenerated]
	private BNIOMMGLFOO AGDCNPEHGON__BackingField;

	private Material PIPFJNEBDHM;

	private Material IGOMIBMHPKG;

	private static MaterialPropertyBlock POCNIKEPPFG;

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

	private Mesh[] KHDBGIABPDC
	{
		[CompilerGenerated]
		get
		{
			return LFEHMIJLICL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LFEHMIJLICL__BackingField = value;
		}
	}

	private int KKHBNAECMFL
	{
		[CompilerGenerated]
		get
		{
			return ADJNDDDNEEF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ADJNDDDNEEF__BackingField = value;
		}
	}

	private int KMOPBICJONN
	{
		[CompilerGenerated]
		get
		{
			return JIBOKLNJBKP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JIBOKLNJBKP__BackingField = value;
		}
	}

	public Mesh CKLOPAMBPEE => KHDBGIABPDC[KKHBNAECMFL];

	public MeshFilter AOLKAHKOOFG => FJFJAOFCPHN;

	public MeshRenderer BGPKOKAPLMK => KHGBLHKHELF;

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

	private float KMMKDFGCGLI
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

	private BNIOMMGLFOO JKHEAPCFGCM
	{
		[CompilerGenerated]
		get
		{
			return MABEMDHBMDC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MABEMDHBMDC__BackingField = value;
		}
	}

	private BNIOMMGLFOO EDJPKCEFGBI
	{
		[CompilerGenerated]
		get
		{
			return AGDCNPEHGON__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AGDCNPEHGON__BackingField = value;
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

	public void LHBEKPPOLJE()
	{
		if (JKHEAPCFGCM.DGFACNCMIJN)
		{
			BGPKOKAPLMK.enabled = true;
		}
		else if (JKHEAPCFGCM.EKNLCCBDJMK)
		{
			BGPKOKAPLMK.enabled = false;
			Debug.Log($"OnBecomeInVisible {BGPKOKAPLMK.gameObject.name}: {BGPKOKAPLMK.enabled} ");
		}
		NHGPCBCDGAF();
	}

	public void OHHALDJHAMB(bool KOLDCIABJGA)
	{
		if (KOLDCIABJGA)
		{
			if (PIPFJNEBDHM != null && IEDCOHHHLFK != PIPFJNEBDHM)
			{
				IGOMIBMHPKG = IEDCOHHHLFK;
				IEDCOHHHLFK = PIPFJNEBDHM;
			}
		}
		else if (IGOMIBMHPKG != null && IEDCOHHHLFK != IGOMIBMHPKG)
		{
			PIPFJNEBDHM = IEDCOHHHLFK;
			IEDCOHHHLFK = IGOMIBMHPKG;
		}
	}

	private void HFHCFIBHBEI()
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

	private void OnDestroy()
	{
		if (KHDBGIABPDC != null)
		{
			for (int i = 0; i < KHDBGIABPDC.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(KHDBGIABPDC[i]);
			}
			if (PIPFJNEBDHM != null)
			{
				UnityEngine.Object.DestroyImmediate(PIPFJNEBDHM);
			}
		}
	}

	public void MOPOMKCGNIK()
	{
		if (JKHEAPCFGCM.KEKMEBINHJL)
		{
			HFHCFIBHBEI();
		}
		CHGIEKFAIDG();
	}

	internal void NMNDLCJFFLA(bool HBKAELAHBJF)
	{
		if (HBKAELAHBJF)
		{
			DBFINBOLDJD();
		}
		else
		{
			FMCKJOGPOGI();
		}
	}

	private void EKIGDNDOMHF()
	{
		BGPKOKAPLMK.GetPropertyBlock(MHCMFHHCFIA);
		MHCMFHHCFIA.SetTexture("_MainTex", LIOBPLBCILC);
		BGPKOKAPLMK.SetPropertyBlock(MHCMFHHCFIA);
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

	internal void DCGGGGGCKFO(float FPOHHBDOIGJ)
	{
		ELAHPNLBCDO = FPOHHBDOIGJ;
		HFHCFIBHBEI();
	}

	private void KIAIBIKAAGO()
	{
		BNIOMMGLFOO iMBDBDFDNLH = EDJPKCEFGBI;
		iMBDBDFDNLH.KEKMEBINHJL = true;
		EDJPKCEFGBI = iMBDBDFDNLH;
	}

	internal void FPIKEKIJMDM(JLCDDENKJKH APJLKPNBDBA)
	{
		BGPKOKAPLMK.GetPropertyBlock(MHCMFHHCFIA);
		MHCMFHHCFIA.SetTexture("cubism_MaskTexture", CustomLive2dMaskTexture.MEKONCAOKFG(APJLKPNBDBA.IOLKFCPJKBE));
		MHCMFHHCFIA.SetVector("cubism_MaskTile", BLGNPFKCDEM.MEKONCAOKFG(APJLKPNBDBA.ABNEJIKFFJB));
		MHCMFHHCFIA.SetVector("cubism_MaskTransform", HFLHONHCIPM.MEKONCAOKFG(APJLKPNBDBA.EEICGDNBCHC));
		BGPKOKAPLMK.SetPropertyBlock(MHCMFHHCFIA);
	}

	internal void LNNEPMEBDJG(float IBOOLBDHCFJ)
	{
		KHGBLHKHELF.GetPropertyBlock(MHCMFHHCFIA);
		MHCMFHHCFIA.SetFloat("cubism_ModelOpacity", IBOOLBDHCFJ);
		BGPKOKAPLMK.SetPropertyBlock(MHCMFHHCFIA);
	}

	internal void PDNAOFJAHPA(int LGFJDCBICGP)
	{
		BGPKOKAPLMK.sortingLayerID = LGFJDCBICGP;
	}

	private void CHGIEKFAIDG()
	{
		BNIOMMGLFOO iMBDBDFDNLH = JKHEAPCFGCM;
		iMBDBDFDNLH.KEKMEBINHJL = false;
		JKHEAPCFGCM = iMBDBDFDNLH;
	}

	internal void FCIBMHMDMIH(float LEGOKHLBKHL)
	{
		KMMKDFGCGLI = LEGOKHLBKHL;
		BGMHFACEPII();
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
	}

	internal void JJKOPCIDPKK(int KADMJPCBJHN)
	{
		GGGMNGFNPJH = KADMJPCBJHN;
		HFHCFIBHBEI();
	}

	private void NHGPCBCDGAF()
	{
		BNIOMMGLFOO iMBDBDFDNLH = JKHEAPCFGCM;
		iMBDBDFDNLH.DGFACNCMIJN = false;
		iMBDBDFDNLH.EKNLCCBDJMK = false;
		JKHEAPCFGCM = iMBDBDFDNLH;
	}

	public void BMFAKABJJKF()
	{
		KMOPBICJONN = KKHBNAECMFL;
		KKHBNAECMFL = ((KKHBNAECMFL == 0) ? 1 : 0);
		Mesh mesh = KHDBGIABPDC[KKHBNAECMFL];
		KHDBGIABPDC[KMOPBICJONN].colors = JLFOLAAPCIE;
		JKHEAPCFGCM = EDJPKCEFGBI;
		DLCDDKGMCOO();
		AOLKAHKOOFG.mesh = mesh;
	}

	private void FMCKJOGPOGI()
	{
		BNIOMMGLFOO iMBDBDFDNLH = EDJPKCEFGBI;
		iMBDBDFDNLH.EKNLCCBDJMK = true;
		EDJPKCEFGBI = iMBDBDFDNLH;
	}

	private void DLCDDKGMCOO()
	{
		BNIOMMGLFOO iMBDBDFDNLH = EDJPKCEFGBI;
		iMBDBDFDNLH.KEMJAGBHFOM = false;
		iMBDBDFDNLH.JFOAFCDKBNN = false;
		iMBDBDFDNLH.DGFACNCMIJN = false;
		iMBDBDFDNLH.EKNLCCBDJMK = false;
		EDJPKCEFGBI = iMBDBDFDNLH;
	}

	private void DBFINBOLDJD()
	{
		BNIOMMGLFOO iMBDBDFDNLH = EDJPKCEFGBI;
		iMBDBDFDNLH.DGFACNCMIJN = true;
		EDJPKCEFGBI = iMBDBDFDNLH;
	}

	private void HEGMPCEMGBO()
	{
		BNIOMMGLFOO iMBDBDFDNLH = EDJPKCEFGBI;
		iMBDBDFDNLH.JFOAFCDKBNN = true;
		EDJPKCEFGBI = iMBDBDFDNLH;
	}

	private void NLLGIDOIOME()
	{
		BNIOMMGLFOO iMBDBDFDNLH = EDJPKCEFGBI;
		iMBDBDFDNLH.KEMJAGBHFOM = true;
		EDJPKCEFGBI = iMBDBDFDNLH;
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
		NLLGIDOIOME();
	}

	private void BMCMICNHOBF()
	{
		if (LIOBPLBCILC == null)
		{
			LIOBPLBCILC = null;
		}
		EKIGDNDOMHF();
	}

	private void LCPMDBENBDD()
	{
		if (KHDBGIABPDC == null || CKLOPAMBPEE.vertexCount <= 0)
		{
			CustomLive2dDrawable component = GetComponent<CustomLive2dDrawable>();
			if (KHDBGIABPDC == null)
			{
				KHDBGIABPDC = new Mesh[2];
			}
			for (int i = 0; i < 2; i++)
			{
				Mesh mesh = new Mesh
				{
					name = component.name,
					vertices = component.VertexPositions,
					uv = component.VertexUvs,
					triangles = component.Indices
				};
				mesh.MarkDynamic();
				mesh.RecalculateBounds();
				KHDBGIABPDC[i] = mesh;
			}
		}
	}

	public void AODPJCLNLKF()
	{
		IOCCJACMBJE();
		BFFJMDPNBIC();
		LCPMDBENBDD();
		LIJAHNFBMIG();
		BMCMICNHOBF();
		HFHCFIBHBEI();
		if (IEDCOHHHLFK != null)
		{
			IGOMIBMHPKG = IEDCOHHHLFK;
		}
	}

	internal void LLBCBBPMBCC(BPMNBNLGEMC KPFFIOICFPG)
	{
		NOFLGMNDGJN = KPFFIOICFPG;
		HFHCFIBHBEI();
	}

	internal void MKOKDOMLOCB(Vector3[] GKJCDAMEPHK)
	{
		Mesh mesh = CKLOPAMBPEE;
		mesh.vertices = GKJCDAMEPHK;
		mesh.RecalculateBounds();
		HEGMPCEMGBO();
	}

	public CustomLive2dExpressionData.ExpressionFrameData NHOPMILLDMK()
	{
		return new CustomLive2dExpressionData.ExpressionFrameData
		{
			Vertices = CKLOPAMBPEE.vertices,
			ModelOpacity = KMMKDFGCGLI,
			RenderOrder = _renderOrder,
			Enable = BGPKOKAPLMK.enabled
		};
	}

	internal void GAHMFBMCJMH(int ICJPCGOABPI)
	{
		DGCDJNJGJAC = ICJPCGOABPI;
		KIAIBIKAAGO();
	}
}
