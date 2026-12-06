using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;

public class IDIKFEAIMIJ : Singleton<IDIKFEAIMIJ>
{
	[CompilerGenerated]
	private sealed class AMMNIFNMFJB
	{
		public BKJPKCHIDKA modData;

		internal bool BOBAMAFIMDI(PACDLCIAFCK data)
		{
			return data.LLHOLOLDGHL > modData.LLHOLOLDGHL;
		}

		public AMMNIFNMFJB()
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
	private sealed class JPGMPBDEMOF
	{
		public IDIKFEAIMIJ _003C_003E4__this;

		public uint modPowerDataId;

		public JPGMPBDEMOF()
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

		internal int GAOBFJCFIJO(PACDLCIAFCK d)
		{
			if (d.CDLJAPOLIKM == null)
			{
				return int.MaxValue;
			}
			if (d.CDLJAPOLIKM.IHCHOJFOAAJ != modPowerDataId)
			{
				return 0;
			}
			return -1;
		}

		internal int GHPAIGEDPKH(PACDLCIAFCK data)
		{
			return _003C_003E4__this.FIPAFKAGMEG(data);
		}
	}

	[CompilerGenerated]
	private sealed class OMLEKDPFAPK
	{
		public int index;

		public IDIKFEAIMIJ _003C_003E4__this;

		public Action<int> cb;

		public OMLEKDPFAPK()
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

		internal void GFKNECGLAKM(int ret)
		{
			if (ret.PDGJBGCPCDD())
			{
				if (index >= 0)
				{
					PACDLCIAFCK pACDLCIAFCK = _003C_003E4__this.MHIEAHFDHOL(_003C_003E4__this.BLHKPBBKOLL);
					pACDLCIAFCK.EELAGPJBHLE.IELALKMFKPN = _003C_003E4__this.PJPJILKCMFH[index];
					pACDLCIAFCK.JCNCLFBEMBI();
					if (pACDLCIAFCK.OHGOENDCKKI != 0L)
					{
						Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(pACDLCIAFCK.OHGOENDCKKI).OAGMBOBOCKF();
					}
					if (pACDLCIAFCK.LODIDHFFFIH != 0L)
					{
						Singleton<JPNCPBHPNLA>.Instance.IBHANFCDNAH((uint)pACDLCIAFCK.LODIDHFFFIH);
					}
				}
				_003C_003E4__this.BLHKPBBKOLL = 0u;
				_003C_003E4__this.PJPJILKCMFH = null;
			}
			cb?.Invoke(ret);
		}
	}

	private Dictionary<ulong, PACDLCIAFCK> DKOOKJBIEJB = new Dictionary<ulong, PACDLCIAFCK>();

	public Dictionary<uint, ulong> AEAAHGCMDNI = new Dictionary<uint, ulong>();

	private static Dictionary<uint, uint> KABBAPECNCL = new Dictionary<uint, uint>();

	private ulong CCDMBFOODEH;

	public uint BLHKPBBKOLL;

	public RepeatedField<ulong> PJPJILKCMFH;

	public List<int> DJELGKODPBN = new List<int>();

	public Dictionary<int, List<PPBLPOHELCD>> IDAMIMIHMNO = new Dictionary<int, List<PPBLPOHELCD>>();

	private bool LHJNKBAHGDC;

	private Dictionary<uint, bool> HILAJHPLKMI = new Dictionary<uint, bool>();

	private List<uint> FIHNKBPKFKE = new List<uint>();

	public Dictionary<uint, List<uint>> KFAHADGGDOI = new Dictionary<uint, List<uint>>();

	public const string JIALEBCLBEC = "WeaponPartSkinKey";

	private static Dictionary<uint, List<KLEILCKNCFO>> LCNADMCMLNE;

	public static List<uint> MHDLCIFNMEI;

	public static Dictionary<uint, uint> MCPJEBKJOAI;

	public string CCDDJNKDDKL => "WeaponPartPolarityRollBackKey";

	public string HPFAEJOAABL => DKPKAKAEJLO.IMEHFOJFKKB.NCLNHAFKGOG.KOEPFFMKOGI + "_" + DKPKAKAEJLO.IMEHFOJFKKB.NCLNHAFKGOG.DIABDOHFGNK + "_" + DKPKAKAEJLO.IMEHFOJFKKB.NCLNHAFKGOG.HKGOGPJKHJK;

	public Dictionary<uint, bool> MANKDFEPHDE => HILAJHPLKMI;

	public List<uint> EANJKHFNKDO => FIHNKBPKFKE;

	public bool JLGCCOPFFEK(uint PAPJDGEPNMB, uint DNDHNGIMBDF = 0u)
	{
		AMMNIFNMFJB CS_0024_003C_003E8__locals4 = new AMMNIFNMFJB();
		CS_0024_003C_003E8__locals4.modData = null;
		if (DNDHNGIMBDF != 0)
		{
			CS_0024_003C_003E8__locals4.modData = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(DNDHNGIMBDF);
		}
		List<PACDLCIAFCK> list = CCKPOPANMPI(PAPJDGEPNMB);
		if (CS_0024_003C_003E8__locals4.modData == null)
		{
			return list.Count > 0;
		}
		return list.Find((PACDLCIAFCK data) => data.LLHOLOLDGHL > CS_0024_003C_003E8__locals4.modData.LLHOLOLDGHL) != null;
	}

	public IOrderedEnumerable<PACDLCIAFCK> OINHNKJAOGC(List<PACDLCIAFCK> MHFAMHJOIEO)
	{
		return MHFAMHJOIEO.OrderByDescending((PACDLCIAFCK d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (uint)(int)/*OpCode not supported: Nop*/;
		}).ThenBy((PACDLCIAFCK d) => (!d.AJNDDJCCPAL) ? 1 : 0).ThenByDescending((PACDLCIAFCK d) => d.JJDBINEHHEK)
			.ThenBy((Func<PACDLCIAFCK, int>)((PACDLCIAFCK DMLAAAJAFLL) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = -9;
				/*Error near IL_0004: Unknown opcode: 0xF7*/;
			}))
			.ThenByDescending((PACDLCIAFCK d) => d.IGMMJGIAPCA)
			.ThenBy((PACDLCIAFCK d) => d.CCHKHABFNNM)
			.ThenByDescending((PACDLCIAFCK d) => d.IHCHOJFOAAJ);
	}

	public ulong MNIEDIFINLO(uint CJJKMPMJOGB)
	{
		AEAAHGCMDNI.TryGetValue(CJJKMPMJOGB, out var value);
		return value;
	}

	public void CGFBPKHFNMK(uint IHCHOJFOAAJ)
	{
		BEPLBKNBEFL bEPLBKNBEFL = new BEPLBKNBEFL();
		bEPLBKNBEFL.ICEEOLKLJJM.Add(IHCHOJFOAAJ);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bEPLBKNBEFL);
	}

	private List<PACDLCIAFCK> JOCIHECLLPB(List<PACDLCIAFCK> CBBMGOBIAKP, int HOIDOONBHGG, bool FDBFDGGMCBG)
	{
		if (FDBFDGGMCBG)
		{
			return HOIDOONBHGG switch
			{
				1 => CBBMGOBIAKP.OrderBy((PACDLCIAFCK d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					return (uint)(int)/*OpCode not supported: Nop*/;
				}).ThenByDescending((PACDLCIAFCK d) => d.JJDBINEHHEK).ThenByDescending((PACDLCIAFCK d) => d.IHCHOJFOAAJ)
					.ToList(), 
				2 => CBBMGOBIAKP.OrderBy((PACDLCIAFCK d) => d.JJDBINEHHEK).ThenByDescending((PACDLCIAFCK d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					return (uint)(int)/*OpCode not supported: Nop*/;
				}).ThenByDescending((PACDLCIAFCK d) => d.IHCHOJFOAAJ)
					.ToList(), 
				_ => CBBMGOBIAKP.OrderBy((PACDLCIAFCK d) => d.IHCHOJFOAAJ).ToList(), 
			};
		}
		return HOIDOONBHGG switch
		{
			1 => CBBMGOBIAKP.OrderByDescending((PACDLCIAFCK d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (uint)(int)/*OpCode not supported: Nop*/;
			}).ThenByDescending((PACDLCIAFCK d) => d.JJDBINEHHEK).ThenByDescending((PACDLCIAFCK d) => d.IHCHOJFOAAJ)
				.ToList(), 
			2 => CBBMGOBIAKP.OrderByDescending((PACDLCIAFCK d) => d.JJDBINEHHEK).ThenByDescending((PACDLCIAFCK d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (uint)(int)/*OpCode not supported: Nop*/;
			}).ThenByDescending((PACDLCIAFCK d) => d.IHCHOJFOAAJ)
				.ToList(), 
			_ => CBBMGOBIAKP.OrderByDescending((PACDLCIAFCK d) => d.IHCHOJFOAAJ).ToList(), 
		};
	}

	public List<PACDLCIAFCK> MJFCICCOCEB()
	{
		return DKOOKJBIEJB.Values.ToList();
	}

	public List<PACDLCIAFCK> CCKPOPANMPI(uint FJNNBGNGFJA = 0u, uint INOOHKKLAAB = 0u, uint MFKPKHGPOCK = 0u)
	{
		if (FJNNBGNGFJA == 0)
		{
			return DKOOKJBIEJB.Values.ToList();
		}
		List<PACDLCIAFCK> list = new List<PACDLCIAFCK>();
		foreach (PACDLCIAFCK value in DKOOKJBIEJB.Values)
		{
			if (value.PAPJDGEPNMB != FJNNBGNGFJA || !DDNAIKGHMKH(MFKPKHGPOCK, value.NJHNENBKMKG.AOILIMPLLND))
			{
				continue;
			}
			if (INOOHKKLAAB != 0)
			{
				if (value.INOOHKKLAAB == INOOHKKLAAB)
				{
					list.Add(value);
				}
			}
			else
			{
				list.Add(value);
			}
		}
		return list;
	}

	public void GHGICAOCJFH(uint MJENHEAPIDA, uint FJNNBGNGFJA = 0u)
	{
		if (FJNNBGNGFJA == 0)
		{
			IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(MJENHEAPIDA);
			if (dataById == null)
			{
				return;
			}
			FJNNBGNGFJA = dataById.NLCEOGLCJCH;
		}
		LCNADMCMLNE.TryGetValue(FJNNBGNGFJA, out var value);
		if (value == null)
		{
			value = new List<KLEILCKNCFO>();
			LCNADMCMLNE.Add(FJNNBGNGFJA, value);
		}
		KLEILCKNCFO item = new KLEILCKNCFO(MJENHEAPIDA);
		if (!value.Contains(item))
		{
			value.Add(item);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		}
	}

	private void BALOCNMOFKL()
	{
		PACDLCIAFCK pACDLCIAFCK = MHIEAHFDHOL(BLHKPBBKOLL);
		DJELGKODPBN.Clear();
		IDAMIMIHMNO.Clear();
		for (int i = 0; i < PJPJILKCMFH.Count; i++)
		{
			ulong eBBDFJIBJKH = PJPJILKCMFH[i];
			List<PPBLPOHELCD> value = pACDLCIAFCK.NEAGCEMNBGG(eBBDFJIBJKH);
			IDAMIMIHMNO.Add(i, value);
			DJELGKODPBN.Add(i);
		}
		DJELGKODPBN.Sort((int ACCGGGPIHAM, int FMDHHEJLPML) =>
		{
			int num = 0;
			int num2 = 0;
			foreach (PPBLPOHELCD item in IDAMIMIHMNO.get_Item(ACCGGGPIHAM))
			{
				num += item.BJCIDJFDBED;
			}
			foreach (PPBLPOHELCD item2 in IDAMIMIHMNO.get_Item(FMDHHEJLPML))
			{
				num2 += item2.BJCIDJFDBED;
			}
			return num2 - num;
		});
	}

	[CompilerGenerated]
	private int BIBKENGNOHH(PACDLCIAFCK DMLAAAJAFLL)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -9;
		/*Error near IL_0004: Unknown opcode: 0xF7*/;
	}

	public bool LKGPEGOBKKA()
	{
		string text = PGCDLFJOLEL.IEHPKLPNECJ(CCDDJNKDDKL);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		return text.Equals(HPFAEJOAABL);
	}

	private void EMMKIODNOAE()
	{
		foreach (PPNGEMIONBK item in LKPKEOCIFAI.LBKKIPIMCOF.GetList())
		{
			foreach (uint item2 in item.BJHIGAPDGBP)
			{
				if (!IIOKANFGCMA(item2) && LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(item2).PLHCMMLOBOE == 2)
				{
					int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI(61u, item2);
					bool flag = Singleton<BJMKLHLNMJL>.Instance.FLKLPEABHJM(61u, item2);
					if ((num == 1) & flag)
					{
						GHGICAOCJFH(item2);
					}
				}
			}
		}
	}

	public RepeatedField<uint> KEAMCDCIGNB(uint LKJJDDCIOML, int MFKPKHGPOCK)
	{
		NAIDBOFOMDK dataById = LKPKEOCIFAI.IMPLHDGFNFE.GetDataById(LKJJDDCIOML);
		if (dataById == null)
		{
			LoggerHelper.Error("配件皮肤--找不到武器类型：" + LKJJDDCIOML);
			return null;
		}
		RepeatedField<uint> repeatedField = dataById.KMDNJCIPCFN(MFKPKHGPOCK + 1);
		if (repeatedField == null)
		{
			LoggerHelper.Error("配件皮肤--找不到槽位数据：" + MFKPKHGPOCK);
			return null;
		}
		RepeatedField<uint> repeatedField2 = new RepeatedField<uint>();
		foreach (uint item in repeatedField)
		{
			PPNGEMIONBK dataById2 = LKPKEOCIFAI.LBKKIPIMCOF.GetDataById(item, ignoreEmpty: true);
			if (dataById2 == null || dataById2.BJHIGAPDGBP.Count <= 0)
			{
				continue;
			}
			foreach (uint item2 in dataById2.BJHIGAPDGBP)
			{
				if (LLNPBEGOLDK(item2))
				{
					repeatedField2.Add(item2);
				}
			}
		}
		return repeatedField2;
	}

	public void HJNAHCMOCFM(ulong OBPCDBEKMAJ, MapField<uint, uint> FOAMILCACNC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FHDEGEELCJE fHDEGEELCJE = new FHDEGEELCJE();
		fHDEGEELCJE.BJHIGAPDGBP = (uint)OBPCDBEKMAJ;
		fHDEGEELCJE.HCHGFJEDAPA.Add(FOAMILCACNC);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fHDEGEELCJE, JJKNCOLEFOO);
	}

	private uint GONGJOLIKAK(uint DHCMOEMPPIF)
	{
		CPGDOJEFKCM dataById = LKPKEOCIFAI.ANNGJBMINIO.GetDataById(DHCMOEMPPIF);
		if (dataById != null && dataById.BJHIGAPDGBP != null && dataById.BJHIGAPDGBP.Length == 1)
		{
			return dataById.BJHIGAPDGBP[0];
		}
		return 0u;
	}

	public void LFEKPGGCLCK(ulong IHCHOJFOAAJ, ulong[] BENLCAGKOJI, Dictionary<uint, uint> FJCKKPPFOEF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GBACCIGFNNN gBACCIGFNNN = new GBACCIGFNNN();
		gBACCIGFNNN.BJHIGAPDGBP = IHCHOJFOAAJ;
		gBACCIGFNNN.FKFHDCDGCHC.Add(BENLCAGKOJI);
		if (FJCKKPPFOEF != null)
		{
			foreach (KeyValuePair<uint, uint> item in FJCKKPPFOEF)
			{
				gBACCIGFNNN.OLDCFFCHHMK[item.Key] = item.Value;
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gBACCIGFNNN, JJKNCOLEFOO);
	}

	private void AFNFGDEDMIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (LCNADMCMLNE == null)
		{
			CFKOCPGDHNJ();
		}
		foreach (uint item in MHDLCIFNMEI)
		{
			if (Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(61u, item))
			{
				GHGICAOCJFH(item);
			}
		}
	}

	public bool DDNAIKGHMKH(uint MFKPKHGPOCK, uint OMDPMFDBGBO)
	{
		if (MFKPKHGPOCK == 0)
		{
			return true;
		}
		return LKPKEOCIFAI.ODIHBEBHHNG.GetDataById(MFKPKHGPOCK).ICMBLMOGINJ.Contains(OMDPMFDBGBO);
	}

	[CompilerGenerated]
	private int MBJNMPMDKJB(PACDLCIAFCK DMLAAAJAFLL)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -9;
		/*Error near IL_0004: Unknown opcode: 0xF7*/;
	}

	public void DLJDKJCEPFP(int JFDBEBMJNEE, Action<int> PJOEPJLIBJB = null)
	{
		OMLEKDPFAPK CS_0024_003C_003E8__locals12 = new OMLEKDPFAPK();
		CS_0024_003C_003E8__locals12.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.cb = PJOEPJLIBJB;
		PKDCIAFCIGH pKDCIAFCIGH = new PKDCIAFCIGH();
		pKDCIAFCIGH.BJHIGAPDGBP = BLHKPBBKOLL;
		pKDCIAFCIGH.IAHAHEIPBPH = CS_0024_003C_003E8__locals12.index;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pKDCIAFCIGH, (int ret) =>
		{
			if (ret.PDGJBGCPCDD())
			{
				if (CS_0024_003C_003E8__locals12.index >= 0)
				{
					PACDLCIAFCK pACDLCIAFCK = CS_0024_003C_003E8__locals12._003C_003E4__this.MHIEAHFDHOL(CS_0024_003C_003E8__locals12._003C_003E4__this.BLHKPBBKOLL);
					pACDLCIAFCK.EELAGPJBHLE.IELALKMFKPN = CS_0024_003C_003E8__locals12._003C_003E4__this.PJPJILKCMFH[CS_0024_003C_003E8__locals12.index];
					pACDLCIAFCK.JCNCLFBEMBI();
					if (pACDLCIAFCK.OHGOENDCKKI != 0L)
					{
						Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(pACDLCIAFCK.OHGOENDCKKI).OAGMBOBOCKF();
					}
					if (pACDLCIAFCK.LODIDHFFFIH != 0L)
					{
						Singleton<JPNCPBHPNLA>.Instance.IBHANFCDNAH((uint)pACDLCIAFCK.LODIDHFFFIH);
					}
				}
				CS_0024_003C_003E8__locals12._003C_003E4__this.BLHKPBBKOLL = 0u;
				CS_0024_003C_003E8__locals12._003C_003E4__this.PJPJILKCMFH = null;
			}
			CS_0024_003C_003E8__locals12.cb?.Invoke(ret);
		});
	}

	private void CMAEEKMEOLO(CPNEGGEMLOC FJIJPJEHALB)
	{
		if (DKOOKJBIEJB.ContainsKey(FJIJPJEHALB.BJHIGAPDGBP))
		{
			PACDLCIAFCK pACDLCIAFCK = MHIEAHFDHOL(FJIJPJEHALB.BJHIGAPDGBP);
			if (pACDLCIAFCK != null)
			{
				Singleton<PCJKIFLOMPO>.Instance.OKMDLABHIKD(pACDLCIAFCK);
			}
			DKOOKJBIEJB.Remove(FJIJPJEHALB.BJHIGAPDGBP);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public void ODLOGGBBEAM(uint CJJKMPMJOGB, ulong EICKOKPLAJM)
	{
		AEAAHGCMDNI.set_Item(CJJKMPMJOGB, EICKOKPLAJM);
	}

	public List<PACDLCIAFCK> KCMEJAIDAGH(int PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			1 => (from x in DKOOKJBIEJB.Values
				select (x) into x
				where x.LLHOLOLDGHL == 3 && x.JJDBINEHHEK <= 1 && x.GOLBJICPKEE == 0
				select x).ToList(), 
			2 => (from x in DKOOKJBIEJB.Values
				select (x) into x
				where x.LLHOLOLDGHL <= 4 && x.JJDBINEHHEK <= 1 && x.GOLBJICPKEE == 0
				select x).ToList(), 
			3 => (from x in DKOOKJBIEJB.Values
				select (x) into x
				where x.LLHOLOLDGHL <= 5 && x.JJDBINEHHEK <= 1 && x.GOLBJICPKEE == 0
				select x).ToList(), 
			_ => DKOOKJBIEJB.Values.ToList(), 
		};
	}

	public List<PACDLCIAFCK> LMLNFOHMNMA(int PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			1 => (from x in DKOOKJBIEJB.Values
				select (x) into x
				where x.LLHOLOLDGHL == 3 && x.JJDBINEHHEK <= 1 && x.GOLBJICPKEE == 0 && !x.OCPCPAPOHFG && x.OHGOENDCKKI == 0
				select x).ToList(), 
			2 => (from x in DKOOKJBIEJB.Values
				select (x) into x
				where x.LLHOLOLDGHL <= 4 && x.JJDBINEHHEK <= 1 && x.GOLBJICPKEE == 0 && !x.OCPCPAPOHFG && x.OHGOENDCKKI == 0
				select x).ToList(), 
			3 => (from x in DKOOKJBIEJB.Values
				select (x) into x
				where x.LLHOLOLDGHL <= 5 && x.JJDBINEHHEK <= 1 && x.GOLBJICPKEE == 0 && !x.OCPCPAPOHFG && x.OHGOENDCKKI == 0
				select x).ToList(), 
			_ => DKOOKJBIEJB.Values.Where((PACDLCIAFCK x) => x.OHGOENDCKKI == 0).ToList(), 
		};
	}

	public void KMBHBIFHJIO(uint MJENHEAPIDA, uint FJNNBGNGFJA = 0u)
	{
		if (FJNNBGNGFJA == 0)
		{
			IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(MJENHEAPIDA);
			if (dataById == null)
			{
				return;
			}
			FJNNBGNGFJA = dataById.NLCEOGLCJCH;
		}
		LCNADMCMLNE.TryGetValue(FJNNBGNGFJA, out var value);
		if (value == null || value.Count == 0)
		{
			return;
		}
		KLEILCKNCFO item = new KLEILCKNCFO(MJENHEAPIDA);
		if (value.Contains(item))
		{
			value.Remove(item);
			switch (item.IHPBNEOJMPF.PLHCMMLOBOE)
			{
			case 1u:
				MHDLCIFNMEI.Remove(item.IHPBNEOJMPF.IHCHOJFOAAJ);
				break;
			case 3u:
				MCPJEBKJOAI.Remove(item.IHPBNEOJMPF.FABHGKBLCDP);
				break;
			}
			PGCDLFJOLEL.JLMFMPLFJFL("WeaponPartSkinKey" + MJENHEAPIDA, 1);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		}
		if (value.Count == 0)
		{
			LCNADMCMLNE.Remove(FJNNBGNGFJA);
		}
	}

	public void PIEHBJDEJFE(ulong IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PLDGHBELIGM pLDGHBELIGM = new PLDGHBELIGM();
		pLDGHBELIGM.BJHIGAPDGBP = (uint)IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pLDGHBELIGM, JJKNCOLEFOO);
	}

	public string NEBCFBKFAMP(uint KIPOHAKKNKN)
	{
		List<uint> list = LGFDDHMMOCK(KIPOHAKKNKN);
		if (list == null || list.Count <= 0)
		{
			return "";
		}
		string text = "";
		string text2 = HOMJKCMHFCE.OEFJKLGKDEC(108110);
		for (int i = 0; i < list.Count; i++)
		{
			uint num = list.get_Item(i);
			NAIDBOFOMDK dataById = LKPKEOCIFAI.IMPLHDGFNFE.GetDataById(num);
			text = ((i != 0) ? (text + text2 + JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM)) : (text + JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM)));
		}
		return text;
	}

	private void JIJBDLAPBKG(GNENLJNGAEO FJIJPJEHALB)
	{
		if (DKOOKJBIEJB == null)
		{
			DKOOKJBIEJB = new Dictionary<ulong, PACDLCIAFCK>();
		}
		foreach (KJJMGKGAOAK item in FJIJPJEHALB.JDHPLLHFJOB)
		{
			if (!DKOOKJBIEJB.ContainsKey(item.BJHIGAPDGBP))
			{
				DKOOKJBIEJB.Add(item.BJHIGAPDGBP, new PACDLCIAFCK(item));
			}
		}
		CFKOCPGDHNJ();
		foreach (KeyValuePair<uint, uint> item2 in FJIJPJEHALB.AOAACCJIGPG)
		{
			AEAAHGCMDNI.Add(item2.Key, item2.Value);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public bool LPMOCCMIBCC(uint PAPJDGEPNMB, uint DNDHNGIMBDF = 0u, uint MFKPKHGPOCK = 0u, ulong EICKOKPLAJM = 0uL)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.WeaponModBelong))
		{
			return false;
		}
		return EBJAOMDGFKF(PAPJDGEPNMB, DNDHNGIMBDF, MFKPKHGPOCK, EICKOKPLAJM);
	}

	public List<PACDLCIAFCK> GAJLDDMIJKG(uint DHPNLCAPGJI = 0u, uint INOOHKKLAAB = 0u, int HOIDOONBHGG = 0, bool FDBFDGGMCBG = true)
	{
		if (DHPNLCAPGJI == 0 && INOOHKKLAAB == 0)
		{
			return JOCIHECLLPB(DKOOKJBIEJB.Values.ToList(), HOIDOONBHGG, FDBFDGGMCBG);
		}
		List<PACDLCIAFCK> list = new List<PACDLCIAFCK>();
		if (DHPNLCAPGJI == 0)
		{
			foreach (PACDLCIAFCK value in DKOOKJBIEJB.Values)
			{
				if (value.INOOHKKLAAB == INOOHKKLAAB)
				{
					list.Add(value);
				}
			}
			return JOCIHECLLPB(list, HOIDOONBHGG, FDBFDGGMCBG);
		}
		if (INOOHKKLAAB == 0)
		{
			foreach (PACDLCIAFCK value2 in DKOOKJBIEJB.Values)
			{
				if (value2.DBJAPJGPCKD == DHPNLCAPGJI)
				{
					list.Add(value2);
				}
			}
			return JOCIHECLLPB(list, HOIDOONBHGG, FDBFDGGMCBG);
		}
		foreach (PACDLCIAFCK value3 in DKOOKJBIEJB.Values)
		{
			if (value3.DBJAPJGPCKD == DHPNLCAPGJI && value3.INOOHKKLAAB == INOOHKKLAAB)
			{
				list.Add(value3);
			}
		}
		return JOCIHECLLPB(list, HOIDOONBHGG, FDBFDGGMCBG);
	}

	private void ICBNEEPNDPP(KHAAIGFBHJM BPNAMLNEDMJ)
	{
		BLHKPBBKOLL = BPNAMLNEDMJ.BJHIGAPDGBP;
		PJPJILKCMFH = BPNAMLNEDMJ.JGDNLJIIALN;
		BALOCNMOFKL();
	}

	private void MLPIHOCICJE()
	{
		LCNADMCMLNE = new Dictionary<uint, List<KLEILCKNCFO>>();
		MHDLCIFNMEI = new List<uint>();
		MCPJEBKJOAI = new Dictionary<uint, uint>();
		foreach (PPNGEMIONBK item in LKPKEOCIFAI.LBKKIPIMCOF.GetList())
		{
			foreach (uint item2 in item.BJHIGAPDGBP)
			{
				if (!IIOKANFGCMA(item2))
				{
					IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(item2);
					switch (dataById.PLHCMMLOBOE)
					{
					case 1u:
						MHDLCIFNMEI.Add(dataById.IHCHOJFOAAJ);
						break;
					case 3u:
						MCPJEBKJOAI.Add(dataById.FABHGKBLCDP, dataById.IHCHOJFOAAJ);
						break;
					}
				}
			}
		}
	}

	public List<uint> LGFDDHMMOCK(uint KIPOHAKKNKN)
	{
		if (KFAHADGGDOI.Count == 0)
		{
			OLEBBAJNENC();
		}
		if (KFAHADGGDOI.TryGetValue(KIPOHAKKNKN, out var value))
		{
			return value;
		}
		return new List<uint>();
	}

	private void NNBJIJDDDEF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AFNFGDEDMIL(null);
		EMMKIODNOAE();
	}

	private void PLMALCJMDNG(ENGEJAPCHAN FJIJPJEHALB)
	{
		if (!DKOOKJBIEJB.ContainsKey(FJIJPJEHALB.BJHIGAPDGBP))
		{
			LoggerHelper.Error("服务器返回[移除]了一个不存在/未存储的武器！ id = " + FJIJPJEHALB.BJHIGAPDGBP);
			return;
		}
		PACDLCIAFCK pACDLCIAFCK = null;
		PACDLCIAFCK pACDLCIAFCK2 = DKOOKJBIEJB.get_Item((ulong)FJIJPJEHALB.BJHIGAPDGBP);
		if (FJIJPJEHALB.ODCFGINCCNG != null)
		{
			pACDLCIAFCK = new PACDLCIAFCK(FJIJPJEHALB.ODCFGINCCNG);
			pACDLCIAFCK.ANHBOOFBFNA(pACDLCIAFCK2);
			DKOOKJBIEJB.set_Item((ulong)FJIJPJEHALB.BJHIGAPDGBP, pACDLCIAFCK);
			if (pACDLCIAFCK2.OHGOENDCKKI != 0L)
			{
				Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(pACDLCIAFCK2.OHGOENDCKKI).OAGMBOBOCKF();
			}
			if (pACDLCIAFCK2.LODIDHFFFIH != 0L)
			{
				Singleton<JPNCPBHPNLA>.Instance.IBHANFCDNAH((uint)pACDLCIAFCK2.LODIDHFFFIH);
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public void CFKOCPGDHNJ()
	{
		if (LHJNKBAHGDC)
		{
			return;
		}
		HILAJHPLKMI = new Dictionary<uint, bool>();
		FIHNKBPKFKE = new List<uint>();
		List<PPNGEMIONBK> list = LKPKEOCIFAI.LBKKIPIMCOF.GetList();
		List<IPLKCKKPEBM> list2 = new List<IPLKCKKPEBM>();
		foreach (PPNGEMIONBK item in list)
		{
			foreach (uint item2 in item.BJHIGAPDGBP)
			{
				HILAJHPLKMI.Add(item2, value: false);
				IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(item2);
				if (dataById != null)
				{
					list2.Add(dataById);
				}
			}
		}
		foreach (IPLKCKKPEBM item3 in ((IEnumerable<IPLKCKKPEBM>)list2).OrderBy((Func<IPLKCKKPEBM, uint>)((IPLKCKKPEBM o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xEE*/;
		})))
		{
			EANJKHFNKDO.Add(item3.IHCHOJFOAAJ);
		}
		LHJNKBAHGDC = true;
		MLPIHOCICJE();
	}

	public void KMIIKDAHFJB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AEAAHGCMDNI.Clear();
		LHHKDKBEADH dKMPBDOFJNA = new LHHKDKBEADH();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool NHGLKBABAFI(IPLKCKKPEBM IFEGHHBJAIH)
	{
		if (!CCLIEPEBJPB.KGAPDNJNAKC)
		{
			return false;
		}
		if (!CCLIEPEBJPB.JPEPBGGBHNB)
		{
			return false;
		}
		if (PGCDLFJOLEL.OOCOIBFDPPE("WeaponPartSkinKey" + IFEGHHBJAIH.IHCHOJFOAAJ) == 1)
		{
			return false;
		}
		LCNADMCMLNE.TryGetValue(IFEGHHBJAIH.PAPJDGEPNMB, out var value);
		if (value == null || value.Count == 0)
		{
			return false;
		}
		KLEILCKNCFO item = new KLEILCKNCFO(IFEGHHBJAIH);
		return value.Contains(item);
	}

	public uint NLMFJAOFKBL(uint AHPPNIDKGOI)
	{
		if (KABBAPECNCL.TryGetValue(AHPPNIDKGOI, out var value))
		{
			return value;
		}
		uint num = GONGJOLIKAK(AHPPNIDKGOI);
		KABBAPECNCL.Add(AHPPNIDKGOI, num);
		return num;
	}

	private int FIPAFKAGMEG(PACDLCIAFCK DMLAAAJAFLL)
	{
		int num = 0;
		if (DMLAAAJAFLL.DBJAPJGPCKD == 0)
		{
			return int.MaxValue;
		}
		if (DMLAAAJAFLL.KEEKFHNNPDB)
		{
			num -= 100000;
		}
		for (int i = 0; i < DMLAAAJAFLL.NPFPOGHDAFD.Count; i++)
		{
			PPBLPOHELCD pPBLPOHELCD = DMLAAAJAFLL.NPFPOGHDAFD.get_Item(i);
			num -= pPBLPOHELCD.BJCIDJFDBED;
		}
		return num;
	}

	public void ABPBKIKLJON(ulong IHCHOJFOAAJ, bool JBHGONLKJKI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KMAIBEMBAFB kMAIBEMBAFB = new KMAIBEMBAFB();
		kMAIBEMBAFB.HFNNJAGIJCD = (uint)IHCHOJFOAAJ;
		kMAIBEMBAFB.LIGIJGDIBIE = JBHGONLKJKI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kMAIBEMBAFB, JJKNCOLEFOO);
	}

	private void LGHPENLLAHA(OKHAEIAAILP FJIJPJEHALB)
	{
	}

	public List<PACDLCIAFCK> GBCFMICIJDE(List<PACDLCIAFCK> MHFAMHJOIEO, uint PDLIENDEEFD = 0u)
	{
		JPGMPBDEMOF CS_0024_003C_003E8__locals5 = new JPGMPBDEMOF();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.modPowerDataId = PDLIENDEEFD;
		if (CS_0024_003C_003E8__locals5.modPowerDataId == 0)
		{
			return BOAGIFNEPBF(MHFAMHJOIEO);
		}
		return MHFAMHJOIEO.OrderByDescending((PACDLCIAFCK d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (uint)(int)/*OpCode not supported: Nop*/;
		}).ThenBy((PACDLCIAFCK d) => (!d.AJNDDJCCPAL) ? 1 : 0).ThenBy((PACDLCIAFCK data) => CS_0024_003C_003E8__locals5._003C_003E4__this.FIPAFKAGMEG(data))
			.ThenBy((PACDLCIAFCK d) =>
			{
				if (d.CDLJAPOLIKM == null)
				{
					return int.MaxValue;
				}
				return (d.CDLJAPOLIKM.IHCHOJFOAAJ == CS_0024_003C_003E8__locals5.modPowerDataId) ? (-1) : 0;
			})
			.ThenByDescending((PACDLCIAFCK d) => d.JJDBINEHHEK)
			.ThenByDescending((PACDLCIAFCK d) => d.IGMMJGIAPCA)
			.ThenBy((PACDLCIAFCK d) => d.CCHKHABFNNM)
			.ThenByDescending((PACDLCIAFCK d) => d.IHCHOJFOAAJ)
			.ToList();
	}

	public void MFNJKCMFMKL()
	{
		PGCDLFJOLEL.IAJOODHADFC(CCDDJNKDDKL, HPFAEJOAABL);
	}

	public void NAJAAOJBMPI(ulong IHCHOJFOAAJ, ulong[] BENLCAGKOJI, Dictionary<uint, uint> FJCKKPPFOEF, uint HOEOJNDCLNA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HKMGIEMCJNA hKMGIEMCJNA = new HKMGIEMCJNA();
		hKMGIEMCJNA.BJHIGAPDGBP = (uint)IHCHOJFOAAJ;
		hKMGIEMCJNA.FKFHDCDGCHC.Clear();
		foreach (ulong num in BENLCAGKOJI)
		{
			hKMGIEMCJNA.FKFHDCDGCHC.Add((uint)num);
		}
		hKMGIEMCJNA.GGMMCNGHAFF = HOEOJNDCLNA;
		if (FJCKKPPFOEF != null)
		{
			foreach (KeyValuePair<uint, uint> item in FJCKKPPFOEF)
			{
				hKMGIEMCJNA.OLDCFFCHHMK[item.Key] = item.Value;
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hKMGIEMCJNA, JJKNCOLEFOO);
	}

	public void OLEBBAJNENC()
	{
		if (KFAHADGGDOI.Count > 0)
		{
			return;
		}
		foreach (NAIDBOFOMDK item in LKPKEOCIFAI.IMPLHDGFNFE.GetList())
		{
			foreach (uint item2 in item.NPKGMDGMIDK)
			{
				RepeatedField<uint> repeatedField = item.KMDNJCIPCFN((int)item2);
				if (repeatedField.Length <= 0)
				{
					continue;
				}
				foreach (uint item3 in repeatedField)
				{
					if (!KFAHADGGDOI.ContainsKey(item3))
					{
						List<uint> list = new List<uint>();
						list.Add(item.LKKDKMMMOKM);
						KFAHADGGDOI.Add(item3, list);
					}
					else
					{
						KFAHADGGDOI.get_Item(item3).Add(item.LKKDKMMMOKM);
					}
				}
			}
		}
	}

	private void KBGJBHAEJHI(MEOGMJIOEFA FJIJPJEHALB)
	{
	}

	public void KJPAMNFHMNJ(uint KOKKEMABOMA)
	{
		if (MCPJEBKJOAI == null)
		{
			CFKOCPGDHNJ();
		}
		MCPJEBKJOAI.TryGetValue(KOKKEMABOMA, out var value);
		if (value != 0)
		{
			GHGICAOCJFH(value);
		}
	}

	public void DIJLMCLMPBG(ulong IHCHOJFOAAJ, ulong EICKOKPLAJM, uint LIIAEDJDEMG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FKMOMJNNCJM fKMOMJNNCJM = new FKMOMJNNCJM();
		fKMOMJNNCJM.PEKKELHLIHP = (uint)IHCHOJFOAAJ;
		fKMOMJNNCJM.HOHEFNPLCLH = (uint)EICKOKPLAJM;
		fKMOMJNNCJM.DMNFLGOJGPC = LIIAEDJDEMG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fKMOMJNNCJM, JJKNCOLEFOO);
	}

	public void ILFPJCEHFDK(ulong IMBDBDFDNLH)
	{
		CCDMBFOODEH = IMBDBDFDNLH;
	}

	public void KCPCLICGEJG()
	{
		HILAJHPLKMI = null;
		FIHNKBPKFKE = null;
		LCNADMCMLNE = null;
		MHDLCIFNMEI = null;
		MCPJEBKJOAI = null;
		LHJNKBAHGDC = false;
	}

	public PACDLCIAFCK MHIEAHFDHOL(ulong IHCHOJFOAAJ)
	{
		PACDLCIAFCK value = null;
		if (DKOOKJBIEJB.TryGetValue(IHCHOJFOAAJ, out value))
		{
			return value;
		}
		return null;
	}

	public void OAAGPEHBHAK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(5008u, NNBJIJDDDEF);
	}

	public List<PACDLCIAFCK> OJPNLNGGBOF(List<PACDLCIAFCK> MHFAMHJOIEO)
	{
		return (from d in MHFAMHJOIEO
			orderby d.IHCHOJFOAAJ descending, d.JJDBINEHHEK descending
			select d).ThenByDescending((PACDLCIAFCK d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (uint)(int)/*OpCode not supported: Nop*/;
		}).ThenBy((PACDLCIAFCK d) => (!d.AJNDDJCCPAL) ? 1 : 0).ThenBy((Func<PACDLCIAFCK, int>)((PACDLCIAFCK DMLAAAJAFLL) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = -9;
			/*Error near IL_0004: Unknown opcode: 0xF7*/;
		}))
			.ThenByDescending((PACDLCIAFCK d) => d.IGMMJGIAPCA)
			.ThenBy((PACDLCIAFCK d) => d.CCHKHABFNNM)
			.ToList();
	}

	private void LCIFDAPAPIC(JPLOHJABAFN FJIJPJEHALB)
	{
		PACDLCIAFCK pACDLCIAFCK = MHIEAHFDHOL(FJIJPJEHALB.PEKKELHLIHP);
		CCLIEPEBJPB cCLIEPEBJPB;
		if (FJIJPJEHALB.HOHEFNPLCLH == 0)
		{
			cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(pACDLCIAFCK.OHGOENDCKKI);
			if (cCLIEPEBJPB != null && FJIJPJEHALB.DMNFLGOJGPC != 0)
			{
				cCLIEPEBJPB.OAGMBOBOCKF((int)FJIJPJEHALB.DMNFLGOJGPC, null, FJIJPJEHALB.PEKKELHLIHP);
				cCLIEPEBJPB.PCIOINLKLOB(DEGIKJNDPNE: true);
				Singleton<JPNCPBHPNLA>.Instance.IBHANFCDNAH((uint)cCLIEPEBJPB.KOPEKKOAHAD);
			}
		}
		else
		{
			cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(FJIJPJEHALB.HOHEFNPLCLH);
			if (cCLIEPEBJPB != null && FJIJPJEHALB.DMNFLGOJGPC != 0)
			{
				cCLIEPEBJPB.OAGMBOBOCKF((int)FJIJPJEHALB.DMNFLGOJGPC, pACDLCIAFCK, FJIJPJEHALB.PEKKELHLIHP);
				cCLIEPEBJPB.PCIOINLKLOB(DEGIKJNDPNE: true);
				Singleton<JPNCPBHPNLA>.Instance.IBHANFCDNAH((uint)cCLIEPEBJPB.KOPEKKOAHAD);
			}
		}
		pACDLCIAFCK.OHGOENDCKKI = FJIJPJEHALB.HOHEFNPLCLH;
		ODLOGGBBEAM(FJIJPJEHALB.PEKKELHLIHP, FJIJPJEHALB.HOHEFNPLCLH);
		long num = Singleton<KPAPOJAFCEN>.Instance.AOGLCINKCFP;
		KIBBHKACAFD kIBBHKACAFD = Singleton<KPAPOJAFCEN>.Instance.HAFOJLFGHPJ;
		if (num != 0L && kIBBHKACAFD != null)
		{
			if (cCLIEPEBJPB != null && cCLIEPEBJPB.KOPEKKOAHAD != 0L)
			{
				if (num == cCLIEPEBJPB.KOPEKKOAHAD)
				{
					EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
					if (eOICOPLMKAL != null && !eOICOPLMKAL.AFJBHENALFN)
					{
						kIBBHKACAFD.PFLFKMFFHJP(eOICOPLMKAL.HOHEFNPLCLH, null, AGMBJAFGOMF: true);
					}
				}
				else
				{
					EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(cCLIEPEBJPB.KOPEKKOAHAD);
					if (eOICOPLMKAL2 != null && !eOICOPLMKAL2.AFJBHENALFN)
					{
						uint jACONMNICNN = eOICOPLMKAL2.BOHJCMEPBHO;
						Singleton<KPAPOJAFCEN>.Instance.JHGFMNEAILO((uint)eOICOPLMKAL2.CMJCEJMNODO, jACONMNICNN)?.PFLFKMFFHJP(eOICOPLMKAL2.HOHEFNPLCLH, null, AGMBJAFGOMF: true);
					}
				}
			}
		}
		else if (FJIJPJEHALB.HOHEFNPLCLH != 0)
		{
			Singleton<KPAPOJAFCEN>.Instance.FJOFADIHJPL(FJIJPJEHALB.HOHEFNPLCLH);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public List<PACDLCIAFCK> HPOFIPHPHCM(ulong CJJKMPMJOGB, uint PAPJDGEPNMB = 0u)
	{
		List<PACDLCIAFCK> list = DKOOKJBIEJB.Values.ToList();
		if (CJJKMPMJOGB != 0L)
		{
			List<PACDLCIAFCK> list2 = new List<PACDLCIAFCK>();
			{
				foreach (PACDLCIAFCK item in list)
				{
					if (item.CPGJMDCNAEA && item.IHCHOJFOAAJ != CJJKMPMJOGB && (PAPJDGEPNMB == 0 || item.PLHAIPPGEFE == PAPJDGEPNMB))
					{
						list2.Add(item);
					}
				}
				return list2;
			}
		}
		JOCIHECLLPB(list, 1, FDBFDGGMCBG: true);
		return list;
	}

	private bool IIOKANFGCMA(uint LCNCFIPHIMH)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("WeaponPartSkinKey" + LCNCFIPHIMH) == 1;
	}

	private void FLOPGMDDKOA(OLFHNJCPGIG FJIJPJEHALB)
	{
		if (!DKOOKJBIEJB.ContainsKey(FJIJPJEHALB.BJHIGAPDGBP))
		{
			LoggerHelper.Error("服务器返回[移除]了一个不存在/未存储的武器！ id = " + FJIJPJEHALB.BJHIGAPDGBP);
			return;
		}
		PACDLCIAFCK pACDLCIAFCK = DKOOKJBIEJB.get_Item(FJIJPJEHALB.BJHIGAPDGBP);
		pACDLCIAFCK.GOLBJICPKEE = FJIJPJEHALB.LDGIGHCJCIM;
		pACDLCIAFCK.JJDBINEHHEK = FJIJPJEHALB.CBLHHMLLKCE;
		pACDLCIAFCK.LKHDAAFABBO();
		if (pACDLCIAFCK.OHGOENDCKKI != 0L)
		{
			Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(pACDLCIAFCK.OHGOENDCKKI).OAGMBOBOCKF();
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GNENLJNGAEO>(AFKDMDMGOAJ.MsgScGunWeaponMods, JIJBDLAPBKG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PAFDFOEJFGI>(AFKDMDMGOAJ.MsgScNewGunWeaponMod, CNPNANBGKOH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CPNEGGEMLOC>(AFKDMDMGOAJ.MsgScRemoveGunWeaponMod, CMAEEKMEOLO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LNNNDNEHAIN>(AFKDMDMGOAJ.MsgScGunWeaponModLockUnlock, AHECKECHLPD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JPLOHJABAFN>(AFKDMDMGOAJ.MsgScGunWeaponModBelong, LCIFDAPAPIC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CJADANOABHP>(AFKDMDMGOAJ.MsgScGunWeaponModAffix, CIAFANAFDLM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OLFHNJCPGIG>(AFKDMDMGOAJ.MsgScGunWeaponModLvUp, FLOPGMDDKOA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ENGEJAPCHAN>(AFKDMDMGOAJ.MsgScGunWeaponModPolarization, PLMALCJMDNG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IHDFJGIDKDC>(AFKDMDMGOAJ.MsgScGunWeaponModDismantle, IPOIHDAFCCI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KGJBOGDLOIN>(AFKDMDMGOAJ.MsgScUnlockGunWeaponModSkin, EECHOHFGKNF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EDPDPIAKCIB>(AFKDMDMGOAJ.MsgScReplaceGunWeaponModSkin, ADONAGPMILG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MEOGMJIOEFA>(AFKDMDMGOAJ.MsgScBuyGunWeaponModSkin, KBGJBHAEJHI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OKHAEIAAILP>(AFKDMDMGOAJ.MsgScWeaponModPolarityRollBack, LGHPENLLAHA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DCPKOOIEEIC>(AFKDMDMGOAJ.MsgScWeaponModAdvanceEnhance, GJEJBPOIEMO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KHAAIGFBHJM>(AFKDMDMGOAJ.MsgScGunWeaponModContinuouslyPolarization, ICBNEEPNDPP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ILGHKPFCAMF>(AFKDMDMGOAJ.MsgScGunWeaponModGetContinuouslyPolarization, EDLAMAMIHNF);
		APFIPAIBLPG();
	}

	public int JDKLMKLBJEG(uint CBJNDIILHBB = 0u, uint INOOHKKLAAB = 0u)
	{
		return CCKPOPANMPI(CBJNDIILHBB, INOOHKKLAAB).Count;
	}

	private void EDLAMAMIHNF(ILGHKPFCAMF BPNAMLNEDMJ)
	{
		BLHKPBBKOLL = BPNAMLNEDMJ.FJHHPKMCPOF.KEEJGEGMCIC;
		PJPJILKCMFH = BPNAMLNEDMJ.FJHHPKMCPOF.JGDNLJIIALN;
		BALOCNMOFKL();
	}

	public bool LLNPBEGOLDK(uint PHCCACPDAPO)
	{
		if (PHCCACPDAPO == 0)
		{
			return false;
		}
		IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(PHCCACPDAPO);
		if (dataById == null)
		{
			return false;
		}
		return HOMJKCMHFCE.LCKCNCHCODK(PHCCACPDAPO, HOMJKCMHFCE.AMIMOHLAOML.WeaponModSkin);
	}

	public void HIEEPMPIBJD()
	{
		DKOOKJBIEJB.Clear();
		BLHKPBBKOLL = 0u;
		KCPCLICGEJG();
	}

	public int ODPJBIDPBPG()
	{
		return DKOOKJBIEJB.Count;
	}

	private void GJEJBPOIEMO(DCPKOOIEEIC FJIJPJEHALB)
	{
		AMDBIKOOPOA(FJIJPJEHALB.ODCFGINCCNG);
	}

	private void EECHOHFGKNF(KGJBOGDLOIN BPNAMLNEDMJ)
	{
	}

	public uint IHLLGOMCGOJ(uint BDKKCKPMKND)
	{
		BKJPKCHIDKA dataById = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(BDKKCKPMKND);
		KOJGIONEDJJ dataById2 = LKPKEOCIFAI.KNBKFEHBNCA.GetDataById(dataById.OCKCHDNPAEP);
		return LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(dataById2.PAPJDGEPNMB)?.PBBPAJAPJJL ?? 0;
	}

	private void IPOIHDAFCCI(IHDFJGIDKDC FJIJPJEHALB)
	{
		foreach (ulong item in FJIJPJEHALB.AILLJFKNAEJ)
		{
			if (DKOOKJBIEJB.ContainsKey(item))
			{
				DKOOKJBIEJB.Remove(item);
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public ulong LBOBAGPFNHF()
	{
		return CCDMBFOODEH;
	}

	public bool EBJAOMDGFKF(uint PAPJDGEPNMB, uint DNDHNGIMBDF = 0u, uint MFKPKHGPOCK = 0u, ulong EICKOKPLAJM = 0uL)
	{
		BKJPKCHIDKA bKJPKCHIDKA = null;
		if (DNDHNGIMBDF != 0)
		{
			bKJPKCHIDKA = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(DNDHNGIMBDF);
		}
		List<PACDLCIAFCK> list = CCKPOPANMPI(PAPJDGEPNMB, 0u, MFKPKHGPOCK);
		PACDLCIAFCK pACDLCIAFCK = null;
		if (bKJPKCHIDKA == null)
		{
			foreach (PACDLCIAFCK item in list)
			{
				if (item.OHGOENDCKKI == 0L && DDNAIKGHMKH(MFKPKHGPOCK, item.NJHNENBKMKG.AOILIMPLLND))
				{
					pACDLCIAFCK = item;
					break;
				}
			}
			if (list.Count > 0)
			{
				return pACDLCIAFCK != null;
			}
			return false;
		}
		foreach (PACDLCIAFCK item2 in list)
		{
			if (item2.LLHOLOLDGHL > bKJPKCHIDKA.LLHOLOLDGHL && item2.OHGOENDCKKI == 0L && DDNAIKGHMKH(MFKPKHGPOCK, item2.NJHNENBKMKG.AOILIMPLLND))
			{
				pACDLCIAFCK = item2;
				break;
			}
		}
		return pACDLCIAFCK != null;
	}

	public void APFIPAIBLPG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(5008u, NNBJIJDDDEF);
	}

	public void CMHFJEIFNAH(uint JCLIANGLPBP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PGIHHAJGMCM pGIHHAJGMCM = new PGIHHAJGMCM();
		pGIHHAJGMCM.PPELAJBDGDG = JCLIANGLPBP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pGIHHAJGMCM, JJKNCOLEFOO);
	}

	public bool NFKLLGDFAPH(uint EHIPLEEDKKK)
	{
		if (!CCLIEPEBJPB.KGAPDNJNAKC)
		{
			return false;
		}
		if (!CCLIEPEBJPB.JPEPBGGBHNB)
		{
			return false;
		}
		if (LCNADMCMLNE == null)
		{
			CFKOCPGDHNJ();
		}
		LCNADMCMLNE.TryGetValue(EHIPLEEDKKK, out var value);
		if (value != null)
		{
			return value.Count > 0;
		}
		return false;
	}

	private void AHECKECHLPD(LNNNDNEHAIN FJIJPJEHALB)
	{
		if (DKOOKJBIEJB.ContainsKey(FJIJPJEHALB.BJHIGAPDGBP))
		{
			PACDLCIAFCK pACDLCIAFCK = DKOOKJBIEJB.get_Item((ulong)FJIJPJEHALB.BJHIGAPDGBP);
			pACDLCIAFCK.OCPCPAPOHFG = FJIJPJEHALB.AEKKIFDNCHB;
			Singleton<PCJKIFLOMPO>.Instance.AHECKECHLPD(pACDLCIAFCK);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(FJIJPJEHALB.AEKKIFDNCHB ? 102272 : 102273));
			Singleton<MessageSystemEx>.Instance.SendMessage(29022u, null, FJIJPJEHALB.BJHIGAPDGBP);
		}
	}

	public bool EPIKBPIPEIB(uint JCLIANGLPBP)
	{
		bool result = false;
		IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(JCLIANGLPBP);
		if (LCNADMCMLNE.TryGetValue(dataById.PAPJDGEPNMB, out var value))
		{
			KLEILCKNCFO item = new KLEILCKNCFO(JCLIANGLPBP);
			result = value.Contains(item);
		}
		return result;
	}

	public void CNCGJPDCGCC(ulong EICKOKPLAJM, uint JCLIANGLPBP, uint MFKPKHGPOCK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MIGDDGPCIKC mIGDDGPCIKC = new MIGDDGPCIKC();
		mIGDDGPCIKC.BJHIGAPDGBP = (uint)EICKOKPLAJM;
		mIGDDGPCIKC.PPELAJBDGDG = JCLIANGLPBP;
		mIGDDGPCIKC.DCPIPPLDOFG = MFKPKHGPOCK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mIGDDGPCIKC, JJKNCOLEFOO);
	}

	public List<PACDLCIAFCK> BOAGIFNEPBF(List<PACDLCIAFCK> MHFAMHJOIEO)
	{
		return OINHNKJAOGC(MHFAMHJOIEO).ToList();
	}

	private void CIAFANAFDLM(CJADANOABHP FJIJPJEHALB)
	{
		MHIEAHFDHOL(FJIJPJEHALB.BJHIGAPDGBP);
	}

	[CompilerGenerated]
	private int NNGCIINIFKO(int ACCGGGPIHAM, int FMDHHEJLPML)
	{
		int num = 0;
		int num2 = 0;
		foreach (PPBLPOHELCD item in IDAMIMIHMNO.get_Item(ACCGGGPIHAM))
		{
			num += item.BJCIDJFDBED;
		}
		foreach (PPBLPOHELCD item2 in IDAMIMIHMNO.get_Item(FMDHHEJLPML))
		{
			num2 += item2.BJCIDJFDBED;
		}
		return num2 - num;
	}

	private void ADONAGPMILG(EDPDPIAKCIB FJIJPJEHALB)
	{
		CCLIEPEBJPB cCLIEPEBJPB = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(FJIJPJEHALB.BJHIGAPDGBP);
		if (cCLIEPEBJPB == null)
		{
			LoggerHelper.Error("替换了不存在的配件皮肤，武器id：" + FJIJPJEHALB.BJHIGAPDGBP);
			return;
		}
		cCLIEPEBJPB.FGECBLIGOAH(FJIJPJEHALB.DCPIPPLDOFG, FJIJPJEHALB.PPELAJBDGDG);
		cCLIEPEBJPB.NDIFJBIDMCL();
		Singleton<KOBBPNOHLFJ>.Instance.OFFOOCNNIHG(cCLIEPEBJPB.IHCHOJFOAAJ);
	}

	private void CNPNANBGKOH(PAFDFOEJFGI FJIJPJEHALB)
	{
		PACDLCIAFCK pACDLCIAFCK;
		if (DKOOKJBIEJB.ContainsKey(FJIJPJEHALB.ODCFGINCCNG.BJHIGAPDGBP))
		{
			PACDLCIAFCK jJMOIGJDDKD = DKOOKJBIEJB.get_Item((ulong)FJIJPJEHALB.ODCFGINCCNG.BJHIGAPDGBP);
			Singleton<PCJKIFLOMPO>.Instance.OKMDLABHIKD(jJMOIGJDDKD);
			pACDLCIAFCK = new PACDLCIAFCK(FJIJPJEHALB.ODCFGINCCNG);
			DKOOKJBIEJB.set_Item((ulong)FJIJPJEHALB.ODCFGINCCNG.BJHIGAPDGBP, pACDLCIAFCK);
		}
		else
		{
			pACDLCIAFCK = new PACDLCIAFCK(FJIJPJEHALB.ODCFGINCCNG);
			DKOOKJBIEJB.Add(FJIJPJEHALB.ODCFGINCCNG.BJHIGAPDGBP, pACDLCIAFCK);
		}
		Singleton<PCJKIFLOMPO>.Instance.NCOHGBMDMPJ(pACDLCIAFCK);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	private void AMDBIKOOPOA(KJJMGKGAOAK KCIOKFCLJMJ)
	{
		if (KCIOKFCLJMJ == null)
		{
			return;
		}
		PACDLCIAFCK pACDLCIAFCK = MHIEAHFDHOL(KCIOKFCLJMJ.BJHIGAPDGBP);
		if (pACDLCIAFCK != null)
		{
			PACDLCIAFCK pACDLCIAFCK2 = null;
			PACDLCIAFCK pACDLCIAFCK3 = pACDLCIAFCK;
			pACDLCIAFCK2 = new PACDLCIAFCK(KCIOKFCLJMJ);
			PACDLCIAFCK oBKBCOOHGPJ = new PACDLCIAFCK(pACDLCIAFCK3.EELAGPJBHLE);
			pACDLCIAFCK2.ANHBOOFBFNA(oBKBCOOHGPJ);
			DKOOKJBIEJB.set_Item((ulong)KCIOKFCLJMJ.BJHIGAPDGBP, pACDLCIAFCK2);
			if (pACDLCIAFCK3.OHGOENDCKKI != 0L)
			{
				Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(pACDLCIAFCK3.OHGOENDCKKI).OAGMBOBOCKF();
			}
			if (pACDLCIAFCK3.LODIDHFFFIH != 0L)
			{
				Singleton<JPNCPBHPNLA>.Instance.IBHANFCDNAH((uint)pACDLCIAFCK3.LODIDHFFFIH);
			}
		}
	}

	public void KFKINBLDMBA(ulong NJNPFMFJJCP, uint JCLIANGLPBP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JEACEJLOJEB jEACEJLOJEB = new JEACEJLOJEB();
		jEACEJLOJEB.PPELAJBDGDG = JCLIANGLPBP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jEACEJLOJEB, JJKNCOLEFOO);
	}
}
