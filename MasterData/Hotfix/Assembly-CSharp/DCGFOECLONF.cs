using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class DCGFOECLONF : ALBNDPJILAF
{
	[CompilerGenerated]
	private sealed class ANFNGPBCKKA
	{
		public bool completed;

		public FPMEMJGMAJF callback;

		public ANFNGPBCKKA()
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

		internal void DIIGIDKBNHL(int code)
		{
			if (!completed)
			{
				completed = true;
				callback?.Invoke(code);
			}
		}
	}

	[CompilerGenerated]
	private DDLLACOCJJM AGIDGNDDDJK__BackingField;

	private uint MKCJOCBBDMM;

	[CompilerGenerated]
	private uint NFLAJPAHBDH__BackingField;

	[CompilerGenerated]
	private uint BBBGLGLLMMM__BackingField;

	[CompilerGenerated]
	private int[] OMFFGENCJED__BackingField;

	public DDLLACOCJJM HECOJIFEGPF
	{
		[CompilerGenerated]
		get
		{
			return AGIDGNDDDJK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AGIDGNDDDJK__BackingField = value;
		}
	}

	public uint GGMHCKOAKEI
	{
		[CompilerGenerated]
		get
		{
			return NFLAJPAHBDH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NFLAJPAHBDH__BackingField = value;
		}
	}

	public uint BFJLACHNEHM
	{
		[CompilerGenerated]
		get
		{
			return BBBGLGLLMMM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BBBGLGLLMMM__BackingField = value;
		}
	}

	public int[] NMOJOECFLHG
	{
		[CompilerGenerated]
		get
		{
			return OMFFGENCJED__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OMFFGENCJED__BackingField = value;
		}
	}

	public event Action BCANCFLLKEO;

	public uint COBDJMDLOJK(NJEDNGHNLKB OIAPNLFMIFI)
	{
		return MHJIIPMGNOD.COBDJMDLOJK(HECOJIFEGPF, OIAPNLFMIFI);
	}

	public bool IHPOEEJPHML(uint EONGALBBLOO)
	{
		if (!DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(MKCJOCBBDMM, out var DKCCIKDMMLJ))
		{
			return true;
		}
		HIHDKOADPBH hIHDKOADPBH = DKCCIKDMMLJ.ABFIBOMEJBN.IIIGMIGDOHI();
		if (hIHDKOADPBH == null || hIHDKOADPBH.AHAJGMLIJFK == null || hIHDKOADPBH.AHAJGMLIJFK.Count == 0 || !hIHDKOADPBH.AHAJGMLIJFK.TryGetValue(EONGALBBLOO, out var value))
		{
			return true;
		}
		return value == 0;
	}

	public DCGFOECLONF(uint MKCJOCBBDMM, DDLLACOCJJM DLPNOHGPCCJ = DDLLACOCJJM.DarkovStoreBlackmarket)
	{
		this.MKCJOCBBDMM = MKCJOCBBDMM;
		HECOJIFEGPF = DLPNOHGPCCJ;
		IICBPLJIGEM();
	}

	private void IICBPLJIGEM()
	{
		if (DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(MKCJOCBBDMM, out var DKCCIKDMMLJ))
		{
			uint num = DKCCIKDMMLJ.ABFIBOMEJBN?.JPLPGLAMCNK ?? 0;
			uint num2 = LKPKEOCIFAI.MCFPAEAAIAH.GetDataById(num)?.KFEBNDGJHFD ?? 0;
			OEEBCOFCAHM dataById = LKPKEOCIFAI.DJKOHKAFDON.GetDataById(num2);
			uint num3 = dataById?.OFPJFAJCLFJ ?? 0;
			KKBPNEAAEAI dataById2 = LKPKEOCIFAI.PBFJBKEBKHK.GetDataById(num3);
			if (dataById2 != null)
			{
				int[] array = new int[dataById2.BJHIGAPDGBP.Count];
				uint iMBDBDFDNLH = 0u;
				foreach (uint item in dataById2.BJHIGAPDGBP)
				{
					EBNFBCFCGLE dataById3 = LKPKEOCIFAI.DIJCKMDNBPJ.GetDataById(item);
					if (dataById3 == null)
					{
						continue;
					}
					uint num4 = dataById3.INBEPFFJIJG;
					foreach (KeyValuePair<uint, uint> item2 in dataById3.FDGIKCFGPLB)
					{
						iMBDBDFDNLH = item2.Key;
						int num5 = (int)(num4 - 1);
						if (num5 >= 0 && num5 < array.Length)
						{
							if (array[num5] != 0)
							{
								ICGIBJMKKJL.HCACLDKOOCC($"已经设置过此次刷新的消耗值, RefreshPriceDataId:{item}");
							}
							array[num5] = (int)item2.Value;
						}
					}
				}
				GGMHCKOAKEI = dataById?.GGMHCKOAKEI ?? 0;
				BFJLACHNEHM = iMBDBDFDNLH;
				NMOJOECFLHG = array;
			}
			else
			{
				GGMHCKOAKEI = 0u;
				BFJLACHNEHM = 0u;
				NMOJOECFLHG = null;
			}
		}
		else
		{
			GGMHCKOAKEI = 0u;
			BFJLACHNEHM = 0u;
			NMOJOECFLHG = null;
		}
	}

	public bool HFMECIPLIPH(Dictionary<uint, uint> OLLPNEOCLIK)
	{
		return JCFBEKBMEJI.AFHDFIAFOOI.MFHCPPHLJDG(OLLPNEOCLIK.ToDictionary((KeyValuePair<uint, uint> kvp) => kvp.Key, (KeyValuePair<uint, uint> kvp) => (int)kvp.Value));
	}

	public bool NDDICFEMDKO(uint EONGALBBLOO)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public long JCJGBCIJCKJ(uint EONGALBBLOO)
	{
		return 0L;
	}

	public bool EAHPIHENJMJ(uint EONGALBBLOO)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (checked(/*Error near IL_0002: Stack underflow*/ * 6) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Invalid branch target*/;
	}

	private void LIMADIMAGEL(uint PEPGCNDOOGP)
	{
		if (MKCJOCBBDMM == PEPGCNDOOGP)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(43018u, null);
		}
	}

	public void FPDNDOMGIBL(List<MHJIIPMGNOD.EDHILMPLMFF> BLBAOLKJKLI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IFDFPIGHBAG.LBNEBCGOFEG<LOKHCDPECDM>()?.FEFCMDCNIAL(MKCJOCBBDMM, BLBAOLKJKLI, JJKNCOLEFOO).KACFPBGMEPG();
	}

	public unsafe void CCONJEFHOBD(out List<uint> GAHIGFNBIKF, out List<uint> JLEGFMMMJAD, out List<uint> IOJGKFDLPHD)
	{
		GAHIGFNBIKF = new List<uint>();
		JLEGFMMMJAD = new List<uint>();
		IOJGKFDLPHD = new List<uint>();
		if (!DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(MKCJOCBBDMM, out var DKCCIKDMMLJ))
		{
			return;
		}
		HIHDKOADPBH hIHDKOADPBH = DKCCIKDMMLJ.ABFIBOMEJBN.IIIGMIGDOHI();
		if (hIHDKOADPBH == null || hIHDKOADPBH.AHAJGMLIJFK == null || hIHDKOADPBH.AHAJGMLIJFK.Count == 0)
		{
			return;
		}
		List<uint> list = new List<uint>(hIHDKOADPBH.AHAJGMLIJFK.Keys);
		list.Sort((uint a, uint b) =>
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Invalid comparison between Unknown and I4
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Invalid comparison between Unknown and I4
			//IL_0080: Invalid comparison between Unknown and I4
			//IL_00c4: Invalid comparison between Unknown and Obj
			//IL_0055: Invalid comparison between Unknown and I4
			//IL_00c4: Invalid comparison between Unknown and Obj
			//IL_009f: Invalid comparison between I4 and Unknown
			//IL_00aa: Invalid comparison between Unknown and F8
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f->IL008f: Incompatible stack heights: 1 vs 0
			*(IntPtr*)(nint)/*Error near IL_0002: Stack underflow*/ = (IntPtr)3;
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error near IL_0004: Invalid branch target*/;
			}
			if ((int)/*Error near IL_003e: Stack underflow*/ > (int)checked((byte)unchecked(/*Error near IL_003b: Stack underflow*/ / /*Error near IL_003b: Stack underflow*/)))
			{
				if (/*Error near IL_0043: Stack underflow*/ > /*Error near IL_0043: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0048: Stack underflow*/ == /*Error near IL_0048: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_004c: Stack underflow*/ < 5)
				{
					if (/*Error near IL_0051: Stack underflow*/ > /*Error near IL_0051: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0053: Stack underflow*/ > /*Error near IL_0053: Stack underflow*/)
					{
						*(_003F*)(nint)/*Error near IL_0054: Stack underflow*/ = /*Error near IL_0054: Stack underflow*/;
						if ((int)/*Error near IL_0057: Stack underflow*/ >= (int)checked((sbyte)/*Error near IL_0055: Stack underflow*/))
						{
							if (/*Error near IL_005c: Stack underflow*/ >= /*Error near IL_005c: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_005e: Stack underflow*/ > /*Error near IL_005e: Stack underflow*/)
							{
								_ = /*Error near IL_005f: Stack underflow*/& /*Error near IL_005f: Stack underflow*/;
								/*Error near IL_005f: Metadata token must be either a methoddef, memberref or methodspec*/;
							}
							if (5 != (int)/*Error near IL_009d: ldarga 54 (out-of-bounds)*/)
							{
								/*Error: Invalid branch target*/;
							}
							if ((double)/*Error near IL_00ac: Stack underflow*/ > 3.6746659292925006E-163)
							{
								/*Error: Invalid branch target*/;
							}
							_ = (int)/*Error near IL_00ad: Stack underflow*/;
							/*Error near IL_00ad: Unknown opcode: 0xFE37*/;
						}
						_ = 1834694930;
					}
					if (/*Error near IL_0091: Stack underflow*/ <= /*Error near IL_0091: Stack underflow*/)
					{
						if ((int)/*Error near IL_0096: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0096: Invalid branch target*/;
					}
					if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_00c6: Stack underflow*/) < Unsafe.As<@null, UIntPtr>(ref null))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_00c8: Stack underflow*/ <= /*Error near IL_00c8: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
				}
				else
				{
					if ((int)/*Error near IL_0082: Stack underflow*/ <= (int)(short)/*Error near IL_0080: Stack underflow*/)
					{
						/*Error near IL_0082: Invalid branch target*/;
					}
					if (/*Error near IL_00ba: Stack underflow*/ != /*Error near IL_00ba: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					OIJFLKHENML oIJFLKHENML = default;
					if (4 != (nint)oIJFLKHENML)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_00c3: Stack underflow*/ >= /*Error near IL_00c3: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_00c6: Stack underflow*/) < Unsafe.As<@null, UIntPtr>(ref null))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_00c8: Stack underflow*/ <= /*Error near IL_00c8: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
				}
				if (/*Error near IL_00cd: Stack underflow*/ > /*Error near IL_00cd: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_00cf: Stack underflow*/ > /*Error near IL_00cf: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_00d0: Stack underflow*/ == /*Error near IL_00d0: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error: End of method reached without returning.*/;
			}
			_ = /*Error near IL_0072: Stack underflow*// /*Error near IL_0072: Stack underflow*/;
			/*Error near IL_0072: Unknown opcode: 0xB1*/;
		});
		for (int num = 0; num < list.Count; num++)
		{
			uint num2 = list.get_Item(num);
			if (hIHDKOADPBH.AHAJGMLIJFK[num2] == 0)
			{
				IOJGKFDLPHD.Add(num2);
			}
			else if (EAHPIHENJMJ(num2))
			{
				GAHIGFNBIKF.Add(num2);
			}
			else
			{
				JLEGFMMMJAD.Add(num2);
			}
		}
	}

	private bool IGFAFDKPFNB(uint KOKKEMABOMA)
	{
		AKPIIEGOPBJ dataById = LKPKEOCIFAI.COHHGPNEFGO.GetDataById((uint)HECOJIFEGPF, ignoreEmpty: true);
		if (dataById?.HIJNKOPLMHA == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.HIJNKOPLMHA.Count; i++)
		{
			if (dataById.HIJNKOPLMHA[i] == KOKKEMABOMA)
			{
				return true;
			}
		}
		return false;
	}

	public uint KCCCAGHJKEK(uint EONGALBBLOO)
	{
		if (!DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(MKCJOCBBDMM, out var DKCCIKDMMLJ))
		{
			return 0u;
		}
		HIHDKOADPBH hIHDKOADPBH = DKCCIKDMMLJ.ABFIBOMEJBN.IIIGMIGDOHI();
		if (hIHDKOADPBH == null || hIHDKOADPBH.AHAJGMLIJFK == null || hIHDKOADPBH.AHAJGMLIJFK.Count == 0 || !hIHDKOADPBH.AHAJGMLIJFK.TryGetValue(EONGALBBLOO, out var value))
		{
			return 0u;
		}
		return LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(EONGALBBLOO).ADMFKLMEHJJ - value;
	}

	public int KPGJPGAHDMG()
	{
		if (!DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(MKCJOCBBDMM, out var DKCCIKDMMLJ))
		{
			return 0;
		}
		return (int)(DKCCIKDMMLJ.ABFIBOMEJBN.IIIGMIGDOHI()?.FLJIBJPOFDB ?? 0);
	}

	private void POCBNGHCNJE(uint PEPGCNDOOGP)
	{
		if (MKCJOCBBDMM == PEPGCNDOOGP)
		{
			BCANCFLLKEO?.Invoke();
		}
	}

	public List<MHJIIPMGNOD.LMHMGKHOFLP> AKKJDHMIBKJ(HJIDLMLOJGF PAPJDGEPNMB, uint MBJOODGIDIG)
	{
		List<MHJIIPMGNOD.LMHMGKHOFLP> list = new List<MHJIIPMGNOD.LMHMGKHOFLP>();
		if (PAPJDGEPNMB != HJIDLMLOJGF.Bag)
		{
			return list;
		}
		GOHMINAOAOF dataById = LKPKEOCIFAI.KBEKDFCICLP.GetDataById(MBJOODGIDIG);
		List<AIKPJLGPDMI> list2 = JCFBEKBMEJI.AFHDFIAFOOI.NIPCPBBNHPI()?.EDCLJKGNOLE ?? null;
		if (list2 == null || list2.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < list2.Count; i++)
		{
			AIKPJLGPDMI aIKPJLGPDMI = list2.get_Item(i);
			uint item = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(aIKPJLGPDMI.HLBEMDFFEFE.IMMJDDPMPDO, ignoreEmpty: true)?.NLCEOGLCJCH ?? 0;
			if (MBJOODGIDIG == 0 || dataById.GAIODEHAMFI.Contains(item))
			{
				JIBNNNKHFIB jIBNNNKHFIB = new JIBNNNKHFIB();
				jIBNNNKHFIB.AEKKIFDNCHB = aIKPJLGPDMI.OCPCPAPOHFG;
				NJEDNGHNLKB iMBDBDFDNLH = JCFBEKBMEJI.AFHDFIAFOOI.GAHKIJNJMED(aIKPJLGPDMI.HLBEMDFFEFE);
				jIBNNNKHFIB.BBIPLPPPFFN = iMBDBDFDNLH;
				list.Add(new MHJIIPMGNOD.LMHMGKHOFLP
				{
					LIIAEDJDEMG = jIBNNNKHFIB,
					DJAICNKPIGO = i,
					PAPJDGEPNMB = PAPJDGEPNMB,
					OIBJDGBHJKI = DDLLACOCJJM.DarkovStoreBlackmarket
				});
			}
		}
		return list;
	}

	public int FEBADGIPLCO(uint KOKKEMABOMA)
	{
		return Singleton<MHJIIPMGNOD>.Instance.DHGPIGMPLNA(KOKKEMABOMA);
	}

	public void NHABFPCCDOO(uint EONGALBBLOO, int CCFNJIAIHMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IFDFPIGHBAG.LBNEBCGOFEG<NGEKAFLLGEC>()?.FEFCMDCNIAL(MKCJOCBBDMM, EONGALBBLOO, CCFNJIAIHMB, JJKNCOLEFOO).KACFPBGMEPG();
	}

	public void MHGHCBFCGMA(uint EONGALBBLOO, int DGHKDPIENPC)
	{
	}

	public bool PAELEOGPPFH()
	{
		return true;
	}

	public bool OOMGDALMDOJ()
	{
		return true;
	}

	public void GCOIBHGFMOC()
	{
		HCIOOINBBED.BCGOBDIMKFI.MODICEEOPPK(LIMADIMAGEL);
		HCIOOINBBED.GLDOIJKKFFP.MODICEEOPPK(POCBNGHCNJE);
	}

	public void LPGHBBNLIFA()
	{
		HCIOOINBBED.BCGOBDIMKFI.BKLNOBHICGJ(LIMADIMAGEL);
		HCIOOINBBED.GLDOIJKKFFP.BKLNOBHICGJ(POCBNGHCNJE);
	}

	public int LEMMOOEPCDK(uint KOKKEMABOMA)
	{
		if (KOKKEMABOMA == BFJLACHNEHM)
		{
			return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KOKKEMABOMA, 0L);
		}
		return JCFBEKBMEJI.AFHDFIAFOOI.DLCOCKKPLKJ(KOKKEMABOMA) + JCFBEKBMEJI.AFHDFIAFOOI.HPLADNICFDB(KOKKEMABOMA);
	}

	public uint HBOOPOFGGDN(uint EONGALBBLOO)
	{
		if (!DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(MKCJOCBBDMM, out var DKCCIKDMMLJ))
		{
			return 0u;
		}
		HIHDKOADPBH hIHDKOADPBH = DKCCIKDMMLJ.ABFIBOMEJBN.IIIGMIGDOHI();
		if (hIHDKOADPBH == null || hIHDKOADPBH.AHAJGMLIJFK == null || hIHDKOADPBH.AHAJGMLIJFK.Count == 0 || !hIHDKOADPBH.AHAJGMLIJFK.TryGetValue(EONGALBBLOO, out var value))
		{
			return 0u;
		}
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(EONGALBBLOO);
		if (dataById == null || dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count == 0)
		{
			return 0u;
		}
		int num = 0;
		if (dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
		{
			for (int i = 0; i < dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count; i++)
			{
				uint kOKKEMABOMA = dataById.CBGNFEICFLJ.OMLJOLDNBOE[i];
				int num2 = MHJIIPMGNOD.EODNJKFNEJK(dataById, dataById.CBGNFEICFLJ.DNKINNAGKKE[i]);
				if (num2 > 0)
				{
					num = LEMMOOEPCDK(kOKKEMABOMA) / num2;
				}
			}
		}
		else
		{
			for (int j = 0; j < dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count; j++)
			{
				uint kOKKEMABOMA2 = dataById.IDJKLDNOAAA.OMLJOLDNBOE[j];
				int num3 = MHJIIPMGNOD.EODNJKFNEJK(dataById, dataById.IDJKLDNOAAA.DNKINNAGKKE[j]);
				if (num3 > 0)
				{
					num = LEMMOOEPCDK(kOKKEMABOMA2) / num3;
				}
			}
		}
		if (num < value)
		{
			return (uint)num;
		}
		return value;
	}

	public bool EBOPINCBBOF(uint EONGALBBLOO, uint LDBGOMCMGGJ)
	{
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(EONGALBBLOO);
		if (dataById == null || dataById.JEOOIECEMAO == 0)
		{
			return false;
		}
		return LDBGOMCMGGJ >= dataById.JEOOIECEMAO;
	}

	public bool JENHBCEPDHA()
	{
		return true;
	}

	public void JDDNKMJFFLL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ANFNGPBCKKA aNFNGPBCKKA = new ANFNGPBCKKA();
		aNFNGPBCKKA.callback = JJKNCOLEFOO;
		aNFNGPBCKKA.completed = false;
		FPMEMJGMAJF fPMEMJGMAJF = (int code) =>
		{
			if (!aNFNGPBCKKA.completed)
			{
				aNFNGPBCKKA.completed = true;
				aNFNGPBCKKA.callback?.Invoke(code);
			}
		};
		KABHJFGOLFE kABHJFGOLFE = IFDFPIGHBAG.LBNEBCGOFEG<KABHJFGOLFE>();
		if (kABHJFGOLFE == null || !kABHJFGOLFE.FEFCMDCNIAL(MKCJOCBBDMM, fPMEMJGMAJF).KACFPBGMEPG())
		{
			fPMEMJGMAJF(-1);
		}
	}

	public void NDMKPANMPDN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IFDFPIGHBAG.LBNEBCGOFEG<PBGFIBBILHA>()?.FEFCMDCNIAL(MKCJOCBBDMM, JJKNCOLEFOO).KACFPBGMEPG();
	}

	public bool NAJEJFKNOED()
	{
		return true;
	}
}
