using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;
using UnityEngine.Rendering;

public class BACPBJAAMDE : Singleton<BACPBJAAMDE>
{
	[CompilerGenerated]
	private sealed class CIEGAAOBHNB
	{
		public string Color;

		public BACPBJAAMDE _003C_003E4__this;

		public uint EventId;

		public uint LineType;

		internal void ADPIIDKNIKJ()
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(Color))
			{
				ColorUtility.TryParseHtmlString(Color, out var color);
				_003C_003E4__this.EFEBGAHOLHA.get_Item(EventId).CHODPEGKBGD(color);
			}
			if (LineType != 0)
			{
				_003C_003E4__this.EFEBGAHOLHA.get_Item(EventId).HMMFHFCAGFB();
			}
		}

		public CIEGAAOBHNB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class JKOBCJOHMOD
	{
		public string Color;

		public BACPBJAAMDE _003C_003E4__this;

		public uint EventId;

		public uint LineType;

		public JKOBCJOHMOD()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void PILGMMOCMHB()
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(Color))
			{
				ColorUtility.TryParseHtmlString(Color, out var color);
				_003C_003E4__this.EFEBGAHOLHA.get_Item(EventId).CHODPEGKBGD(color);
			}
			if (LineType != 0)
			{
				_003C_003E4__this.EFEBGAHOLHA.get_Item(EventId).HMMFHFCAGFB();
			}
		}
	}

	[CompilerGenerated]
	private sealed class ONODELBPJPB
	{
		public BACPBJAAMDE _003C_003E4__this;

		public KKBEGBNPCPP lineStyle;

		internal void IHEJOJLJPNA()
		{
			foreach (GLKMFDJKPKJ item in _003C_003E4__this.EDNLPEFCNAO)
			{
				item.DKGFNKMGOME = lineStyle;
			}
			_003C_003E4__this.EIGFKMBBIGA.AddRange(_003C_003E4__this.EDNLPEFCNAO);
			_003C_003E4__this.FMKPABPEPLO--;
			if (_003C_003E4__this.FMKPABPEPLO == 0)
			{
				_003C_003E4__this.EHMBPBCEKMA();
			}
		}

		public ONODELBPJPB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class GDDPLBBEGPJ
	{
		public BACPBJAAMDE _003C_003E4__this;

		public PJLBEMJEBEL gridStyle;

		internal void LGMHLCINCCA()
		{
			_003C_003E4__this.JJOBKNPJGNC(gridStyle);
			_003C_003E4__this.GFKCFHLHEDC--;
			if (_003C_003E4__this.GFKCFHLHEDC == 0)
			{
				_003C_003E4__this.GHGLKMPMGAM();
			}
		}

		public GDDPLBBEGPJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class IIFKEELMGON : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BACPBJAAMDE _003C_003E4__this;

		public JFPIKMCLDBB filter;

		public PJLBEMJEBEL gridStyle;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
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
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
		}

		[DebuggerHidden]
		public IIFKEELMGON(int _003C_003E1__state)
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
			BACPBJAAMDE bACPBJAAMDE = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				bACPBJAAMDE.EIHLFICJPHC.Clear();
				bACPBJAAMDE.FONJOOAGOKK.Clear();
				bACPBJAAMDE.DJJGJIBNPAA.Clear();
				_003C_003E2__current = filter.FMNGHHJPAKE(bACPBJAAMDE.EIHLFICJPHC, bACPBJAAMDE.FONJOOAGOKK, bACPBJAAMDE.DJJGJIBNPAA);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				bACPBJAAMDE.KJPEIONBEGK(gridStyle);
				bACPBJAAMDE.BDPEEKGNCAP();
				if (gridStyle == PJLBEMJEBEL.NormalMoveRange && Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI != null)
				{
					GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI;
					float fMDDONDECMJ = ((gEDOJPFMCMG.HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM) ? ((float)gEDOJPFMCMG.LBGONFHHELL * 0.01f) : ((float)gEDOJPFMCMG.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxAp, false) * 0.01f));
					bACPBJAAMDE.MAMHCJCILEI(Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI.BHHDFGNPJGE, fMDDONDECMJ);
				}
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private OGNDAJIEOHA KGDAGIIEEBG;

	private ObjectPool<OPDBIAMPNLO> KJGNENNMEGH = new ObjectPool<OPDBIAMPNLO>(null, (OPDBIAMPNLO x) =>
	{
		x.NALMLFBHNBK();
	}, collectionCheck: true, (OPDBIAMPNLO x) =>
	{
		x.GCOIBHGFMOC();
	});

	private ObjectPool<KCFOBHODAJP> NFMAOHAIAAP = new ObjectPool<KCFOBHODAJP>(null, (KCFOBHODAJP x) =>
	{
		x.NALMLFBHNBK();
	}, collectionCheck: true, (KCFOBHODAJP x) =>
	{
		x.GCOIBHGFMOC();
	});

	private ObjectPool<JIGIPFKDJCE> MDAKBAEBHLH = new ObjectPool<JIGIPFKDJCE>(null, (JIGIPFKDJCE x) =>
	{
		x.NALMLFBHNBK();
	}, collectionCheck: true, (JIGIPFKDJCE x) =>
	{
		x.GCOIBHGFMOC();
	});

	private Dictionary<uint, OPDBIAMPNLO> HJLAAIBBDCH = new Dictionary<uint, OPDBIAMPNLO>();

	private Dictionary<PAOHHKIMGEH, KCFOBHODAJP> DADMONGLMPB = new Dictionary<PAOHHKIMGEH, KCFOBHODAJP>();

	private List<GLKMFDJKPKJ> FGFBJDFEJMB = new List<GLKMFDJKPKJ>();

	private List<GLKMFDJKPKJ> EIGFKMBBIGA = new List<GLKMFDJKPKJ>();

	private List<NCNLJOAEJGK> MJKAPEHADKC = new List<NCNLJOAEJGK>();

	private List<NCNLJOAEJGK> NPOJLPGALGI = new List<NCNLJOAEJGK>();

	private Dictionary<uint, HCMPGNPAIFP> DEPLPCPDJHM = new Dictionary<uint, HCMPGNPAIFP>();

	private HashSet<GameObject> DDCEKIONLJJ = new HashSet<GameObject>();

	private HashSet<GameObject> LDCDCGILMBP = new HashSet<GameObject>();

	private HashSet<GameObject> HKHGFEKIIDP = new HashSet<GameObject>();

	private HashSet<GameObject> LAOJMHHKIAL = new HashSet<GameObject>();

	private HashSet<GameObject> HCMIBALGAJH = new HashSet<GameObject>();

	private Transform MAKOJMMDBKL;

	private Transform JIMHHBNKALJ;

	private Transform ANHNIKLGJLA;

	private Transform EPEHKJFEDNA;

	private Dictionary<uint, JIGIPFKDJCE> HMEFJBDIDCG = new Dictionary<uint, JIGIPFKDJCE>();

	private MAMJDJIICHA HLMPJAPBILN = new MAMJDJIICHA();

	private MIPAILPDBHF JEEDJLAJGEH = new MIPAILPDBHF();

	public static float AJAHAIJOGPF = 1f;

	private Dictionary<uint, uint> NICKIPAFDBN = new Dictionary<uint, uint>();

	private Dictionary<uint, uint> PCMMKCCJKLO = new Dictionary<uint, uint>();

	private Dictionary<uint, uint> JEPBOACIFOO = new Dictionary<uint, uint>();

	private Dictionary<uint, uint> HADHPGDAFPI = new Dictionary<uint, uint>();

	private List<NCNLJOAEJGK> ACIKDIALNHG = new List<NCNLJOAEJGK>();

	private MultiBranchLineCtrl OJEOBOKJGLG;

	private List<MultiBranchLineCtrl> CAHBEOCOGDB = new List<MultiBranchLineCtrl>();

	private Dictionary<uint, MultiBranchLineCtrl> FOICIJPHNHL = new Dictionary<uint, MultiBranchLineCtrl>();

	private HashSet<uint> JCIAPIEABFI = new HashSet<uint>();

	private List<PJBHFIBBAGC> OEDKOJPHGJK = new List<PJBHFIBBAGC>();

	private HashSet<KeyValuePair<uint, uint>> DFKCDKCIFMM = new HashSet<KeyValuePair<uint, uint>>();

	private List<NCNLJOAEJGK> JGLJFOGPJJP = new List<NCNLJOAEJGK>();

	private Dictionary<uint, List<KeyValuePair<uint, uint>>> DJOCOKMPBAF = new Dictionary<uint, List<KeyValuePair<uint, uint>>>();

	private List<MultiBranchLineCtrl> IPBMGGJPAKP = new List<MultiBranchLineCtrl>();

	private Dictionary<uint, MultiBranchLineCtrl> EFEBGAHOLHA = new Dictionary<uint, MultiBranchLineCtrl>();

	private bool IAFNHNPMEDM;

	private List<GLKMFDJKPKJ> MMJNHECOJBC = new List<GLKMFDJKPKJ>();

	private List<uint> KONCJOGHLEN = new List<uint>();

	private List<NCNLJOAEJGK> APOKPPPBLGG = new List<NCNLJOAEJGK>();

	private List<NCNLJOAEJGK> GANIOJCIMPA = new List<NCNLJOAEJGK>();

	private List<GLKMFDJKPKJ> EDNLPEFCNAO = new List<GLKMFDJKPKJ>();

	private List<uint> NIBDANHIKCM = new List<uint>();

	private List<NCNLJOAEJGK> IHIOLOPJJJP = new List<NCNLJOAEJGK>();

	public bool GHCCKPECPLO;

	private AJKNCHEJGEA MGGHBMHEAKF;

	private int KLCCMKMKKCN;

	private Material KBNCHLBMCAK;

	private readonly int GOENEHNBBJM = Shader.PropertyToID("_OpenEffect");

	private readonly int ENFNGGCJPFF = Shader.PropertyToID("_CenterWorldSpace");

	public int GFKCFHLHEDC;

	public int FMKPABPEPLO;

	public List<Action> NGLMIKNEDEI = new List<Action>(8);

	private List<GLKMFDJKPKJ> EIHLFICJPHC = new List<GLKMFDJKPKJ>();

	private List<uint> FONJOOAGOKK = new List<uint>();

	private List<NCNLJOAEJGK> DJJGJIBNPAA = new List<NCNLJOAEJGK>();

	private List<GEDOJPFMCMG> EENGKFAMJGD = new List<GEDOJPFMCMG>();

	private List<long> PDOIONGBBMP = new List<long>();

	private List<uint> GHLPBNIPAGA = new List<uint>();

	private List<GEDOJPFMCMG> NMNAOHIEFGD = new List<GEDOJPFMCMG>();

	public Transform MOAKOEPJAGD
	{
		get
		{
			if (MAKOJMMDBKL == null)
			{
				MAKOJMMDBKL = new GameObject("SceneUIRoot").transform;
			}
			return MAKOJMMDBKL;
		}
	}

	public Transform CBBDCHFDMFO
	{
		get
		{
			if (JIMHHBNKALJ == null)
			{
				JIMHHBNKALJ = new GameObject("CombatGridRoot").transform;
				JIMHHBNKALJ.SetParent(MOAKOEPJAGD);
			}
			return JIMHHBNKALJ;
		}
	}

	public Transform JKGHCGJAIDE
	{
		get
		{
			if (ANHNIKLGJLA == null)
			{
				ANHNIKLGJLA = new GameObject("GridSfxRoot").transform;
				ANHNIKLGJLA.SetParent(MOAKOEPJAGD);
				ANHNIKLGJLA.position = Vector3.zero;
				ANHNIKLGJLA.localScale = Vector3.one;
				ANHNIKLGJLA.rotation = Quaternion.identity;
			}
			return ANHNIKLGJLA;
		}
	}

	private Transform IAONKPOKOPC
	{
		get
		{
			if (EPEHKJFEDNA == null)
			{
				EPEHKJFEDNA = new GameObject("CombatLineRoot").transform;
				EPEHKJFEDNA.SetParent(MOAKOEPJAGD);
			}
			return EPEHKJFEDNA;
		}
	}

	public void IJFMPHHAAOB(List<GLKMFDJKPKJ> JDFOKFJODHB, BHJKFCLIGPC FHAEJGELBFD, HKGPJAKNMDP PAICNDDONKG, GEDOJPFMCMG MJCGECFOFLP, HBLOAPNMMHD IEELGIJIDAL)
	{
		if (PAICNDDONKG == null || !FHAEJGELBFD.ECEGGFLPAOC)
		{
			return;
		}
		IAFNHNPMEDM = true;
		EENGKFAMJGD.Clear();
		PDOIONGBBMP.Clear();
		if (!IAFNHNPMEDM)
		{
			return;
		}
		List<AKMOPIFGKBB> list = global::CBJBMMNFNCJ<List<AKMOPIFGKBB>>.BPNNBLKPKGL();
		FHAEJGELBFD.AHKJAANCABO(list);
		if (list.Count != 0)
		{
			foreach (AKMOPIFGKBB item in list)
			{
				if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(item.BJHIGAPDGBP) != null)
				{
					EENGKFAMJGD.Add(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(item.BJHIGAPDGBP));
					continue;
				}
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE.JOLIBKNKANG(item.BJHIGAPDGBP, LIGNEHLDCCF: true, BJELBPNBMGF.DGMJEHPLIAO(LKPKEOCIFAI.CJBBBNEDPJE.ODJPMGAFOFI));
				PDOIONGBBMP.Add(item.BJHIGAPDGBP);
			}
		}
		List<long> list2 = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE.KPLKOMLBBPE(list2);
		if (list2.Count != 0)
		{
			foreach (long item2 in list2)
			{
				if (FHAEJGELBFD.LPCCKPFEFFD(item2, out var _))
				{
					Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE.JOLIBKNKANG(item2, LIGNEHLDCCF: true, BJELBPNBMGF.DGMJEHPLIAO(LKPKEOCIFAI.CJBBBNEDPJE.ODJPMGAFOFI));
					if (!PDOIONGBBMP.Contains(item2))
					{
						PDOIONGBBMP.Add(item2);
					}
				}
			}
		}
		global::CBJBMMNFNCJ<List<long>>.ReleaseGlobal(list2);
		if (PDOIONGBBMP.Count != 0)
		{
			PBAAAOCGNBO(FHAEJGELBFD);
		}
		if (EENGKFAMJGD.Count != 0)
		{
			LPNPIMFDJIC(EENGKFAMJGD, JDFOKFJODHB, PAICNDDONKG.OHJJNCNJCCN);
		}
	}

	public void JCBAMFAFPNB()
	{
		if (CAHBEOCOGDB == null && FOICIJPHNHL == null)
		{
			return;
		}
		for (int i = 0; i < CAHBEOCOGDB.Count; i++)
		{
			if (CAHBEOCOGDB.get_Item(i) != null && CAHBEOCOGDB.get_Item(i).gameObject != null)
			{
				KBEBLHEANKM.BGEOHDGJPOC(CAHBEOCOGDB.get_Item(i).gameObject);
			}
		}
	}

	public void BDPEEKGNCAP()
	{
		GMCIEBNGJII();
		GHGLKMPMGAM();
		JFPODIIIECH();
	}

	public bool IOJGCOLDACD(uint FLCMAAHGEPI, float MKLGCENPBKL = -1f)
	{
		bool flag = false;
		if (JEPBOACIFOO.TryGetValue(FLCMAAHGEPI, out var value))
		{
			flag = CKJDFJBBJDJ(value, FLCMAAHGEPI);
			if (flag && MKLGCENPBKL > 0f && OJEOBOKJGLG != null)
			{
				OJEOBOKJGLG.FCJDEAAHIDN(MKLGCENPBKL);
			}
		}
		return flag;
	}

	public void OJCAFIFHGBG()
	{
		for (int i = 0; i < NMNAOHIEFGD.Count; i++)
		{
			(NMNAOHIEFGD.get_Item(i).AEMIODFJKKJ as BOJFGPGNBNC)?.KGKLBBJNEKO?.KFDHANEDMIN();
		}
		NMNAOHIEFGD.Clear();
	}

	private OPDBIAMPNLO MBDDDIAFCOD(Transform PPJGFEAOAKE)
	{
		foreach (OPDBIAMPNLO value in HJLAAIBBDCH.Values)
		{
			if (value.HKHNLOMKDMN == PPJGFEAOAKE.gameObject)
			{
				return value;
			}
		}
		return null;
	}

	public void HNBHBJBMANB()
	{
		NPOJLPGALGI.Clear();
	}

	public void IJFMPHHAAOB(List<GLKMFDJKPKJ> JDFOKFJODHB, HKGPJAKNMDP PAICNDDONKG, NCNLJOAEJGK NONABJHDBEM, out List<GEDOJPFMCMG> MCPIMEMKBCB)
	{
		if (PAICNDDONKG == null)
		{
			MCPIMEMKBCB = null;
			return;
		}
		EENGKFAMJGD.Clear();
		PDOIONGBBMP.Clear();
		JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
		foreach (GLKMFDJKPKJ item in JDFOKFJODHB)
		{
			GEDOJPFMCMG gEDOJPFMCMG = jPIBEPHOMCD.OPBKGIGJJMN(item.BHHDFGNPJGE);
			if (gEDOJPFMCMG != null && (PAICNDDONKG.NPIDAGJAJMK(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM, gEDOJPFMCMG, gEDOJPFMCMG.BHHDFGNPJGE, NONABJHDBEM, gEDOJPFMCMG.HCPKAHOHHNO) || PAICNDDONKG.GIHKAGKCKEL == null))
			{
				EENGKFAMJGD.Add(gEDOJPFMCMG);
			}
		}
		LPNPIMFDJIC(EENGKFAMJGD, JDFOKFJODHB, PAICNDDONKG.OHJJNCNJCCN);
		MCPIMEMKBCB = EENGKFAMJGD;
	}

	public void LPNPIMFDJIC(List<GEDOJPFMCMG> FCCLKAPJDNH, List<GLKMFDJKPKJ> JDFOKFJODHB, HOOKCBGHHLC DMLAAAJAFLL)
	{
		OJCAFIFHGBG();
		MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		for (int i = 0; i < FCCLKAPJDNH.Count; i++)
		{
			GEDOJPFMCMG gEDOJPFMCMG = FCCLKAPJDNH.get_Item(i);
			if (gEDOJPFMCMG.LADOMFNPHAO || !(gEDOJPFMCMG.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC))
			{
				continue;
			}
			BOJFGPGNBNC bOJFGPGNBNC2 = bOJFGPGNBNC;
			if (gEDOJPFMCMG is CIEPPHHPGIP)
			{
				foreach (GLKMFDJKPKJ item in JDFOKFJODHB)
				{
					if (item.BHHDFGNPJGE == gEDOJPFMCMG.BHHDFGNPJGE)
					{
						bOJFGPGNBNC2.KGKLBBJNEKO?.KAOHEJJDPAB(1f, FKMFKJHEBJL.CPHMFKINONE(DMLAAAJAFLL, gEDOJPFMCMG));
						NMNAOHIEFGD.Add(gEDOJPFMCMG);
						break;
					}
				}
				continue;
			}
			GHLPBNIPAGA.Clear();
			mLGCBFDMNPA.PHOLBPNDNGM.KFJIBPKCDIP(gEDOJPFMCMG, GHLPBNIPAGA);
			PJMCJFAEDFP pJMCJFAEDFP = mLGCBFDMNPA.JINMJKMEGOE.HEKPCLACADD(gEDOJPFMCMG);
			foreach (uint item2 in GHLPBNIPAGA)
			{
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(item2);
				if (!gEDOJPFMCMG.LADOMFNPHAO)
				{
					foreach (GLKMFDJKPKJ item3 in JDFOKFJODHB)
					{
						if (item3.BHHDFGNPJGE == nCNLJOAEJGK)
						{
							bOJFGPGNBNC2.KGKLBBJNEKO?.KAOHEJJDPAB(1f, FKMFKJHEBJL.CPHMFKINONE(DMLAAAJAFLL, gEDOJPFMCMG));
							NMNAOHIEFGD.Add(gEDOJPFMCMG);
							break;
						}
					}
				}
				else
				{
					bOJFGPGNBNC2.KGKLBBJNEKO?.KFDHANEDMIN();
				}
			}
		}
	}

	public void MAMHCJCILEI(NCNLJOAEJGK AHPBDLGGLLM, float FMDDONDECMJ)
	{
		FMDDONDECMJ = FMDDONDECMJ * 1.8f + 2f;
		if (GHCCKPECPLO)
		{
			MGGHBMHEAKF?.OFCHJEBIIKP();
			MGGHBMHEAKF = null;
			KLCCMKMKKCN = 0;
		}
		GHCCKPECPLO = true;
		if (KBNCHLBMCAK == null)
		{
			OPDBIAMPNLO oPDBIAMPNLO = KJGNENNMEGH.Get();
			oPDBIAMPNLO.LPGHBBNLIFA(new GLKMFDJKPKJ(AHPBDLGGLLM, 1.8f * Vector3.one));
			oPDBIAMPNLO.GHHMGPGKEBD(CBBDCHFDMFO, LELAAMKKANP: false, CAGPDHGMGEG: false);
			KBNCHLBMCAK = oPDBIAMPNLO.OANOGMJOJMG();
			KJGNENNMEGH.Release(oPDBIAMPNLO);
			if (KBNCHLBMCAK == null)
			{
				return;
			}
		}
		Vector3 vector = AHPBDLGGLLM.DNDDFBCEICN;
		KBNCHLBMCAK.SetVector(ENFNGGCJPFF, new Vector4(vector.x, vector.y, vector.z, FMDDONDECMJ));
		KBNCHLBMCAK.SetFloat(GOENEHNBBJM, 0f);
		KBNCHLBMCAK.EnableKeyword("_MOVE_RANGE_EFFECT_ON");
		KLCCMKMKKCN = 0;
		MGGHBMHEAKF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.025f, (object BPHHALPPCME) =>
		{
			KLCCMKMKKCN++;
			if (KBNCHLBMCAK != null)
			{
				KBNCHLBMCAK.SetFloat(GOENEHNBBJM, 0f + 0.125f * (float)KLCCMKMKKCN);
				if (KLCCMKMKKCN == 8)
				{
					GHCCKPECPLO = false;
					MGGHBMHEAKF = null;
					KBNCHLBMCAK.DisableKeyword("_MOVE_RANGE_EFFECT_ON");
				}
			}
		}, null, 8);
	}

	public void NCPJIPCADPP(HHJMIOFNAOC GGOAFPJADHM, List<CCNNNEOBLCH> JEFENJBMPAK, List<NCNLJOAEJGK> IDOJLPAHEGE)
	{
		int num = 0;
		DJOCOKMPBAF.Clear();
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (uint item3 in GGOAFPJADHM.LKBKJBOPILJ)
		{
			DFMGILOAGGB dataById = LKPKEOCIFAI.BCCJLOJOKFF.GetDataById(item3);
			int num2 = 14;
			if (dataById.OLGDGFKCDHD != (FDJIFDAOHGP)num2)
			{
				continue;
			}
			string[] array = dataById.FJOHFBDLKDH.Split(FOLNGIKNDAM.BBGAPLBKDPF);
			List<string> list = array[2].Split(FOLNGIKNDAM.DLOCGCPIOLD).ToList();
			num = int.Parse(array[3]);
			bool flag = false;
			for (int i = 0; i < LKPKEOCIFAI.NFHGNKKDPII.AONOIDOOGME.Count; i++)
			{
				if (LKPKEOCIFAI.NFHGNKKDPII.AONOIDOOGME[i] == num)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				_ = dataById.BLEEPHPJDJO;
				int num3 = int.Parse(array[6]);
				uint dONIJOKCEHD = (uint)(GGOAFPJADHM.GICFPAGICGE * 1000 + num3);
				if (list.Count > 0)
				{
					if (pJMCJFAEDFP == null)
					{
						pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(uint.Parse(list.get_Item(0)));
					}
					NCNLJOAEJGK item = pJMCJFAEDFP.EFNOKNLJFLE(uint.Parse(list.get_Item(0)));
					CCNNNEOBLCH item2 = new CCNNNEOBLCH
					{
						DMLAAAJAFLL = dataById,
						DONIJOKCEHD = dONIJOKCEHD
					};
					JEFENJBMPAK.Add(item2);
					IDOJLPAHEGE.Add(item);
				}
			}
			if (array.Length < 12 || (string.IsNullOrEmpty(array[11]) && !array[11].Equals("0")))
			{
				continue;
			}
			string[] array2 = array[11].Split(FOLNGIKNDAM.BMJKGGMKMKC);
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(uint.Parse(list.get_Item(0)));
			}
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(uint.Parse(list.get_Item(0)));
			global::PPJPCMMKKCL<uint> pPJPCMMKKCL = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
			string[] array3 = array2;
			foreach (string obj in array3)
			{
				string[] array4 = obj.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				if (string.IsNullOrEmpty(obj))
				{
					continue;
				}
				uint num4 = uint.Parse(array4[0]);
				uint value = uint.Parse(array4[1]);
				if (!DJOCOKMPBAF.ContainsKey(nCNLJOAEJGK.GPNEDNDNELJ))
				{
					List<KeyValuePair<uint, uint>> list2 = new List<KeyValuePair<uint, uint>>();
					list2.Add(new KeyValuePair<uint, uint>(num4, value));
					DJOCOKMPBAF.Add(nCNLJOAEJGK.GPNEDNDNELJ, list2);
					if (!pPJPCMMKKCL.Contains(nCNLJOAEJGK.GPNEDNDNELJ))
					{
						pPJPCMMKKCL.Add(nCNLJOAEJGK.GPNEDNDNELJ);
						JGLJFOGPJJP.Add(nCNLJOAEJGK);
					}
					if (!pPJPCMMKKCL.Contains(num4))
					{
						pPJPCMMKKCL.Add(num4);
						JGLJFOGPJJP.Add(pJMCJFAEDFP.EFNOKNLJFLE(num4));
					}
				}
				else
				{
					DJOCOKMPBAF.get_Item(nCNLJOAEJGK.GPNEDNDNELJ).Add(new KeyValuePair<uint, uint>(num4, value));
					if (!pPJPCMMKKCL.Contains(num4))
					{
						pPJPCMMKKCL.Add(num4);
						JGLJFOGPJJP.Add(pJMCJFAEDFP.EFNOKNLJFLE(num4));
					}
				}
			}
			JNIOMFNJBID.EJCOJJOOHFG(pPJPCMMKKCL);
		}
	}

	public bool KGMOIKLCPKB(uint DEEJEJPAMFE, float MKLGCENPBKL = -1f)
	{
		bool flag = false;
		if (HADHPGDAFPI.TryGetValue(DEEJEJPAMFE, out var value))
		{
			flag = CKJDFJBBJDJ(DEEJEJPAMFE, value);
			if (flag && MKLGCENPBKL > 0f && OJEOBOKJGLG != null)
			{
				OJEOBOKJGLG.FCJDEAAHIDN(MKLGCENPBKL);
			}
		}
		return flag;
	}

	private void KJPEIONBEGK(PJLBEMJEBEL EBHIAEGKHGF)
	{
		foreach (GLKMFDJKPKJ item in EIHLFICJPHC)
		{
			if (EBHIAEGKHGF == PJLBEMJEBEL.SkillGridRange)
			{
				item.GODBDPCIMGN = (FONJOOAGOKK.Contains(item.BHHDFGNPJGE.GPNEDNDNELJ) ? PJLBEMJEBEL.BestSkillRange : PJLBEMJEBEL.SkillGridRange);
			}
			else
			{
				item.GODBDPCIMGN = EBHIAEGKHGF;
			}
			if (item.DKGFNKMGOME != KKBEGBNPCPP.FriendSupportAttack && item.DKGFNKMGOME != KKBEGBNPCPP.EnemySupportAttack)
			{
				FGFBJDFEJMB.Add(item);
			}
		}
		GANIOJCIMPA.AddRange(DJJGJIBNPAA);
	}

	public bool AIKJPLLCPAL(uint FLCMAAHGEPI, float MKLGCENPBKL = -1f)
	{
		bool flag = false;
		if (DJOCOKMPBAF.ContainsKey(FLCMAAHGEPI))
		{
			flag = BNEEHLKGOFE(FLCMAAHGEPI);
			if (flag && MKLGCENPBKL > 0f && IPBMGGJPAKP.Count > 0)
			{
				foreach (MultiBranchLineCtrl item in IPBMGGJPAKP)
				{
					if (item.gameObject.activeSelf)
					{
						item.FCJDEAAHIDN(MKLGCENPBKL);
					}
				}
			}
		}
		return flag;
	}

	public void BEFPMFLHCAJ(IPCDJEOIKLI KENJFFOBAGF, List<uint> PEIEIOMAKFM, string PMJNOBKECCA)
	{
		KJDEHCKPLOH();
		if (PEIEIOMAKFM == null)
		{
			return;
		}
		foreach (uint item in PEIEIOMAKFM)
		{
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(item);
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(PMJNOBKECCA);
			if (gameObject != null)
			{
				gameObject.transform.position = new Vector3(nCNLJOAEJGK.DNDDFBCEICN.x, nCNLJOAEJGK.DNDDFBCEICN.y + 0.05f, nCNLJOAEJGK.DNDDFBCEICN.z);
				HCMIBALGAJH.Add(gameObject);
			}
		}
	}

	private void PCPIFGAGDPM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI == JEDDCELOEPH.JEEDBIGHHOM.Auto && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.OPGJCNLGGEB.OOMBBOOCGKH == BBBBFBEABIE.TPS;
		if (MAKOJMMDBKL.gameObject.activeSelf == flag)
		{
			MAKOJMMDBKL.gameObject.SetActive(!flag);
		}
	}

	public void INOMJMFDGCF(NCNLJOAEJGK CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN == null)
		{
			GALBCODFEAH();
		}
		else
		{
			HLMPJAPBILN.Update(CBJNHMPKKCN);
		}
	}

	public void MMEPKKIGJPF(PJLBEMJEBEL EBHIAEGKHGF, EFFMPNFPEJO MODJLNFBHEH, Action EKKHGACDHMG = null)
	{
		GDDPLBBEGPJ CS_0024_003C_003E8__locals10 = new GDDPLBBEGPJ();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.gridStyle = EBHIAEGKHGF;
		MMJNHECOJBC.Clear();
		KONCJOGHLEN.Clear();
		APOKPPPBLGG.Clear();
		if (CS_0024_003C_003E8__locals10.gridStyle == PJLBEMJEBEL.AoeSkillRange)
		{
			GFKCFHLHEDC++;
			MODJLNFBHEH.HKKOALHFELP(MMJNHECOJBC, KONCJOGHLEN, APOKPPPBLGG, () =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.JJOBKNPJGNC(CS_0024_003C_003E8__locals10.gridStyle);
				CS_0024_003C_003E8__locals10._003C_003E4__this.GFKCFHLHEDC = CS_0024_003C_003E8__locals10._003C_003E4__this.GFKCFHLHEDC - 1;
				if (CS_0024_003C_003E8__locals10._003C_003E4__this.GFKCFHLHEDC == 0)
				{
					CS_0024_003C_003E8__locals10._003C_003E4__this.GHGLKMPMGAM();
				}
			});
		}
		else
		{
			MODJLNFBHEH.HKKOALHFELP(MMJNHECOJBC, KONCJOGHLEN, APOKPPPBLGG, EKKHGACDHMG);
			JJOBKNPJGNC(CS_0024_003C_003E8__locals10.gridStyle);
		}
	}

	[CompilerGenerated]
	private void MCKFOHIAOGA(HKGPJAKNMDP KMFLLDEAIFL, HBLOAPNMMHD NAEMNHBEEAM)
	{
		if (NAEMNHBEEAM.PMNBAHFIOLA())
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(NAEMNHBEEAM.GPNEDNDNELJ);
			if (gEDOJPFMCMG != null)
			{
				if (FEIGEFKHBMM.KNHLHBEEDKK(gEDOJPFMCMG.HPMLIOLJFFH, Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.HPMLIOLJFFH))
				{
					MMEPKKIGJPF(PJLBEMJEBEL.HealingSelected, DKEGFJLECIO.HIPMAIDPKOC(gEDOJPFMCMG));
					MMEPKKIGJPF(PJLBEMJEBEL.HealingFriendly, DKEGFJLECIO.LFFCOACJFEC(KMFLLDEAIFL, EDFBCJPLOOD: false, NAEMNHBEEAM));
				}
				else
				{
					MMEPKKIGJPF(PJLBEMJEBEL.EnemySkill, DKEGFJLECIO.DBHOFJJIGCK(gEDOJPFMCMG, KMFLLDEAIFL));
				}
			}
		}
		else
		{
			NCNLJOAEJGK jCMPGFFGENB = NAEMNHBEEAM.MIBCJKCDMDG();
			MMEPKKIGJPF(PJLBEMJEBEL.NormalSkill, DKEGFJLECIO.BAIDCCOPDEG(jCMPGFFGENB));
		}
	}

	public OPDBIAMPNLO KCDEDHOPNDN(Vector2 CDNBFBNDOAL)
	{
		if (KBEBLHEANKM.ACKGOLJHOED(NKKIJGDCLGA.NKAPEHMHMDB, CDNBFBNDOAL, 10000f, KBEBLHEANKM.PMDOBLMEHIK(), out var PFMMHOHNIAA))
		{
			OPDBIAMPNLO oPDBIAMPNLO = MBDDDIAFCOD(PFMMHOHNIAA.transform);
			if (oPDBIAMPNLO != null)
			{
				return oPDBIAMPNLO;
			}
		}
		return null;
	}

	private void ACACIOKGIKK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CIEGAAOBHNB CS_0024_003C_003E8__locals15 = new CIEGAAOBHNB();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		List<List<Vector2Int>> dPNDBEBCAGB = (List<List<Vector2Int>>)IHIJNGMLPPK.PGLIFEADPLM;
		Dictionary<uint, List<KeyValuePair<uint, uint>>> dJOCOKMPBAF = (Dictionary<uint, List<KeyValuePair<uint, uint>>>)IHIJNGMLPPK.NGKDJOAJPGD;
		List<NCNLJOAEJGK> fCCLKAPJDNH = (List<NCNLJOAEJGK>)IHIJNGMLPPK.JOKJKBCBJAG("Targets");
		NCNLJOAEJGK iMJEPJKHLDA = (NCNLJOAEJGK)IHIJNGMLPPK.JOKJKBCBJAG("Source");
		CS_0024_003C_003E8__locals15.EventId = (uint)IHIJNGMLPPK.JOKJKBCBJAG("EventId");
		CS_0024_003C_003E8__locals15.Color = (string)IHIJNGMLPPK.JOKJKBCBJAG("Color");
		CS_0024_003C_003E8__locals15.LineType = (uint)IHIJNGMLPPK.JOKJKBCBJAG("LineType");
		if (EFEBGAHOLHA.ContainsKey(CS_0024_003C_003E8__locals15.EventId))
		{
			EFEBGAHOLHA.get_Item(CS_0024_003C_003E8__locals15.EventId).gameObject.SetActive(value: true);
		}
		else
		{
			MultiBranchLineCtrl value = MultiBranchLineCtrl.LEDHECPALDK(dPNDBEBCAGB, iMJEPJKHLDA, fCCLKAPJDNH, dJOCOKMPBAF, MOAKOEPJAGD);
			EFEBGAHOLHA.Add(CS_0024_003C_003E8__locals15.EventId, value);
		}
		EFEBGAHOLHA.get_Item(CS_0024_003C_003E8__locals15.EventId).LoadingEndAction = () =>
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals15.Color))
			{
				ColorUtility.TryParseHtmlString(CS_0024_003C_003E8__locals15.Color, out var color);
				CS_0024_003C_003E8__locals15._003C_003E4__this.EFEBGAHOLHA.get_Item(CS_0024_003C_003E8__locals15.EventId).CHODPEGKBGD(color);
			}
			if (CS_0024_003C_003E8__locals15.LineType != 0)
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.EFEBGAHOLHA.get_Item(CS_0024_003C_003E8__locals15.EventId).HMMFHFCAGFB();
			}
		};
	}

	public bool KMBGIGKJHGD()
	{
		bool result = false;
		if ((ACIKDIALNHG == null || ACIKDIALNHG.Count == 0) && DJOCOKMPBAF.Count == 0)
		{
			return result;
		}
		JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
		PJMCJFAEDFP pJMCJFAEDFP = null;
		for (int i = 0; i < ACIKDIALNHG.Count; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK = ACIKDIALNHG.get_Item(i);
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(nCNLJOAEJGK.GPNEDNDNELJ);
			}
			if (!NICKIPAFDBN.TryGetValue(nCNLJOAEJGK.GPNEDNDNELJ, out var value))
			{
				continue;
			}
			IReadOnlyList<long> readOnlyList = jPIBEPHOMCD.NHDJJBNMKBM((int)value);
			if (readOnlyList.Count <= 0)
			{
				continue;
			}
			JCIAPIEABFI.Add(nCNLJOAEJGK.GPNEDNDNELJ);
			if (!MHHODAHDCJL(nCNLJOAEJGK.GPNEDNDNELJ))
			{
				continue;
			}
			List<NCNLJOAEJGK> list = new List<NCNLJOAEJGK>(readOnlyList.Count);
			for (int j = 0; j < readOnlyList.Count; j++)
			{
				GEDOJPFMCMG gEDOJPFMCMG = jPIBEPHOMCD.FCEHIPINJJN(readOnlyList.get_Item(j));
				if (gEDOJPFMCMG != null && !gEDOJPFMCMG.LADOMFNPHAO)
				{
					list.Add(gEDOJPFMCMG.HCPKAHOHHNO);
				}
			}
			NCNLJOAEJGK iMJEPJKHLDA = pJMCJFAEDFP.EFNOKNLJFLE(nCNLJOAEJGK.GPNEDNDNELJ);
			CAHBEOCOGDB.Add(MultiBranchLineCtrl.FJCKNDEFDKB(iMJEPJKHLDA, list, ACIKDIALNHG, null, MOAKOEPJAGD));
			CAHBEOCOGDB.get_Item(CAHBEOCOGDB.Count - 1).gameObject.SetActive(value: false);
		}
		foreach (uint key in DJOCOKMPBAF.Keys)
		{
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(key);
			}
			List<NCNLJOAEJGK> list2 = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
			for (int k = 0; k < DJOCOKMPBAF.get_Item(key).Count; k++)
			{
				KeyValuePair<uint, uint> item = new KeyValuePair<uint, uint>(key, DJOCOKMPBAF.get_Item(key).get_Item(k).Key);
				DFKCDKCIFMM.Add(item);
				NCNLJOAEJGK item2 = pJMCJFAEDFP.EFNOKNLJFLE(DJOCOKMPBAF.get_Item(key).get_Item(k).Key);
				list2.Add(item2);
			}
			NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.EFNOKNLJFLE(key);
			if (!FOICIJPHNHL.ContainsKey(nCNLJOAEJGK2.GPNEDNDNELJ))
			{
				FOICIJPHNHL.Add(nCNLJOAEJGK2.GPNEDNDNELJ, MultiBranchLineCtrl.FJCKNDEFDKB(nCNLJOAEJGK2, list2, JGLJFOGPJJP, DJOCOKMPBAF, null, MOAKOEPJAGD));
				FOICIJPHNHL.get_Item(nCNLJOAEJGK2.GPNEDNDNELJ).gameObject.SetActive(value: false);
			}
			global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list2);
		}
		if (CAHBEOCOGDB.Count == ACIKDIALNHG.Count)
		{
			foreach (MultiBranchLineCtrl item3 in CAHBEOCOGDB)
			{
				item3.gameObject.SetActive(value: true);
			}
			result = true;
		}
		foreach (KeyValuePair<uint, MultiBranchLineCtrl> item4 in FOICIJPHNHL)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BHMEHEDDGNI(item4.Key, out var PLDNADKNAIA))
			{
				item4.Value.gameObject.SetActive(PLDNADKNAIA.BGMELEHLILO && !PLDNADKNAIA.LADOMFNPHAO);
			}
		}
		return result;
	}

	public void GALAMJKINGB()
	{
	}

	public void DPOICLKMHNO()
	{
		foreach (GameObject item in DDCEKIONLJJ)
		{
			item.SetActive(value: false);
		}
	}

	public void CKJMPBMDOBD()
	{
		for (int i = 0; i < 64; i++)
		{
			OPDBIAMPNLO oPDBIAMPNLO = new OPDBIAMPNLO();
			oPDBIAMPNLO.CKJMPBMDOBD(CBBDCHFDMFO);
			KJGNENNMEGH.Release(oPDBIAMPNLO);
		}
	}

	public void FEGJJICOOGI(KKBEGBNPCPP HHHOKJIGLBH, EFFMPNFPEJO MODJLNFBHEH, bool DOHDELDIJNE = false)
	{
		ONODELBPJPB CS_0024_003C_003E8__locals11 = new ONODELBPJPB();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.lineStyle = HHHOKJIGLBH;
		MMJNHECOJBC.Clear();
		KONCJOGHLEN.Clear();
		APOKPPPBLGG.Clear();
		if (DOHDELDIJNE)
		{
			EDNLPEFCNAO.Clear();
			NIBDANHIKCM.Clear();
			IHIOLOPJJJP.Clear();
			FMKPABPEPLO++;
			MODJLNFBHEH.HKKOALHFELP(EDNLPEFCNAO, NIBDANHIKCM, IHIOLOPJJJP, () =>
			{
				foreach (GLKMFDJKPKJ item in CS_0024_003C_003E8__locals11._003C_003E4__this.EDNLPEFCNAO)
				{
					item.DKGFNKMGOME = CS_0024_003C_003E8__locals11.lineStyle;
				}
				CS_0024_003C_003E8__locals11._003C_003E4__this.EIGFKMBBIGA.AddRange(CS_0024_003C_003E8__locals11._003C_003E4__this.EDNLPEFCNAO);
				CS_0024_003C_003E8__locals11._003C_003E4__this.FMKPABPEPLO = CS_0024_003C_003E8__locals11._003C_003E4__this.FMKPABPEPLO - 1;
				if (CS_0024_003C_003E8__locals11._003C_003E4__this.FMKPABPEPLO == 0)
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.EHMBPBCEKMA();
				}
			});
			EIGFKMBBIGA.AddRange(EDNLPEFCNAO);
			return;
		}
		MODJLNFBHEH.HKKOALHFELP(MMJNHECOJBC, KONCJOGHLEN, APOKPPPBLGG);
		foreach (GLKMFDJKPKJ item2 in MMJNHECOJBC)
		{
			item2.DKGFNKMGOME = CS_0024_003C_003E8__locals11.lineStyle;
		}
		EIGFKMBBIGA.AddRange(MMJNHECOJBC);
	}

	[CompilerGenerated]
	private void MPIJNDLKJGK(object BPHHALPPCME)
	{
		KLCCMKMKKCN++;
		if (KBNCHLBMCAK != null)
		{
			KBNCHLBMCAK.SetFloat(GOENEHNBBJM, 0f + 0.125f * (float)KLCCMKMKKCN);
			if (KLCCMKMKKCN == 8)
			{
				GHCCKPECPLO = false;
				MGGHBMHEAKF = null;
				KBNCHLBMCAK.DisableKeyword("_MOVE_RANGE_EFFECT_ON");
			}
		}
	}

	private bool MHHODAHDCJL(uint FLCMAAHGEPI)
	{
		MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		MCKPPIFHLGM mCKPPIFHLGM = mLGCBFDMNPA.PHOLBPNDNGM;
		if (mCKPPIFHLGM != null)
		{
			long iHCHOJFOAAJ = mCKPPIFHLGM.LAHGFEMEGBL(FLCMAAHGEPI);
			BIGJNAILOBD bIGJNAILOBD = mLGCBFDMNPA.DKOAFMOOAJI.JPOPHDOMOIH(iHCHOJFOAAJ);
			if (bIGJNAILOBD != null && bIGJNAILOBD.AEMIODFJKKJ != null && bIGJNAILOBD.AEMIODFJKKJ.CLMHKIKNFKA)
			{
				return true;
			}
		}
		return false;
	}

	public void KNPFLJOEKMI(GEDOJPFMCMG MJCGECFOFLP, bool IDJOLHPECMD, uint ADGAEJOCILH = 0u, uint CMIJCFHPPEM = 0u)
	{
		string text = string.Empty;
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(MJCGECFOFLP);
		GEOBAEMHBHB gEOBAEMHBHB = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE;
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM, ignoreEmpty: true);
		if (dataById != null)
		{
			text = dataById.GEGFPOOFMCO.DCALIDMABLO;
		}
		if (text == string.Empty)
		{
			text = "warning_active";
		}
		if (IDJOLHPECMD)
		{
			if (dataById == null || text == string.Empty)
			{
				return;
			}
			NCNLJOAEJGK oEKBDIEELED = pJMCJFAEDFP.EFNOKNLJFLE(ADGAEJOCILH);
			List<NCNLJOAEJGK> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
			CNCNIMPHOAM.ELAEOKOONPP(pJMCJFAEDFP, oEKBDIEELED, fix64.MEKONCAOKFG(0), dataById.EFCKECFGBJO, ref PLDNADKNAIA, (int)dataById.MNJOIOEHOLD, null, (CNCNIMPHOAM.KIODIPANMDI?)null);
			{
				foreach (NCNLJOAEJGK item in PLDNADKNAIA)
				{
					if (pJMCJFAEDFP.BJLHJLFKMMM(item.GPNEDNDNELJ) && !gEOBAEMHBHB.IELDPCDONIK(item.GPNEDNDNELJ))
					{
						if (!NPOJLPGALGI.Contains(item))
						{
							NPOJLPGALGI.Add(item);
						}
						HCMPGNPAIFP value = null;
						if (!DEPLPCPDJHM.TryGetValue(item.GPNEDNDNELJ, out value) && IDJOLHPECMD)
						{
							value = new HCMPGNPAIFP();
							DEPLPCPDJHM.set_Item(item.GPNEDNDNELJ, value);
						}
						string oBPFFNOFNIO = "Buff/" + text;
						value?.KPCBIGPMEIM(item, oBPFFNOFNIO, MJCGECFOFLP);
					}
				}
				return;
			}
		}
		foreach (NCNLJOAEJGK item2 in NPOJLPGALGI)
		{
			if (pJMCJFAEDFP.BJLHJLFKMMM(item2.GPNEDNDNELJ) && !gEOBAEMHBHB.IELDPCDONIK(item2.GPNEDNDNELJ))
			{
				HCMPGNPAIFP value2 = null;
				if (DEPLPCPDJHM.TryGetValue(item2.GPNEDNDNELJ, out value2))
				{
					value2?.FFGCDNAKHJI(item2, MJCGECFOFLP);
				}
			}
		}
	}

	public NCNLJOAEJGK FACDHEHOAHP(Vector2 CDNBFBNDOAL)
	{
		if (!KBEBLHEANKM.ACKGOLJHOED(NKKIJGDCLGA.NKAPEHMHMDB, CDNBFBNDOAL, 10000f, KBEBLHEANKM.FKGPCKDEAIC(), out var PFMMHOHNIAA))
		{
			return null;
		}
		if (PFMMHOHNIAA.transform != null)
		{
			return Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HENIFNGPLIL(PFMMHOHNIAA.transform.position);
		}
		return null;
	}

	public void LPGHBBNLIFA(OGNDAJIEOHA LBAGFFMFJLC, HNOIJIAPLAD PLIAKPIMEOB)
	{
		KGDAGIIEEBG = LBAGFFMFJLC;
		HHJMIOFNAOC gGOAFPJADHM = HOMJKCMHFCE.JPIBJONFMDH(PLIAKPIMEOB.DABMILPHGHA);
		List<CCNNNEOBLCH> list = new List<CCNNNEOBLCH>();
		NCPJIPCADPP(gGOAFPJADHM, list, ACIKDIALNHG);
		for (int i = 0; i < ACIKDIALNHG.Count; i++)
		{
			NICKIPAFDBN.Add(ACIKDIALNHG.get_Item(i).GPNEDNDNELJ, list.get_Item(i).DONIJOKCEHD);
			if (!PCMMKCCJKLO.ContainsKey(list.get_Item(i).DONIJOKCEHD))
			{
				PCMMKCCJKLO.Add(list.get_Item(i).DONIJOKCEHD, ACIKDIALNHG.get_Item(i).GPNEDNDNELJ);
			}
		}
		AJENKABBEBF();
		Singleton<MessageSystemEx>.Instance.AddListener(101140u, OLAKPHGLDDD);
		Singleton<MessageSystemEx>.Instance.AddListener(71u, GIELMDOMKPO);
		Singleton<MessageSystemEx>.Instance.AddListener(673u, MBJGJFCLLNP);
		Singleton<MessageSystemEx>.Instance.AddListener(101194u, ACACIOKGIKK);
		Singleton<MessageSystemEx>.Instance.AddListener(101196u, KMLICEBOIFE);
		Singleton<MessageSystemEx>.Instance.AddListener(101200u, OGBCJEGHNDA);
		Singleton<MessageSystemEx>.Instance.AddListener(101208u, CMMCLDFECAI);
		Singleton<MessageSystemEx>.Instance.AddListener(4294967193u, MHDJBJPOMJB);
		Singleton<MessageSystemEx>.Instance.AddListener(221011u, PCPIFGAGDPM);
		MOAKOEPJAGD.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void GIELMDOMKPO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		IAONKPOKOPC.gameObject.SetActive(value: true);
	}

	public void AOLIFBEKAKO(HCMEGELGGDA MLMLGHLBPJJ, HCMEGELGGDA JFOELAGHNBJ, NCNLJOAEJGK JCMPGFFGENB)
	{
		bool flag = false;
		foreach (PAOHHKIMGEH key in DADMONGLMPB.Keys)
		{
			if (key.PMCIPGIMHCF == JCMPGFFGENB.GPNEDNDNELJ)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			KCFOBHODAJP kCFOBHODAJP = NFMAOHAIAAP.Get();
			kCFOBHODAJP.JACPEEOFFFP(MLMLGHLBPJJ, JCMPGFFGENB);
			Vector3 fEJNILNCPEL = MLMLGHLBPJJ.JEMOHMDKCNI.MPJKALMKEDE(PIMILFHPNJI.ChestNode).OPADFCOKLIM;
			_ = JFOELAGHNBJ.JEMOHMDKCNI.MPJKALMKEDE(PIMILFHPNJI.ChestNode).OPADFCOKLIM;
			kCFOBHODAJP.AIAKCNADNJN(fEJNILNCPEL, JCMPGFFGENB.DNDDFBCEICN, IAONKPOKOPC);
			DADMONGLMPB.Add(new PAOHHKIMGEH(JCMPGFFGENB.GPNEDNDNELJ, 0u, kCFOBHODAJP.DKGFNKMGOME), kCFOBHODAJP);
		}
	}

	public void NKOJEOLPDAG(bool ECACABAAFDJ)
	{
		if (ECACABAAFDJ)
		{
			foreach (KeyValuePair<uint, MultiBranchLineCtrl> item in FOICIJPHNHL)
			{
				if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BHMEHEDDGNI(item.Key, out var PLDNADKNAIA))
				{
					item.Value.gameObject.SetActive(PLDNADKNAIA.BGMELEHLILO);
				}
			}
			return;
		}
		foreach (KeyValuePair<uint, MultiBranchLineCtrl> item2 in FOICIJPHNHL)
		{
			item2.Value.gameObject.SetActive(value: false);
		}
	}

	private void ALLFFJDMIHH()
	{
		if (OJEOBOKJGLG != null && OJEOBOKJGLG.gameObject != null)
		{
			KBEBLHEANKM.BGEOHDGJPOC(OJEOBOKJGLG.gameObject);
		}
		OJEOBOKJGLG = null;
		List<MultiBranchLineCtrl> iPBMGGJPAKP = IPBMGGJPAKP;
		if (iPBMGGJPAKP != null && iPBMGGJPAKP.Count > 0)
		{
			foreach (MultiBranchLineCtrl item in IPBMGGJPAKP)
			{
				if (item != null && item.gameObject != null)
				{
					KBEBLHEANKM.BGEOHDGJPOC(item.gameObject);
				}
			}
		}
		Dictionary<uint, MultiBranchLineCtrl> fOICIJPHNHL = FOICIJPHNHL;
		if (fOICIJPHNHL != null && fOICIJPHNHL.Count > 0)
		{
			foreach (KeyValuePair<uint, MultiBranchLineCtrl> item2 in FOICIJPHNHL)
			{
				if (item2.Value != null && item2.Value.gameObject != null)
				{
					KBEBLHEANKM.BGEOHDGJPOC(item2.Value.gameObject);
				}
			}
		}
		Dictionary<uint, MultiBranchLineCtrl> eFEBGAHOLHA = EFEBGAHOLHA;
		if (eFEBGAHOLHA != null && eFEBGAHOLHA.Count > 0)
		{
			foreach (KeyValuePair<uint, MultiBranchLineCtrl> item3 in EFEBGAHOLHA)
			{
				if (item3.Value != null && item3.Value.gameObject != null)
				{
					KBEBLHEANKM.BGEOHDGJPOC(item3.Value.gameObject);
				}
			}
		}
		FOICIJPHNHL?.Clear();
		IPBMGGJPAKP?.Clear();
		EFEBGAHOLHA?.Clear();
	}

	public void KJDEHCKPLOH()
	{
		foreach (GameObject item in HCMIBALGAJH)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		HCMIBALGAJH.Clear();
	}

	private bool BNEEHLKGOFE(uint FLCMAAHGEPI)
	{
		if (!MHHODAHDCJL(FLCMAAHGEPI))
		{
			return false;
		}
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		NCNLJOAEJGK iMJEPJKHLDA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(FLCMAAHGEPI);
		foreach (KeyValuePair<uint, uint> item2 in DJOCOKMPBAF.get_Item(FLCMAAHGEPI))
		{
			NCNLJOAEJGK item = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(item2.Key);
			list.Add(item);
		}
		foreach (MultiBranchLineCtrl item3 in IPBMGGJPAKP)
		{
			item3.gameObject.SetActive(value: false);
		}
		if (IPBMGGJPAKP.Count == 0)
		{
			IPBMGGJPAKP.Add(MultiBranchLineCtrl.FJCKNDEFDKB(iMJEPJKHLDA, list, JGLJFOGPJJP, DJOCOKMPBAF, null, MOAKOEPJAGD));
		}
		else
		{
			IPBMGGJPAKP.get_Item(0).gameObject.SetActive(value: true);
			IPBMGGJPAKP.get_Item(0).LPGHBBNLIFA(iMJEPJKHLDA, list, JGLJFOGPJJP, DJOCOKMPBAF);
		}
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
		return true;
	}

	private void FFANBNMACEL(bool IDJOLHPECMD)
	{
		if (IDJOLHPECMD)
		{
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.OHBBFBHOKMB();
		}
		else
		{
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.KCPIJOKGEBO();
		}
	}

	public void PBAAAOCGNBO(BHJKFCLIGPC PPGAIENCJIM)
	{
		IPCDJEOIKLI iPCDJEOIKLI = null;
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		foreach (long item in PDOIONGBBMP)
		{
			iPCDJEOIKLI = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.GIBOGLIBHNJ.GJFDLIMHNGA(item);
			iPCDJEOIKLI?.CCJDPBMHPLI(PPGAIENCJIM, list);
		}
		BEFPMFLHCAJ(iPCDJEOIKLI, list, "Assets/ArtsResource/Effect/Effect_sum/Scene/fragile_effect.prefab");
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
	}

	private void MHDJBJPOMJB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (KeyValuePair<uint, MultiBranchLineCtrl> item in FOICIJPHNHL)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BHMEHEDDGNI(item.Key, out var PLDNADKNAIA))
			{
				item.Value.gameObject.SetActive(PLDNADKNAIA.BGMELEHLILO && !PLDNADKNAIA.LADOMFNPHAO);
			}
		}
	}

	public void Update()
	{
		if (OEDKOJPHGJK.Count <= 0)
		{
			return;
		}
		for (int num = OEDKOJPHGJK.Count - 1; num >= 0; num--)
		{
			if (!OEDKOJPHGJK.get_Item(num).Update())
			{
				OEDKOJPHGJK.RemoveAt(num);
			}
		}
		if (OEDKOJPHGJK.Count == 0)
		{
			BDPEEKGNCAP();
		}
	}

	public void IPKFIHBCGGK(bool IBMDHCFIMDO = true)
	{
		MCHHBGNOAFD();
		FGFBJDFEJMB.Clear();
		OJCAFIFHGBG();
		AGDADFPKGKE();
		if (IBMDHCFIMDO)
		{
			GALBCODFEAH();
		}
		GFKCFHLHEDC = 0;
		foreach (GameObject item in LDCDCGILMBP)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		LDCDCGILMBP.Clear();
		MCEBACNDNOO();
		foreach (KeyValuePair<uint, OPDBIAMPNLO> item2 in HJLAAIBBDCH)
		{
			KJGNENNMEGH.Release(item2.Value);
		}
		HJLAAIBBDCH.Clear();
		foreach (JIGIPFKDJCE value in HMEFJBDIDCG.Values)
		{
			MDAKBAEBHLH.Release(value);
		}
		HMEFJBDIDCG.Clear();
		GANIOJCIMPA.Clear();
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.LPKIKJLHIMG?.HBCDNDLIGBA();
	}

	private bool NJAOOEJBDNI(uint NFIFNLJNCJD)
	{
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		bool result = false;
		foreach (MultiBranchLineCtrl item2 in IPBMGGJPAKP)
		{
			item2.gameObject.SetActive(value: false);
		}
		int count = IPBMGGJPAKP.Count;
		int num = 0;
		foreach (uint key in DJOCOKMPBAF.Keys)
		{
			if (!MHHODAHDCJL(key))
			{
				continue;
			}
			list.Clear();
			foreach (KeyValuePair<uint, uint> item3 in DJOCOKMPBAF.get_Item(key))
			{
				if (item3.Key != NFIFNLJNCJD)
				{
					continue;
				}
				PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(NFIFNLJNCJD);
				if (list.Count == 0)
				{
					foreach (KeyValuePair<uint, uint> item4 in DJOCOKMPBAF.get_Item(key))
					{
						NCNLJOAEJGK item = pJMCJFAEDFP.EFNOKNLJFLE(item4.Key);
						list.Add(item);
					}
				}
				NCNLJOAEJGK pMOGLGNNNAA = pJMCJFAEDFP.EFNOKNLJFLE(item3.Key);
				NCNLJOAEJGK iMJEPJKHLDA = pJMCJFAEDFP.EFNOKNLJFLE(key);
				if (num > count - 1)
				{
					IPBMGGJPAKP.Add(MultiBranchLineCtrl.FJCKNDEFDKB(iMJEPJKHLDA, list, JGLJFOGPJJP, DJOCOKMPBAF, pMOGLGNNNAA, MOAKOEPJAGD));
				}
				else
				{
					IPBMGGJPAKP.get_Item(num).gameObject.SetActive(value: true);
					IPBMGGJPAKP.get_Item(num).LPGHBBNLIFA(iMJEPJKHLDA, list, JGLJFOGPJJP, DJOCOKMPBAF, pMOGLGNNNAA);
					result = true;
				}
				num++;
			}
		}
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
		return result;
	}

	public void NEEGPJCCEAL(IReadOnlyList<uint> PEIEIOMAKFM, bool JLDANEKNAAH = true)
	{
		MCEBACNDNOO();
		if (PEIEIOMAKFM == null)
		{
			return;
		}
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (uint item in PEIEIOMAKFM)
		{
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(item);
			}
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(item);
			string oICLNGFHCKK = (JLDANEKNAAH ? "interaction_grid" : "interaction_disable_grid");
			GameObject gameObject = (GameObject)Singleton<JIHMNDGPNMF>.Instance.LOEAKIEGMMD(oICLNGFHCKK);
			if (gameObject != null)
			{
				gameObject.transform.SetParent(MOAKOEPJAGD);
				gameObject.transform.position = new Vector3(nCNLJOAEJGK.DNDDFBCEICN.x, nCNLJOAEJGK.DNDDFBCEICN.y + 0.05f, nCNLJOAEJGK.DNDDFBCEICN.z);
				HKHGFEKIIDP.Add(gameObject);
			}
		}
	}

	public void IKKIMDEOMJF(List<uint> EKJBFIPKFGP, string PPFLANOKOJN)
	{
		if (!int.TryParse(PPFLANOKOJN, out var result))
		{
			return;
		}
		BMLDAMNKKHM dataById = LKPKEOCIFAI.ADJDBMLBBKO.GetDataById(result);
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (uint item in EKJBFIPKFGP)
		{
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(item);
			}
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(item);
			GameObject gameObject = (GameObject)Singleton<JIHMNDGPNMF>.Instance.NHBIPOGGIAJ(dataById.OPGMMCKPDLJ);
			if (gameObject != null)
			{
				gameObject.transform.SetParent(JKGHCGJAIDE);
				gameObject.transform.position = new Vector3(nCNLJOAEJGK.DNDDFBCEICN.x, nCNLJOAEJGK.DNDDFBCEICN.y + 0.05f, nCNLJOAEJGK.DNDDFBCEICN.z);
				LDCDCGILMBP.Add(gameObject);
			}
		}
	}

	public GameObject LFNEOKLGHKB()
	{
		if (DDCEKIONLJJ.Count > 0)
		{
			GameObject gameObject = DDCEKIONLJJ.First();
			DDCEKIONLJJ.Remove(gameObject);
			gameObject.SetActive(value: true);
			return gameObject;
		}
		GameObject gameObject2 = Singleton<JIHMNDGPNMF>.Instance.FEFGPJKFHJM("Effect/GridSfx/direction_choose.prefab");
		if (gameObject2 != null)
		{
			gameObject2.transform.SetParent(MOAKOEPJAGD);
		}
		return gameObject2;
	}

	public void HMFDDMOFFOC(GameObject LLJMDMEOLKJ, bool NMBFAHLNFFF = false)
	{
		if (LLJMDMEOLKJ != null)
		{
			LLJMDMEOLKJ.transform.SetParent(MOAKOEPJAGD);
		}
		LLJMDMEOLKJ.SetActive(NMBFAHLNFFF);
		DDCEKIONLJJ.Add(LLJMDMEOLKJ);
	}

	public void IPILJGLIIAC()
	{
		FGFBJDFEJMB.Clear();
	}

	private void JJOBKNPJGNC(PJLBEMJEBEL EBHIAEGKHGF)
	{
		foreach (GLKMFDJKPKJ item in MMJNHECOJBC)
		{
			if (EBHIAEGKHGF == PJLBEMJEBEL.SkillGridRange)
			{
				item.GODBDPCIMGN = (KONCJOGHLEN.Contains(item.BHHDFGNPJGE.GPNEDNDNELJ) ? PJLBEMJEBEL.BestSkillRange : PJLBEMJEBEL.SkillGridRange);
			}
			else
			{
				item.GODBDPCIMGN = EBHIAEGKHGF;
			}
			if (item.DKGFNKMGOME != KKBEGBNPCPP.FriendSupportAttack && item.DKGFNKMGOME != KKBEGBNPCPP.EnemySupportAttack)
			{
				FGFBJDFEJMB.Add(item);
			}
		}
		GANIOJCIMPA.AddRange(APOKPPPBLGG);
	}

	public void JFPODIIIECH()
	{
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		HFHPGDOKJOH hFHPGDOKJOH = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG;
		if (Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI != null && Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI is MJDGGFCLNLM mJDGGFCLNLM)
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGABHEBAFOH(list, (int)mJDGGFCLNLM.GPNEDNDNELJ);
			if (list.Count == 0)
			{
				hFHPGDOKJOH.FAGLKBMDNPK();
			}
			else
			{
				hFHPGDOKJOH.GIEGBILCCKE(list, StageSide.Player2);
			}
		}
		else
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGABHEBAFOH(list);
			if (list.Count == 0)
			{
				hFHPGDOKJOH.FAGLKBMDNPK();
			}
			else
			{
				hFHPGDOKJOH.GIEGBILCCKE(list, StageSide.Player2);
			}
		}
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
	}

	public void MBJGJFCLLNP(DNJBEJGCEKM DEBMNNHHPOB)
	{
		uint key = (uint)DEBMNNHHPOB.PGLIFEADPLM;
		bool active = (bool)DEBMNNHHPOB.NGKDJOAJPGD;
		if (FOICIJPHNHL.ContainsKey(key))
		{
			FOICIJPHNHL.get_Item(key).gameObject.SetActive(active);
		}
	}

	[CompilerGenerated]
	private void BIBFBDKPJCF(HBLOAPNMMHD NAEMNHBEEAM)
	{
		if (NAEMNHBEEAM.PMNBAHFIOLA())
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(NAEMNHBEEAM.GPNEDNDNELJ);
			if (gEDOJPFMCMG != null && !gEDOJPFMCMG.IIKLIGKJFEH)
			{
				bool flag = FEIGEFKHBMM.KNHLHBEEDKK(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.HPMLIOLJFFH, gEDOJPFMCMG.HPMLIOLJFFH);
				FEGJJICOOGI(flag ? KKBEGBNPCPP.AllyHighlight : KKBEGBNPCPP.Highlight, DKEGFJLECIO.HIPMAIDPKOC(gEDOJPFMCMG));
			}
		}
	}

	private void EHMBPBCEKMA()
	{
		foreach (GLKMFDJKPKJ item in EIGFKMBBIGA)
		{
			PAOHHKIMGEH key = new PAOHHKIMGEH(item.BHHDFGNPJGE.GPNEDNDNELJ, (item.EBFAGBDLGDJ != null) ? item.EBFAGBDLGDJ.BHHDFGNPJGE.GPNEDNDNELJ : 0u, item.DKGFNKMGOME);
			PAOHHKIMGEH key2 = default;
			int num = 1;
			foreach (PAOHHKIMGEH key3 in DADMONGLMPB.Keys)
			{
				if (key3.PMCIPGIMHCF != item.BHHDFGNPJGE.GPNEDNDNELJ)
				{
					continue;
				}
				if (key3.DKGFNKMGOME != KKBEGBNPCPP.AllEnemyAttack && item.DKGFNKMGOME != KKBEGBNPCPP.AllEnemyAttack && key3.DKGFNKMGOME != KKBEGBNPCPP.FriendSupportAttack && item.DKGFNKMGOME != KKBEGBNPCPP.FriendSupportAttack && key3.DKGFNKMGOME != KKBEGBNPCPP.EnemySupportAttack && item.DKGFNKMGOME != KKBEGBNPCPP.EnemySupportAttack)
				{
					if (key3.DKGFNKMGOME < item.DKGFNKMGOME)
					{
						key2 = key3;
						num = 4;
					}
					else
					{
						num = 8;
					}
				}
				else
				{
					num = 2;
				}
				break;
			}
			if ((num & 8) != 0)
			{
				continue;
			}
			if ((num & 1) != 0)
			{
				if (!DADMONGLMPB.ContainsKey(key))
				{
					KCFOBHODAJP kCFOBHODAJP = NFMAOHAIAAP.Get();
					kCFOBHODAJP.LPGHBBNLIFA(item);
					DADMONGLMPB.Add(key, kCFOBHODAJP);
				}
				else
				{
					UnityEngine.Debug.LogError($"同一格子的同种类型线是不是多算了，from格子id：{key.PMCIPGIMHCF}，to格子id:{key.ANEFJONIDMM} 线类型{key.DKGFNKMGOME}");
				}
			}
			if ((num & 2) != 0 && !DADMONGLMPB.ContainsKey(key))
			{
				KCFOBHODAJP kCFOBHODAJP2 = NFMAOHAIAAP.Get();
				kCFOBHODAJP2.LPGHBBNLIFA(item);
				DADMONGLMPB.Add(key, kCFOBHODAJP2);
			}
			if ((num & 4) != 0)
			{
				if (!DADMONGLMPB.ContainsKey(key))
				{
					KCFOBHODAJP kCFOBHODAJP3 = DADMONGLMPB.get_Item(key2);
					kCFOBHODAJP3.LPGHBBNLIFA(item);
					DADMONGLMPB.Add(key, kCFOBHODAJP3);
					DADMONGLMPB.Remove(key2);
				}
				else
				{
					UnityEngine.Debug.LogError($"同一格子的同种类型线是不是多算了，from格子id：{key.PMCIPGIMHCF}，to格子id:{key.ANEFJONIDMM} 线类型{key.DKGFNKMGOME}");
				}
			}
		}
		bool flag = false;
		bool flag2 = false;
		foreach (KCFOBHODAJP value in DADMONGLMPB.Values)
		{
			if (value.DKGFNKMGOME == KKBEGBNPCPP.FriendSupportAttack)
			{
				flag2 = true;
			}
			if (value.DKGFNKMGOME == KKBEGBNPCPP.EnemySupportAttack)
			{
				flag = true;
			}
		}
		foreach (KCFOBHODAJP value2 in DADMONGLMPB.Values)
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(value2.KBMONOHFAIG.GPNEDNDNELJ);
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(value2.KBMONOHFAIG.GPNEDNDNELJ);
			if (gEDOJPFMCMG != null && gEDOJPFMCMG.NLCEOGLCJCH != FEEBKCEFLHH.eSupport && gEDOJPFMCMG.GFBBPOKJGNF == GFBBPOKJGNF.kAlive)
			{
				value2.GHHMGPGKEBD(IAONKPOKOPC, flag & flag2);
			}
		}
	}

	private void KMLICEBOIFE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool active = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		foreach (uint item in (List<uint>)IHIJNGMLPPK.NGKDJOAJPGD)
		{
			if (EFEBGAHOLHA.TryGetValue(item, out var value))
			{
				value.gameObject.SetActive(active);
			}
		}
	}

	public void CHOPFINCLFN(bool ECACABAAFDJ)
	{
		if (ECACABAAFDJ)
		{
			foreach (KeyValuePair<uint, bool> item in Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.FGCKOIFMBFB.FNNBMONBEJP())
			{
				if (EFEBGAHOLHA.TryGetValue(item.Key, out var value))
				{
					value.gameObject.SetActive(item.Value);
				}
			}
			return;
		}
		foreach (KeyValuePair<uint, MultiBranchLineCtrl> item2 in EFEBGAHOLHA)
		{
			item2.Value.gameObject.SetActive(value: false);
		}
	}

	public void KGLBMNBHBCE()
	{
		EIGFKMBBIGA.Clear();
		foreach (KCFOBHODAJP value in DADMONGLMPB.Values)
		{
			NFMAOHAIAAP.Release(value);
		}
		DADMONGLMPB.Clear();
		FMKPABPEPLO = 0;
	}

	private void OGBCJEGHNDA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool flag = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		uint num = (uint)IHIJNGMLPPK.NGKDJOAJPGD;
		if (EFEBGAHOLHA.TryGetValue(num, out var value))
		{
			value.gameObject.SetActive(flag);
			return;
		}
		string[] array = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(num).FJOHFBDLKDH.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		List<bool> list = new List<bool>();
		List<List<uint>> list2 = new List<List<uint>>();
		uint jEDDAKJPADI = uint.Parse(array[0]);
		string lFPLAOOIIHC = array[1];
		if (array.Length >= 3)
		{
			string[] array2 = array[2].Split(FOLNGIKNDAM.BMJKGGMKMKC);
			for (int i = 0; i < array2.Length; i++)
			{
				list2.Add(new List<uint>());
				string[] array3 = array2[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				list.Add(bool.Parse(array3[0]));
				string[] array4 = array3[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (uint num2 = 0u; num2 < array4.Length; num2++)
				{
					list2.get_Item(i).Add(uint.Parse(array4[num2]));
				}
			}
		}
		LJAKIGKIECE(jEDDAKJPADI, lFPLAOOIIHC, list, list2, num, flag);
	}

	public (KAJPBNMHECA, KAJPBNMHECA, KAJPBNMHECA, KAJPBNMHECA) ELIADDONFFO(NCNLJOAEJGK OEKBDIEELED, int ELMIMECHFIN, int MCDAKDBJJPP)
	{
		MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		return CNCNIMPHOAM.OCCIDCPCFOK(mLGCBFDMNPA.JINMJKMEGOE.HEKPCLACADD(OEKBDIEELED), mLGCBFDMNPA.NAGCHEHLIDE, OEKBDIEELED, ELMIMECHFIN, MCDAKDBJJPP);
	}

	public void PKLLCDNIOEI(IPCDJEOIKLI KENJFFOBAGF)
	{
		IReadOnlyList<uint> readOnlyList = KENJFFOBAGF.JGJEOPLGMCP;
		string lJOKKHADJFE = KENJFFOBAGF.GEHJGFLHBMA.OPGMMCKPDLJ;
		DPOGLBDMGHL();
		KJDEHCKPLOH();
		if (readOnlyList == null)
		{
			return;
		}
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (uint item in readOnlyList)
		{
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(item);
			}
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(item);
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			if (gameObject != null)
			{
				gameObject.transform.position = new Vector3(nCNLJOAEJGK.DNDDFBCEICN.x, nCNLJOAEJGK.DNDDFBCEICN.y + 0.05f, nCNLJOAEJGK.DNDDFBCEICN.z);
				gameObject.transform.localEulerAngles = new Vector3(0f, KENJFFOBAGF.JBAADMBMJJE, 0f);
				LAOJMHHKIAL.Add(gameObject);
			}
		}
	}

	private void GHGLKMPMGAM()
	{
		foreach (GLKMFDJKPKJ item in FGFBJDFEJMB)
		{
			if (!HJLAAIBBDCH.ContainsKey(item.BHHDFGNPJGE.GPNEDNDNELJ))
			{
				OPDBIAMPNLO oPDBIAMPNLO = KJGNENNMEGH.Get();
				HJLAAIBBDCH.Add(item.BHHDFGNPJGE.GPNEDNDNELJ, oPDBIAMPNLO);
				oPDBIAMPNLO.LPGHBBNLIFA(item);
				continue;
			}
			OPDBIAMPNLO oPDBIAMPNLO2 = HJLAAIBBDCH.get_Item(item.BHHDFGNPJGE.GPNEDNDNELJ);
			if (oPDBIAMPNLO2.GODBDPCIMGN <= item.GODBDPCIMGN)
			{
				oPDBIAMPNLO2.LPGHBBNLIFA(item);
			}
		}
		foreach (OPDBIAMPNLO value in HJLAAIBBDCH.Values)
		{
			value.GHHMGPGKEBD(CBBDCHFDMFO, LELAAMKKANP: false, CAGPDHGMGEG: false);
		}
		foreach (NCNLJOAEJGK item2 in GANIOJCIMPA)
		{
			bool flag = true;
			foreach (OPDBIAMPNLO value2 in HJLAAIBBDCH.Values)
			{
				if (value2.LLMDEDJFAED.GPNEDNDNELJ == item2.GPNEDNDNELJ)
				{
					flag = false;
					break;
				}
			}
			if (flag && !HMEFJBDIDCG.ContainsKey(item2.GPNEDNDNELJ))
			{
				JIGIPFKDJCE jIGIPFKDJCE = MDAKBAEBHLH.Get();
				jIGIPFKDJCE.LPGHBBNLIFA(item2);
				HMEFJBDIDCG.Add(item2.GPNEDNDNELJ, jIGIPFKDJCE);
			}
		}
	}

	public bool MFOOBDPLJHG(GEDOJPFMCMG LMCLLHKLKJH, float MKLGCENPBKL = -1f)
	{
		bool flag = false;
		int num = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.LHICNPPAMEJ(LMCLLHKLKJH.GPNEDNDNELJ);
		if (num != -1 && PCMMKCCJKLO.TryGetValue((uint)num, out var value))
		{
			flag = MFOOBDPLJHG(num, value);
			if (flag && MKLGCENPBKL > 0f && OJEOBOKJGLG != null)
			{
				OJEOBOKJGLG.FCJDEAAHIDN(MKLGCENPBKL);
			}
		}
		return flag;
	}

	public bool EILJNIIHPMJ(uint DEEJEJPAMFE, float MKLGCENPBKL = -1f)
	{
		bool flag = false;
		flag = NJAOOEJBDNI(DEEJEJPAMFE);
		if (flag && MKLGCENPBKL > 0f && IPBMGGJPAKP.Count > 0)
		{
			foreach (MultiBranchLineCtrl item in IPBMGGJPAKP)
			{
				if (item.gameObject.activeSelf)
				{
					item.FCJDEAAHIDN(MKLGCENPBKL);
				}
			}
		}
		return flag;
	}

	public void MOCOIFEIJGH(PJLBEMJEBEL EBHIAEGKHGF, DKEGFJLECIO.BDFAIGBLIHP MODJLNFBHEH, AKBIIOMOEJA LKAOOFNDINI, float DPMJPOOHALF, StageSide JHFANBOIACB)
	{
		MMJNHECOJBC.Clear();
		KONCJOGHLEN.Clear();
		APOKPPPBLGG.Clear();
		MODJLNFBHEH.HKKOALHFELP(MMJNHECOJBC, KONCJOGHLEN, APOKPPPBLGG, LKAOOFNDINI, DPMJPOOHALF, JHFANBOIACB);
		JJOBKNPJGNC(EBHIAEGKHGF);
	}

	[IteratorStateMachine(typeof(IIFKEELMGON))]
	private IEnumerator EGBDPMMEHHP(PJLBEMJEBEL EBHIAEGKHGF, JFPIKMCLDBB MODJLNFBHEH)
	{
		//yield-return decompiler failed: Could not find currentField
		return new IIFKEELMGON(0)
		{
			_003C_003E4__this = this,
			gridStyle = EBHIAEGKHGF,
			filter = MODJLNFBHEH
		};
	}

	public void CILHIMBHFAP(List<uint> OJOPDNLEDJM)
	{
		MCHHBGNOAFD();
		foreach (uint item in OJOPDNLEDJM)
		{
			if (HJLAAIBBDCH.ContainsKey(item))
			{
				KJGNENNMEGH.Release(HJLAAIBBDCH.get_Item(item));
				HJLAAIBBDCH.Remove(item);
			}
		}
		OJCAFIFHGBG();
		AGDADFPKGKE();
		foreach (JIGIPFKDJCE value in HMEFJBDIDCG.Values)
		{
			MDAKBAEBHLH.Release(value);
		}
		HMEFJBDIDCG.Clear();
		GANIOJCIMPA.Clear();
		foreach (uint item2 in OJOPDNLEDJM)
		{
			foreach (GLKMFDJKPKJ item3 in FGFBJDFEJMB)
			{
				if (item3.BHHDFGNPJGE.GPNEDNDNELJ != item2)
				{
					continue;
				}
				if (!HJLAAIBBDCH.ContainsKey(item3.BHHDFGNPJGE.GPNEDNDNELJ))
				{
					OPDBIAMPNLO oPDBIAMPNLO = KJGNENNMEGH.Get();
					HJLAAIBBDCH.Add(item3.BHHDFGNPJGE.GPNEDNDNELJ, oPDBIAMPNLO);
					oPDBIAMPNLO.LPGHBBNLIFA(item3);
					continue;
				}
				OPDBIAMPNLO oPDBIAMPNLO2 = HJLAAIBBDCH.get_Item(item3.BHHDFGNPJGE.GPNEDNDNELJ);
				if (oPDBIAMPNLO2.GODBDPCIMGN <= item3.GODBDPCIMGN)
				{
					oPDBIAMPNLO2.LPGHBBNLIFA(item3);
				}
			}
		}
		foreach (uint item4 in OJOPDNLEDJM)
		{
			if (HJLAAIBBDCH.ContainsKey(item4))
			{
				HJLAAIBBDCH.get_Item(item4).GHHMGPGKEBD(CBBDCHFDMFO, LELAAMKKANP: false, CAGPDHGMGEG: false);
			}
		}
		foreach (NCNLJOAEJGK item5 in GANIOJCIMPA)
		{
			bool flag = true;
			foreach (OPDBIAMPNLO value2 in HJLAAIBBDCH.Values)
			{
				if (value2.LLMDEDJFAED.GPNEDNDNELJ == item5.GPNEDNDNELJ)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				JIGIPFKDJCE jIGIPFKDJCE = MDAKBAEBHLH.Get();
				jIGIPFKDJCE.LPGHBBNLIFA(item5);
				if (!HMEFJBDIDCG.ContainsKey(item5.GPNEDNDNELJ))
				{
					HMEFJBDIDCG.Add(item5.GPNEDNDNELJ, jIGIPFKDJCE);
				}
				else
				{
					HMEFJBDIDCG.set_Item(item5.GPNEDNDNELJ, jIGIPFKDJCE);
				}
			}
		}
	}

	public void FOCODIFONDK()
	{
		CEECFOBODNN();
		EHMBPBCEKMA();
	}

	private void CJBHHOOEHDG()
	{
		uint num = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ;
		AAANIBKCFLG dataById = LKPKEOCIFAI.KKNNGKFGEEL.GetDataById(num, ignoreEmpty: true);
		if (dataById == null || dataById.NIGKAKJPCEH == null || dataById.NIGKAKJPCEH.Length <= 0)
		{
			return;
		}
		foreach (uint item in dataById.NIGKAKJPCEH)
		{
			if (item != 0)
			{
				GJIINNKMKIG dataById2 = LKPKEOCIFAI.HBIFALNHNIJ.GetDataById(item);
				if (dataById2 != null)
				{
					Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(dataById2.JCMPGFFGENB);
				}
			}
		}
	}

	public void PMFPILEBLEK(List<GLKMFDJKPKJ> JDFOKFJODHB, KKLFNLOPMHB LJBGJCEBIFN, DJNKOKAJJMF OFGKMCAMJFI, bool AMOOLJBNHJH)
	{
		HKGPJAKNMDP hKGPJAKNMDP = LJBGJCEBIFN.FCEENHGHECC;
		GEDOJPFMCMG gEDOJPFMCMG = hKGPJAKNMDP.GIHKAGKCKEL as GEDOJPFMCMG;
		NCNLJOAEJGK nCNLJOAEJGK = LJBGJCEBIFN.IIGNFPLPFGL(gEDOJPFMCMG);
		GEDOJPFMCMG gEDOJPFMCMG2 = gEDOJPFMCMG;
		if (gEDOJPFMCMG2 == null || hKGPJAKNMDP == null)
		{
			return;
		}
		NCNLJOAEJGK nCNLJOAEJGK2 = nCNLJOAEJGK;
		float iMBDBDFDNLH = EFHJLELOGML.CJAGFLJMEME(gEDOJPFMCMG2.AEMIODFJKKJ.KEDKDBNFCJF, gEDOJPFMCMG2, LJBGJCEBIFN);
		PFCALOHBMDJ oNPBCOBKFAG = new PFCALOHBMDJ(nCNLJOAEJGK2, gEDOJPFMCMG2.JJFJOECBHPM);
		MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		MJKAPEHADKC.Clear();
		PJMCJFAEDFP mCFCFONAKIL = mLGCBFDMNPA.JINMJKMEGOE.HEKPCLACADD(gEDOJPFMCMG2);
		CNCNIMPHOAM.KIODIPANMDI? FPPAAHBGDIC = LJBGJCEBIFN.CLOOMOIOFEB();
		CNCNIMPHOAM.OLKDKINAABA(mCFCFONAKIL, nCNLJOAEJGK2, fix64.MEKONCAOKFG(iMBDBDFDNLH), hKGPJAKNMDP.HIMNGKNIIBB(AMOOLJBNHJH), ref MJKAPEHADKC, null, in FPPAAHBGDIC);
		for (int num = MJKAPEHADKC.Count - 1; num >= 0; num--)
		{
			NCNLJOAEJGK nCNLJOAEJGK3 = MJKAPEHADKC.get_Item(num);
			if (CNCNIMPHOAM.MLNHPLEMJGN(CGPKBOLDIDH: new PFCALOHBMDJ(nCNLJOAEJGK3, KKKHLGEPPEJ.None), MCFCFONAKIL: mCFCFONAKIL, IODBNOAGLBD: mLGCBFDMNPA.NAGCHEHLIDE, OLHBNJPIPKA: mLGCBFDMNPA.PHOLBPNDNGM, ONPBCOBKFAG: oNPBCOBKFAG, PAICNDDONKG: hKGPJAKNMDP, KBDLEIHBHMF: gEDOJPFMCMG2.HCPKAHOHHNO, JHEMHIPNCMC: false, PIGNBBIJJAA: false, AMOOLJBNHJH: AMOOLJBNHJH))
			{
				bool flag = true;
				if (OFGKMCAMJFI.IMOIABNBOED && !OFGKMCAMJFI.LKCGJIDKNHG)
				{
					if (mLGCBFDMNPA.PHOLBPNDNGM.MFLECJCIEJM(nCNLJOAEJGK3.GPNEDNDNELJ))
					{
						flag = false;
					}
					if (gEDOJPFMCMG2.HCPKAHOHHNO.GPNEDNDNELJ != gEDOJPFMCMG2.BHHDFGNPJGE.GPNEDNDNELJ)
					{
						if (gEDOJPFMCMG2.BHHDFGNPJGE.GPNEDNDNELJ == nCNLJOAEJGK3.GPNEDNDNELJ)
						{
							flag = false;
						}
						else if (gEDOJPFMCMG2.HCPKAHOHHNO.GPNEDNDNELJ == nCNLJOAEJGK3.GPNEDNDNELJ)
						{
							flag = true;
						}
					}
				}
				if (flag && OFGKMCAMJFI.LFHBHANKHEE)
				{
					flag = DKEGFJLECIO.PEECFKBMPMJ(nCNLJOAEJGK3, OFGKMCAMJFI.MCIPCMNMFCA);
				}
				if (flag)
				{
					JDFOKFJODHB.Add(new GLKMFDJKPKJ(nCNLJOAEJGK3, 1.8f * Vector3.one));
				}
			}
			else
			{
				MJKAPEHADKC.RemoveAt(num);
				bool flag2 = gEDOJPFMCMG2 is FEAOJHGABFL fEAOJHGABFL && (fEAOJHGABFL.ILAIDCFCGCI & PJEKEGFHHOC.eNotHighLand) != 0 && !gEDOJPFMCMG2.BHHDFGNPJGE.BEKHOLNEJPB && nCNLJOAEJGK3.BEKHOLNEJPB;
				if (gEDOJPFMCMG2.HCPKAHOHHNO.GPNEDNDNELJ != gEDOJPFMCMG2.BHHDFGNPJGE.GPNEDNDNELJ && gEDOJPFMCMG2.HCPKAHOHHNO.GPNEDNDNELJ == nCNLJOAEJGK3.GPNEDNDNELJ && !flag2)
				{
					JDFOKFJODHB.Add(new GLKMFDJKPKJ(nCNLJOAEJGK3, 1.8f * Vector3.one));
				}
			}
		}
	}

	public List<GLKMFDJKPKJ> OAALINCDLDD()
	{
		return FGFBJDFEJMB;
	}

	public void GALBCODFEAH()
	{
		HLMPJAPBILN.NALMLFBHNBK();
	}

	public bool PNLMMJJGMIJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool result = false;
		if ((ACIKDIALNHG == null || ACIKDIALNHG.Count == 0) && DJOCOKMPBAF.Count == 0)
		{
			return result;
		}
		JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
		PJMCJFAEDFP pJMCJFAEDFP = null;
		for (int i = 0; i < ACIKDIALNHG.Count; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK = ACIKDIALNHG.get_Item(i);
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(nCNLJOAEJGK.GPNEDNDNELJ);
			}
			if (JCIAPIEABFI.Contains(nCNLJOAEJGK.GPNEDNDNELJ) || !NICKIPAFDBN.TryGetValue(nCNLJOAEJGK.GPNEDNDNELJ, out var value))
			{
				continue;
			}
			IReadOnlyList<long> readOnlyList = jPIBEPHOMCD.NHDJJBNMKBM((int)value);
			if (readOnlyList.Count <= 0)
			{
				continue;
			}
			JCIAPIEABFI.Add(nCNLJOAEJGK.GPNEDNDNELJ);
			if (!MHHODAHDCJL(nCNLJOAEJGK.GPNEDNDNELJ))
			{
				continue;
			}
			List<NCNLJOAEJGK> list = new List<NCNLJOAEJGK>(readOnlyList.Count);
			for (int j = 0; j < readOnlyList.Count; j++)
			{
				GEDOJPFMCMG gEDOJPFMCMG = jPIBEPHOMCD.FCEHIPINJJN(readOnlyList.get_Item(j));
				if (gEDOJPFMCMG != null && !gEDOJPFMCMG.LADOMFNPHAO)
				{
					list.Add(gEDOJPFMCMG.HCPKAHOHHNO);
				}
			}
			NCNLJOAEJGK iMJEPJKHLDA = pJMCJFAEDFP.EFNOKNLJFLE(nCNLJOAEJGK.GPNEDNDNELJ);
			CAHBEOCOGDB.Add(MultiBranchLineCtrl.FJCKNDEFDKB(iMJEPJKHLDA, list, ACIKDIALNHG, null, MOAKOEPJAGD));
			CAHBEOCOGDB.get_Item(CAHBEOCOGDB.Count - 1).gameObject.SetActive(value: false);
		}
		List<NCNLJOAEJGK> list2 = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		foreach (uint key in DJOCOKMPBAF.Keys)
		{
			list2.Clear();
			for (int k = 0; k < DJOCOKMPBAF.get_Item(key).Count; k++)
			{
				KeyValuePair<uint, uint> item = new KeyValuePair<uint, uint>(key, DJOCOKMPBAF.get_Item(key).get_Item(k).Key);
				if (!DFKCDKCIFMM.Contains(item))
				{
					DFKCDKCIFMM.Add(item);
					NCNLJOAEJGK item2 = pJMCJFAEDFP.EFNOKNLJFLE(DJOCOKMPBAF.get_Item(key).get_Item(k).Key);
					list2.Add(item2);
				}
			}
			if (list2.Count != 0)
			{
				NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.EFNOKNLJFLE(key);
				if (!FOICIJPHNHL.ContainsKey(nCNLJOAEJGK2.GPNEDNDNELJ))
				{
					FOICIJPHNHL.Add(nCNLJOAEJGK2.GPNEDNDNELJ, MultiBranchLineCtrl.FJCKNDEFDKB(nCNLJOAEJGK2, list2, JGLJFOGPJJP, DJOCOKMPBAF, null, MOAKOEPJAGD));
					FOICIJPHNHL.get_Item(nCNLJOAEJGK2.GPNEDNDNELJ).gameObject.SetActive(value: false);
				}
			}
		}
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list2);
		if (CAHBEOCOGDB.Count == ACIKDIALNHG.Count)
		{
			foreach (MultiBranchLineCtrl item3 in CAHBEOCOGDB)
			{
				item3.gameObject.SetActive(value: true);
			}
			result = true;
		}
		foreach (KeyValuePair<uint, MultiBranchLineCtrl> item4 in FOICIJPHNHL)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BHMEHEDDGNI(item4.Key, out var PLDNADKNAIA))
			{
				item4.Value.gameObject.SetActive(PLDNADKNAIA.BGMELEHLILO);
			}
		}
		return result;
	}

	public bool MFOOBDPLJHG(uint FLCMAAHGEPI, float MKLGCENPBKL = -1f)
	{
		bool flag = false;
		if (NICKIPAFDBN.TryGetValue(FLCMAAHGEPI, out var value))
		{
			flag = MFOOBDPLJHG((int)value, FLCMAAHGEPI);
			if (flag && MKLGCENPBKL > 0f && OJEOBOKJGLG != null)
			{
				OJEOBOKJGLG.FCJDEAAHIDN(MKLGCENPBKL);
			}
		}
		return flag;
	}

	public bool DHEMPOPPKHK(NCNLJOAEJGK PLBJLNMMDCI, StageSide PCDLCHPJHKB, ALGDNACNAHL GLIKOMMOPHC)
	{
		List<DGBHFPIMCAC> list = global::CBJBMMNFNCJ<List<DGBHFPIMCAC>>.BPNNBLKPKGL();
		list.Clear();
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.HCLHDBKIEJN.HAAKBDOIDJP(PLBJLNMMDCI.GPNEDNDNELJ, list);
		bool flag = false;
		foreach (DGBHFPIMCAC item in list)
		{
			if (item.FNPEKDGCHHJ || (GLIKOMMOPHC.GDMLLGDPGJO != 0 && !FEIGEFKHBMM.GFIGKAKFCPE(item.HPMLIOLJFFH, PCDLCHPJHKB, GLIKOMMOPHC.GDMLLGDPGJO)))
			{
				continue;
			}
			if (GLIKOMMOPHC.EHKEKDPHHIF > 0)
			{
				flag = item.GPNEDNDNELJ == GLIKOMMOPHC.EHKEKDPHHIF;
				if (flag)
				{
					break;
				}
			}
			LJDMKEIMDCM lJDMKEIMDCM = item.GNMPEMELNBJ;
			if (lJDMKEIMDCM == null)
			{
				continue;
			}
			if (GLIKOMMOPHC.ALFNCBELBMB > 0)
			{
				flag = lJDMKEIMDCM.MKDCIJONPHJ((long)GLIKOMMOPHC.ALFNCBELBMB);
				if (flag)
				{
					break;
				}
			}
			if (GLIKOMMOPHC.FODFFADPLDA > 0)
			{
				flag = lJDMKEIMDCM.FODFFADPLDA == GLIKOMMOPHC.FODFFADPLDA;
				if (flag)
				{
					break;
				}
			}
		}
		global::CBJBMMNFNCJ<List<DGBHFPIMCAC>>.ReleaseGlobal(list);
		return flag;
	}

	private bool MFOOBDPLJHG(int FPFGDLHHJLN, uint FLCMAAHGEPI)
	{
		JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
		IReadOnlyList<long> readOnlyList = jPIBEPHOMCD.NHDJJBNMKBM(FPFGDLHHJLN);
		if (readOnlyList.Count > 0)
		{
			if (!MHHODAHDCJL(FLCMAAHGEPI))
			{
				return false;
			}
			List<NCNLJOAEJGK> list = new List<NCNLJOAEJGK>(readOnlyList.Count);
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				GEDOJPFMCMG gEDOJPFMCMG = jPIBEPHOMCD.FCEHIPINJJN(readOnlyList.get_Item(i));
				if (gEDOJPFMCMG != null && !gEDOJPFMCMG.LADOMFNPHAO)
				{
					list.Add(gEDOJPFMCMG.HCPKAHOHHNO);
				}
			}
			if (list.Count > 0)
			{
				NCNLJOAEJGK iMJEPJKHLDA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(FLCMAAHGEPI);
				if (OJEOBOKJGLG == null)
				{
					OJEOBOKJGLG = MultiBranchLineCtrl.FJCKNDEFDKB(iMJEPJKHLDA, list, ACIKDIALNHG, null, MOAKOEPJAGD);
				}
				else
				{
					OJEOBOKJGLG.gameObject.SetActive(value: true);
					OJEOBOKJGLG.LPGHBBNLIFA(iMJEPJKHLDA, list, ACIKDIALNHG);
				}
				return true;
			}
		}
		return false;
	}

	private void LJAKIGKIECE(uint JEDDAKJPADI, string LFPLAOOIIHC, List<bool> AMNMCAFEIHN, List<List<uint>> JGOKOMHHCMK, uint EGMMPPMFOHG, bool HHLCKPCEPJD)
	{
		JKOBCJOHMOD CS_0024_003C_003E8__locals16 = new JKOBCJOHMOD();
		CS_0024_003C_003E8__locals16.Color = LFPLAOOIIHC;
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.EventId = EGMMPPMFOHG;
		CS_0024_003C_003E8__locals16.LineType = JEDDAKJPADI;
		List<List<Vector2Int>> list = new List<List<Vector2Int>>();
		Dictionary<uint, List<KeyValuePair<uint, uint>>> dictionary = new Dictionary<uint, List<KeyValuePair<uint, uint>>>();
		List<NCNLJOAEJGK> list2 = new List<NCNLJOAEJGK>();
		NCNLJOAEJGK nCNLJOAEJGK = null;
		uint value = 0u;
		for (int i = 0; i < JGOKOMHHCMK.Count; i++)
		{
			bool flag = AMNMCAFEIHN.get_Item(i);
			list.Add(new List<Vector2Int>());
			if (i == 0)
			{
				nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(JGOKOMHHCMK.get_Item(i).get_Item(0));
				if (flag)
				{
					dictionary.Add(nCNLJOAEJGK.GPNEDNDNELJ, new List<KeyValuePair<uint, uint>>());
				}
			}
			HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
			for (int j = 0; j < JGOKOMHHCMK.get_Item(i).Count; j++)
			{
				Vector2Int zero = Vector2Int.zero;
				Vector2Int zero2 = Vector2Int.zero;
				NCNLJOAEJGK nCNLJOAEJGK2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(JGOKOMHHCMK.get_Item(i).get_Item(j));
				zero = new Vector2Int(nCNLJOAEJGK2.HMAFMFPMMAA, nCNLJOAEJGK2.PDJKLHDPGMC);
				if (j >= JGOKOMHHCMK.get_Item(i).Count - 1)
				{
					continue;
				}
				NCNLJOAEJGK nCNLJOAEJGK3 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(JGOKOMHHCMK.get_Item(i).get_Item(j + 1));
				zero2 = new Vector2Int(nCNLJOAEJGK3.HMAFMFPMMAA, nCNLJOAEJGK3.PDJKLHDPGMC);
				if (zero.x == zero2.x)
				{
					if (zero.y > zero2.y)
					{
						for (int num = zero.y; num >= zero2.y; num--)
						{
							hashSet.Add(new Vector2Int(zero.x, num));
						}
						value = 3u;
					}
					else
					{
						for (int k = zero.y; k <= zero2.y; k++)
						{
							hashSet.Add(new Vector2Int(zero.x, k));
						}
						value = 4u;
					}
					continue;
				}
				if (zero.y != zero2.y)
				{
					return;
				}
				if (zero.x > zero2.x)
				{
					for (int num2 = zero.x; num2 >= zero2.x; num2--)
					{
						hashSet.Add(new Vector2Int(num2, zero.y));
					}
					value = 2u;
				}
				else
				{
					for (int l = zero.x; l <= zero2.x; l++)
					{
						hashSet.Add(new Vector2Int(l, zero.y));
					}
					value = 1u;
				}
			}
			list2.Add(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(JGOKOMHHCMK.get_Item(i).get_Item(JGOKOMHHCMK.get_Item(i).Count - 1)));
			if (flag)
			{
				dictionary.get_Item(nCNLJOAEJGK.GPNEDNDNELJ).Add(new KeyValuePair<uint, uint>(JGOKOMHHCMK.get_Item(i).get_Item(JGOKOMHHCMK.get_Item(i).Count - 1), value));
			}
			list.get_Item(i).AddRange(hashSet);
		}
		if (EFEBGAHOLHA.ContainsKey(CS_0024_003C_003E8__locals16.EventId))
		{
			EFEBGAHOLHA.get_Item(CS_0024_003C_003E8__locals16.EventId).gameObject.SetActive(HHLCKPCEPJD);
		}
		else
		{
			MultiBranchLineCtrl value2 = MultiBranchLineCtrl.LEDHECPALDK(list, nCNLJOAEJGK, list2, dictionary, MOAKOEPJAGD);
			EFEBGAHOLHA.Add(CS_0024_003C_003E8__locals16.EventId, value2);
			EFEBGAHOLHA.get_Item(CS_0024_003C_003E8__locals16.EventId).gameObject.SetActive(HHLCKPCEPJD);
		}
		EFEBGAHOLHA.get_Item(CS_0024_003C_003E8__locals16.EventId).LoadingEndAction = () =>
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals16.Color))
			{
				ColorUtility.TryParseHtmlString(CS_0024_003C_003E8__locals16.Color, out var color);
				CS_0024_003C_003E8__locals16._003C_003E4__this.EFEBGAHOLHA.get_Item(CS_0024_003C_003E8__locals16.EventId).CHODPEGKBGD(color);
			}
			if (CS_0024_003C_003E8__locals16.LineType != 0)
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.EFEBGAHOLHA.get_Item(CS_0024_003C_003E8__locals16.EventId).HMMFHFCAGFB();
			}
		};
	}

	private bool CKJDFJBBJDJ(uint DEEJEJPAMFE, uint FLCMAAHGEPI)
	{
		if (!MHHODAHDCJL(FLCMAAHGEPI))
		{
			return false;
		}
		List<NCNLJOAEJGK> list = new List<NCNLJOAEJGK>();
		NCNLJOAEJGK iMJEPJKHLDA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(FLCMAAHGEPI);
		list.Add(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(DEEJEJPAMFE));
		if (OJEOBOKJGLG == null)
		{
			OJEOBOKJGLG = MultiBranchLineCtrl.FJCKNDEFDKB(iMJEPJKHLDA, list, null, null, MOAKOEPJAGD);
			OJEOBOKJGLG.transform.SetParent(MAKOJMMDBKL);
		}
		else
		{
			OJEOBOKJGLG.gameObject.SetActive(value: true);
			OJEOBOKJGLG.LPGHBBNLIFA(iMJEPJKHLDA, list, null);
		}
		return true;
	}

	public void MCEBACNDNOO()
	{
		foreach (GameObject item in HKHGFEKIIDP)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		HKHGFEKIIDP.Clear();
	}

	private void GMCIEBNGJII()
	{
		KKLFNLOPMHB? kKLFNLOPMHB = Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE?.PIHGHGCMMEA;
		if (!kKLFNLOPMHB.HasValue || kKLFNLOPMHB.Value.FCEENHGHECC == null)
		{
			return;
		}
		foreach (ONKINACNAPF item in kKLFNLOPMHB.Value.FKNGGGBAIJJ)
		{
			if (item.KKBJGAFJACP)
			{
				MCKFOHIAOGA(item.FCEENHGHECC, item.CCAGLCECIOB);
			}
			if (item.LCBENLCMAKI)
			{
				MCKFOHIAOGA(item.FCEENHGHECC, item.IOCJINOCDKO);
			}
		}
	}

	private void MCHHBGNOAFD()
	{
		foreach (PJBHFIBBAGC item in OEDKOJPHGJK)
		{
			item.OFCHJEBIIKP();
		}
		OEDKOJPHGJK.Clear();
	}

	public void DOKHDKMDEAB(uint ADGAEJOCILH)
	{
		List<PAOHHKIMGEH> list = global::CBJBMMNFNCJ<List<PAOHHKIMGEH>>.BPNNBLKPKGL();
		foreach (PAOHHKIMGEH key in DADMONGLMPB.Keys)
		{
			if (key.PMCIPGIMHCF == ADGAEJOCILH)
			{
				list.Add(key);
			}
		}
		foreach (PAOHHKIMGEH item in list)
		{
			if (DADMONGLMPB.TryGetValue(item, out var value))
			{
				value.GCOIBHGFMOC();
				DADMONGLMPB.Remove(item);
			}
		}
		global::CBJBMMNFNCJ<List<PAOHHKIMGEH>>.ReleaseGlobal(list);
	}

	public void LDGNKIPCFLF(Transform PPJGFEAOAKE, bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			OPDBIAMPNLO oPDBIAMPNLO = MBDDDIAFCOD(PPJGFEAOAKE);
			if (oPDBIAMPNLO != null)
			{
				JEEDJLAJGEH.Update(oPDBIAMPNLO.LLMDEDJFAED);
			}
			else
			{
				JEEDJLAJGEH?.NALMLFBHNBK();
			}
		}
		else
		{
			JEEDJLAJGEH?.NALMLFBHNBK();
		}
	}

	public void LCIAJPFBGMI(PJLBEMJEBEL EBHIAEGKHGF, JFPIKMCLDBB MODJLNFBHEH)
	{
		OEDKOJPHGJK.Add(new PJBHFIBBAGC(EGBDPMMEHHP(EBHIAEGKHGF, MODJLNFBHEH)));
	}

	private void AGDADFPKGKE()
	{
		foreach (long item in PDOIONGBBMP)
		{
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE.JOLIBKNKANG(item, LIGNEHLDCCF: false, Color.white);
		}
		KJDEHCKPLOH();
		IAFNHNPMEDM = false;
		PDOIONGBBMP.Clear();
	}

	public void DPOGLBDMGHL()
	{
		foreach (GameObject item in LAOJMHHKIAL)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		LAOJMHHKIAL.Clear();
	}

	public void GCOIBHGFMOC()
	{
		MCHHBGNOAFD();
		JGLJFOGPJJP.Clear();
		PCMMKCCJKLO.Clear();
		NICKIPAFDBN.Clear();
		ACIKDIALNHG?.Clear();
		CAHBEOCOGDB?.Clear();
		JCIAPIEABFI?.Clear();
		FOICIJPHNHL?.Clear();
		DFKCDKCIFMM?.Clear();
		KGDAGIIEEBG = null;
		KJGNENNMEGH.Destroy();
		MDAKBAEBHLH.Destroy();
		foreach (KeyValuePair<uint, OPDBIAMPNLO> item in HJLAAIBBDCH)
		{
			item.Value.GCOIBHGFMOC();
		}
		HJLAAIBBDCH.Clear();
		NFMAOHAIAAP.Destroy();
		foreach (KCFOBHODAJP value in DADMONGLMPB.Values)
		{
			value.GCOIBHGFMOC();
		}
		DADMONGLMPB.Clear();
		foreach (GLKMFDJKPKJ item2 in FGFBJDFEJMB)
		{
			item2.GCOIBHGFMOC();
		}
		FGFBJDFEJMB.Clear();
		EIGFKMBBIGA.Clear();
		GANIOJCIMPA.Clear();
		HLMPJAPBILN.GCOIBHGFMOC();
		JEEDJLAJGEH?.GCOIBHGFMOC();
		if (DEPLPCPDJHM != null)
		{
			foreach (KeyValuePair<uint, HCMPGNPAIFP> item3 in DEPLPCPDJHM)
			{
				item3.Value?.GCOIBHGFMOC();
			}
			DEPLPCPDJHM.Clear();
		}
		ALLFFJDMIHH();
		foreach (GameObject item4 in DDCEKIONLJJ)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item4);
		}
		DDCEKIONLJJ.Clear();
		foreach (GameObject item5 in LDCDCGILMBP)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item5);
		}
		LDCDCGILMBP.Clear();
		foreach (GameObject item6 in HKHGFEKIIDP)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item6);
		}
		HKHGFEKIIDP.Clear();
		foreach (GameObject item7 in LAOJMHHKIAL)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item7);
		}
		LAOJMHHKIAL.Clear();
		foreach (GameObject item8 in HCMIBALGAJH)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item8);
		}
		HCMIBALGAJH.Clear();
		HMEFJBDIDCG.Clear();
		NPOJLPGALGI.Clear();
		HADHPGDAFPI.Clear();
		MJKAPEHADKC.Clear();
		JEPBOACIFOO.Clear();
		DJOCOKMPBAF.Clear();
		EENGKFAMJGD.Clear();
		GHLPBNIPAGA.Clear();
		NMNAOHIEFGD.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(101140u, OLAKPHGLDDD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(71u, GIELMDOMKPO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(673u, MBJGJFCLLNP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101194u, ACACIOKGIKK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101196u, KMLICEBOIFE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101200u, OGBCJEGHNDA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101208u, CMMCLDFECAI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(4294967193u, MHDJBJPOMJB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(221011u, PCPIFGAGDPM);
		KBNCHLBMCAK = null;
		MMJNHECOJBC.Clear();
		KONCJOGHLEN.Clear();
		APOKPPPBLGG.Clear();
		GANIOJCIMPA.Clear();
	}

	public void MILMHEPDKCJ()
	{
		if (OJEOBOKJGLG != null)
		{
			OJEOBOKJGLG.gameObject.SetActive(value: false);
		}
		if (IPBMGGJPAKP.Count <= 0)
		{
			return;
		}
		foreach (MultiBranchLineCtrl item in IPBMGGJPAKP)
		{
			item.gameObject.SetActive(value: false);
		}
	}

	private void CEECFOBODNN()
	{
		KKLFNLOPMHB? kKLFNLOPMHB = Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE?.PIHGHGCMMEA;
		if (!kKLFNLOPMHB.HasValue || kKLFNLOPMHB.Value.FCEENHGHECC == null)
		{
			return;
		}
		foreach (ONKINACNAPF item in kKLFNLOPMHB.Value.FKNGGGBAIJJ)
		{
			if (item.KKBJGAFJACP)
			{
				BIBFBDKPJCF(item.CCAGLCECIOB);
			}
			if (item.LCBENLCMAKI)
			{
				BIBFBDKPJCF(item.IOCJINOCDKO);
			}
		}
	}

	private void CMMCLDFECAI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool iDJOLHPECMD = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		FFANBNMACEL(iDJOLHPECMD);
	}

	private void OLAKPHGLDDD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool active = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		IAONKPOKOPC.gameObject.SetActive(active);
	}

	public void AJENKABBEBF()
	{
		if (DOIAAKIFOEE.NMCKCGOLLLK)
		{
			FFANBNMACEL(IDJOLHPECMD: true);
		}
	}
}
