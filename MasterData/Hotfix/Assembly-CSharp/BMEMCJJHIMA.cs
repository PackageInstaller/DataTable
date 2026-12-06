using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class BMEMCJJHIMA
{
	private CINNJNOFAJP NOECEPBMMNP;

	private NNLLOONEAJN NGKBHIKJNFF;

	private OHKGKALHLJG HDOEEPJJPFO;

	public int KAKLHKKOFGP;

	public int JOLBDMDEFPF;

	public readonly SortedDictionary<uint, List<FCCPDPAEGNB>> KLHEOOHKLPE = new SortedDictionary<uint, List<FCCPDPAEGNB>>();

	private readonly Dictionary<uint, DPIALEGEHPC> IOCAOFJGDJN = new Dictionary<uint, DPIALEGEHPC>();

	private readonly Dictionary<uint, FOJOOBLJPJM> FPJPHLPBKPC = new Dictionary<uint, FOJOOBLJPJM>();

	private readonly Dictionary<uint, List<uint>> PNBHHFKJPCO = new Dictionary<uint, List<uint>>();

	private readonly Dictionary<uint, Dictionary<uint, uint>> EOAHGKLEEDB = new Dictionary<uint, Dictionary<uint, uint>>();

	private Dictionary<uint, uint> KDLBBHCGMOP = new Dictionary<uint, uint>();

	private readonly List<POEMABMJIJO.NCKPLNNOKDH.DLBFJMDCCPA> NJIBKJLDKMI = new List<POEMABMJIJO.NCKPLNNOKDH.DLBFJMDCCPA>();

	private readonly Queue<uint> JKJAKJMDLEC = new Queue<uint>(4);

	[CompilerGenerated]
	private uint EICCLDDFFDF__BackingField;

	public uint IEOEDKDKIDF;

	public NNLLOONEAJN GMGLFCMBJGE
	{
		get
		{
			return NGKBHIKJNFF;
		}
		set
		{
			NGKBHIKJNFF = value;
			if (NGKBHIKJNFF != null)
			{
				IMAHLBHBNAM = NGKBHIKJNFF.MINCOOPPMND;
				IEOEDKDKIDF = NGKBHIKJNFF.MINCOOPPMND;
				KAKLHKKOFGP = NOECEPBMMNP.PNGNACJJFFJ;
				JOLBDMDEFPF = NOECEPBMMNP.PNGNACJJFFJ;
				CKKBOLKLGLN();
				BDKEEFDFPBN();
			}
		}
	}

	public OHKGKALHLJG DPPEPBPBADN
	{
		get
		{
			return HDOEEPJJPFO;
		}
		set
		{
			HDOEEPJJPFO = value;
			if (HDOEEPJJPFO == null)
			{
				return;
			}
			FPJPHLPBKPC.Clear();
			foreach (KeyValuePair<uint, FOJOOBLJPJM> item in DPPEPBPBADN.BCCOMKBMHIJ)
			{
				FPJPHLPBKPC.Add(item.Key, item.Value);
			}
			PMFOOKLLNDM();
		}
	}

	public uint DIAPPOFFABM => HDOEEPJJPFO.MIABIJBFLBE;

	public int EIHFHKJHIGM => Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(LMPAKHIPFDA, MDNIILLFDAD: false, 0L);

	public uint LMPAKHIPFDA => IAGMCJFLOIF.NMCPKCPDNNG(NOECEPBMMNP.PFINJNBFBFG)?.GEHDGIPELJC ?? 0;

	public uint IMAHLBHBNAM
	{
		[CompilerGenerated]
		get
		{
			return EICCLDDFFDF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EICCLDDFFDF__BackingField = value;
		}
	}

	public bool CGIKNEKFDOH()
	{
		if (JKJAKJMDLEC.Count == 0)
		{
			return false;
		}
		uint num = JKJAKJMDLEC.Dequeue();
		if (num != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueSuitActivatedDialog, num);
		}
		return true;
	}

	public unsafe bool BDJBLOOABPI(uint GLMHFKJLMDP, out FBGCLIOMHED CGHOGKPKNLE)
	{
		//Discarded unreachable code: IL_003d, IL_003f, IL_0042, IL_004c, IL_004e, IL_004f, IL_0050, IL_0051, IL_005d, IL_0063
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and Obj
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Obj and Unknown
		//IL_001c: Invalid comparison between Obj and F4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020->IL0020: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0005: Stack underflow*/ <= (/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/))
			{
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Could not find block for branch target IL_003f*/;
				}
				do
				{
					if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_000c: Stack underflow*/) >= Unsafe.As<@null, UIntPtr>(ref null))
					{
						/*Error: Could not find block for branch target IL_003f*/;
					}
				}
				while ((int)/*Error near IL_000f: Stack underflow*/ <= 2);
				if (/*Error near IL_0011: Stack underflow*/ != /*Error near IL_0011: Stack underflow*/)
				{
					/*Error: Could not find block for branch target IL_0042*/;
				}
				if (Unsafe.As<object, UIntPtr>(ref ((object[])/*Error near IL_0013: Stack underflow*/)[/*Error near IL_0012: Stack underflow*/ / /*Error near IL_0012: Stack underflow*/]) < Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0013: ldarg 3 (out-of-bounds)*/))
				{
					/*Error: Could not find block for branch target IL_0050*/;
				}
				if (null != (object)(-2.2988184E+35f))
				{
					/*Error: Could not find block for branch target IL_004f*/;
				}
				_ = ((object[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_001f: Stack underflow*/ / /*Error near IL_001f: Stack underflow*/];
			}
			if (/*Error near IL_0023: Stack underflow*/ < /*Error near IL_0020: ldarg 3 (out-of-bounds)*/)
			{
				/*Error: Could not find block for branch target IL_005d*/;
			}
			*(_003F*)(nint)/*Error near IL_0024: Stack underflow*/ = /*Error near IL_0024: Stack underflow*/;
			checked
			{
				_ = (ushort)/*Error near IL_0025: Stack underflow*/;
				/*Error near IL_0025: stloc 3 (out-of-bounds)*/;
				if (/*Error near IL_0028: Stack underflow*/ > /*Error near IL_0028: Stack underflow*/)
				{
					/*Error: Could not find block for branch target IL_0063*/;
				}
			}
			if ((int)/*Error near IL_002b: Stack underflow*/ != 3)
			{
				/*Error: Could not find block for branch target IL_004c*/;
			}
			if ((int)/*Error near IL_002e: Stack underflow*/ <= 3)
			{
				/*Error: Could not find block for branch target IL_003f*/;
			}
		}
		else
		{
			if ((int)/*Error near IL_0027: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002c: Stack underflow*/ == /*Error near IL_002c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002e: Stack underflow*/ <= /*Error near IL_002e: Stack underflow*/)
			{
				/*Error: Could not find block for branch target IL_003f*/;
			}
		}
		while (/*Error near IL_0030: Stack underflow*/ < /*Error near IL_0030: Stack underflow*/)
		{
		}
		if ((int)/*Error near IL_0035: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0037: Stack underflow*/ >= /*Error near IL_0037: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0038: Stack underflow*/+ /*Error near IL_0038: Stack underflow*/;
		/*Error near IL_0038: Unknown opcode: 0xC4*/;
	}

	public HNOIJIAPLAD AAOBJIJKHDH(uint LCOENBNFJBE)
	{
		FOJOOBLJPJM fOJOOBLJPJM = FJBGECHODDB(LCOENBNFJBE);
		return LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(fOJOOBLJPJM.BLDJLHNKEBF);
	}

	public void NGGNHDPLHGH(POEMABMJIJO.NCKPLNNOKDH.DLBFJMDCCPA OIAPNLFMIFI)
	{
		NJIBKJLDKMI.Add(OIAPNLFMIFI);
	}

	public BMEMCJJHIMA(CINNJNOFAJP DMLAAAJAFLL)
	{
		NOECEPBMMNP = DMLAAAJAFLL;
	}

	public uint FFANJLKAKJM()
	{
		if (NGKBHIKJNFF.ICJLPNAMLJO == null || NGKBHIKJNFF.ICJLPNAMLJO.BGDAPPGGDKP == null)
		{
			return 0u;
		}
		int num = NOECEPBMMNP.CJMNFHKFDHC(HJMIAMGAJAI.ChipRefresh);
		if (num == 0)
		{
			return 0u;
		}
		return (uint)(num - NGKBHIKJNFF.ICJLPNAMLJO.BGDAPPGGDKP.FLJIBJPOFDB);
	}

	public JEHHFLALMDF LDCEECDIFAB(uint LCOENBNFJBE)
	{
		JDGJMNINNHB jDGJMNINNHB = LLOMKOBHBCG(LCOENBNFJBE);
		if (jDGJMNINNHB == null)
		{
			return LKPKEOCIFAI.OMLKJLIMFAL.GetDataByIndex(0);
		}
		return LKPKEOCIFAI.OMLKJLIMFAL.GetDataById(jDGJMNINNHB.IHCHOJFOAAJ);
	}

	public int IIGMKKHABHF()
	{
		return GMGLFCMBJGE.EJDJJAOGPIC.Count;
	}

	private void HHCBGHOANIE(FOJOOBLJPJM HAODNBHIDML)
	{
		if (!IOCAOFJGDJN.TryGetValue(HAODNBHIDML.IIAJBGHIJIK, out var value))
		{
			return;
		}
		if (KLHEOOHKLPE.TryGetValue(value.GBPNKCPJGCJ, out var value2))
		{
			foreach (FCCPDPAEGNB item in value2)
			{
				if (item.EBGBJJIAFKH.IIAJBGHIJIK == HAODNBHIDML.IIAJBGHIJIK)
				{
					item.EENNBBCACIC = (HAODNBHIDML.CHBHOPHEGHL ? OIPECGCKCCB.Finish : OIPECGCKCCB.UnLock);
				}
				else
				{
					item.EENNBBCACIC = OIPECGCKCCB.Lock;
				}
			}
		}
		if (!HAODNBHIDML.CHBHOPHEGHL || !KLHEOOHKLPE.TryGetValue(value.GBPNKCPJGCJ + 1, out var value3))
		{
			return;
		}
		foreach (FCCPDPAEGNB item2 in value3)
		{
			if (value.DDDLFFNACGN.Contains(item2.EBGBJJIAFKH.IIAJBGHIJIK))
			{
				item2.EENNBBCACIC = OIPECGCKCCB.UnLock;
			}
		}
	}

	private void PMFOOKLLNDM()
	{
		KLHEOOHKLPE.Clear();
		RepeatedField<uint> repeatedField = null;
		if (FPJPHLPBKPC.TryGetValue(IEOEDKDKIDF, out var value) && IOCAOFJGDJN.TryGetValue(IEOEDKDKIDF, out var value2))
		{
			repeatedField = (value.CHBHOPHEGHL ? value2.DDDLFFNACGN : new RepeatedField<uint> { IEOEDKDKIDF });
		}
		foreach (KeyValuePair<uint, FOJOOBLJPJM> item in FPJPHLPBKPC)
		{
			if (!IOCAOFJGDJN.TryGetValue(item.Key, out var value3))
			{
				continue;
			}
			FCCPDPAEGNB fCCPDPAEGNB = new FCCPDPAEGNB
			{
				EBGBJJIAFKH = item.Value,
				EENNBBCACIC = (item.Value.CHBHOPHEGHL ? OIPECGCKCCB.Finish : OIPECGCKCCB.Lock)
			};
			if (repeatedField == null)
			{
				if (value3.GBPNKCPJGCJ == 1)
				{
					fCCPDPAEGNB.EENNBBCACIC = OIPECGCKCCB.UnLock;
				}
			}
			else if (repeatedField.Contains(item.Key))
			{
				fCCPDPAEGNB.EENNBBCACIC = OIPECGCKCCB.UnLock;
			}
			if (KLHEOOHKLPE.ContainsKey(value3.GBPNKCPJGCJ))
			{
				KLHEOOHKLPE.get_Item(value3.GBPNKCPJGCJ).Add(fCCPDPAEGNB);
				continue;
			}
			List<FCCPDPAEGNB> value4 = new List<FCCPDPAEGNB> { fCCPDPAEGNB };
			KLHEOOHKLPE.Add(value3.GBPNKCPJGCJ, value4);
		}
		foreach (KeyValuePair<uint, List<FCCPDPAEGNB>> item2 in KLHEOOHKLPE)
		{
			item2.Value.Sort((FCCPDPAEGNB x, FCCPDPAEGNB y) => x.EBGBJJIAFKH.IIAJBGHIJIK.CompareTo(y.EBGBJJIAFKH.IIAJBGHIJIK));
		}
	}

	public void KOLCLNHDCDH(uint IHCHOJFOAAJ)
	{
		GMGLFCMBJGE.EJDJJAOGPIC.Add(IHCHOJFOAAJ);
		BDKEEFDFPBN();
	}

	public List<(uint, uint, uint, bool)> GHAMKBHFLFO()
	{
		List<(uint, uint, uint, bool)> list = new List<(uint, uint, uint, bool)>();
		foreach (KeyValuePair<uint, uint> item in KDLBBHCGMOP)
		{
			if (!PNBHHFKJPCO.ContainsKey(item.Key))
			{
				continue;
			}
			List<uint> list2 = PNBHHFKJPCO.get_Item(item.Key);
			for (int i = 0; i < list2.Count; i++)
			{
				uint num = list2.get_Item(i);
				if (num >= item.Value || i >= list2.Count - 1)
				{
					uint num2 = ((item.Value > num) ? num : item.Value);
					if (num2 == num && i < list2.Count - 1)
					{
						list.Add((item.Key, num2, list2.get_Item(i + 1), i > 0));
					}
					else
					{
						list.Add((item.Key, num2, num, i > 0));
					}
					break;
				}
			}
		}
		list.Sort(((uint, uint, uint, bool) x, (uint, uint, uint, bool) y) => ((float)y.Item2 / (float)y.Item3).CompareTo((float)x.Item2 / (float)x.Item3));
		return list;
	}

	public unsafe bool NCCIHGAFLKP(uint GLMHFKJLMDP, out FBGCLIOMHED KDABDJKFIPN)
	{
		//Discarded unreachable code: IL_003d, IL_003f, IL_0042, IL_004c, IL_004e, IL_004f, IL_0050, IL_0051, IL_005d, IL_0063
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and Obj
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Obj and Unknown
		//IL_001c: Invalid comparison between Obj and F4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020->IL0020: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0005: Stack underflow*/ <= (/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/))
			{
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Could not find block for branch target IL_003f*/;
				}
				do
				{
					if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_000c: Stack underflow*/) >= Unsafe.As<@null, UIntPtr>(ref null))
					{
						/*Error: Could not find block for branch target IL_003f*/;
					}
				}
				while ((int)/*Error near IL_000f: Stack underflow*/ <= 2);
				if (/*Error near IL_0011: Stack underflow*/ != /*Error near IL_0011: Stack underflow*/)
				{
					/*Error: Could not find block for branch target IL_0042*/;
				}
				if (Unsafe.As<object, UIntPtr>(ref ((object[])/*Error near IL_0013: Stack underflow*/)[/*Error near IL_0012: Stack underflow*/ / /*Error near IL_0012: Stack underflow*/]) < Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0013: ldarg 3 (out-of-bounds)*/))
				{
					/*Error: Could not find block for branch target IL_0050*/;
				}
				if (null != (object)(-2.2988184E+35f))
				{
					/*Error: Could not find block for branch target IL_004f*/;
				}
				_ = ((object[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_001f: Stack underflow*/ / /*Error near IL_001f: Stack underflow*/];
			}
			if (/*Error near IL_0023: Stack underflow*/ < /*Error near IL_0020: ldarg 3 (out-of-bounds)*/)
			{
				/*Error: Could not find block for branch target IL_005d*/;
			}
			*(_003F*)(nint)/*Error near IL_0024: Stack underflow*/ = /*Error near IL_0024: Stack underflow*/;
			checked
			{
				_ = (ushort)/*Error near IL_0025: Stack underflow*/;
				/*Error near IL_0025: stloc 3 (out-of-bounds)*/;
				if (/*Error near IL_0028: Stack underflow*/ > /*Error near IL_0028: Stack underflow*/)
				{
					/*Error: Could not find block for branch target IL_0063*/;
				}
			}
			if ((int)/*Error near IL_002b: Stack underflow*/ != 3)
			{
				/*Error: Could not find block for branch target IL_004c*/;
			}
			if ((int)/*Error near IL_002e: Stack underflow*/ <= 3)
			{
				/*Error: Could not find block for branch target IL_003f*/;
			}
		}
		else
		{
			if ((int)/*Error near IL_0027: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002c: Stack underflow*/ == /*Error near IL_002c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002e: Stack underflow*/ <= /*Error near IL_002e: Stack underflow*/)
			{
				/*Error: Could not find block for branch target IL_003f*/;
			}
		}
		while (/*Error near IL_0030: Stack underflow*/ < /*Error near IL_0030: Stack underflow*/)
		{
		}
		if ((int)/*Error near IL_0035: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0037: Stack underflow*/ >= /*Error near IL_0037: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0038: Stack underflow*/+ /*Error near IL_0038: Stack underflow*/;
		/*Error near IL_0038: Unknown opcode: 0xC4*/;
	}

	public bool PLMKONEIPKK()
	{
		if (NGKBHIKJNFF.ICJLPNAMLJO != null)
		{
			bool flag = false;
			foreach (uint item in NGKBHIKJNFF.ICJLPNAMLJO.IEOHIKGAEDG)
			{
				if (NGKBHIKJNFF.EJDJJAOGPIC.Contains(item))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return NGKBHIKJNFF.ICJLPNAMLJO.IEOHIKGAEDG.Count > 0;
			}
			return false;
		}
		return false;
	}

	public RepeatedField<FBGCLIOMHED> NKCOLPMIOFP()
	{
		return GMGLFCMBJGE.LOPFDOPGCMA?.ECMKELOIKFJ;
	}

	private void BDKEEFDFPBN()
	{
		KDLBBHCGMOP.Clear();
		foreach (uint item in NGKBHIKJNFF.EJDJJAOGPIC)
		{
			BJCCDKFBOBG dataById = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(item);
			if (KDLBBHCGMOP.ContainsKey(dataById.NLCEOGLCJCH))
			{
				KDLBBHCGMOP.get_Item(dataById.NLCEOGLCJCH)++;
			}
			else
			{
				KDLBBHCGMOP.Add(dataById.NLCEOGLCJCH, 1u);
			}
		}
		if (PNBHHFKJPCO.Count != 0)
		{
			return;
		}
		LKPKEOCIFAI.EJPIJJLLGAF.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.EJPIJJLLGAF.Count; i++)
		{
			LMAKDPECGDF dataByIndex = LKPKEOCIFAI.EJPIJJLLGAF.GetDataByIndex(i);
			if (!EOAHGKLEEDB.TryGetValue(dataByIndex.MFCEICGKLFP, out var value))
			{
				value = new Dictionary<uint, uint>(3);
				EOAHGKLEEDB.Add(dataByIndex.MFCEICGKLFP, value);
			}
			if (!PNBHHFKJPCO.ContainsKey(dataByIndex.CGKEMBLGKIA))
			{
				PNBHHFKJPCO.Add(dataByIndex.CGKEMBLGKIA, new List<uint>());
			}
			PNBHHFKJPCO.get_Item(dataByIndex.CGKEMBLGKIA).Add(dataByIndex.INBEPFFJIJG);
			PNBHHFKJPCO.get_Item(dataByIndex.CGKEMBLGKIA).Sort();
			if (!value.TryGetValue(dataByIndex.INBEPFFJIJG, out var _))
			{
				value.Add(dataByIndex.INBEPFFJIJG, dataByIndex.IHCHOJFOAAJ);
			}
		}
	}

	public DPIALEGEHPC MNLNFIAPEGM(uint LCOENBNFJBE)
	{
		if (IOCAOFJGDJN.TryGetValue(LCOENBNFJBE, out var value))
		{
			return value;
		}
		return null;
	}

	public JDGJMNINNHB LLOMKOBHBCG(uint LCOENBNFJBE)
	{
		FOJOOBLJPJM fOJOOBLJPJM = FJBGECHODDB(LCOENBNFJBE);
		JDGJMNINNHB dataById = LKPKEOCIFAI.PIMMOKNCMFC.GetDataById(fOJOOBLJPJM.BLDJLHNKEBF);
		if (dataById == null)
		{
			Debug.LogError($"nodeInfo.ContentId 数据不对 ：nodeId:{LCOENBNFJBE}nodeInfo.ContentId:{fOJOOBLJPJM.BLDJLHNKEBF}");
			return LKPKEOCIFAI.PIMMOKNCMFC.GetDataByIndex(0);
		}
		return dataById;
	}

	public FOJOOBLJPJM FJBGECHODDB(uint LCOENBNFJBE)
	{
		if (FPJPHLPBKPC.TryGetValue(LCOENBNFJBE, out var value))
		{
			return value;
		}
		return null;
	}

	private void CKKBOLKLGLN()
	{
		if (GMGLFCMBJGE.MKFEHHPFAPG.Count <= GMGLFCMBJGE.DIPFOJBBAKF - 1)
		{
			return;
		}
		OHKGKALHLJG oHKGKALHLJG = GMGLFCMBJGE.MKFEHHPFAPG[(int)(GMGLFCMBJGE.DIPFOJBBAKF - 1)];
		LKPKEOCIFAI.NOPJJGEKEKO.ForcePreLoadAll();
		List<DPIALEGEHPC> list = LKPKEOCIFAI.NOPJJGEKEKO.GetList();
		IOCAOFJGDJN.Clear();
		foreach (DPIALEGEHPC item in list)
		{
			if (item.ICNDEIKBNGG == oHKGKALHLJG.MIABIJBFLBE)
			{
				IOCAOFJGDJN.Add(item.IHCHOJFOAAJ, item);
			}
		}
		DPPEPBPBADN = oHKGKALHLJG;
	}

	public Sprite EDEEPCOKAAE()
	{
		return APCFNMEIDEM.NKNPPPJIJLH(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LMPAKHIPFDA).GPCAEFFCAME);
	}

	public void APPALMCAPJG(FOJOOBLJPJM JOIJOILJLBF, bool HNJIBCAJCLP = false)
	{
		if (FPJPHLPBKPC.ContainsKey(JOIJOILJLBF.IIAJBGHIJIK))
		{
			FPJPHLPBKPC.set_Item(JOIJOILJLBF.IIAJBGHIJIK, JOIJOILJLBF);
		}
		else
		{
			FPJPHLPBKPC.Add(JOIJOILJLBF.IIAJBGHIJIK, JOIJOILJLBF);
		}
		if (!HNJIBCAJCLP)
		{
			HHCBGHOANIE(JOIJOILJLBF);
		}
	}

	public uint BCIMICOODHH()
	{
		if (NGKBHIKJNFF.LOPFDOPGCMA == null || NGKBHIKJNFF.LOPFDOPGCMA.BGDAPPGGDKP == null)
		{
			return 0u;
		}
		int num = NOECEPBMMNP.CJMNFHKFDHC(HJMIAMGAJAI.GunRefresh);
		if (num == 0)
		{
			return 0u;
		}
		return (uint)(num - NGKBHIKJNFF.LOPFDOPGCMA.BGDAPPGGDKP.FLJIBJPOFDB);
	}

	public uint HBGPCKPIHHB(uint INOOHKKLAAB)
	{
		if (!KDLBBHCGMOP.TryGetValue(INOOHKKLAAB, out var value))
		{
			return 0u;
		}
		return value;
	}

	public uint BCCALDNDAPM(uint LCOENBNFJBE)
	{
		return FJBGECHODDB(LCOENBNFJBE).BLDJLHNKEBF;
	}

	public void MDPFPKLDGNA(bool KHGIGPAOPDF = true)
	{
		if (NGKBHIKJNFF == null)
		{
			return;
		}
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		if (NGKBHIKJNFF.EJDJJAOGPIC != null)
		{
			foreach (uint item in NGKBHIKJNFF.EJDJJAOGPIC)
			{
				BJCCDKFBOBG dataById = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(item);
				if (dictionary.ContainsKey(dataById.NLCEOGLCJCH))
				{
					dictionary.get_Item(dataById.NLCEOGLCJCH)++;
				}
				else
				{
					dictionary.Add(dataById.NLCEOGLCJCH, 1u);
				}
			}
		}
		foreach (uint key in dictionary.Keys)
		{
			if ((KDLBBHCGMOP.TryGetValue(key, out var value) && dictionary.get_Item(key) == value) || !PNBHHFKJPCO.TryGetValue(key, out var value2))
			{
				continue;
			}
			int num = -1;
			for (int i = 0; i < value2.Count && value >= value2.get_Item(i); i++)
			{
				num = i;
			}
			if (num < value2.Count - 1)
			{
				num++;
				if (dictionary.get_Item(key) >= value2.get_Item(num) && EOAHGKLEEDB.TryGetValue(key, out var value3) && (value3.TryGetValue(value2.get_Item(num), out var value4) & KHGIGPAOPDF))
				{
					JKJAKJMDLEC.Enqueue(value4);
				}
			}
		}
		KDLBBHCGMOP = dictionary;
	}

	public uint DBBPAHCOHKO(uint INOOHKKLAAB)
	{
		if (PNBHHFKJPCO.TryGetValue(INOOHKKLAAB, out var value))
		{
			return value.get_Item(value.Count - 1);
		}
		return 0u;
	}

	public bool OCEIDFIFGFO()
	{
		if (NGKBHIKJNFF.LOPFDOPGCMA != null)
		{
			bool flag = false;
			foreach (FBGCLIOMHED item in NGKBHIKJNFF.LOPFDOPGCMA.ECMKELOIKFJ)
			{
				if (NGKBHIKJNFF.AIHNOHMJAKL.Contains(item))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return NGKBHIKJNFF.LOPFDOPGCMA.ECMKELOIKFJ.Count > 0;
			}
			return false;
		}
		return false;
	}

	public EIFMIBHHINA MGHBLPJGEJG(uint LCOENBNFJBE)
	{
		FOJOOBLJPJM fOJOOBLJPJM = FJBGECHODDB(LCOENBNFJBE);
		EIFMIBHHINA dataById = LKPKEOCIFAI.MKJNJEOBGMJ.GetDataById(fOJOOBLJPJM.BLDJLHNKEBF);
		if (dataById == null)
		{
			Debug.LogError($"nodeInfo.ContentId 数据不对 ：nodeId:{LCOENBNFJBE}nodeInfo.ContentId:{fOJOOBLJPJM.BLDJLHNKEBF}");
			return LKPKEOCIFAI.MKJNJEOBGMJ.GetDataByIndex(0);
		}
		return dataById;
	}

	public List<POEMABMJIJO.NCKPLNNOKDH.DLBFJMDCCPA> MKIHGGEICGG()
	{
		return NJIBKJLDKMI;
	}

	public bool KDEEHKDJEMK(bool OJIBEPFAOMM = true)
	{
		if (GMGLFCMBJGE.MINCOOPPMND == 0)
		{
			return false;
		}
		DPIALEGEHPC dataById = LKPKEOCIFAI.NOPJJGEKEKO.GetDataById(GMGLFCMBJGE.MINCOOPPMND);
		if (dataById == null || dataById.DDDLFFNACGN.Count != 0 || GMGLFCMBJGE.DIPFOJBBAKF != GMGLFCMBJGE.MKFEHHPFAPG.Count)
		{
			return false;
		}
		FOJOOBLJPJM fOJOOBLJPJM = FJBGECHODDB(dataById.IHCHOJFOAAJ);
		if (!OJIBEPFAOMM)
		{
			return fOJOOBLJPJM?.CHBHOPHEGHL ?? false;
		}
		return true;
	}

	public RepeatedField<uint> GDFCALCMAJD()
	{
		return GMGLFCMBJGE.EJDJJAOGPIC;
	}

	public void EFKCDNENGPO()
	{
		KLHEOOHKLPE.Clear();
		HDOEEPJJPFO = null;
		IOCAOFJGDJN.Clear();
		KDLBBHCGMOP.Clear();
		PNBHHFKJPCO.Clear();
		FPJPHLPBKPC.Clear();
		IEOEDKDKIDF = 0u;
		NJIBKJLDKMI.Clear();
		JKJAKJMDLEC.Clear();
	}
}
