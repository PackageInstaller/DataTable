using System;
using System.Collections.Generic;
using UnityEngine;

public class GBKHGKCNLLH : JJLHGCCHEDD
{
	public interface MOPJFGBPHHK
	{
		int DECAHODEMEC { get; }

		NOIBENINIII EGPOKHLBGIN { get; }

		Vector3 BMPKMJAHGJB { get; }
	}

	public class ICBOBKCDFBF : EIMLDMBKGLN
	{
		public JJHIGFGHGMP NLCEOGLCJCH;

		public Vector3 LLNFIDOBHCG;

		public Vector3 OCIPEFDNGOB;

		public ICBOBKCDFBF()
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

		public void CANAJMOAMLK(ICBOBKCDFBF FAGMGGJEEDO)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			LLNFIDOBHCG = FAGMGGJEEDO.LLNFIDOBHCG;
			OCIPEFDNGOB = FAGMGGJEEDO.OCIPEFDNGOB;
		}

		public virtual void GGMBBFPLMHH()
		{
			NLCEOGLCJCH = JJHIGFGHGMP.Cube;
			LLNFIDOBHCG = Vector3.zero;
			OCIPEFDNGOB = Vector3.zero;
		}

		public float EAEOCKOMKAO()
		{
			float a = 0f;
			switch (NLCEOGLCJCH)
			{
			case JJHIGFGHGMP.Plane:
				return float.PositiveInfinity;
			case JJHIGFGHGMP.Sphere:
				return LLNFIDOBHCG.magnitude + OCIPEFDNGOB.x;
			case JJHIGFGHGMP.Cylinder:
				return LLNFIDOBHCG.magnitude + OCIPEFDNGOB.magnitude;
			case JJHIGFGHGMP.Pyramid:
			{
				float num = OCIPEFDNGOB.z / Mathf.Tan(OCIPEFDNGOB.x / 2f);
				float num2 = OCIPEFDNGOB.z / Mathf.Tan(OCIPEFDNGOB.y / 2f);
				return Mathf.Sqrt(num * num + num2 * num2 + OCIPEFDNGOB.z * OCIPEFDNGOB.z);
			}
			case JJHIGFGHGMP.Sector:
				return LLNFIDOBHCG.magnitude + OCIPEFDNGOB.x;
			case JJHIGFGHGMP.Capsule:
				return (LLNFIDOBHCG + new Vector3(0f, OCIPEFDNGOB.x + OCIPEFDNGOB.y, 0f)).magnitude;
			case JJHIGFGHGMP.Line:
				return Mathf.Max(LLNFIDOBHCG.magnitude, OCIPEFDNGOB.magnitude);
			default:
				a = Mathf.Max(a, (LLNFIDOBHCG + OCIPEFDNGOB / 2f).magnitude);
				return Mathf.Max(a, (LLNFIDOBHCG - OCIPEFDNGOB / 2f).magnitude);
			}
		}
	}

	public class EDABHKFNKOM : ICBOBKCDFBF
	{
		public Vector3[] IKKDMMPBHEL;

		public int[] MCBGDPLNCDF;

		public override void GGMBBFPLMHH()
		{
			base.GGMBBFPLMHH();
			IKKDMMPBHEL = null;
			MCBGDPLNCDF = null;
		}
	}

	public class DDMOFGMNPKJ
	{
		public ICBOBKCDFBF[] HCGOICAFHMJ;

		public ICBOBKCDFBF[] GGAKFDJLJMH;

		public uint MPGDGALNHOB;

		public Vector3? IMAHLILCOFC;

		public uint IEDCOHHHLFK;

		public bool HNMCDKGMOMG;

		public MOPJFGBPHHK GIHKAGKCKEL;

		public IAJKGPBALMF KEKGDAEMPKO;

		public uint BJHIGAPDGBP;

		public bool JHPBPHNNDNB = true;

		public bool AJDDJIHICGJ;

		public bool AHNKIDJIMAH = true;

		public bool IILIILDOLFG;

		public Vector3 BMPKMJAHGJB;

		public Quaternion MBBACMGANGM = Quaternion.identity;

		public Action<DKKMBKINGGB> CCCHFBOLFLI;

		public Action<DKKMBKINGGB> JCOAMDGMPGJ;

		public bool FLPBOHBBDGD = true;
	}

	public class DKKMBKINGGB
	{
		public Vector3 IGNBLLBFLNL;

		public MOPJFGBPHHK FOGGPDJOKBP;

		public uint ELGLGKGABND;

		public uint DOMEKLJOAAB;

		public MOPJFGBPHHK KKGEHCPMFDC;

		public uint BPCNNAMFCCO;

		public uint NJJFFHPEGAF;

		public void GGMBBFPLMHH()
		{
			IGNBLLBFLNL = Vector3.zero;
			FOGGPDJOKBP = null;
			ELGLGKGABND = 0u;
			DOMEKLJOAAB = 0u;
			KKGEHCPMFDC = null;
			BPCNNAMFCCO = 0u;
			NJJFFHPEGAF = 0u;
		}

		public DKKMBKINGGB()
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

	public struct JFHACJOOKDO
	{
		public Vector3 FMGBEOFMIDM;

		public Vector3 FKEOEKIOIKN;

		public float CBMMNJHIOLH;
	}

	private class OKALHIELPIH
	{
		public uint GPNEDNDNELJ;

		public int OFJPJKBGEPA;

		public ICBOBKCDFBF[] HCGOICAFHMJ;

		public float EAEOCKOMKAO;

		public HashSet<IOCJLNKABFP> MCBGDPLNCDF = new HashSet<IOCJLNKABFP>();

		public Vector3 BMPKMJAHGJB;

		public Matrix4x4 NLPINCIMJDH;

		public Matrix4x4 AHLMNAPDHKP;

		public readonly HashSet<uint> GIAECJPJEDB = new HashSet<uint>();

		public void JKFMGBIILGJ(ICBOBKCDFBF[] HCPEGCJLEOB)
		{
			if (HCPEGCJLEOB == null)
			{
				return;
			}
			OFJPJKBGEPA = HCPEGCJLEOB.Length;
			HCGOICAFHMJ = HCPEGCJLEOB;
			EAEOCKOMKAO = 0f;
			for (int i = 0; i < HCGOICAFHMJ.Length; i++)
			{
				if (HCGOICAFHMJ[i] is EDABHKFNKOM eDABHKFNKOM)
				{
					if (MCBGDPLNCDF == null)
					{
						MCBGDPLNCDF = new HashSet<IOCJLNKABFP>();
					}
					if (MCBGDPLNCDF.Count > 0)
					{
						MCBGDPLNCDF.Clear();
					}
					int num = eDABHKFNKOM.MCBGDPLNCDF.Length / 3;
					for (int j = 0; j < num; j++)
					{
						IOCJLNKABFP item = new IOCJLNKABFP(j);
						item.JDEPPHKMMHG[0] = eDABHKFNKOM.IKKDMMPBHEL[eDABHKFNKOM.MCBGDPLNCDF[j * 3]];
						item.JDEPPHKMMHG[1] = eDABHKFNKOM.IKKDMMPBHEL[eDABHKFNKOM.MCBGDPLNCDF[j * 3 + 1]];
						item.JDEPPHKMMHG[2] = eDABHKFNKOM.IKKDMMPBHEL[eDABHKFNKOM.MCBGDPLNCDF[j * 3 + 2]];
						LAPNMCKOFOK.FBEPBOAODPF(ref item.DFADCJIPDON, item.JDEPPHKMMHG);
						MCBGDPLNCDF.Add(item);
					}
				}
				EAEOCKOMKAO = Mathf.Max(EAEOCKOMKAO, HCGOICAFHMJ[i].EAEOCKOMKAO());
			}
		}

		public void LPGHBBNLIFA(DDMOFGMNPKJ FAMFIJKJMEL)
		{
			JKFMGBIILGJ(FAMFIJKJMEL);
		}

		public void JKFMGBIILGJ(DDMOFGMNPKJ FAMFIJKJMEL)
		{
			FAMFIJKJMEL.IILIILDOLFG = false;
			OFJPJKBGEPA = FAMFIJKJMEL.HCGOICAFHMJ.Length;
			JKFMGBIILGJ(FAMFIJKJMEL.HCGOICAFHMJ);
		}

		public void GGMBBFPLMHH()
		{
			GPNEDNDNELJ = 0u;
			OFJPJKBGEPA = 0;
			HCGOICAFHMJ = null;
			EAEOCKOMKAO = 0f;
			BMPKMJAHGJB = Vector3.zero;
			NLPINCIMJDH = Matrix4x4.identity;
			AHLMNAPDHKP = Matrix4x4.identity;
			GIAECJPJEDB.Clear();
			MCBGDPLNCDF.Clear();
		}

		public void EOOFPGNPJEF(ICBOBKCDFBF KILFPECINGN)
		{
			OFJPJKBGEPA = 1;
			if (HCGOICAFHMJ == null || HCGOICAFHMJ.Length > 1)
			{
				HCGOICAFHMJ = new ICBOBKCDFBF[OFJPJKBGEPA];
			}
			HCGOICAFHMJ[0] = KILFPECINGN;
			if (KILFPECINGN is EDABHKFNKOM eDABHKFNKOM)
			{
				if (MCBGDPLNCDF == null)
				{
					MCBGDPLNCDF = new HashSet<IOCJLNKABFP>();
				}
				if (MCBGDPLNCDF.Count > 0)
				{
					MCBGDPLNCDF.Clear();
				}
				int num = eDABHKFNKOM.MCBGDPLNCDF.Length / 3;
				for (int i = 0; i < num; i++)
				{
					IOCJLNKABFP item = new IOCJLNKABFP(i);
					item.JDEPPHKMMHG[0] = eDABHKFNKOM.IKKDMMPBHEL[eDABHKFNKOM.MCBGDPLNCDF[i * 3]];
					item.JDEPPHKMMHG[1] = eDABHKFNKOM.IKKDMMPBHEL[eDABHKFNKOM.MCBGDPLNCDF[i * 3 + 1]];
					item.JDEPPHKMMHG[2] = eDABHKFNKOM.IKKDMMPBHEL[eDABHKFNKOM.MCBGDPLNCDF[i * 3 + 2]];
					LAPNMCKOFOK.FBEPBOAODPF(ref item.DFADCJIPDON, item.JDEPPHKMMHG);
					MCBGDPLNCDF.Add(item);
				}
			}
			EAEOCKOMKAO = KILFPECINGN.EAEOCKOMKAO();
		}

		public bool BGICJNKDNEK(Vector3 HIBJHKBGELE, Quaternion IEJOGHOKIIB)
		{
			if (!MFLMJCJOKGE(HIBJHKBGELE, IEJOGHOKIIB))
			{
				return false;
			}
			BMPKMJAHGJB = HIBJHKBGELE;
			Matrix4x4 matrix4x = (NLPINCIMJDH = Matrix4x4.TRS(HIBJHKBGELE, IEJOGHOKIIB, Vector3.one));
			AHLMNAPDHKP = matrix4x.inverse;
			return true;
		}

		public void BGICJNKDNEK(DDMOFGMNPKJ FAMFIJKJMEL)
		{
			FAMFIJKJMEL.AJDDJIHICGJ = false;
			if (!JFOFJKEMMJN(FAMFIJKJMEL, "ColliderCache.UpdateTransform"))
			{
				FAMFIJKJMEL.AHNKIDJIMAH = false;
				return;
			}
			BMPKMJAHGJB = FAMFIJKJMEL.BMPKMJAHGJB;
			Matrix4x4 matrix4x = (NLPINCIMJDH = Matrix4x4.TRS(FAMFIJKJMEL.BMPKMJAHGJB, FAMFIJKJMEL.MBBACMGANGM, Vector3.one));
			AHLMNAPDHKP = matrix4x.inverse;
			FAMFIJKJMEL.AHNKIDJIMAH = true;
		}
	}

	private struct IOCJLNKABFP(int IHCHOJFOAAJ)
	{
		public int IHCHOJFOAAJ = IHCHOJFOAAJ;

		public Vector2[] DFADCJIPDON = new Vector2[3];

		public Vector3[] JDEPPHKMMHG = new Vector3[3];
	}

	public struct JGEPAFHGHFG
	{
		public Vector3 JIGEFNHJBBE;

		public Vector3 KHCFIGIJBHG;

		public Vector3 NHMNKCHKFHM;

		public bool BHIHKDCOJBJ;

		public bool BGIOEJFALFG;
	}

	public enum GBDAALGKOJP
	{
		Ray,
		Throw
	}

	private sealed class LPOHLCBAIFN
	{
		public OKALHIELPIH KKGEHCPMFDC;

		public ICBOBKCDFBF[] HCGOICAFHMJ;

		public int OFJPJKBGEPA;

		public bool ANDPKAIIPFI;

		public readonly List<IOCJLNKABFP> MCBGDPLNCDF = new List<IOCJLNKABFP>();
	}

	private sealed class PDFLFEMEEFB
	{
		public bool CLMHKIKNFKA;

		public NOIBENINIII FOGGPDJOKBP;

		public GBDAALGKOJP HPJHGCMDJAB;

		public bool BPDONNAGMGO;

		public Vector3 GBIJCAMCGIG;

		public Vector3 OLIKIFENNAK;

		public bool KPCGJPIKECG;

		public Vector3 CGPKAFMGIPK;

		public Vector3 JNPEACHJLGB;

		public readonly List<LPOHLCBAIFN> FANBDCMPAEF = new List<LPOHLCBAIFN>(32);

		public readonly Stack<LPOHLCBAIFN> EPGLPEMPNMK = new Stack<LPOHLCBAIFN>(32);
	}

	private NAMKBDCJGIM COJLDMANDAI = new NAMKBDCJGIM();

	private HashSet<GADAGKNKBLD> MPKNHMKBFGE = new HashSet<GADAGKNKBLD>();

	private HashSet<GADAGKNKBLD> FJCDPJLPBNE = new HashSet<GADAGKNKBLD>();

	private HashSet<GADAGKNKBLD> MDADAHCIAIK = new HashSet<GADAGKNKBLD>();

	private List<uint[]> BGFNOFMMMPG = new List<uint[]>(4);

	private List<uint[]> FCKAEDNIBNC;

	private Dictionary<uint, HashSet<uint>> NAIMOFHHOKO = new Dictionary<uint, HashSet<uint>>(4);

	private Dictionary<uint, HashSet<uint>> BDFCOLAPMEF = new Dictionary<uint, HashSet<uint>>(16);

	private Dictionary<uint, HashSet<uint>> BMPEEOGNBIB = new Dictionary<uint, HashSet<uint>>(16);

	private Stack<HashSet<uint>> GHCOMAKMDDA = new Stack<HashSet<uint>>(16);

	private uint CDNIHCKJHKI;

	private bool LOPIAIPFIMD;

	private Dictionary<uint, DDMOFGMNPKJ> LCBHMFEIEDN = new Dictionary<uint, DDMOFGMNPKJ>(32);

	private Queue<OKALHIELPIH> CHBHPOMDKJA = new Queue<OKALHIELPIH>(32);

	private Dictionary<uint, OKALHIELPIH> EHODHHHMJIH = new Dictionary<uint, OKALHIELPIH>(32);

	private readonly ICBOBKCDFBF EEKKADMBGMK = new ICBOBKCDFBF();

	private readonly ICBOBKCDFBF NKNPNPPLAPD = new ICBOBKCDFBF();

	private Vector3[] AGEFFNLIMBA = new Vector3[2];

	private Vector2[] CKCCHOCAIBD = new Vector2[3];

	public static bool LFKEKMANDFO = true;

	private readonly HashSet<uint> GILMJDMKNIF = new HashSet<uint>();

	private readonly Dictionary<uint, JALENEHDNEB> DDAHPMDFLKN = new Dictionary<uint, JALENEHDNEB>(8);

	private readonly HashSet<uint> NOFJEOCFIKN = new HashSet<uint>();

	private readonly HashSet<uint> KEFOLKLLLMG = new HashSet<uint>();

	private readonly Dictionary<uint, float> CIKCPBFBAEK = new Dictionary<uint, float>();

	private readonly List<uint> ANAHJEAEDOA = new List<uint>(64);

	private readonly List<uint> DGKBLMJOGNF = new List<uint>(16);

	private float ELLMBIHDMFF = 4f;

	private float MBEMJFLBJIE = 8f;

	private int MINANABNFOD = 16;

	private readonly Dictionary<uint, float> JAOPILLEMGH = new Dictionary<uint, float>();

	public static bool GMOEMNDACPA = false;

	private readonly HashSet<ulong> ELHDBLACGHM = new HashSet<ulong>();

	private readonly HashSet<ulong> LDHGBINMFOE = new HashSet<ulong>();

	public static bool CMEKHOCHDLM = true;

	private readonly Queue<DKKMBKINGGB> FBINEECNKMN = new Queue<DKKMBKINGGB>(16);

	public static bool MDGBPDHADPK = false;

	private readonly HashSet<uint> FIHFJLDMPFK = new HashSet<uint>();

	private readonly AEHPKPLKEDA IFHKIBFJEMC = new AEHPKPLKEDA();

	private readonly List<uint> LGIFKHDNMPA = new List<uint>(8);

	private readonly List<uint> ABKKOLBEDKA = new List<uint>(32);

	private readonly List<uint> OIEMGHGLBBD = new List<uint>(64);

	private readonly ICBOBKCDFBF AJCGGNFEFKK = new ICBOBKCDFBF();

	private readonly OKALHIELPIH OLNPABDMAHA = new OKALHIELPIH();

	public static bool NONBIFFIEGH = false;

	public const int OPAKIOLFEEE = 64;

	private readonly JGEPAFHGHFG[] BHPCEJBPHNL = new JGEPAFHGHFG[64];

	private int ANPGNPNKIGO;

	private int JEGBKPDAKKO;

	private readonly List<uint> CBJDMMMHGLE = new List<uint>();

	private const int EAEFLMIMEJK = 4;

	public static readonly uint[] LNJADJJGOKF = new uint[4] { 3u, 4u, 2u, 6u };

	private const float MIPNEBDICIK = 0.05f;

	private const float NMPCIOEPOEB = 4f;

	private const float EJHEKNLFIPF = 0.05f;

	private readonly PDFLFEMEEFB FFOGIKBGANO = new PDFLFEMEEFB();

	private void IFINLHPCHHL(OKALHIELPIH MFEGNJHOFCM)
	{
		MFEGNJHOFCM.GGMBBFPLMHH();
		CHBHPOMDKJA.Enqueue(MFEGNJHOFCM);
	}

	private bool FAAKIAHLDBO(uint IHCHOJFOAAJ)
	{
		foreach (KeyValuePair<uint, HashSet<uint>> item in NAIMOFHHOKO)
		{
			if (item.Value.Contains(IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	private void BCNCHJOHEBB(OKALHIELPIH IBNOFECCLNF, uint IMBMCDOCLFE, OKALHIELPIH BCPOJLAGKHL, uint CBNKAIFDNLH, Vector3 PLBJLNMMDCI)
	{
		DDMOFGMNPKJ dDMOFGMNPKJ = LCBHMFEIEDN.get_Item(IBNOFECCLNF.GPNEDNDNELJ);
		DDMOFGMNPKJ dDMOFGMNPKJ2 = LCBHMFEIEDN.get_Item(BCPOJLAGKHL.GPNEDNDNELJ);
		if (!IBNOFECCLNF.GIAECJPJEDB.Contains(BCPOJLAGKHL.GPNEDNDNELJ))
		{
			IBNOFECCLNF.GIAECJPJEDB.Add(BCPOJLAGKHL.GPNEDNDNELJ);
			KPOBJBNKLJP(dDMOFGMNPKJ.CCCHFBOLFLI, dDMOFGMNPKJ.FLPBOHBBDGD, PLBJLNMMDCI, dDMOFGMNPKJ.GIHKAGKCKEL, IMBMCDOCLFE, dDMOFGMNPKJ.IEDCOHHHLFK, dDMOFGMNPKJ2.GIHKAGKCKEL, CBNKAIFDNLH, dDMOFGMNPKJ2.IEDCOHHHLFK);
		}
		if (!BCPOJLAGKHL.GIAECJPJEDB.Contains(IBNOFECCLNF.GPNEDNDNELJ))
		{
			BCPOJLAGKHL.GIAECJPJEDB.Add(IBNOFECCLNF.GPNEDNDNELJ);
			KPOBJBNKLJP(dDMOFGMNPKJ2.CCCHFBOLFLI, dDMOFGMNPKJ2.FLPBOHBBDGD, PLBJLNMMDCI, dDMOFGMNPKJ2.GIHKAGKCKEL, CBNKAIFDNLH, dDMOFGMNPKJ2.IEDCOHHHLFK, dDMOFGMNPKJ.GIHKAGKCKEL, IMBMCDOCLFE, dDMOFGMNPKJ.IEDCOHHHLFK);
		}
	}

	public override void ANFGKNDPANM(float PHLIBECGKMO)
	{
		foreach (GADAGKNKBLD item in MPKNHMKBFGE)
		{
			if (item.JHPBPHNNDNB)
			{
				item.KPODEDMCDEI(PHLIBECGKMO);
			}
		}
		DLOMDGAAHBN();
		EFOFNHDAKPN();
		if (LFKEKMANDFO)
		{
			DNOAHIKDMMH();
		}
		GHOPMJGMPIF();
	}

	public bool OOBLNHGAAIC(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, out JFHACJOOKDO PLDNADKNAIA, float NKDPMNMCAED = 0.001f)
	{
		PLDNADKNAIA = default;
		Vector3 vector = JCECOLIPJCB - CONEILLICCH;
		float magnitude = vector.magnitude;
		if (magnitude < 1E-06f)
		{
			return false;
		}
		Vector3 mAFGBGEHLBJ = vector / magnitude;
		EEKKADMBGMK.NLCEOGLCJCH = JJHIGFGHGMP.Line;
		EEKKADMBGMK.LLNFIDOBHCG = CONEILLICCH;
		EEKKADMBGMK.OCIPEFDNGOB = JCECOLIPJCB;
		OKALHIELPIH oKALHIELPIH = NFLLEDIBEIM();
		oKALHIELPIH.EOOFPGNPJEF(EEKKADMBGMK);
		if (!oKALHIELPIH.BGICJNKDNEK(Vector3.zero, Quaternion.identity))
		{
			IFINLHPCHHL(oKALHIELPIH);
			return false;
		}
		AGEFFNLIMBA[0] = CONEILLICCH;
		AGEFFNLIMBA[1] = JCECOLIPJCB;
		NOCOJCHDIFK.FBEPBOAODPF(ref CKCCHOCAIBD, AGEFFNLIMBA);
		bool PCGBBNKCLNB = false;
		float OHFFBNPLEMI = float.MaxValue;
		Vector3 CDDENBGIPKG = Vector3.zero;
		if (NAIMOFHHOKO.TryGetValue(4u, out var value))
		{
			foreach (uint item in value)
			{
				if (!LCBHMFEIEDN.TryGetValue(item, out var value2) || !value2.JHPBPHNNDNB || !value2.AHNKIDJIMAH)
				{
					continue;
				}
				OKALHIELPIH oKALHIELPIH2 = EHODHHHMJIH.get_Item(item);
				if (!MMMBMENKEFA(oKALHIELPIH, oKALHIELPIH2))
				{
					continue;
				}
				for (int i = 0; i < oKALHIELPIH2.OFJPJKBGEPA; i++)
				{
					ICBOBKCDFBF iCBOBKCDFBF = oKALHIELPIH2.HCGOICAFHMJ[i];
					if (iCBOBKCDFBF.NLCEOGLCJCH == JJHIGFGHGMP.Mesh)
					{
						foreach (IOCJLNKABFP item2 in oKALHIELPIH2.MCBGDPLNCDF)
						{
							if (NOCOJCHDIFK.NNIMJNIMPCM(CKCCHOCAIBD, item2.DFADCJIPDON) && COJLDMANDAI.OGPLFGFCIEN(AGEFFNLIMBA, item2.JDEPPHKMMHG, ref CDDENBGIPKG))
							{
								Vector3 eDMLKCMJGCP = Vector3.Cross(item2.JDEPPHKMMHG[1] - item2.JDEPPHKMMHG[0], item2.JDEPPHKMMHG[2] - item2.JDEPPHKMMHG[0]);
								ICGHMCDOLEB(CONEILLICCH, mAFGBGEHLBJ, magnitude, NKDPMNMCAED, CDDENBGIPKG, eDMLKCMJGCP, ref PCGBBNKCLNB, ref OHFFBNPLEMI, ref PLDNADKNAIA);
							}
						}
					}
					else if (iCBOBKCDFBF.NLCEOGLCJCH == JJHIGFGHGMP.Cube && COJLDMANDAI.AOMHBJMBCFA(AGEFFNLIMBA, oKALHIELPIH2.NLPINCIMJDH, oKALHIELPIH2.AHLMNAPDHKP, iCBOBKCDFBF.LLNFIDOBHCG, iCBOBKCDFBF.OCIPEFDNGOB, ref CDDENBGIPKG))
					{
						Vector3 eDMLKCMJGCP2 = IPMPAPDFDHB(oKALHIELPIH2, iCBOBKCDFBF, CDDENBGIPKG);
						ICGHMCDOLEB(CONEILLICCH, mAFGBGEHLBJ, magnitude, NKDPMNMCAED, CDDENBGIPKG, eDMLKCMJGCP2, ref PCGBBNKCLNB, ref OHFFBNPLEMI, ref PLDNADKNAIA);
					}
				}
			}
		}
		IFINLHPCHHL(oKALHIELPIH);
		return PCGBBNKCLNB;
	}

	private static Vector3 OADKILCHLEJ(OKALHIELPIH IEELGIJIDAL, ICBOBKCDFBF KILFPECINGN, Vector3 CDDENBGIPKG)
	{
		Vector3 vector = IEELGIJIDAL.AHLMNAPDHKP.MultiplyPoint(CDDENBGIPKG) - KILFPECINGN.LLNFIDOBHCG;
		float num = Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
		float num2 = Mathf.Abs(Mathf.Abs(vector.y) - KILFPECINGN.OCIPEFDNGOB.y * 0.5f);
		float num3 = Mathf.Abs(num - KILFPECINGN.OCIPEFDNGOB.x);
		Vector3 vector2;
		if (!(num2 <= num3) && !(num < 1E-06f))
		{
			vector2 = new Vector3(vector.x, 0f, vector.z);
		}
		else
		{
			vector2 = ((vector.y >= 0f) ? Vector3.up : Vector3.down);
		}
		return IEELGIJIDAL.NLPINCIMJDH.MultiplyVector(vector2).normalized;
	}

	public void LNEHAPPNIEN()
	{
		PDFLFEMEEFB fFOGIKBGANO = FFOGIKBGANO;
		EBOGHDNLLIE();
		fFOGIKBGANO.CLMHKIKNFKA = false;
		fFOGIKBGANO.FOGGPDJOKBP = null;
		fFOGIKBGANO.KPCGJPIKECG = false;
	}

	public void GGNIPKNAHKJ(uint IHCHOJFOAAJ, HashSet<uint> AKPDMDMOEBL)
	{
		if (LOPIAIPFIMD)
		{
			return;
		}
		foreach (uint item in AKPDMDMOEBL)
		{
			PCDNAJECDNE(BDFCOLAPMEF, IHCHOJFOAAJ, item);
		}
		HashSet<uint> hashSet = HBOFMAFLEDL();
		hashSet.UnionWith(AKPDMDMOEBL);
		BMPEEOGNBIB.Add(IHCHOJFOAAJ, hashSet);
	}

	private static Vector3 IPMPAPDFDHB(OKALHIELPIH IEELGIJIDAL, ICBOBKCDFBF KILFPECINGN, Vector3 CDDENBGIPKG)
	{
		Vector3 vector = IEELGIJIDAL.AHLMNAPDHKP.MultiplyPoint(CDDENBGIPKG) - KILFPECINGN.LLNFIDOBHCG;
		Vector3 vector2 = KILFPECINGN.OCIPEFDNGOB * 0.5f;
		float num = Mathf.Abs(Mathf.Abs(vector.x) - vector2.x);
		float num2 = Mathf.Abs(Mathf.Abs(vector.y) - vector2.y);
		float num3 = Mathf.Abs(Mathf.Abs(vector.z) - vector2.z);
		Vector3 vector3;
		if (num <= num2 && num <= num3)
		{
			vector3 = ((vector.x >= 0f) ? Vector3.right : Vector3.left);
		}
		else if (num2 <= num3)
		{
			vector3 = ((vector.y >= 0f) ? Vector3.up : Vector3.down);
		}
		else
		{
			vector3 = ((vector.z >= 0f) ? Vector3.forward : Vector3.back);
		}
		return IEELGIJIDAL.NLPINCIMJDH.MultiplyVector(vector3).normalized;
	}

	private void NDHCOOEJEJN(IOCJLNKABFP BFBNFOLEOFE, Vector3 CONEILLICCH, Vector3 MAFGBGEHLBJ, float DIDGGOPGKLJ, float NKDPMNMCAED, ref Vector3 CDDENBGIPKG, ref bool PCGBBNKCLNB, ref float OHFFBNPLEMI, ref JFHACJOOKDO PLDNADKNAIA)
	{
		if (NOCOJCHDIFK.NNIMJNIMPCM(CKCCHOCAIBD, BFBNFOLEOFE.DFADCJIPDON) && COJLDMANDAI.OGPLFGFCIEN(AGEFFNLIMBA, BFBNFOLEOFE.JDEPPHKMMHG, ref CDDENBGIPKG))
		{
			Vector3 eDMLKCMJGCP = Vector3.Cross(BFBNFOLEOFE.JDEPPHKMMHG[1] - BFBNFOLEOFE.JDEPPHKMMHG[0], BFBNFOLEOFE.JDEPPHKMMHG[2] - BFBNFOLEOFE.JDEPPHKMMHG[0]);
			ICGHMCDOLEB(CONEILLICCH, MAFGBGEHLBJ, DIDGGOPGKLJ, NKDPMNMCAED, CDDENBGIPKG, eDMLKCMJGCP, ref PCGBBNKCLNB, ref OHFFBNPLEMI, ref PLDNADKNAIA);
		}
	}

	public bool BIGKFCGGDDC(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, ref Vector3 PLBJLNMMDCI, params uint[] AKPDMDMOEBL)
	{
		ICBOBKCDFBF kILFPECINGN = new ICBOBKCDFBF
		{
			NLCEOGLCJCH = JJHIGFGHGMP.Line,
			LLNFIDOBHCG = CONEILLICCH,
			OCIPEFDNGOB = JCECOLIPJCB
		};
		return LKOKHMGFBLB(kILFPECINGN, Vector3.zero, Quaternion.identity, ref PLBJLNMMDCI, AKPDMDMOEBL);
	}

	private bool KIKIDEMLJDD(uint CBNKAIFDNLH)
	{
		for (int i = 0; i < BGFNOFMMMPG.Count; i++)
		{
			if (BGFNOFMMMPG.get_Item(i)[1] == CBNKAIFDNLH && NAIMOFHHOKO.TryGetValue(BGFNOFMMMPG.get_Item(i)[0], out var value) && value.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool LKOKHMGFBLB(ICBOBKCDFBF KILFPECINGN, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, ref Vector3 PLBJLNMMDCI, params uint[] AKPDMDMOEBL)
	{
		PLBJLNMMDCI = Vector3.zero;
		if (AKPDMDMOEBL == null || AKPDMDMOEBL.Length == 0)
		{
			return false;
		}
		if (!MFLMJCJOKGE(OPADFCOKLIM, LLKOLAIIBDB))
		{
			Debug.LogError($"PhysicSystem DetectCollision: 临时检测Position/Rotation非法，已跳过碰撞判定。Position:{OPADFCOKLIM}, Rotation:{LLKOLAIIBDB}");
			return false;
		}
		OKALHIELPIH oKALHIELPIH = NFLLEDIBEIM();
		oKALHIELPIH.EOOFPGNPJEF(KILFPECINGN);
		if (!oKALHIELPIH.BGICJNKDNEK(OPADFCOKLIM, LLKOLAIIBDB))
		{
			IFINLHPCHHL(oKALHIELPIH);
			return false;
		}
		foreach (uint key in AKPDMDMOEBL)
		{
			if (!NAIMOFHHOKO.TryGetValue(key, out var value) || value.Count == 0)
			{
				continue;
			}
			foreach (uint item in value)
			{
				if (LCBHMFEIEDN.TryGetValue(item, out var value2) && value2.JHPBPHNNDNB && value2.AHNKIDJIMAH)
				{
					OKALHIELPIH bCPOJLAGKHL = EHODHHHMJIH.get_Item(item);
					if (MMMBMENKEFA(oKALHIELPIH, bCPOJLAGKHL) && LKOKHMGFBLB(oKALHIELPIH, bCPOJLAGKHL, ref PLBJLNMMDCI))
					{
						IFINLHPCHHL(oKALHIELPIH);
						return true;
					}
				}
			}
		}
		IFINLHPCHHL(oKALHIELPIH);
		return false;
	}

	public void CHEOANDAGAM(uint IHCHOJFOAAJ, HashSet<uint> AKPDMDMOEBL)
	{
		if (LOPIAIPFIMD)
		{
			return;
		}
		foreach (uint item in AKPDMDMOEBL)
		{
			PCDNAJECDNE(BMPEEOGNBIB, IHCHOJFOAAJ, item);
		}
		HashSet<uint> hashSet = HBOFMAFLEDL();
		hashSet.UnionWith(AKPDMDMOEBL);
		BDFCOLAPMEF.Add(IHCHOJFOAAJ, hashSet);
	}

	private float KNAEOEAFPKE(uint MOOIAKONNFG)
	{
		if (!CIKCPBFBAEK.TryGetValue(MOOIAKONNFG, out var value))
		{
			return ELLMBIHDMFF;
		}
		return value;
	}

	public void FEGKDACHNFE(List<JGEPAFHGHFG> PLDNADKNAIA)
	{
		int num = ((ANPGNPNKIGO >= 64) ? JEGBKPDAKKO : 0);
		for (int i = 0; i < ANPGNPNKIGO; i++)
		{
			PLDNADKNAIA.Add(BHPCEJBPHNL[(num + i) % 64]);
		}
	}

	public override void NHLCAJHFPLF()
	{
		foreach (GADAGKNKBLD item in MPKNHMKBFGE)
		{
			if (item.JHPBPHNNDNB)
			{
				item.ODHNMKLDBDF();
			}
		}
		if (FJCDPJLPBNE.Count > 0)
		{
			foreach (GADAGKNKBLD item2 in FJCDPJLPBNE)
			{
				MPKNHMKBFGE.Add(item2);
			}
			FJCDPJLPBNE.Clear();
		}
		if (MDADAHCIAIK.Count > 0)
		{
			foreach (GADAGKNKBLD item3 in MDADAHCIAIK)
			{
				MPKNHMKBFGE.Remove(item3);
			}
			MDADAHCIAIK.Clear();
		}
		if (BDFCOLAPMEF.Count > 0)
		{
			foreach (uint key in BDFCOLAPMEF.Keys)
			{
				foreach (uint item4 in BDFCOLAPMEF.get_Item(key))
				{
					if (!NAIMOFHHOKO.ContainsKey(item4))
					{
						NAIMOFHHOKO.Add(item4, new HashSet<uint>());
					}
					if (NAIMOFHHOKO.get_Item(item4).Add(key))
					{
						EFPDAILEOCP(item4);
					}
				}
				if (LCBHMFEIEDN.TryGetValue(key, out var value) && value.KEKGDAEMPKO != IAJKGPBALMF.None)
				{
					MCLHDKNOHAB(key, value);
				}
			}
			foreach (HashSet<uint> value3 in BDFCOLAPMEF.Values)
			{
				IMFEBLFIBIH(value3);
			}
			BDFCOLAPMEF.Clear();
		}
		if (BMPEEOGNBIB.Count > 0)
		{
			foreach (uint key2 in BMPEEOGNBIB.Keys)
			{
				foreach (uint item5 in BMPEEOGNBIB.get_Item(key2))
				{
					if (NAIMOFHHOKO.TryGetValue(item5, out var value2))
					{
						if (value2.Remove(key2))
						{
							EFPDAILEOCP(item5);
						}
						if (value2.Count == 0)
						{
							NAIMOFHHOKO.Remove(item5);
						}
					}
				}
				if (NPHLCJLHPCJ(key2) && !FAAKIAHLDBO(key2))
				{
					OGPHBANHNNG(key2);
				}
			}
			foreach (HashSet<uint> value4 in BMPEEOGNBIB.Values)
			{
				IMFEBLFIBIH(value4);
			}
			BMPEEOGNBIB.Clear();
		}
		if (LGIFKHDNMPA.Count > 0)
		{
			PBAMHJONDCN();
		}
	}

	private void PICBFLNALFB(DKKMBKINGGB NIKPMJIOEBP)
	{
		NIKPMJIOEBP.GGMBBFPLMHH();
		FBINEECNKMN.Enqueue(NIKPMJIOEBP);
	}

	private bool IHFACJAJJNI(OKALHIELPIH CMEGDKFJNDL, OKALHIELPIH IEELGIJIDAL, Vector3 KJHBGFCCFCE, ref Vector3 PLBJLNMMDCI)
	{
		bool result = false;
		float num = float.MaxValue;
		for (int i = 0; i < CMEGDKFJNDL.OFJPJKBGEPA; i++)
		{
			for (int j = 0; j < IEELGIJIDAL.OFJPJKBGEPA; j++)
			{
				Vector3 PLBJLNMMDCI2 = Vector3.zero;
				bool flag = ((IEELGIJIDAL.HCGOICAFHMJ[j].NLCEOGLCJCH != JJHIGFGHGMP.Mesh) ? COJLDMANDAI.DNNAFAGLMKF(CMEGDKFJNDL.NLPINCIMJDH, CMEGDKFJNDL.AHLMNAPDHKP, CMEGDKFJNDL.HCGOICAFHMJ[i].NLCEOGLCJCH, CMEGDKFJNDL.HCGOICAFHMJ[i].LLNFIDOBHCG, CMEGDKFJNDL.HCGOICAFHMJ[i].OCIPEFDNGOB, IEELGIJIDAL.NLPINCIMJDH, IEELGIJIDAL.AHLMNAPDHKP, IEELGIJIDAL.HCGOICAFHMJ[j].NLCEOGLCJCH, IEELGIJIDAL.HCGOICAFHMJ[j].LLNFIDOBHCG, IEELGIJIDAL.HCGOICAFHMJ[j].OCIPEFDNGOB, ref PLBJLNMMDCI2) : ACLCKMCCJPG(CMEGDKFJNDL, i, IEELGIJIDAL, ref PLBJLNMMDCI2, KJHBGFCCFCE));
				float num2 = Vector3.Dot(PLBJLNMMDCI2, KJHBGFCCFCE);
				if (flag && num2 < num)
				{
					num = num2;
					PLBJLNMMDCI = PLBJLNMMDCI2;
					result = true;
				}
			}
		}
		return result;
	}

	private void OGPHBANHNNG(uint IHCHOJFOAAJ)
	{
		FIHFJLDMPFK.Remove(IHCHOJFOAAJ);
		LGIFKHDNMPA.Remove(IHCHOJFOAAJ);
		IFHKIBFJEMC.BPHECINOEEH(IHCHOJFOAAJ);
	}

	public bool INIIKEAGAGI(ICBOBKCDFBF IBNOFECCLNF, Matrix4x4 JNHILKOEFHC, Matrix4x4 HOODMGAHMMA, ICBOBKCDFBF[] GBLBLEMKDGK, Vector3 PDGHBPFFIJB, Quaternion EDBFMGNAAAA)
	{
		if (IBNOFECCLNF == null || GBLBLEMKDGK == null || GBLBLEMKDGK.Length == 0 || !MFLMJCJOKGE(PDGHBPFFIJB, EDBFMGNAAAA))
		{
			return false;
		}
		Matrix4x4 cPMPHHNCADI = Matrix4x4.TRS(PDGHBPFFIJB, EDBFMGNAAAA, Vector3.one);
		Matrix4x4 inverse = cPMPHHNCADI.inverse;
		foreach (ICBOBKCDFBF iCBOBKCDFBF in GBLBLEMKDGK)
		{
			if (iCBOBKCDFBF != null && COJLDMANDAI.DNNAFAGLMKF(JNHILKOEFHC, HOODMGAHMMA, IBNOFECCLNF.NLCEOGLCJCH, IBNOFECCLNF.LLNFIDOBHCG, IBNOFECCLNF.OCIPEFDNGOB, cPMPHHNCADI, inverse, iCBOBKCDFBF.NLCEOGLCJCH, iCBOBKCDFBF.LLNFIDOBHCG, iCBOBKCDFBF.OCIPEFDNGOB))
			{
				return true;
			}
		}
		return false;
	}

	private void EJPJKJCOPJG(OKALHIELPIH KILFPECINGN, DDMOFGMNPKJ FAMFIJKJMEL)
	{
		if (KILFPECINGN.GIAECJPJEDB.Count == 0)
		{
			return;
		}
		foreach (uint item in new List<uint>(KILFPECINGN.GIAECJPJEDB))
		{
			if (EHODHHHMJIH.TryGetValue(item, out var value) && LCBHMFEIEDN.TryGetValue(item, out var value2))
			{
				JECIOCPOCJC(KILFPECINGN, FAMFIJKJMEL.MPGDGALNHOB, value, value2.MPGDGALNHOB);
			}
			else
			{
				KILFPECINGN.GIAECJPJEDB.Remove(item);
			}
		}
	}

	public static bool JEDNGEIJOJG(NOIBENINIII LCHFINGILBK, NOIBENINIII IMJEPJKHLDA)
	{
		NOIBENINIII nOIBENINIII = LCHFINGILBK?.FBAFLPPGGAB?.FOGGPDJOKBP;
		if (nOIBENINIII == IMJEPJKHLDA)
		{
			return true;
		}
		if (nOIBENINIII?.GMFACDDDBBA != null && IMJEPJKHLDA?.GMFACDDDBBA != null)
		{
			return DMAIBPDOCDD.GAFFGBIKDFN.KJEDELDAEMA(IMJEPJKHLDA.GMFACDDDBBA.PMNKNAAFMAO, nOIBENINIII.GMFACDDDBBA.PMNKNAAFMAO) != GKLICMGGPHN.Hostile;
		}
		return false;
	}

	private void JECIOCPOCJC(OKALHIELPIH IBNOFECCLNF, uint IMBMCDOCLFE, OKALHIELPIH BCPOJLAGKHL, uint CBNKAIFDNLH)
	{
		DDMOFGMNPKJ dDMOFGMNPKJ = LCBHMFEIEDN.get_Item(IBNOFECCLNF.GPNEDNDNELJ);
		DDMOFGMNPKJ dDMOFGMNPKJ2 = LCBHMFEIEDN.get_Item(BCPOJLAGKHL.GPNEDNDNELJ);
		if (IBNOFECCLNF.GIAECJPJEDB.Contains(BCPOJLAGKHL.GPNEDNDNELJ))
		{
			IBNOFECCLNF.GIAECJPJEDB.Remove(BCPOJLAGKHL.GPNEDNDNELJ);
			KPOBJBNKLJP(dDMOFGMNPKJ.JCOAMDGMPGJ, dDMOFGMNPKJ.FLPBOHBBDGD, Vector3.zero, dDMOFGMNPKJ.GIHKAGKCKEL, IMBMCDOCLFE, 0u, dDMOFGMNPKJ2.GIHKAGKCKEL, CBNKAIFDNLH, 0u);
		}
		if (BCPOJLAGKHL.GIAECJPJEDB.Contains(IBNOFECCLNF.GPNEDNDNELJ))
		{
			BCPOJLAGKHL.GIAECJPJEDB.Remove(IBNOFECCLNF.GPNEDNDNELJ);
			KPOBJBNKLJP(dDMOFGMNPKJ2.JCOAMDGMPGJ, dDMOFGMNPKJ2.FLPBOHBBDGD, Vector3.zero, dDMOFGMNPKJ2.GIHKAGKCKEL, CBNKAIFDNLH, 0u, dDMOFGMNPKJ.GIHKAGKCKEL, IMBMCDOCLFE, 0u);
		}
	}

	private OKALHIELPIH NFLLEDIBEIM()
	{
		if (CHBHPOMDKJA.Count > 0)
		{
			return CHBHPOMDKJA.Dequeue();
		}
		return new OKALHIELPIH();
	}

	private DKKMBKINGGB NHHEJKOLNAJ()
	{
		if (FBINEECNKMN.Count <= 0)
		{
			return new DKKMBKINGGB();
		}
		return FBINEECNKMN.Dequeue();
	}

	public void OPHPBPILHIJ(out int IOBJHHJOPKL, out int ANNMMKOCELB, out int NCAJHIFLACM, out int EOPAFMELJNO, out int CGGNLFDOFCB)
	{
		IOBJHHJOPKL = FIHFJLDMPFK.Count;
		ANNMMKOCELB = IFHKIBFJEMC.MNELADAJEDD;
		NCAJHIFLACM = IFHKIBFJEMC.OCFOCECLEJC;
		EOPAFMELJNO = IFHKIBFJEMC.LEIOOPILBFH;
		CGGNLFDOFCB = LGIFKHDNMPA.Count;
	}

	public override void GCOIBHGFMOC()
	{
		LOPIAIPFIMD = true;
		COJLDMANDAI.FKBEHNIDJED();
		COJLDMANDAI = null;
		CDNIHCKJHKI = 0u;
		MPKNHMKBFGE?.Clear();
		MPKNHMKBFGE = null;
		FJCDPJLPBNE?.Clear();
		FJCDPJLPBNE = null;
		MDADAHCIAIK?.Clear();
		MDADAHCIAIK = null;
		BGFNOFMMMPG?.Clear();
		BGFNOFMMMPG = null;
		FCKAEDNIBNC?.Clear();
		FCKAEDNIBNC = null;
		NAIMOFHHOKO?.Clear();
		NAIMOFHHOKO = null;
		BDFCOLAPMEF?.Clear();
		BDFCOLAPMEF = null;
		BMPEEOGNBIB?.Clear();
		BMPEEOGNBIB = null;
		GHCOMAKMDDA?.Clear();
		GHCOMAKMDDA = null;
		LCBHMFEIEDN?.Clear();
		LCBHMFEIEDN = null;
		CHBHPOMDKJA?.Clear();
		CHBHPOMDKJA = null;
		EHODHHHMJIH?.Clear();
		EHODHHHMJIH = null;
		AGEFFNLIMBA = null;
		CKCCHOCAIBD = null;
		DDAHPMDFLKN.Clear();
		GILMJDMKNIF.Clear();
		NOFJEOCFIKN.Clear();
		KEFOLKLLLMG.Clear();
		CIKCPBFBAEK.Clear();
		JAOPILLEMGH.Clear();
		ANAHJEAEDOA.Clear();
		DGKBLMJOGNF.Clear();
		ELHDBLACGHM.Clear();
		LDHGBINMFOE.Clear();
		FBINEECNKMN.Clear();
		FIHFJLDMPFK.Clear();
		IFHKIBFJEMC.NIJCKENBIHJ();
		LGIFKHDNMPA.Clear();
		ABKKOLBEDKA.Clear();
		OIEMGHGLBBD.Clear();
		ANPGNPNKIGO = 0;
		JEGBKPDAKKO = 0;
	}

	private bool LKOKHMGFBLB(OKALHIELPIH IBNOFECCLNF, OKALHIELPIH BCPOJLAGKHL, ref Vector3 PLBJLNMMDCI)
	{
		for (int i = 0; i < IBNOFECCLNF.OFJPJKBGEPA; i++)
		{
			for (int j = 0; j < BCPOJLAGKHL.OFJPJKBGEPA; j++)
			{
				if (IBNOFECCLNF.HCGOICAFHMJ[i].NLCEOGLCJCH == JJHIGFGHGMP.Line && BCPOJLAGKHL.HCGOICAFHMJ[j].NLCEOGLCJCH == JJHIGFGHGMP.Mesh)
				{
					return ACLCKMCCJPG(IBNOFECCLNF, i, BCPOJLAGKHL, ref PLBJLNMMDCI);
				}
				if (IBNOFECCLNF.HCGOICAFHMJ[i].NLCEOGLCJCH == JJHIGFGHGMP.Mesh && BCPOJLAGKHL.HCGOICAFHMJ[j].NLCEOGLCJCH == JJHIGFGHGMP.Line)
				{
					return ACLCKMCCJPG(BCPOJLAGKHL, j, IBNOFECCLNF, ref PLBJLNMMDCI);
				}
				if (COJLDMANDAI.DNNAFAGLMKF(IBNOFECCLNF.NLPINCIMJDH, IBNOFECCLNF.AHLMNAPDHKP, IBNOFECCLNF.HCGOICAFHMJ[i].NLCEOGLCJCH, IBNOFECCLNF.HCGOICAFHMJ[i].LLNFIDOBHCG, IBNOFECCLNF.HCGOICAFHMJ[i].OCIPEFDNGOB, BCPOJLAGKHL.NLPINCIMJDH, BCPOJLAGKHL.AHLMNAPDHKP, BCPOJLAGKHL.HCGOICAFHMJ[j].NLCEOGLCJCH, BCPOJLAGKHL.HCGOICAFHMJ[j].LLNFIDOBHCG, BCPOJLAGKHL.HCGOICAFHMJ[j].OCIPEFDNGOB, ref PLBJLNMMDCI))
				{
					return true;
				}
			}
		}
		return false;
	}

	public uint HAPGGBKAPNI(DDMOFGMNPKJ FAMFIJKJMEL)
	{
		if (LOPIAIPFIMD)
		{
			return 0u;
		}
		CDNIHCKJHKI++;
		uint num = (FAMFIJKJMEL.BJHIGAPDGBP = CDNIHCKJHKI);
		LCBHMFEIEDN.Add(num, FAMFIJKJMEL);
		OKALHIELPIH oKALHIELPIH = NFLLEDIBEIM();
		oKALHIELPIH.GPNEDNDNELJ = num;
		oKALHIELPIH.LPGHBBNLIFA(FAMFIJKJMEL);
		oKALHIELPIH.BGICJNKDNEK(FAMFIJKJMEL);
		EHODHHHMJIH.Add(num, oKALHIELPIH);
		return num;
	}

	private bool KAGJNNMICFN(uint IHCHOJFOAAJ)
	{
		if (!NAIMOFHHOKO.TryGetValue(4u, out var value) || !value.Contains(IHCHOJFOAAJ))
		{
			if (NAIMOFHHOKO.TryGetValue(2u, out var value2))
			{
				return value2.Contains(IHCHOJFOAAJ);
			}
			return false;
		}
		return true;
	}

	private float DENDGONGIBM(uint MOOIAKONNFG)
	{
		if (!JAOPILLEMGH.TryGetValue(MOOIAKONNFG, out var value))
		{
			return MBEMJFLBJIE;
		}
		return value;
	}

	public bool LKOKHMGFBLB(ICBOBKCDFBF KILFPECINGN, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, params uint[] AKPDMDMOEBL)
	{
		MOPJFGBPHHK IEELGIJIDAL = null;
		return LKOKHMGFBLB(KILFPECINGN, OPADFCOKLIM, LLKOLAIIBDB, ref IEELGIJIDAL, AKPDMDMOEBL);
	}

	private void EFOFNHDAKPN()
	{
		foreach (uint key in LCBHMFEIEDN.Keys)
		{
			if (LCBHMFEIEDN.get_Item(key).AJDDJIHICGJ)
			{
				EHODHHHMJIH.get_Item(key).BGICJNKDNEK(LCBHMFEIEDN.get_Item(key));
				BDJLNHMDDGM(key);
			}
			if (!LCBHMFEIEDN.get_Item(key).AHNKIDJIMAH)
			{
				EJPJKJCOPJG(EHODHHHMJIH.get_Item(key), LCBHMFEIEDN.get_Item(key));
			}
			else if (LCBHMFEIEDN.get_Item(key).IILIILDOLFG)
			{
				EHODHHHMJIH.get_Item(key).JKFMGBIILGJ(LCBHMFEIEDN.get_Item(key));
				BDJLNHMDDGM(key);
			}
		}
	}

	public DDMOFGMNPKJ EOPBCAHENPI(uint IHCHOJFOAAJ)
	{
		if (LOPIAIPFIMD)
		{
			return null;
		}
		if (LCBHMFEIEDN.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return null;
	}

	public void LBDOIKCFFFD(float MDLJCPCEJCM, float DMDHHKAKIGL, float KKLLNAOJDIL, List<long> PLDNADKNAIA)
	{
		IFHKIBFJEMC.OFNPKPPBOOG(MDLJCPCEJCM, DMDHHKAKIGL, KKLLNAOJDIL, PLDNADKNAIA);
	}

	public void NHHPOIPODGM(uint IMBMCDOCLFE, uint CBNKAIFDNLH)
	{
		uint[] array = null;
		foreach (uint[] item in BGFNOFMMMPG)
		{
			if ((item[0] == IMBMCDOCLFE && item[1] == CBNKAIFDNLH) || (item[0] == CBNKAIFDNLH && item[1] == IMBMCDOCLFE))
			{
				array = item;
			}
		}
		if (array != null)
		{
			BGFNOFMMMPG.Remove(array);
		}
	}

	internal static bool HFKHEDABCAC(NOIBENINIII DKCCIKDMMLJ, out Vector3 PLBJLNMMDCI)
	{
		PLBJLNMMDCI = Vector3.zero;
		NCBKOGOLNEK nCBKOGOLNEK = DKCCIKDMMLJ?.NKGLAKNLJJM;
		if (nCBKOGOLNEK?.DIMLPEDMIBI == null)
		{
			return false;
		}
		Transform transform = nCBKOGOLNEK.GNGLOGNENCG(104u);
		if (transform == null || !ABMBPEEPLLA(transform.position))
		{
			return false;
		}
		PLBJLNMMDCI = transform.position;
		return true;
	}

	private bool ACLCKMCCJPG(OKALHIELPIH JFACAOFHFJN, int JFDBEBMJNEE, OKALHIELPIH LPMEKMGBBIG, ref Vector3 PLBJLNMMDCI, Vector3? ONCKCBBFLHE = null)
	{
		AGEFFNLIMBA[0] = JFACAOFHFJN.NLPINCIMJDH.MultiplyPoint(JFACAOFHFJN.HCGOICAFHMJ[JFDBEBMJNEE].LLNFIDOBHCG);
		AGEFFNLIMBA[1] = JFACAOFHFJN.NLPINCIMJDH.MultiplyPoint(JFACAOFHFJN.HCGOICAFHMJ[JFDBEBMJNEE].OCIPEFDNGOB);
		NOCOJCHDIFK.FBEPBOAODPF(ref CKCCHOCAIBD, AGEFFNLIMBA);
		bool result = false;
		float num = float.MaxValue;
		foreach (IOCJLNKABFP item in LPMEKMGBBIG.MCBGDPLNCDF)
		{
			if (!NOCOJCHDIFK.NNIMJNIMPCM(CKCCHOCAIBD, item.DFADCJIPDON))
			{
				continue;
			}
			Vector3 CDDENBGIPKG = PLBJLNMMDCI;
			if (COJLDMANDAI.OGPLFGFCIEN(AGEFFNLIMBA, item.JDEPPHKMMHG, ref CDDENBGIPKG))
			{
				if (!ONCKCBBFLHE.HasValue)
				{
					PLBJLNMMDCI = CDDENBGIPKG;
					return true;
				}
				float num2 = Vector3.Dot(CDDENBGIPKG, ONCKCBBFLHE.Value);
				if (num2 < num)
				{
					num = num2;
					PLBJLNMMDCI = CDDENBGIPKG;
					result = true;
				}
			}
		}
		return result;
	}

	private void EBOGHDNLLIE()
	{
		PDFLFEMEEFB fFOGIKBGANO = FFOGIKBGANO;
		for (int i = 0; i < fFOGIKBGANO.FANBDCMPAEF.Count; i++)
		{
			LPOHLCBAIFN lPOHLCBAIFN = fFOGIKBGANO.FANBDCMPAEF.get_Item(i);
			lPOHLCBAIFN.KKGEHCPMFDC = null;
			lPOHLCBAIFN.HCGOICAFHMJ = null;
			lPOHLCBAIFN.OFJPJKBGEPA = 0;
			lPOHLCBAIFN.ANDPKAIIPFI = false;
			lPOHLCBAIFN.MCBGDPLNCDF.Clear();
			fFOGIKBGANO.EPGLPEMPNMK.Push(lPOHLCBAIFN);
		}
		fFOGIKBGANO.FANBDCMPAEF.Clear();
	}

	private bool IENLMCHBOCH(OKALHIELPIH IEELGIJIDAL, ICBOBKCDFBF[] HCPEGCJLEOB, int FLHHINJJAOG)
	{
		for (int i = 0; i < FLHHINJJAOG; i++)
		{
			ICBOBKCDFBF iCBOBKCDFBF = HCPEGCJLEOB[i];
			float num;
			switch (iCBOBKCDFBF.NLCEOGLCJCH)
			{
			case JJHIGFGHGMP.Mesh:
				return true;
			case JJHIGFGHGMP.Cube:
				num = iCBOBKCDFBF.OCIPEFDNGOB.magnitude * 0.5f;
				break;
			case JJHIGFGHGMP.Cylinder:
				num = new Vector2(iCBOBKCDFBF.OCIPEFDNGOB.x, iCBOBKCDFBF.OCIPEFDNGOB.y * 0.5f).magnitude;
				break;
			case JJHIGFGHGMP.Sphere:
				num = Mathf.Abs(iCBOBKCDFBF.OCIPEFDNGOB.x);
				break;
			default:
				continue;
			}
			Vector3 vector = IEELGIJIDAL.NLPINCIMJDH.MultiplyPoint(iCBOBKCDFBF.LLNFIDOBHCG);
			num += 0.05f;
			float num2 = Mathf.Max(0f, Mathf.Max(CKCCHOCAIBD[0].x - vector.x, vector.x - CKCCHOCAIBD[0].y));
			float num3 = Mathf.Max(0f, Mathf.Max(CKCCHOCAIBD[1].x - vector.y, vector.y - CKCCHOCAIBD[1].y));
			float num4 = Mathf.Max(0f, Mathf.Max(CKCCHOCAIBD[2].x - vector.z, vector.z - CKCCHOCAIBD[2].y));
			if (num2 * num2 + num3 * num3 + num4 * num4 <= num * num)
			{
				return true;
			}
		}
		return false;
	}

	public bool BIGKFCGGDDC(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, MOPJFGBPHHK IEELGIJIDAL, params uint[] AKPDMDMOEBL)
	{
		ICBOBKCDFBF kILFPECINGN = new ICBOBKCDFBF
		{
			NLCEOGLCJCH = JJHIGFGHGMP.Line,
			LLNFIDOBHCG = CONEILLICCH,
			OCIPEFDNGOB = JCECOLIPJCB
		};
		return LKOKHMGFBLB(kILFPECINGN, Vector3.zero, Quaternion.identity, AKPDMDMOEBL);
	}

	public static bool MFLMJCJOKGE(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		if (!ABMBPEEPLLA(OPADFCOKLIM))
		{
			return false;
		}
		return KPPFJONNACP(LLKOLAIIBDB);
	}

	private static bool JFOFJKEMMJN(DDMOFGMNPKJ FAMFIJKJMEL, string GEGHENLENEF)
	{
		if (FAMFIJKJMEL != null && MFLMJCJOKGE(FAMFIJKJMEL.BMPKMJAHGJB, FAMFIJKJMEL.MBBACMGANGM))
		{
			return true;
		}
		IGHEJJCPPID(FAMFIJKJMEL, GEGHENLENEF);
		return false;
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	private void DHIAGGLPIEB(OKALHIELPIH IBNOFECCLNF, uint IMBMCDOCLFE, uint CBNKAIFDNLH, HashSet<uint> IKPLELJEGDE)
	{
		if (IBNOFECCLNF.GIAECJPJEDB.Count == 0)
		{
			return;
		}
		DGKBLMJOGNF.Clear();
		foreach (uint item in IBNOFECCLNF.GIAECJPJEDB)
		{
			if (IKPLELJEGDE.Contains(item))
			{
				if (!EHODHHHMJIH.TryGetValue(item, out var value) || !LCBHMFEIEDN.TryGetValue(item, out var value2))
				{
					DGKBLMJOGNF.Add(item);
				}
				else if (value2.JHPBPHNNDNB && value2.AHNKIDJIMAH && !MMMBMENKEFA(IBNOFECCLNF, value))
				{
					DGKBLMJOGNF.Add(item);
				}
			}
		}
		for (int i = 0; i < DGKBLMJOGNF.Count; i++)
		{
			uint num = DGKBLMJOGNF.get_Item(i);
			if (EHODHHHMJIH.TryGetValue(num, out var value3) && LCBHMFEIEDN.ContainsKey(num))
			{
				JECIOCPOCJC(IBNOFECCLNF, IMBMCDOCLFE, value3, CBNKAIFDNLH);
			}
			else
			{
				IBNOFECCLNF.GIAECJPJEDB.Remove(num);
			}
		}
	}

	public static bool KPPFJONNACP(Quaternion IMBDBDFDNLH)
	{
		if (!KHJMECKLPGG(IMBDBDFDNLH.x) || !KHJMECKLPGG(IMBDBDFDNLH.y) || !KHJMECKLPGG(IMBDBDFDNLH.z) || !KHJMECKLPGG(IMBDBDFDNLH.w))
		{
			return false;
		}
		float num = IMBDBDFDNLH.x * IMBDBDFDNLH.x + IMBDBDFDNLH.y * IMBDBDFDNLH.y + IMBDBDFDNLH.z * IMBDBDFDNLH.z + IMBDBDFDNLH.w * IMBDBDFDNLH.w;
		if (KHJMECKLPGG(num))
		{
			return num > 1E-06f;
		}
		return false;
	}

	public static bool OFFDHJPKEMD(uint MOOIAKONNFG)
	{
		for (int i = 0; i < LNJADJJGOKF.Length; i++)
		{
			if (LNJADJJGOKF[i] == MOOIAKONNFG)
			{
				return true;
			}
		}
		return false;
	}

	private static bool GPOEIGIDACF(Vector3 OEKBDIEELED, float KKLLNAOJDIL, Vector3 AHODKMPDNEP, Vector3 HIDMHKCBMGC)
	{
		float num = Mathf.Max(0f, Mathf.Max(AHODKMPDNEP.x - OEKBDIEELED.x, OEKBDIEELED.x - HIDMHKCBMGC.x));
		float num2 = Mathf.Max(0f, Mathf.Max(AHODKMPDNEP.y - OEKBDIEELED.y, OEKBDIEELED.y - HIDMHKCBMGC.y));
		float num3 = Mathf.Max(0f, Mathf.Max(AHODKMPDNEP.z - OEKBDIEELED.z, OEKBDIEELED.z - HIDMHKCBMGC.z));
		return num * num + num2 * num2 + num3 * num3 <= KKLLNAOJDIL * KKLLNAOJDIL;
	}

	private void ALCCJKFEBGH(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, Vector3 MAFGBGEHLBJ, float DIDGGOPGKLJ, float NKDPMNMCAED, ref bool PCGBBNKCLNB, ref float OHFFBNPLEMI, ref JFHACJOOKDO PLDNADKNAIA)
	{
		PDFLFEMEEFB fFOGIKBGANO = FFOGIKBGANO;
		Vector3 vector = Vector3.Min(CONEILLICCH, JCECOLIPJCB);
		Vector3 vector2 = Vector3.Max(CONEILLICCH, JCECOLIPJCB);
		if (!fFOGIKBGANO.KPCGJPIKECG || !FCKPGGNHPHI(fFOGIKBGANO.CGPKAFMGIPK, fFOGIKBGANO.JNPEACHJLGB, vector, vector2))
		{
			if (fFOGIKBGANO.BPDONNAGMGO && FCKPGGNHPHI(fFOGIKBGANO.GBIJCAMCGIG, fFOGIKBGANO.OLIKIFENNAK, vector, vector2))
			{
				NNDHBEBAPJK(fFOGIKBGANO.GBIJCAMCGIG, fFOGIKBGANO.OLIKIFENNAK);
			}
			else
			{
				Vector3 vector3 = new Vector3(4f, 4f, 4f);
				NNDHBEBAPJK(vector - vector3, vector2 + vector3);
			}
			fFOGIKBGANO.BPDONNAGMGO = false;
		}
		float num = Mathf.Max(CONEILLICCH.magnitude, JCECOLIPJCB.magnitude);
		List<LPOHLCBAIFN> fANBDCMPAEF = fFOGIKBGANO.FANBDCMPAEF;
		for (int i = 0; i < fANBDCMPAEF.Count; i++)
		{
			LPOHLCBAIFN lPOHLCBAIFN = fANBDCMPAEF.get_Item(i);
			OKALHIELPIH kKGEHCPMFDC = lPOHLCBAIFN.KKGEHCPMFDC;
			float num2 = num + kKGEHCPMFDC.EAEOCKOMKAO;
			if (!(kKGEHCPMFDC.BMPKMJAHGJB.sqrMagnitude > num2 * num2) && IENLMCHBOCH(kKGEHCPMFDC, lPOHLCBAIFN.HCGOICAFHMJ, lPOHLCBAIFN.OFJPJKBGEPA))
			{
				ICIBNHEAMDH(kKGEHCPMFDC, lPOHLCBAIFN.HCGOICAFHMJ, lPOHLCBAIFN.OFJPJKBGEPA, CONEILLICCH, MAFGBGEHLBJ, DIDGGOPGKLJ, NKDPMNMCAED, ref PCGBBNKCLNB, ref OHFFBNPLEMI, ref PLDNADKNAIA, lPOHLCBAIFN.ANDPKAIIPFI ? lPOHLCBAIFN.MCBGDPLNCDF : null);
			}
		}
	}

	private void PCDNAJECDNE(Dictionary<uint, HashSet<uint>> GDOHPHAFIEO, uint IHCHOJFOAAJ, uint MOOIAKONNFG)
	{
		if (GDOHPHAFIEO.TryGetValue(IHCHOJFOAAJ, out var value) && value.Remove(MOOIAKONNFG) && value.Count == 0)
		{
			GDOHPHAFIEO.Remove(IHCHOJFOAAJ);
			IMFEBLFIBIH(value);
		}
	}

	private bool PPAKDNEIIMJ(HashSet<uint> FOAGGMFBPEI, Vector3 PLBJLNMMDCI, float IJANCPEJPBA, out Vector3 KOOLEEOEOHN)
	{
		KOOLEEOEOHN = PLBJLNMMDCI;
		EEKKADMBGMK.NLCEOGLCJCH = JJHIGFGHGMP.Line;
		EEKKADMBGMK.LLNFIDOBHCG = PLBJLNMMDCI;
		EEKKADMBGMK.OCIPEFDNGOB = PLBJLNMMDCI + Vector3.up * IJANCPEJPBA;
		OKALHIELPIH oKALHIELPIH = NFLLEDIBEIM();
		oKALHIELPIH.EOOFPGNPJEF(EEKKADMBGMK);
		if (!oKALHIELPIH.BGICJNKDNEK(Vector3.zero, Quaternion.identity))
		{
			IFINLHPCHHL(oKALHIELPIH);
			return false;
		}
		bool flag = false;
		foreach (uint item in FOAGGMFBPEI)
		{
			if (!LCBHMFEIEDN.TryGetValue(item, out var value) || !value.JHPBPHNNDNB || !value.AHNKIDJIMAH)
			{
				continue;
			}
			OKALHIELPIH oKALHIELPIH2 = EHODHHHMJIH.get_Item(item);
			if (!MMMBMENKEFA(oKALHIELPIH, oKALHIELPIH2))
			{
				continue;
			}
			for (int i = 0; i < oKALHIELPIH2.OFJPJKBGEPA; i++)
			{
				ICBOBKCDFBF iCBOBKCDFBF = oKALHIELPIH2.HCGOICAFHMJ[i];
				if (iCBOBKCDFBF.NLCEOGLCJCH != JJHIGFGHGMP.Cube)
				{
					continue;
				}
				Vector3 vector = oKALHIELPIH2.AHLMNAPDHKP.MultiplyPoint(PLBJLNMMDCI) - iCBOBKCDFBF.LLNFIDOBHCG;
				Vector3 vector2 = iCBOBKCDFBF.OCIPEFDNGOB * 0.5f;
				float num = vector2.x - Mathf.Abs(vector.x);
				float num2 = vector2.y - Mathf.Abs(vector.y);
				float num3 = vector2.z - Mathf.Abs(vector.z);
				if (!(num <= 0f) && !(num2 <= 0f) && !(num3 <= 0f))
				{
					if (num <= num2 && num <= num3)
					{
						vector.x = Mathf.Sign((vector.x == 0f) ? 1f : vector.x) * (vector2.x + IJANCPEJPBA / LDMINLBIBFA(oKALHIELPIH2.NLPINCIMJDH, Vector3.right));
					}
					else if (num2 <= num3)
					{
						vector.y = Mathf.Sign((vector.y == 0f) ? 1f : vector.y) * (vector2.y + IJANCPEJPBA / LDMINLBIBFA(oKALHIELPIH2.NLPINCIMJDH, Vector3.up));
					}
					else
					{
						vector.z = Mathf.Sign((vector.z == 0f) ? 1f : vector.z) * (vector2.z + IJANCPEJPBA / LDMINLBIBFA(oKALHIELPIH2.NLPINCIMJDH, Vector3.forward));
					}
					KOOLEEOEOHN = oKALHIELPIH2.NLPINCIMJDH.MultiplyPoint(vector + iCBOBKCDFBF.LLNFIDOBHCG);
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		IFINLHPCHHL(oKALHIELPIH);
		return flag;
	}

	public bool LKOKHMGFBLB(ICBOBKCDFBF KILFPECINGN, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, ref MOPJFGBPHHK IEELGIJIDAL, params uint[] AKPDMDMOEBL)
	{
		if (AKPDMDMOEBL == null || AKPDMDMOEBL.Length == 0)
		{
			return false;
		}
		if (!MFLMJCJOKGE(OPADFCOKLIM, LLKOLAIIBDB))
		{
			IEELGIJIDAL = null;
			Debug.LogError($"PhysicSystem DetectCollision: 临时检测Position/Rotation非法，已跳过碰撞判定。Position:{OPADFCOKLIM}, Rotation:{LLKOLAIIBDB}");
			return false;
		}
		OKALHIELPIH oKALHIELPIH = NFLLEDIBEIM();
		oKALHIELPIH.EOOFPGNPJEF(KILFPECINGN);
		if (!oKALHIELPIH.BGICJNKDNEK(OPADFCOKLIM, LLKOLAIIBDB))
		{
			IFINLHPCHHL(oKALHIELPIH);
			return false;
		}
		foreach (uint key in AKPDMDMOEBL)
		{
			if (!NAIMOFHHOKO.TryGetValue(key, out var value) || value.Count == 0)
			{
				continue;
			}
			foreach (uint item in value)
			{
				if (!LCBHMFEIEDN.TryGetValue(item, out var value2) || !value2.JHPBPHNNDNB || !value2.AHNKIDJIMAH)
				{
					continue;
				}
				OKALHIELPIH oKALHIELPIH2 = EHODHHHMJIH.get_Item(item);
				if (MMMBMENKEFA(oKALHIELPIH, oKALHIELPIH2) && LKOKHMGFBLB(oKALHIELPIH, oKALHIELPIH2))
				{
					if (LCBHMFEIEDN.TryGetValue(oKALHIELPIH2.GPNEDNDNELJ, out var value3))
					{
						IEELGIJIDAL = value3.GIHKAGKCKEL;
					}
					IFINLHPCHHL(oKALHIELPIH);
					return true;
				}
			}
		}
		IFINLHPCHHL(oKALHIELPIH);
		return false;
	}

	public void CHEOANDAGAM(uint IHCHOJFOAAJ, uint MOOIAKONNFG)
	{
		if (!LOPIAIPFIMD)
		{
			PCDNAJECDNE(BMPEEOGNBIB, IHCHOJFOAAJ, MOOIAKONNFG);
			if (!BDFCOLAPMEF.TryGetValue(IHCHOJFOAAJ, out var value))
			{
				value = HBOFMAFLEDL();
				BDFCOLAPMEF.Add(IHCHOJFOAAJ, value);
			}
			value.Add(MOOIAKONNFG);
		}
	}

	private void MEIPINCLFDB(OKALHIELPIH JFACAOFHFJN, Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		Vector3 HCAMKFEPJJI = Vector3.zero;
		OIEMGHGLBBD.Clear();
		IFHKIBFJEMC.KOANJDHKMEL(OIEMGHGLBBD);
		for (int i = 0; i < OIEMGHGLBBD.Count; i++)
		{
			uint num = OIEMGHGLBBD.get_Item(i);
			if (DNGOLEDEOHA(JFACAOFHFJN, num, ref HCAMKFEPJJI) && !ABKKOLBEDKA.Contains(num))
			{
				Debug.LogError($"[SightOcclusion dual-run] 网格漏报 id:{num} from:{FEJNILNCPEL} to:{BHPNAHLMIHE}");
			}
		}
	}

	private void AKPGBMLFDBO(OKALHIELPIH IBNOFECCLNF, uint IMBMCDOCLFE, OKALHIELPIH BCPOJLAGKHL, uint CBNKAIFDNLH, bool BIJJOACKAEB)
	{
		if (!MMMBMENKEFA(IBNOFECCLNF, BCPOJLAGKHL))
		{
			JECIOCPOCJC(IBNOFECCLNF, IMBMCDOCLFE, BCPOJLAGKHL, CBNKAIFDNLH);
		}
		else if (BIJJOACKAEB)
		{
			Vector3 PLBJLNMMDCI = Vector3.zero;
			Vector3? iMAHLILCOFC = LCBHMFEIEDN.get_Item(IBNOFECCLNF.GPNEDNDNELJ).IMAHLILCOFC;
			if (iMAHLILCOFC.HasValue ? IHFACJAJJNI(IBNOFECCLNF, BCPOJLAGKHL, iMAHLILCOFC.Value, ref PLBJLNMMDCI) : LKOKHMGFBLB(IBNOFECCLNF, BCPOJLAGKHL, ref PLBJLNMMDCI))
			{
				BCNCHJOHEBB(IBNOFECCLNF, IMBMCDOCLFE, BCPOJLAGKHL, CBNKAIFDNLH, PLBJLNMMDCI);
			}
			else
			{
				JECIOCPOCJC(IBNOFECCLNF, IMBMCDOCLFE, BCPOJLAGKHL, CBNKAIFDNLH);
			}
		}
		else if (LKOKHMGFBLB(IBNOFECCLNF, BCPOJLAGKHL))
		{
			BCNCHJOHEBB(IBNOFECCLNF, IMBMCDOCLFE, BCPOJLAGKHL, CBNKAIFDNLH, Vector3.zero);
		}
		else
		{
			JECIOCPOCJC(IBNOFECCLNF, IMBMCDOCLFE, BCPOJLAGKHL, CBNKAIFDNLH);
		}
	}

	private void GHOPMJGMPIF()
	{
		if (BGFNOFMMMPG.Count == 0)
		{
			return;
		}
		for (int i = 0; i < BGFNOFMMMPG.Count; i++)
		{
			if (!NAIMOFHHOKO.TryGetValue(BGFNOFMMMPG.get_Item(i)[0], out var value) || !NAIMOFHHOKO.TryGetValue(BGFNOFMMMPG.get_Item(i)[1], out var value2))
			{
				continue;
			}
			uint iMBMCDOCLFE = BGFNOFMMMPG.get_Item(i)[0];
			uint num = BGFNOFMMMPG.get_Item(i)[1];
			bool bIJJOACKAEB = BGFNOFMMMPG.get_Item(i)[2] == 1;
			JALENEHDNEB value3 = null;
			bool flag = LFKEKMANDFO && GILMJDMKNIF.Contains(num) && DDAHPMDFLKN.TryGetValue(num, out value3) && value2.Count >= MINANABNFOD;
			foreach (uint item in value)
			{
				if (!LCBHMFEIEDN.TryGetValue(item, out var value4) || !value4.JHPBPHNNDNB || !value4.AHNKIDJIMAH)
				{
					continue;
				}
				OKALHIELPIH oKALHIELPIH = EHODHHHMJIH.get_Item(item);
				if (flag && !value3.NMOKCCBFBKG(oKALHIELPIH.EAEOCKOMKAO, value2.Count))
				{
					ANAHJEAEDOA.Clear();
					value3.EHMPPDHGAEJ(oKALHIELPIH.BMPKMJAHGJB.x, oKALHIELPIH.BMPKMJAHGJB.z, oKALHIELPIH.EAEOCKOMKAO, ANAHJEAEDOA);
					for (int j = 0; j < ANAHJEAEDOA.Count; j++)
					{
						uint key = ANAHJEAEDOA.get_Item(j);
						if (LCBHMFEIEDN.TryGetValue(key, out var value5) && value5.JHPBPHNNDNB && value5.AHNKIDJIMAH)
						{
							AKPGBMLFDBO(oKALHIELPIH, iMBMCDOCLFE, EHODHHHMJIH.get_Item(key), num, bIJJOACKAEB);
						}
					}
					DHIAGGLPIEB(oKALHIELPIH, iMBMCDOCLFE, num, value2);
					continue;
				}
				foreach (uint item2 in value2)
				{
					if (LCBHMFEIEDN.TryGetValue(item2, out var value6) && value6.JHPBPHNNDNB && value6.AHNKIDJIMAH)
					{
						AKPGBMLFDBO(oKALHIELPIH, iMBMCDOCLFE, EHODHHHMJIH.get_Item(item2), num, bIJJOACKAEB);
					}
				}
			}
			if (GMOEMNDACPA & flag)
			{
				AFDAGGPGAFN(value, value2, iMBMCDOCLFE, num, value3);
			}
		}
	}

	public void GGNIPKNAHKJ(uint IHCHOJFOAAJ, uint MOOIAKONNFG)
	{
		if (!LOPIAIPFIMD)
		{
			PCDNAJECDNE(BDFCOLAPMEF, IHCHOJFOAAJ, MOOIAKONNFG);
			if (!BMPEEOGNBIB.TryGetValue(IHCHOJFOAAJ, out var value))
			{
				value = HBOFMAFLEDL();
				BMPEEOGNBIB.Add(IHCHOJFOAAJ, value);
			}
			value.Add(MOOIAKONNFG);
		}
	}

	private void BDJLNHMDDGM(uint IHCHOJFOAAJ)
	{
		foreach (uint item in NOFJEOCFIKN)
		{
			if (NAIMOFHHOKO.TryGetValue(item, out var value) && value.Contains(IHCHOJFOAAJ))
			{
				KEFOLKLLLMG.Add(item);
			}
		}
	}

	private bool NPHLCJLHPCJ(uint IHCHOJFOAAJ)
	{
		if (!FIHFJLDMPFK.Contains(IHCHOJFOAAJ) && !IFHKIBFJEMC.IFJABGMAMOB(IHCHOJFOAAJ))
		{
			return LGIFKHDNMPA.Contains(IHCHOJFOAAJ);
		}
		return true;
	}

	public override void LPGHBBNLIFA()
	{
		AGGGGBFICJA(5u, 1u, BIJJOACKAEB: true);
		AGGGGBFICJA(5u, LNJADJJGOKF[0], BIJJOACKAEB: true);
		AGGGGBFICJA(5u, 0u, BIJJOACKAEB: true);
		for (int i = 1; i < LNJADJJGOKF.Length; i++)
		{
			AGGGGBFICJA(5u, LNJADJJGOKF[i], BIJJOACKAEB: true);
		}
		AGGGGBFICJA(11u, 0u);
		AGGGGBFICJA(11u, 1u);
		AGGGGBFICJA(9u, 0u);
		AGGGGBFICJA(9u, 1u);
		AGGGGBFICJA(13u, 0u);
		AGGGGBFICJA(13u, 1u);
		AGGGGBFICJA(0u, 10u);
		AGGGGBFICJA(0u, 12u);
		GILMJDMKNIF.Add(1u);
		GILMJDMKNIF.Add(4u);
		NOFJEOCFIKN.Add(4u);
		KEFOLKLLLMG.Add(4u);
	}

	public bool DAKAMDNOGAM(NOIBENINIII IMJEPJKHLDA, GBDAALGKOJP KAAFGNGLFGL, Vector3 JJOMDHDGKOA, Vector3 AKAHJNMIABJ)
	{
		PDFLFEMEEFB fFOGIKBGANO = FFOGIKBGANO;
		if (fFOGIKBGANO.CLMHKIKNFKA)
		{
			return false;
		}
		fFOGIKBGANO.CLMHKIKNFKA = true;
		fFOGIKBGANO.FOGGPDJOKBP = IMJEPJKHLDA;
		fFOGIKBGANO.HPJHGCMDJAB = KAAFGNGLFGL;
		fFOGIKBGANO.BPDONNAGMGO = true;
		fFOGIKBGANO.GBIJCAMCGIG = JJOMDHDGKOA;
		fFOGIKBGANO.OLIKIFENNAK = AKAHJNMIABJ;
		fFOGIKBGANO.KPCGJPIKECG = false;
		return true;
	}

	private bool LKOKHMGFBLB(OKALHIELPIH IBNOFECCLNF, OKALHIELPIH BCPOJLAGKHL)
	{
		for (int i = 0; i < IBNOFECCLNF.OFJPJKBGEPA; i++)
		{
			for (int j = 0; j < BCPOJLAGKHL.OFJPJKBGEPA; j++)
			{
				if (COJLDMANDAI.DNNAFAGLMKF(IBNOFECCLNF.NLPINCIMJDH, IBNOFECCLNF.AHLMNAPDHKP, IBNOFECCLNF.HCGOICAFHMJ[i].NLCEOGLCJCH, IBNOFECCLNF.HCGOICAFHMJ[i].LLNFIDOBHCG, IBNOFECCLNF.HCGOICAFHMJ[i].OCIPEFDNGOB, BCPOJLAGKHL.NLPINCIMJDH, BCPOJLAGKHL.AHLMNAPDHKP, BCPOJLAGKHL.HCGOICAFHMJ[j].NLCEOGLCJCH, BCPOJLAGKHL.HCGOICAFHMJ[j].LLNFIDOBHCG, BCPOJLAGKHL.HCGOICAFHMJ[j].OCIPEFDNGOB))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void PBAMHJONDCN()
	{
		int num = 0;
		for (int i = 0; i < LGIFKHDNMPA.Count; i++)
		{
			uint num2 = LGIFKHDNMPA.get_Item(i);
			if (LCBHMFEIEDN.TryGetValue(num2, out var value))
			{
				if (value.AJDDJIHICGJ || !value.AHNKIDJIMAH || !EHODHHHMJIH.ContainsKey(num2))
				{
					LGIFKHDNMPA.set_Item(num, num2);
					num++;
				}
				else
				{
					KCHNMCIOGFH(num2);
				}
			}
		}
		if (num < LGIFKHDNMPA.Count)
		{
			LGIFKHDNMPA.RemoveRange(num, LGIFKHDNMPA.Count - num);
		}
	}

	public void IOGKOMNGKJK(uint IHCHOJFOAAJ)
	{
		if (!LOPIAIPFIMD && EHODHHHMJIH.TryGetValue(IHCHOJFOAAJ, out var value) && LCBHMFEIEDN.TryGetValue(IHCHOJFOAAJ, out var value2))
		{
			EJPJKJCOPJG(value, value2);
		}
	}

	private bool DNGOLEDEOHA(OKALHIELPIH JFACAOFHFJN, uint IHCHOJFOAAJ, ref Vector3 HCAMKFEPJJI, uint KOALHOGHAAH = 0u, uint HAHLHNDMKBA = 0u)
	{
		if (!KAGJNNMICFN(IHCHOJFOAAJ))
		{
			return false;
		}
		if (!LCBHMFEIEDN.TryGetValue(IHCHOJFOAAJ, out var value) || !value.JHPBPHNNDNB || !value.AHNKIDJIMAH)
		{
			return false;
		}
		NOIBENINIII nOIBENINIII = value.GIHKAGKCKEL?.EGPOKHLBGIN;
		if (nOIBENINIII != null)
		{
			uint num = nOIBENINIII.DECAHODEMEC;
			if ((KOALHOGHAAH != 0 && num == KOALHOGHAAH) || (HAHLHNDMKBA != 0 && num == HAHLHNDMKBA))
			{
				return false;
			}
		}
		if (!EHODHHHMJIH.TryGetValue(IHCHOJFOAAJ, out var value2))
		{
			return false;
		}
		if (!MMMBMENKEFA(JFACAOFHFJN, value2))
		{
			return false;
		}
		return LKOKHMGFBLB(JFACAOFHFJN, value2, ref HCAMKFEPJJI);
	}

	private void NNDHBEBAPJK(Vector3 AHODKMPDNEP, Vector3 HIDMHKCBMGC)
	{
		PDFLFEMEEFB fFOGIKBGANO = FFOGIKBGANO;
		EBOGHDNLLIE();
		fFOGIKBGANO.CGPKAFMGIPK = AHODKMPDNEP;
		fFOGIKBGANO.JNPEACHJLGB = HIDMHKCBMGC;
		fFOGIKBGANO.KPCGJPIKECG = true;
		NOIBENINIII fOGGPDJOKBP = fFOGIKBGANO.FOGGPDJOKBP;
		HashSet<int> oFNDOKFHELI = fOGGPDJOKBP?.NIDNEAJCGIG?.OFAJLEAGGAI;
		for (int i = 0; i < LNJADJJGOKF.Length; i++)
		{
			uint num = LNJADJJGOKF[i];
			if (!NAIMOFHHOKO.TryGetValue(num, out var value) || value.Count == 0)
			{
				continue;
			}
			foreach (uint item in value)
			{
				if (!LCBHMFEIEDN.TryGetValue(item, out var value2) || !value2.JHPBPHNNDNB || !value2.AHNKIDJIMAH || NKABKCPJGNE(value2, num, fOGGPDJOKBP, oFNDOKFHELI))
				{
					continue;
				}
				OKALHIELPIH oKALHIELPIH = EHODHHHMJIH.get_Item(item);
				int num2;
				ICBOBKCDFBF[] array;
				if (fFOGIKBGANO.HPJHGCMDJAB == GBDAALGKOJP.Throw)
				{
					num2 = ((value2.GGAKFDJLJMH != null) ? 1 : 0);
					if (num2 != 0)
					{
						array = value2.GGAKFDJLJMH;
						goto IL_00fd;
					}
				}
				else
				{
					num2 = 0;
				}
				array = oKALHIELPIH.HCGOICAFHMJ;
				goto IL_00fd;
				IL_00fd:
				ICBOBKCDFBF[] array2 = array;
				int num3 = ((num2 != 0) ? value2.GGAKFDJLJMH.Length : oKALHIELPIH.OFJPJKBGEPA);
				LPOHLCBAIFN lPOHLCBAIFN = ((fFOGIKBGANO.EPGLPEMPNMK.Count > 0) ? fFOGIKBGANO.EPGLPEMPNMK.Pop() : new LPOHLCBAIFN());
				bool flag = false;
				for (int j = 0; j < num3; j++)
				{
					ICBOBKCDFBF iCBOBKCDFBF = array2[j];
					switch (iCBOBKCDFBF.NLCEOGLCJCH)
					{
					case JJHIGFGHGMP.Mesh:
						if (lPOHLCBAIFN.ANDPKAIIPFI)
						{
							break;
						}
						lPOHLCBAIFN.ANDPKAIIPFI = true;
						foreach (IOCJLNKABFP item2 in oKALHIELPIH.MCBGDPLNCDF)
						{
							if (PLEFLACPMGA(item2.DFADCJIPDON, AHODKMPDNEP, HIDMHKCBMGC))
							{
								lPOHLCBAIFN.MCBGDPLNCDF.Add(item2);
							}
						}
						break;
					case JJHIGFGHGMP.Cube:
						flag |= GPOEIGIDACF(oKALHIELPIH.NLPINCIMJDH.MultiplyPoint(iCBOBKCDFBF.LLNFIDOBHCG), iCBOBKCDFBF.OCIPEFDNGOB.magnitude * 0.5f + 0.05f, AHODKMPDNEP, HIDMHKCBMGC);
						break;
					case JJHIGFGHGMP.Cylinder:
						flag |= GPOEIGIDACF(oKALHIELPIH.NLPINCIMJDH.MultiplyPoint(iCBOBKCDFBF.LLNFIDOBHCG), new Vector2(iCBOBKCDFBF.OCIPEFDNGOB.x, iCBOBKCDFBF.OCIPEFDNGOB.y * 0.5f).magnitude + 0.05f, AHODKMPDNEP, HIDMHKCBMGC);
						break;
					case JJHIGFGHGMP.Sphere:
						flag |= GPOEIGIDACF(oKALHIELPIH.NLPINCIMJDH.MultiplyPoint(iCBOBKCDFBF.LLNFIDOBHCG), Mathf.Abs(iCBOBKCDFBF.OCIPEFDNGOB.x) + 0.05f, AHODKMPDNEP, HIDMHKCBMGC);
						break;
					}
				}
				if (!flag && lPOHLCBAIFN.MCBGDPLNCDF.Count == 0)
				{
					lPOHLCBAIFN.ANDPKAIIPFI = false;
					fFOGIKBGANO.EPGLPEMPNMK.Push(lPOHLCBAIFN);
					continue;
				}
				lPOHLCBAIFN.KKGEHCPMFDC = oKALHIELPIH;
				lPOHLCBAIFN.HCGOICAFHMJ = array2;
				lPOHLCBAIFN.OFJPJKBGEPA = num3;
				fFOGIKBGANO.FANBDCMPAEF.Add(lPOHLCBAIFN);
			}
		}
	}

	private void DNOAHIKDMMH()
	{
		if (GILMJDMKNIF.Count == 0)
		{
			return;
		}
		foreach (uint item in GILMJDMKNIF)
		{
			if (!NAIMOFHHOKO.TryGetValue(item, out var value) || value.Count < MINANABNFOD || !KIKIDEMLJDD(item))
			{
				continue;
			}
			bool flag = NOFJEOCFIKN.Contains(item);
			bool flag2 = DDAHPMDFLKN.TryGetValue(item, out var value2);
			if ((flag & flag2) && !KEFOLKLLLMG.Contains(item))
			{
				continue;
			}
			if (!flag2)
			{
				value2 = new JALENEHDNEB();
				DDAHPMDFLKN.set_Item(item, value2);
			}
			value2.AJNNPCEBOHN(KNAEOEAFPKE(item), DENDGONGIBM(item));
			foreach (uint item2 in value)
			{
				if (LCBHMFEIEDN.TryGetValue(item2, out var value3) && (flag || (value3.JHPBPHNNDNB && value3.AHNKIDJIMAH)) && EHODHHHMJIH.TryGetValue(item2, out var value4))
				{
					value2.FHBCJJDONJI(item2, value4.BMPKMJAHGJB.x, value4.BMPKMJAHGJB.z, value4.EAEOCKOMKAO);
				}
			}
			value2.BNEPFCHDDDH();
			if (flag)
			{
				KEFOLKLLLMG.Remove(item);
			}
		}
	}

	public static bool POAKFJNDOCD(NOIBENINIII LHNLBNABPBD, NOIBENINIII IMJEPJKHLDA)
	{
		if (LHNLBNABPBD?.GMFACDDDBBA != null && IMJEPJKHLDA?.GMFACDDDBBA != null)
		{
			return DMAIBPDOCDD.GAFFGBIKDFN.KJEDELDAEMA(IMJEPJKHLDA.GMFACDDDBBA.PMNKNAAFMAO, LHNLBNABPBD.GMFACDDDBBA.PMNKNAAFMAO) != GKLICMGGPHN.Hostile;
		}
		return false;
	}

	private static float LDMINLBIBFA(Matrix4x4 NLPINCIMJDH, Vector3 INKPGHNGGJL)
	{
		float magnitude = NLPINCIMJDH.MultiplyVector(INKPGHNGGJL).magnitude;
		if (!(magnitude > 1E-06f))
		{
			return 1f;
		}
		return magnitude;
	}

	public void AGGGGBFICJA(uint IMBMCDOCLFE, uint CBNKAIFDNLH, bool BIJJOACKAEB = false)
	{
		uint[] item = new uint[3]
		{
			IMBMCDOCLFE,
			CBNKAIFDNLH,
			BIJJOACKAEB ? 1u : 0u
		};
		if (!BGFNOFMMMPG.Contains(item))
		{
			BGFNOFMMMPG.Add(item);
		}
	}

	private static bool NKABKCPJGNE(DDMOFGMNPKJ FAMFIJKJMEL, uint MOOIAKONNFG, NOIBENINIII IMJEPJKHLDA, HashSet<int> OFNDOKFHELI)
	{
		MOPJFGBPHHK gIHKAGKCKEL = FAMFIJKJMEL.GIHKAGKCKEL;
		if (gIHKAGKCKEL == null)
		{
			return false;
		}
		if (IMJEPJKHLDA != null && gIHKAGKCKEL.EGPOKHLBGIN == IMJEPJKHLDA)
		{
			return true;
		}
		return MOOIAKONNFG switch
		{
			3u => OFNDOKFHELI?.Contains(gIHKAGKCKEL.DECAHODEMEC) ?? false, 
			6u => JEDNGEIJOJG(gIHKAGKCKEL.EGPOKHLBGIN, IMJEPJKHLDA), 
			_ => false, 
		};
	}

	public void FIBAAEDGHFC(uint IHCHOJFOAAJ)
	{
		if (!LOPIAIPFIMD)
		{
			if (LCBHMFEIEDN.ContainsKey(IHCHOJFOAAJ))
			{
				LCBHMFEIEDN.Remove(IHCHOJFOAAJ);
			}
			if (EHODHHHMJIH.TryGetValue(IHCHOJFOAAJ, out var value))
			{
				IFINLHPCHHL(value);
				EHODHHHMJIH.Remove(IHCHOJFOAAJ);
			}
			if (NPHLCJLHPCJ(IHCHOJFOAAJ))
			{
				OGPHBANHNNG(IHCHOJFOAAJ);
			}
		}
	}

	private void EFPDAILEOCP(uint MOOIAKONNFG)
	{
		if (NOFJEOCFIKN.Contains(MOOIAKONNFG))
		{
			KEFOLKLLLMG.Add(MOOIAKONNFG);
		}
	}

	private void ICIBNHEAMDH(OKALHIELPIH IEELGIJIDAL, ICBOBKCDFBF[] HCPEGCJLEOB, int FLHHINJJAOG, Vector3 CONEILLICCH, Vector3 MAFGBGEHLBJ, float DIDGGOPGKLJ, float NKDPMNMCAED, ref bool PCGBBNKCLNB, ref float OHFFBNPLEMI, ref JFHACJOOKDO PLDNADKNAIA, List<IOCJLNKABFP> NFDPBOIDLOE = null)
	{
		Vector3 CDDENBGIPKG = Vector3.zero;
		for (int i = 0; i < FLHHINJJAOG; i++)
		{
			ICBOBKCDFBF iCBOBKCDFBF = HCPEGCJLEOB[i];
			switch (iCBOBKCDFBF.NLCEOGLCJCH)
			{
			case JJHIGFGHGMP.Mesh:
				if (NFDPBOIDLOE != null)
				{
					for (int j = 0; j < NFDPBOIDLOE.Count; j++)
					{
						NDHCOOEJEJN(NFDPBOIDLOE.get_Item(j), CONEILLICCH, MAFGBGEHLBJ, DIDGGOPGKLJ, NKDPMNMCAED, ref CDDENBGIPKG, ref PCGBBNKCLNB, ref OHFFBNPLEMI, ref PLDNADKNAIA);
					}
					break;
				}
				foreach (IOCJLNKABFP item in IEELGIJIDAL.MCBGDPLNCDF)
				{
					NDHCOOEJEJN(item, CONEILLICCH, MAFGBGEHLBJ, DIDGGOPGKLJ, NKDPMNMCAED, ref CDDENBGIPKG, ref PCGBBNKCLNB, ref OHFFBNPLEMI, ref PLDNADKNAIA);
				}
				break;
			case JJHIGFGHGMP.Cube:
				if (COJLDMANDAI.AOMHBJMBCFA(AGEFFNLIMBA, IEELGIJIDAL.NLPINCIMJDH, IEELGIJIDAL.AHLMNAPDHKP, iCBOBKCDFBF.LLNFIDOBHCG, iCBOBKCDFBF.OCIPEFDNGOB, ref CDDENBGIPKG))
				{
					ICGHMCDOLEB(CONEILLICCH, MAFGBGEHLBJ, DIDGGOPGKLJ, NKDPMNMCAED, CDDENBGIPKG, IPMPAPDFDHB(IEELGIJIDAL, iCBOBKCDFBF, CDDENBGIPKG), ref PCGBBNKCLNB, ref OHFFBNPLEMI, ref PLDNADKNAIA);
				}
				break;
			case JJHIGFGHGMP.Cylinder:
				if (COJLDMANDAI.FPIPGNFJIBE(AGEFFNLIMBA, IEELGIJIDAL.NLPINCIMJDH, IEELGIJIDAL.AHLMNAPDHKP, iCBOBKCDFBF.LLNFIDOBHCG, iCBOBKCDFBF.OCIPEFDNGOB, ref CDDENBGIPKG))
				{
					ICGHMCDOLEB(CONEILLICCH, MAFGBGEHLBJ, DIDGGOPGKLJ, NKDPMNMCAED, CDDENBGIPKG, OADKILCHLEJ(IEELGIJIDAL, iCBOBKCDFBF, CDDENBGIPKG), ref PCGBBNKCLNB, ref OHFFBNPLEMI, ref PLDNADKNAIA);
				}
				break;
			case JJHIGFGHGMP.Sphere:
			{
				Vector3 vector = IEELGIJIDAL.NLPINCIMJDH.MultiplyPoint(iCBOBKCDFBF.LLNFIDOBHCG);
				if (NEFLLPDHLMJ(CONEILLICCH, MAFGBGEHLBJ, DIDGGOPGKLJ, vector, iCBOBKCDFBF.OCIPEFDNGOB.x, out CDDENBGIPKG))
				{
					ICGHMCDOLEB(CONEILLICCH, MAFGBGEHLBJ, DIDGGOPGKLJ, NKDPMNMCAED, CDDENBGIPKG, CDDENBGIPKG - vector, ref PCGBBNKCLNB, ref OHFFBNPLEMI, ref PLDNADKNAIA);
				}
				break;
			}
			}
		}
	}

	public bool OOFLOPLDCIP(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, NOIBENINIII IMJEPJKHLDA, GBDAALGKOJP KAAFGNGLFGL, out JFHACJOOKDO PLDNADKNAIA, float NKDPMNMCAED = 0.001f)
	{
		PLDNADKNAIA = default;
		Vector3 vector = JCECOLIPJCB - CONEILLICCH;
		float magnitude = vector.magnitude;
		if (magnitude < 1E-06f)
		{
			return false;
		}
		Vector3 mAFGBGEHLBJ = vector / magnitude;
		bool PCGBBNKCLNB = false;
		float OHFFBNPLEMI = float.MaxValue;
		GPLKNMGLCPK gPLKNMGLCPK = DMAIBPDOCDD.LPBPEDFIDJJ;
		if (gPLKNMGLCPK != null && gPLKNMGLCPK.FLGFFBODFBE(CONEILLICCH, JCECOLIPJCB, out var HCAMKFEPJJI))
		{
			ICGHMCDOLEB(CONEILLICCH, mAFGBGEHLBJ, magnitude, NKDPMNMCAED, HCAMKFEPJJI.FMGBEOFMIDM, HCAMKFEPJJI.FKEOEKIOIKN, ref PCGBBNKCLNB, ref OHFFBNPLEMI, ref PLDNADKNAIA);
		}
		AGEFFNLIMBA[0] = CONEILLICCH;
		AGEFFNLIMBA[1] = JCECOLIPJCB;
		NOCOJCHDIFK.FBEPBOAODPF(ref CKCCHOCAIBD, AGEFFNLIMBA);
		if (FFOGIKBGANO.CLMHKIKNFKA && FFOGIKBGANO.FOGGPDJOKBP == IMJEPJKHLDA && FFOGIKBGANO.HPJHGCMDJAB == KAAFGNGLFGL)
		{
			ALCCJKFEBGH(CONEILLICCH, JCECOLIPJCB, mAFGBGEHLBJ, magnitude, NKDPMNMCAED, ref PCGBBNKCLNB, ref OHFFBNPLEMI, ref PLDNADKNAIA);
			return PCGBBNKCLNB;
		}
		NKNPNPPLAPD.NLCEOGLCJCH = JJHIGFGHGMP.Line;
		NKNPNPPLAPD.LLNFIDOBHCG = CONEILLICCH;
		NKNPNPPLAPD.OCIPEFDNGOB = JCECOLIPJCB;
		OKALHIELPIH oKALHIELPIH = NFLLEDIBEIM();
		oKALHIELPIH.EOOFPGNPJEF(NKNPNPPLAPD);
		if (!oKALHIELPIH.BGICJNKDNEK(Vector3.zero, Quaternion.identity))
		{
			IFINLHPCHHL(oKALHIELPIH);
			return PCGBBNKCLNB;
		}
		HashSet<int> oFNDOKFHELI = IMJEPJKHLDA?.NIDNEAJCGIG?.OFAJLEAGGAI;
		for (int i = 0; i < LNJADJJGOKF.Length; i++)
		{
			uint num = LNJADJJGOKF[i];
			if (!NAIMOFHHOKO.TryGetValue(num, out var value) || value.Count == 0)
			{
				continue;
			}
			foreach (uint item in value)
			{
				if (!LCBHMFEIEDN.TryGetValue(item, out var value2) || !value2.JHPBPHNNDNB || !value2.AHNKIDJIMAH || NKABKCPJGNE(value2, num, IMJEPJKHLDA, oFNDOKFHELI))
				{
					continue;
				}
				OKALHIELPIH oKALHIELPIH2 = EHODHHHMJIH.get_Item(item);
				if (!MMMBMENKEFA(oKALHIELPIH, oKALHIELPIH2))
				{
					continue;
				}
				int num2;
				ICBOBKCDFBF[] array;
				if (KAAFGNGLFGL == GBDAALGKOJP.Throw)
				{
					num2 = ((value2.GGAKFDJLJMH != null) ? 1 : 0);
					if (num2 != 0)
					{
						array = value2.GGAKFDJLJMH;
						goto IL_0205;
					}
				}
				else
				{
					num2 = 0;
				}
				array = oKALHIELPIH2.HCGOICAFHMJ;
				goto IL_0205;
				IL_0205:
				ICBOBKCDFBF[] hCPEGCJLEOB = array;
				int fLHHINJJAOG = ((num2 != 0) ? value2.GGAKFDJLJMH.Length : oKALHIELPIH2.OFJPJKBGEPA);
				if (IENLMCHBOCH(oKALHIELPIH2, hCPEGCJLEOB, fLHHINJJAOG))
				{
					ICIBNHEAMDH(oKALHIELPIH2, hCPEGCJLEOB, fLHHINJJAOG, CONEILLICCH, mAFGBGEHLBJ, magnitude, NKDPMNMCAED, ref PCGBBNKCLNB, ref OHFFBNPLEMI, ref PLDNADKNAIA);
				}
			}
		}
		IFINLHPCHHL(oKALHIELPIH);
		return PCGBBNKCLNB;
	}

	public override void PAKCEIGMFDA()
	{
	}

	public bool GJFOHMNBBGM(NOIBENINIII FEJNILNCPEL, NOIBENINIII BHPNAHLMIHE)
	{
		if (HFKHEDABCAC(FEJNILNCPEL, out var PLBJLNMMDCI) && HFKHEDABCAC(BHPNAHLMIHE, out var PLBJLNMMDCI2))
		{
			return ENPLDEJICDN(PLBJLNMMDCI, PLBJLNMMDCI2, FEJNILNCPEL.DECAHODEMEC, BHPNAHLMIHE.DECAHODEMEC);
		}
		return false;
	}

	public void PAPCIHDEKDG(List<Vector4> PLDNADKNAIA)
	{
		foreach (uint item in FIHFJLDMPFK)
		{
			if (EHODHHHMJIH.TryGetValue(item, out var value) && !float.IsPositiveInfinity(value.EAEOCKOMKAO))
			{
				PLDNADKNAIA.Add(new Vector4(value.BMPKMJAHGJB.x, value.BMPKMJAHGJB.y, value.BMPKMJAHGJB.z, value.EAEOCKOMKAO));
			}
		}
	}

	internal bool ENPLDEJICDN(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, uint KOALHOGHAAH, uint HAHLHNDMKBA)
	{
		if (!ABMBPEEPLLA(FEJNILNCPEL) || !ABMBPEEPLLA(BHPNAHLMIHE))
		{
			return false;
		}
		if ((BHPNAHLMIHE - FEJNILNCPEL).sqrMagnitude < 1E-12f)
		{
			return false;
		}
		Vector3 vector = (FEJNILNCPEL + BHPNAHLMIHE) * 0.5f;
		AJCGGNFEFKK.NLCEOGLCJCH = JJHIGFGHGMP.Line;
		AJCGGNFEFKK.LLNFIDOBHCG = FEJNILNCPEL - vector;
		AJCGGNFEFKK.OCIPEFDNGOB = BHPNAHLMIHE - vector;
		OLNPABDMAHA.EOOFPGNPJEF(AJCGGNFEFKK);
		if (!OLNPABDMAHA.BGICJNKDNEK(vector, Quaternion.identity))
		{
			return false;
		}
		Vector3 HCAMKFEPJJI = Vector3.zero;
		foreach (uint item in FIHFJLDMPFK)
		{
			if (DNGOLEDEOHA(OLNPABDMAHA, item, ref HCAMKFEPJJI, KOALHOGHAAH, HAHLHNDMKBA))
			{
				if (NONBIFFIEGH)
				{
					INDKNJPAKNE(FEJNILNCPEL, BHPNAHLMIHE, KBMCMMKGLBK: true, HCAMKFEPJJI, EPBDAGNIOGC: true);
				}
				return true;
			}
		}
		ABKKOLBEDKA.Clear();
		IFHKIBFJEMC.PFMBPMHEMKM(FEJNILNCPEL, BHPNAHLMIHE, ABKKOLBEDKA);
		if (MDGBPDHADPK)
		{
			MEIPINCLFDB(OLNPABDMAHA, FEJNILNCPEL, BHPNAHLMIHE);
		}
		for (int i = 0; i < ABKKOLBEDKA.Count; i++)
		{
			if (DNGOLEDEOHA(OLNPABDMAHA, ABKKOLBEDKA.get_Item(i), ref HCAMKFEPJJI, KOALHOGHAAH, HAHLHNDMKBA))
			{
				if (NONBIFFIEGH)
				{
					INDKNJPAKNE(FEJNILNCPEL, BHPNAHLMIHE, KBMCMMKGLBK: true, HCAMKFEPJJI, EPBDAGNIOGC: true);
				}
				return true;
			}
		}
		if (NONBIFFIEGH)
		{
			INDKNJPAKNE(FEJNILNCPEL, BHPNAHLMIHE, KBMCMMKGLBK: false, Vector3.zero, EPBDAGNIOGC: false);
		}
		return false;
	}

	private static void IGHEJJCPPID(DDMOFGMNPKJ FAMFIJKJMEL, string GEGHENLENEF)
	{
		if (FAMFIJKJMEL == null)
		{
			Debug.LogError("PhysicSystem " + GEGHENLENEF + ": CollisionRequest为空，已跳过碰撞判定");
			return;
		}
		MOPJFGBPHHK gIHKAGKCKEL = FAMFIJKJMEL.GIHKAGKCKEL;
		NOIBENINIII nOIBENINIII = gIHKAGKCKEL?.EGPOKHLBGIN;
		string text = ((nOIBENINIII == null) ? "null" : string.Concat(nOIBENINIII.EOOGFICNNAN, ":", nOIBENINIII.EJNJEKKMDMC));
		int num = gIHKAGKCKEL?.DECAHODEMEC ?? (-1);
		Debug.LogError($"PhysicSystem {GEGHENLENEF}: CollisionRequest(Id:{FAMFIJKJMEL.BJHIGAPDGBP}, Layer:{FAMFIJKJMEL.MPGDGALNHOB}, Entity:{text}, InstanceId:{num}) 的Position/Rotation非法，已跳过碰撞判定。Position:{FAMFIJKJMEL.BMPKMJAHGJB}, Rotation:{FAMFIJKJMEL.MBBACMGANGM}");
	}

	public bool INIIKEAGAGI(ICBOBKCDFBF IBNOFECCLNF, Vector3 IFGBNJHLALG, Quaternion CLGMFCCOHEP, ICBOBKCDFBF[] BCPOJLAGKHL, Vector3 PDGHBPFFIJB, Quaternion EDBFMGNAAAA)
	{
		OKALHIELPIH oKALHIELPIH = NFLLEDIBEIM();
		oKALHIELPIH.EOOFPGNPJEF(IBNOFECCLNF);
		if (!oKALHIELPIH.BGICJNKDNEK(IFGBNJHLALG, CLGMFCCOHEP))
		{
			IFINLHPCHHL(oKALHIELPIH);
			return false;
		}
		OKALHIELPIH oKALHIELPIH2 = NFLLEDIBEIM();
		oKALHIELPIH2.JKFMGBIILGJ(BCPOJLAGKHL);
		if (!oKALHIELPIH2.BGICJNKDNEK(PDGHBPFFIJB, EDBFMGNAAAA))
		{
			IFINLHPCHHL(oKALHIELPIH);
			IFINLHPCHHL(oKALHIELPIH2);
			return false;
		}
		bool result = LKOKHMGFBLB(oKALHIELPIH, oKALHIELPIH2);
		IFINLHPCHHL(oKALHIELPIH);
		IFINLHPCHHL(oKALHIELPIH2);
		return result;
	}

	private void AFDAGGPGAFN(HashSet<uint> MCGEEDCCEHD, HashSet<uint> IKPLELJEGDE, uint IMBMCDOCLFE, uint CBNKAIFDNLH, JALENEHDNEB JCMPGFFGENB)
	{
		ELHDBLACGHM.Clear();
		LDHGBINMFOE.Clear();
		foreach (uint item in MCGEEDCCEHD)
		{
			if (!LCBHMFEIEDN.TryGetValue(item, out var value) || !value.JHPBPHNNDNB || !value.AHNKIDJIMAH)
			{
				continue;
			}
			OKALHIELPIH oKALHIELPIH = EHODHHHMJIH.get_Item(item);
			ANAHJEAEDOA.Clear();
			JCMPGFFGENB.EHMPPDHGAEJ(oKALHIELPIH.BMPKMJAHGJB.x, oKALHIELPIH.BMPKMJAHGJB.z, oKALHIELPIH.EAEOCKOMKAO, ANAHJEAEDOA);
			for (int i = 0; i < ANAHJEAEDOA.Count; i++)
			{
				uint num = ANAHJEAEDOA.get_Item(i);
				if (IKPLELJEGDE.Contains(num) && LCBHMFEIEDN.TryGetValue(num, out var value2) && value2.JHPBPHNNDNB && value2.AHNKIDJIMAH && MMMBMENKEFA(oKALHIELPIH, EHODHHHMJIH.get_Item(num)))
				{
					ELHDBLACGHM.Add(((ulong)item << 32) | num);
				}
			}
			foreach (uint item2 in IKPLELJEGDE)
			{
				if (LCBHMFEIEDN.TryGetValue(item2, out var value3) && value3.JHPBPHNNDNB && value3.AHNKIDJIMAH && MMMBMENKEFA(oKALHIELPIH, EHODHHHMJIH.get_Item(item2)))
				{
					LDHGBINMFOE.Add(((ulong)item << 32) | item2);
				}
			}
		}
		foreach (ulong item3 in LDHGBINMFOE)
		{
			if (!ELHDBLACGHM.Contains(item3))
			{
				uint num2 = (uint)(item3 >> 32);
				uint num3 = (uint)(item3 & 0xFFFFFFFFu);
				Debug.LogError($"[Broadphase dual-run] 漏碰:grid 未覆盖 L{IMBMCDOCLFE}#{num2} × L{CBNKAIFDNLH}#{num3}(全扫命中)—— 覆盖保证被破,查 MaxRadius 是否本帧真值 / cell 尺寸");
			}
		}
		foreach (ulong item4 in ELHDBLACGHM)
		{
			if (!LDHGBINMFOE.Contains(item4))
			{
				uint num4 = (uint)(item4 >> 32);
				uint num5 = (uint)(item4 & 0xFFFFFFFFu);
				Debug.LogWarning($"[Broadphase dual-run] 多判:grid 命中 L{IMBMCDOCLFE}#{num4} × L{CBNKAIFDNLH}#{num5} 全扫未命中 —— 候选去重/过滤不一致");
			}
		}
	}

	public void NDOJGFEPNDA(ref HashSet<uint> CJNGNFKPNBF, params uint[] AKPDMDMOEBL)
	{
		if (LOPIAIPFIMD)
		{
			return;
		}
		if (CJNGNFKPNBF == null)
		{
			CJNGNFKPNBF = new HashSet<uint>();
		}
		if (CJNGNFKPNBF.Count > 0)
		{
			CJNGNFKPNBF.Clear();
		}
		foreach (uint key in AKPDMDMOEBL)
		{
			if (!NAIMOFHHOKO.TryGetValue(key, out var value))
			{
				continue;
			}
			foreach (uint item in value)
			{
				CJNGNFKPNBF.Add(item);
			}
		}
	}

	private void IMFEBLFIBIH(HashSet<uint> AJMCLIAFNIB)
	{
		AJMCLIAFNIB.Clear();
		GHCOMAKMDDA.Push(AJMCLIAFNIB);
	}

	private void KCHNMCIOGFH(uint IHCHOJFOAAJ)
	{
		OKALHIELPIH oKALHIELPIH = EHODHHHMJIH.get_Item(IHCHOJFOAAJ);
		IFHKIBFJEMC.LANOHJBHLHJ(IHCHOJFOAAJ, oKALHIELPIH.BMPKMJAHGJB.x, oKALHIELPIH.BMPKMJAHGJB.z, oKALHIELPIH.EAEOCKOMKAO);
	}

	private void KPOBJBNKLJP(Action<DKKMBKINGGB> PJOEPJLIBJB, bool NHINADKJAKM, Vector3 CDDENBGIPKG, MOPJFGBPHHK IMJEPJKHLDA, uint HAAKJMAHMFE, uint KOPOILMECKG, MOPJFGBPHHK IEELGIJIDAL, uint DCPNDGBLMPM, uint IMIGBIAIDHI)
	{
		if (PJOEPJLIBJB != null)
		{
			bool num = CMEKHOCHDLM & NHINADKJAKM;
			DKKMBKINGGB dKKMBKINGGB = (num ? NHHEJKOLNAJ() : new DKKMBKINGGB());
			dKKMBKINGGB.IGNBLLBFLNL = CDDENBGIPKG;
			dKKMBKINGGB.FOGGPDJOKBP = IMJEPJKHLDA;
			dKKMBKINGGB.ELGLGKGABND = HAAKJMAHMFE;
			dKKMBKINGGB.DOMEKLJOAAB = KOPOILMECKG;
			dKKMBKINGGB.KKGEHCPMFDC = IEELGIJIDAL;
			dKKMBKINGGB.BPCNNAMFCCO = DCPNDGBLMPM;
			dKKMBKINGGB.NJJFFHPEGAF = IMIGBIAIDHI;
			PJOEPJLIBJB(dKKMBKINGGB);
			if (num)
			{
				PICBFLNALFB(dKKMBKINGGB);
			}
		}
	}

	private static bool NEFLLPDHLMJ(Vector3 CONEILLICCH, Vector3 MAFGBGEHLBJ, float JKGKBGCPPDN, Vector3 OEKBDIEELED, float KKLLNAOJDIL, out Vector3 CDDENBGIPKG)
	{
		CDDENBGIPKG = CONEILLICCH;
		Vector3 lhs = CONEILLICCH - OEKBDIEELED;
		float num = lhs.sqrMagnitude - KKLLNAOJDIL * KKLLNAOJDIL;
		if (num <= 0f)
		{
			return true;
		}
		float num2 = Vector3.Dot(lhs, MAFGBGEHLBJ);
		if (num2 > 0f)
		{
			return false;
		}
		float num3 = num2 * num2 - num;
		if (num3 < 0f)
		{
			return false;
		}
		float num4 = 0f - num2 - Mathf.Sqrt(num3);
		if (num4 > JKGKBGCPPDN)
		{
			return false;
		}
		CDDENBGIPKG = CONEILLICCH + MAFGBGEHLBJ * num4;
		return true;
	}

	public void MNOIPCONHJB(HashSet<uint> JPFCMHEDDEJ, ref List<DDMOFGMNPKJ> CALGLMJKFMC)
	{
		if (CALGLMJKFMC == null)
		{
			CALGLMJKFMC = new List<DDMOFGMNPKJ>();
		}
		if (CALGLMJKFMC.Count > 0)
		{
			CALGLMJKFMC.Clear();
		}
		if (LOPIAIPFIMD)
		{
			return;
		}
		foreach (uint item in JPFCMHEDDEJ)
		{
			if (LCBHMFEIEDN.TryGetValue(item, out var value))
			{
				CALGLMJKFMC.Add(value);
			}
		}
	}

	private void MCLHDKNOHAB(uint IHCHOJFOAAJ, DDMOFGMNPKJ FAMFIJKJMEL)
	{
		if (FAMFIJKJMEL.KEKGDAEMPKO == IAJKGPBALMF.Dynamic)
		{
			FIHFJLDMPFK.Add(IHCHOJFOAAJ);
		}
		else if (!IFHKIBFJEMC.IFJABGMAMOB(IHCHOJFOAAJ) && !LGIFKHDNMPA.Contains(IHCHOJFOAAJ))
		{
			if (FAMFIJKJMEL.AJDDJIHICGJ || !FAMFIJKJMEL.AHNKIDJIMAH || !EHODHHHMJIH.ContainsKey(IHCHOJFOAAJ))
			{
				LGIFKHDNMPA.Add(IHCHOJFOAAJ);
			}
			else
			{
				KCHNMCIOGFH(IHCHOJFOAAJ);
			}
		}
	}

	public bool FGINJKMDKFC(uint MOOIAKONNFG, out int CMCPIKHFFCJ, out int MMCKJFDKOIC, out int BMOIFIHMLGJ)
	{
		if (DDAHPMDFLKN != null && DDAHPMDFLKN.TryGetValue(MOOIAKONNFG, out var value))
		{
			CMCPIKHFFCJ = value.MNELADAJEDD;
			MMCKJFDKOIC = value.APFFMGEEKHL;
			BMOIFIHMLGJ = value.IIJNLCEIHOF;
			return true;
		}
		CMCPIKHFFCJ = 0;
		MMCKJFDKOIC = 0;
		BMOIFIHMLGJ = 0;
		return false;
	}

	public bool OHNOFBLNOEK(Vector3 PLBJLNMMDCI, out Vector3 KOOLEEOEOHN, float IJANCPEJPBA = 0.01f)
	{
		KOOLEEOEOHN = PLBJLNMMDCI;
		if (!NAIMOFHHOKO.TryGetValue(4u, out var value))
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < 4; i++)
		{
			if (!PPAKDNEIIMJ(value, KOOLEEOEOHN, IJANCPEJPBA, out var KOOLEEOEOHN2))
			{
				break;
			}
			KOOLEEOEOHN = KOOLEEOEOHN2;
			result = true;
		}
		return result;
	}

	private static bool FCKPGGNHPHI(Vector3 ALJPIMJAHJN, Vector3 LILCDODGPNH, Vector3 IJNKJFCIFPO, Vector3 DMAPEOAJGIF)
	{
		if (IJNKJFCIFPO.x >= ALJPIMJAHJN.x && IJNKJFCIFPO.y >= ALJPIMJAHJN.y && IJNKJFCIFPO.z >= ALJPIMJAHJN.z && DMAPEOAJGIF.x <= LILCDODGPNH.x && DMAPEOAJGIF.y <= LILCDODGPNH.y)
		{
			return DMAPEOAJGIF.z <= LILCDODGPNH.z;
		}
		return false;
	}

	private static void ICGHMCDOLEB(Vector3 CONEILLICCH, Vector3 MAFGBGEHLBJ, float DIDGGOPGKLJ, float NKDPMNMCAED, Vector3 PLBJLNMMDCI, Vector3 EDMLKCMJGCP, ref bool PCGBBNKCLNB, ref float OHFFBNPLEMI, ref JFHACJOOKDO PLDNADKNAIA)
	{
		float num = Vector3.Dot(PLBJLNMMDCI - CONEILLICCH, MAFGBGEHLBJ);
		if (!(num <= NKDPMNMCAED) && !(num > DIDGGOPGKLJ + 0.0001f) && !(num >= OHFFBNPLEMI) && !(EDMLKCMJGCP.sqrMagnitude < 1E-08f))
		{
			EDMLKCMJGCP.Normalize();
			if (Vector3.Dot(EDMLKCMJGCP, MAFGBGEHLBJ) > 0f)
			{
				EDMLKCMJGCP = -EDMLKCMJGCP;
			}
			PCGBBNKCLNB = true;
			OHFFBNPLEMI = num;
			PLDNADKNAIA.FMGBEOFMIDM = PLBJLNMMDCI;
			PLDNADKNAIA.FKEOEKIOIKN = EDMLKCMJGCP;
			PLDNADKNAIA.CBMMNJHIOLH = num;
		}
	}

	private void INDKNJPAKNE(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, bool KBMCMMKGLBK, Vector3 HCAMKFEPJJI, bool EPBDAGNIOGC)
	{
		BHPCEJBPHNL[JEGBKPDAKKO].JIGEFNHJBBE = FEJNILNCPEL;
		BHPCEJBPHNL[JEGBKPDAKKO].KHCFIGIJBHG = BHPNAHLMIHE;
		BHPCEJBPHNL[JEGBKPDAKKO].NHMNKCHKFHM = HCAMKFEPJJI;
		BHPCEJBPHNL[JEGBKPDAKKO].BHIHKDCOJBJ = KBMCMMKGLBK;
		BHPCEJBPHNL[JEGBKPDAKKO].BGIOEJFALFG = EPBDAGNIOGC;
		JEGBKPDAKKO = (JEGBKPDAKKO + 1) % 64;
		if (ANPGNPNKIGO < 64)
		{
			ANPGNPNKIGO++;
		}
	}

	public bool EEIHLEGCGPP(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, ref Vector3 PLBJLNMMDCI, NOIBENINIII IMJEPJKHLDA, HashSet<int> OFNDOKFHELI, params uint[] AKPDMDMOEBL)
	{
		PLBJLNMMDCI = JCECOLIPJCB;
		if (AKPDMDMOEBL == null || AKPDMDMOEBL.Length == 0)
		{
			return false;
		}
		Vector3 vector = JCECOLIPJCB - CONEILLICCH;
		float magnitude = vector.magnitude;
		if (magnitude < 1E-06f)
		{
			return false;
		}
		Vector3 rhs = vector / magnitude;
		ICBOBKCDFBF kILFPECINGN = new ICBOBKCDFBF
		{
			NLCEOGLCJCH = JJHIGFGHGMP.Line,
			LLNFIDOBHCG = CONEILLICCH,
			OCIPEFDNGOB = JCECOLIPJCB
		};
		OKALHIELPIH oKALHIELPIH = NFLLEDIBEIM();
		oKALHIELPIH.EOOFPGNPJEF(kILFPECINGN);
		if (!oKALHIELPIH.BGICJNKDNEK(Vector3.zero, Quaternion.identity))
		{
			IFINLHPCHHL(oKALHIELPIH);
			return false;
		}
		AGEFFNLIMBA[0] = CONEILLICCH;
		AGEFFNLIMBA[1] = JCECOLIPJCB;
		NOCOJCHDIFK.FBEPBOAODPF(ref CKCCHOCAIBD, AGEFFNLIMBA);
		bool flag = false;
		float num = float.MaxValue;
		Vector3 vector2 = JCECOLIPJCB;
		Vector3 CDDENBGIPKG = Vector3.zero;
		foreach (uint num2 in AKPDMDMOEBL)
		{
			if (!NAIMOFHHOKO.TryGetValue(num2, out var value) || value.Count == 0)
			{
				continue;
			}
			foreach (uint item in value)
			{
				if (!LCBHMFEIEDN.TryGetValue(item, out var value2) || !value2.JHPBPHNNDNB || !value2.AHNKIDJIMAH || (IMJEPJKHLDA != null && value2.GIHKAGKCKEL?.EGPOKHLBGIN != null && value2.GIHKAGKCKEL.EGPOKHLBGIN.DECAHODEMEC == IMJEPJKHLDA.DECAHODEMEC) || (num2 == 3 && OFNDOKFHELI != null && value2.GIHKAGKCKEL != null && OFNDOKFHELI.Contains(value2.GIHKAGKCKEL.DECAHODEMEC)))
				{
					continue;
				}
				OKALHIELPIH oKALHIELPIH2 = EHODHHHMJIH.get_Item(item);
				if (!MMMBMENKEFA(oKALHIELPIH, oKALHIELPIH2) || ((num2 == 1 || num2 == 0) && POAKFJNDOCD(value2.GIHKAGKCKEL?.EGPOKHLBGIN, IMJEPJKHLDA)))
				{
					continue;
				}
				bool flag2 = false;
				for (int j = 0; j < oKALHIELPIH2.OFJPJKBGEPA; j++)
				{
					if (oKALHIELPIH2.HCGOICAFHMJ[j].NLCEOGLCJCH == JJHIGFGHGMP.Mesh)
					{
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					foreach (IOCJLNKABFP item2 in oKALHIELPIH2.MCBGDPLNCDF)
					{
						if (NOCOJCHDIFK.NNIMJNIMPCM(CKCCHOCAIBD, item2.DFADCJIPDON) && COJLDMANDAI.OGPLFGFCIEN(AGEFFNLIMBA, item2.JDEPPHKMMHG, ref CDDENBGIPKG))
						{
							float num3 = Vector3.Dot(CDDENBGIPKG - CONEILLICCH, rhs);
							if (num3 >= 0f && num3 < num)
							{
								num = num3;
								vector2 = CDDENBGIPKG;
								flag = true;
							}
						}
					}
				}
				else if (LKOKHMGFBLB(oKALHIELPIH, oKALHIELPIH2, ref CDDENBGIPKG))
				{
					float num4 = Vector3.Dot(CDDENBGIPKG - CONEILLICCH, rhs);
					if (num4 >= 0f && num4 < num)
					{
						num = num4;
						vector2 = CDDENBGIPKG;
						flag = true;
					}
				}
			}
		}
		IFINLHPCHHL(oKALHIELPIH);
		if (flag)
		{
			PLBJLNMMDCI = vector2;
		}
		return flag;
	}

	public void BBLFBNKGGFJ(GADAGKNKBLD AAKDAINNPBB)
	{
		MDADAHCIAIK.Add(AAKDAINNPBB);
	}

	internal bool ENPLDEJICDN(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		return ENPLDEJICDN(FEJNILNCPEL, BHPNAHLMIHE, 0u, 0u);
	}

	public static bool ABMBPEEPLLA(Vector3 IMBDBDFDNLH)
	{
		if (!KHJMECKLPGG(IMBDBDFDNLH.x))
		{
			return false;
		}
		if (!KHJMECKLPGG(IMBDBDFDNLH.y))
		{
			return false;
		}
		return KHJMECKLPGG(IMBDBDFDNLH.z);
	}

	private bool MMMBMENKEFA(OKALHIELPIH IBNOFECCLNF, OKALHIELPIH BCPOJLAGKHL)
	{
		float num = IBNOFECCLNF.EAEOCKOMKAO + BCPOJLAGKHL.EAEOCKOMKAO;
		if ((IBNOFECCLNF.BMPKMJAHGJB - BCPOJLAGKHL.BMPKMJAHGJB).sqrMagnitude > num * num)
		{
			return false;
		}
		return true;
	}

	private void DLOMDGAAHBN()
	{
		CBJDMMMHGLE.Clear();
		foreach (KeyValuePair<uint, HashSet<uint>> item in BDFCOLAPMEF)
		{
			if (item.Value.Contains(5u) && LCBHMFEIEDN.TryGetValue(item.Key, out var value) && value.JHPBPHNNDNB)
			{
				if (!NAIMOFHHOKO.TryGetValue(5u, out var value2))
				{
					value2 = new HashSet<uint>();
					NAIMOFHHOKO.Add(5u, value2);
				}
				value2.Add(item.Key);
				item.Value.Remove(5u);
				if (item.Value.Count == 0)
				{
					CBJDMMMHGLE.Add(item.Key);
				}
			}
		}
		foreach (uint item2 in CBJDMMMHGLE)
		{
			IMFEBLFIBIH(BDFCOLAPMEF.get_Item(item2));
			BDFCOLAPMEF.Remove(item2);
		}
		CBJDMMMHGLE.Clear();
	}

	public void KDKIIMDDIBM(GADAGKNKBLD AAKDAINNPBB)
	{
		FJCDPJLPBNE.Add(AAKDAINNPBB);
	}

	private static bool PLEFLACPMGA(Vector2[] DFADCJIPDON, Vector3 AHODKMPDNEP, Vector3 HIDMHKCBMGC)
	{
		if (DFADCJIPDON[0].x <= HIDMHKCBMGC.x && DFADCJIPDON[0].y >= AHODKMPDNEP.x && DFADCJIPDON[1].x <= HIDMHKCBMGC.y && DFADCJIPDON[1].y >= AHODKMPDNEP.y && DFADCJIPDON[2].x <= HIDMHKCBMGC.z)
		{
			return DFADCJIPDON[2].y >= AHODKMPDNEP.z;
		}
		return false;
	}

	private HashSet<uint> HBOFMAFLEDL()
	{
		if (GHCOMAKMDDA.Count <= 0)
		{
			return new HashSet<uint>();
		}
		return GHCOMAKMDDA.Pop();
	}
}
