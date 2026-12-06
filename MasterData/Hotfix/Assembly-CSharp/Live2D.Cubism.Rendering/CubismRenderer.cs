using System;
using System.Runtime.CompilerServices;
using CustomLive2d;
using Live2D.Cubism.Core;
using Live2D.Cubism.Rendering.Masking;
using UnityEngine;
using UnityEngine.Rendering;

namespace Live2D.Cubism.Rendering;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
[ExecuteInEditMode]
public sealed class CubismRenderer : MonoBehaviour
{
	private struct HAMDOGBBNLM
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

	[HideInInspector]
	[SerializeField]
	private Color _color = Color.white;

	[HideInInspector]
	[SerializeField]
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
	private NHNJGNNINBE _sortingMode;

	[HideInInspector]
	[SerializeField]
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
	private HAMDOGBBNLM MABEMDHBMDC__BackingField;

	[CompilerGenerated]
	private HAMDOGBBNLM AGDCNPEHGON__BackingField;

	private Material PIPFJNEBDHM;

	private Material IGOMIBMHPKG;

	private static MaterialPropertyBlock POCNIKEPPFG;

	[CompilerGenerated]
	private LGCOOONLEED HBDMHDLKCCH__BackingField;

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

	public NHNJGNNINBE NOFLGMNDGJN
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

	private HAMDOGBBNLM JKHEAPCFGCM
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

	private HAMDOGBBNLM EDJPKCEFGBI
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

	public LGCOOONLEED IDNOPJEONGF
	{
		[CompilerGenerated]
		get
		{
			return HBDMHDLKCCH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HBDMHDLKCCH__BackingField = value;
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

	private void HEGMPCEMGBO()
	{
		HAMDOGBBNLM iMBDBDFDNLH = EDJPKCEFGBI;
		iMBDBDFDNLH.JFOAFCDKBNN = true;
		EDJPKCEFGBI = iMBDBDFDNLH;
	}

	private void DBFINBOLDJD()
	{
		HAMDOGBBNLM iMBDBDFDNLH = EDJPKCEFGBI;
		iMBDBDFDNLH.DGFACNCMIJN = true;
		EDJPKCEFGBI = iMBDBDFDNLH;
	}

	internal void JJKOPCIDPKK(int KADMJPCBJHN)
	{
		GGGMNGFNPJH = KADMJPCBJHN;
		HFHCFIBHBEI();
	}

	private void LCPMDBENBDD()
	{
		if (KHDBGIABPDC == null || CKLOPAMBPEE.vertexCount <= 0)
		{
			CubismDrawable component = GetComponent<CubismDrawable>();
			if (KHDBGIABPDC == null)
			{
				KHDBGIABPDC = new Mesh[2];
			}
			for (int i = 0; i < 2; i++)
			{
				Mesh mesh = new Mesh
				{
					name = component.name,
					vertices = component.NILBILDENEF,
					uv = component.HJCOMFHBJJF,
					triangles = component.HJGEGCDHKEF
				};
				mesh.MarkDynamic();
				mesh.RecalculateBounds();
				KHDBGIABPDC[i] = mesh;
			}
		}
	}

	private void CHGIEKFAIDG()
	{
		HAMDOGBBNLM iMBDBDFDNLH = JKHEAPCFGCM;
		iMBDBDFDNLH.KEKMEBINHJL = false;
		JKHEAPCFGCM = iMBDBDFDNLH;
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

	internal void FCIBMHMDMIH(float LEGOKHLBKHL)
	{
		KMMKDFGCGLI = LEGOKHLBKHL;
		BGMHFACEPII();
	}

	private void EKIGDNDOMHF()
	{
		BGPKOKAPLMK.GetPropertyBlock(MHCMFHHCFIA);
		MHCMFHHCFIA.SetTexture("_MainTex", LIOBPLBCILC);
		BGPKOKAPLMK.SetPropertyBlock(MHCMFHHCFIA);
	}

	private void NLLGIDOIOME()
	{
		HAMDOGBBNLM iMBDBDFDNLH = EDJPKCEFGBI;
		iMBDBDFDNLH.KEMJAGBHFOM = true;
		EDJPKCEFGBI = iMBDBDFDNLH;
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

	internal void FPIKEKIJMDM(PLPDBHPGCGE APJLKPNBDBA)
	{
		BGPKOKAPLMK.GetPropertyBlock(MHCMFHHCFIA);
		MHCMFHHCFIA.SetTexture("cubism_MaskTexture", CubismMaskTexture.MEKONCAOKFG(APJLKPNBDBA.IOLKFCPJKBE));
		MHCMFHHCFIA.SetVector("cubism_MaskTile", CBKOCBNOIIN.MEKONCAOKFG(APJLKPNBDBA.ABNEJIKFFJB));
		MHCMFHHCFIA.SetVector("cubism_MaskTransform", GDBFHOCGFDP.MEKONCAOKFG(APJLKPNBDBA.EEICGDNBCHC));
		BGPKOKAPLMK.SetPropertyBlock(MHCMFHHCFIA);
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

	private void FMCKJOGPOGI()
	{
		HAMDOGBBNLM iMBDBDFDNLH = EDJPKCEFGBI;
		iMBDBDFDNLH.EKNLCCBDJMK = true;
		EDJPKCEFGBI = iMBDBDFDNLH;
	}

	private void NHGPCBCDGAF()
	{
		HAMDOGBBNLM iMBDBDFDNLH = JKHEAPCFGCM;
		iMBDBDFDNLH.DGFACNCMIJN = false;
		iMBDBDFDNLH.EKNLCCBDJMK = false;
		JKHEAPCFGCM = iMBDBDFDNLH;
	}

	internal void PDNAOFJAHPA(int LGFJDCBICGP)
	{
		BGPKOKAPLMK.sortingLayerID = LGFJDCBICGP;
	}

	internal void LLBCBBPMBCC(NHNJGNNINBE KPFFIOICFPG)
	{
		NOFLGMNDGJN = KPFFIOICFPG;
		HFHCFIBHBEI();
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

	public void MOPOMKCGNIK()
	{
		if (JKHEAPCFGCM.KEKMEBINHJL)
		{
			HFHCFIBHBEI();
		}
		CHGIEKFAIDG();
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

	internal void DCGGGGGCKFO(float FPOHHBDOIGJ)
	{
		ELAHPNLBCDO = FPOHHBDOIGJ;
		HFHCFIBHBEI();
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
			RenderOrder = DGCDJNJGJAC,
			Enable = BGPKOKAPLMK.enabled
		};
	}

	internal void LNNEPMEBDJG(float IBOOLBDHCFJ)
	{
		KHGBLHKHELF.GetPropertyBlock(MHCMFHHCFIA);
		MHCMFHHCFIA.SetFloat("cubism_ModelOpacity", IBOOLBDHCFJ);
		BGPKOKAPLMK.SetPropertyBlock(MHCMFHHCFIA);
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

	internal void GAHMFBMCJMH(int ICJPCGOABPI)
	{
		DGCDJNJGJAC = ICJPCGOABPI;
		KIAIBIKAAGO();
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

	private void HFHCFIBHBEI()
	{
		if (NOFLGMNDGJN.GPCHOOCFEFP())
		{
			BGPKOKAPLMK.sortingOrder = GGGMNGFNPJH + ((NOFLGMNDGJN == NHNJGNNINBE.BackToFrontOrder) ? (DGCDJNJGJAC + ALCLLEKKDJD) : (-(DGCDJNJGJAC + ALCLLEKKDJD)));
			transform.localPosition = Vector3.zero;
		}
		else
		{
			float num = ((NOFLGMNDGJN == NHNJGNNINBE.BackToFrontZ) ? (0f - ELAHPNLBCDO) : ELAHPNLBCDO);
			BGPKOKAPLMK.sortingOrder = GGGMNGFNPJH + ALCLLEKKDJD;
			transform.localPosition = new Vector3(0f, 0f, (float)DGCDJNJGJAC * num);
		}
	}

	public CustomLive2dDrawableData KMHEJICMDDK(bool OLNAMKHGEJJ = false)
	{
		CustomLive2dDrawableData customLive2dDrawableData = new CustomLive2dDrawableData();
		customLive2dDrawableData.Flags = IDNOPJEONGF.NOIONHMEMJM;
		customLive2dDrawableData.RenderOrder = IDNOPJEONGF.DGCDJNJGJAC;
		customLive2dDrawableData.Opacity = IDNOPJEONGF.KMMKDFGCGLI;
		customLive2dDrawableData.DrawOrder = IDNOPJEONGF.GLGAPBLMBGG;
		if (OLNAMKHGEJJ || IDNOPJEONGF.HLMBAFOGBEE)
		{
			customLive2dDrawableData.VertexPositions = IGAJMMDJDLK.EOHCBHCNLCP(IDNOPJEONGF.NILBILDENEF);
		}
		return customLive2dDrawableData;
	}

	private void DLCDDKGMCOO()
	{
		HAMDOGBBNLM iMBDBDFDNLH = EDJPKCEFGBI;
		iMBDBDFDNLH.KEMJAGBHFOM = false;
		iMBDBDFDNLH.JFOAFCDKBNN = false;
		iMBDBDFDNLH.DGFACNCMIJN = false;
		iMBDBDFDNLH.EKNLCCBDJMK = false;
		EDJPKCEFGBI = iMBDBDFDNLH;
	}

	private void KIAIBIKAAGO()
	{
		HAMDOGBBNLM iMBDBDFDNLH = EDJPKCEFGBI;
		iMBDBDFDNLH.KEKMEBINHJL = true;
		EDJPKCEFGBI = iMBDBDFDNLH;
	}

	public void BPHKHLIPFPP(LGCOOONLEED DMLAAAJAFLL)
	{
		IDNOPJEONGF = DMLAAAJAFLL.MIAONEDPMMA();
		BGPKOKAPLMK.enabled = DMLAAAJAFLL.NFPCBJLKFBL;
		DGCDJNJGJAC = DMLAAAJAFLL.DGCDJNJGJAC;
		HFHCFIBHBEI();
		FCIBMHMDMIH(DMLAAAJAFLL.KMMKDFGCGLI);
		MKOKDOMLOCB(DMLAAAJAFLL.NILBILDENEF);
	}

	private void BMCMICNHOBF()
	{
		if (LIOBPLBCILC == null)
		{
			LIOBPLBCILC = null;
		}
		EKIGDNDOMHF();
	}
}
