using System;
using System.Collections.Generic;
using GF2.Data;
using UnityEngine;

public class EKBFOPPDICH
{
	public static bool LDIJCPIDKEP(AKDHKEJHJKH CCDBFOODLJA, GIENAHNPDIK PILEAFICFFD)
	{
		if (CCDBFOODLJA.NIGNAOPNOIE == PILEAFICFFD.IABCCMLDIBN && CCDBFOODLJA.BIGKPIDLALL == PILEAFICFFD.JFMFBFPEKKN && CCDBFOODLJA.CJPAFMFODHK == PILEAFICFFD.NGBIKPJDDHO && CCDBFOODLJA.ODMAPFKNDAO == PILEAFICFFD.FFLNFICAPLL)
		{
			return CCDBFOODLJA.PBHLHLOBMAD == PILEAFICFFD.NKADKGAMLLJ;
		}
		return false;
	}

	public static int OOINAOMHLEE(INNEPKDCCGK LBAGFFMFJLC, uint MHNLDBNECHC)
	{
		HNOIJIAPLAD hNOIJIAPLAD = LBAGFFMFJLC.EEJDOMEICDN.GJPJLECLPHJ;
		uint num = LBAGFFMFJLC.EEJDOMEICDN.ONCPBMPOKDG;
		if (num == 0)
		{
			num = hNOIJIAPLAD.BDJMJJMOJBK;
		}
		IPJEBGDPLAL iPJEBGDPLAL = (IPJEBGDPLAL)hNOIJIAPLAD.NLCEOGLCJCH;
		if (iPJEBGDPLAL == IPJEBGDPLAL.DarkzoneStage)
		{
			return (int)num;
		}
		int num2 = 0;
		if (LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(MHNLDBNECHC, ignoreEmpty: true) != null)
		{
			num2 = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(MHNLDBNECHC).DNODFMAFGGN;
		}
		else if (LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(MHNLDBNECHC, ignoreEmpty: true) != null)
		{
			num2 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(MHNLDBNECHC).DNODFMAFGGN;
		}
		if (LKPKEOCIFAI.NFHGNKKDPII.FENEJAGNMEA)
		{
			return (int)num + num2;
		}
		return Math.Min((int)num + num2, LKPKEOCIFAI.NFHGNKKDPII.ELODJGDGFKM);
	}

	public static IDictionary<DevelopProperty, GIENAHNPDIK.AAEAGKDLPMP> LGBNEMCECPD(INNEPKDCCGK LBAGFFMFJLC, StageSide ECPLMNIMDGH, uint MHNEDBJJAJC)
	{
		IDictionary<DevelopProperty, GIENAHNPDIK.AAEAGKDLPMP> dictionary = null;
		if (LBAGFFMFJLC.EEJDOMEICDN.EFJOPOJAGNJ != null && LBAGFFMFJLC.EEJDOMEICDN.EFJOPOJAGNJ.TryGetValue((int)ECPLMNIMDGH, out var value))
		{
			dictionary = new Dictionary<DevelopProperty, GIENAHNPDIK.AAEAGKDLPMP>();
			foreach (KeyValuePair<int, int> item in value)
			{
				DevelopProperty key = (DevelopProperty)item.Key;
				int nBLBGOJDHKI = item.Value / 10;
				GIENAHNPDIK.AAEAGKDLPMP value2 = new GIENAHNPDIK.AAEAGKDLPMP(key, 0, nBLBGOJDHKI, 0, LCMPNBGMCDH: false);
				dictionary.set_Item(key, value2);
			}
		}
		if (LBAGFFMFJLC.EEJDOMEICDN.FEOMKPFFFAG != null && LBAGFFMFJLC.EEJDOMEICDN.FEOMKPFFFAG.TryGetValue(MHNEDBJJAJC, out var value3))
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<DevelopProperty, GIENAHNPDIK.AAEAGKDLPMP>();
			}
			foreach (KeyValuePair<int, int> item2 in value3)
			{
				DevelopProperty key2 = (DevelopProperty)item2.Key;
				GIENAHNPDIK.AAEAGKDLPMP value4 = new GIENAHNPDIK.AAEAGKDLPMP(key2, 0, 0, item2.Value, LCMPNBGMCDH: true);
				dictionary.set_Item(key2, value4);
			}
		}
		return dictionary;
	}

	public EKBFOPPDICH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public static uint IPNEGELJILD(CNDDGIHAIKA BELBFACBIAH, ELCJBMGILCA MHOMGIADNBB)
	{
		int index = BELBFACBIAH.CFAGEAGKLIM(5).MCHDLFOLIFB(0, MHOMGIADNBB.OFGOLHHNPDF.Length);
		return MHOMGIADNBB.OFGOLHHNPDF[index];
	}

	public static (bool, AKDHKEJHJKH) OMEJDAGJBFC(INNEPKDCCGK LBAGFFMFJLC, GIENAHNPDIK PILEAFICFFD)
	{
		HNOIJIAPLAD hNOIJIAPLAD = LBAGFFMFJLC.EEJDOMEICDN.GJPJLECLPHJ;
		if (hNOIJIAPLAD == null || hNOIJIAPLAD.NLCEOGLCJCH != 73)
		{
			return (true, null);
		}
		bool flag = false;
		foreach (FCLLMKKDFJD camp in LBAGFFMFJLC.EEJDOMEICDN.LMNNHGIEGJM.Camps)
		{
			if (FODBIKEOEAD.NEKACAHONKA(camp.ABJMHMEFHOE) != PILEAFICFFD.HPMLIOLJFFH)
			{
				continue;
			}
			flag = camp.MPLAEMJPPCL.Count > 0;
			foreach (AKDHKEJHJKH item in camp.MPLAEMJPPCL)
			{
				if (LDIJCPIDKEP(item, PILEAFICFFD))
				{
					if ((item.OFNKJBBOGNO != 0 || item.OAHDPNMNEPF != 0) ? MHJMIMJFCFA.FJLOLLFKFFH(item) : (item.HJGGDGCBOKG == 0))
					{
						NKPCJIMOOLG.GNFCOGGNDKE("无限爬塔继承血量为0且无剩余生命段 屏蔽出生" + PILEAFICFFD.BJJIGOAAHJE());
						return (false, item);
					}
					if (PILEAFICFFD.NGAEMDLPGPA == null)
					{
						PILEAFICFFD.NGAEMDLPGPA = new Dictionary<DevelopProperty, uint>();
					}
					if (item.FNLEFMLEHNK != 0 && item.HJGGDGCBOKG != 0)
					{
						PILEAFICFFD.NGAEMDLPGPA.set_Item(DevelopProperty.Hp, item.HJGGDGCBOKG);
					}
					if (item.BMIIGAFHLBN != 0)
					{
						PILEAFICFFD.ALONANPAACD = item.BMIIGAFHLBN;
					}
					return (true, item);
				}
			}
		}
		if (flag)
		{
			NKPCJIMOOLG.GNFCOGGNDKE("关卡配置" + PILEAFICFFD.BJJIGOAAHJE());
		}
		return (true, null);
	}

	public unsafe static Vector3 KICGFNFLBHF(string GNHCMGKECDM)
	{
		//IL_008d: Invalid comparison between I4 and Unknown
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_007e: Invalid comparison between Unknown and I
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_004e->IL004e: Incompatible stack heights: 1 vs 0
		//IL_004e->IL004e: Incompatible stack heights: 1 vs 0
		//IL_0062->IL0062: Incompatible stack heights: 1 vs 0
		//IL_0062->IL0062: Incompatible stack heights: 1 vs 0
		//IL_0025->IL005a: Incompatible stack heights: 0 vs 1
		//IL_0034->IL0034: Incompatible stack heights: 1 vs 0
		_003F val;
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				goto IL_003f;
			}
			if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				if ((int)/*Error near IL_0011: Stack underflow*/ == 7)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0016: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
				{
					if ((int)/*Error near IL_001b: Stack underflow*/ <= 6)
					{
						/*Error near IL_001b: Metadata token must be either a methoddef, memberref or methodspec*/;
					}
					goto IL_0034;
				}
				while (/*Error near IL_0059: Stack underflow*/ < /*Error near IL_0059: Stack underflow*/)
				{
					*(_003F*)(nint)/*Error near IL_0015: Stack underflow*/ = /*Error near IL_0015: Stack underflow*/;
					if (/*Error near IL_0017: Stack underflow*/ >= /*Error near IL_0017: Stack underflow*/)
					{
						if (/*Error near IL_001c: Stack underflow*/ < /*Error near IL_001c: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_001e: Stack underflow*/ != /*Error near IL_001e: Stack underflow*/)
						{
							continue;
						}
						goto IL_001e;
					}
					goto IL_004b;
				}
				val = /*Error near IL_005a: Stack underflow*/- /*Error near IL_005a: Stack underflow*/;
				goto IL_005a;
			}
			if (/*Error near IL_004c: Stack underflow*/ >= /*Error near IL_004c: Stack underflow*/)
			{
				if (/*Error near IL_0085: Stack underflow*/ < /*Error near IL_0085: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				goto IL_0085;
			}
			_ = (uint)(*(float*)(nint)/*Error near IL_004d: Stack underflow*/);
		}
		goto IL_004e;
		IL_0060:
		_ = ((IntPtr[])/*Error near IL_0062: Stack underflow*/)[2];
		goto IL_0062;
		IL_0062:
		if (/*Error near IL_0064: Stack underflow*/ == /*Error near IL_0064: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0069: Stack underflow*/ <= /*Error near IL_0069: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((uint[])/*Error near IL_006a: Stack underflow*/)[/*Error near IL_006a: Stack underflow*/];
		/*Error near IL_006a: Invalid branch target*/;
		IL_0085:
		/*Error near IL_0085: Invalid branch target*/;
		IL_003f:
		if (/*Error near IL_0041: Stack underflow*/ > /*Error near IL_0041: Stack underflow*/)
		{
			if (/*Error near IL_0079: Stack underflow*/ != /*Error near IL_0079: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_007b: Stack underflow*/ != /*Error near IL_007b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0080: Stack underflow*/ > /*Error near IL_0080: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0080: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		goto IL_0041;
		IL_008f:
		_ = 3;
		/*Error near IL_0090: Metadata token must be either a methoddef, memberref or methodspec*/;
		IL_0041:
		if (/*Error near IL_0046: Stack underflow*/ == /*Error near IL_0046: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0048: Stack underflow*/ <= /*Error near IL_0048: Stack underflow*/)
		{
			/*Error near IL_0048: Invalid branch target*/;
		}
		if ((int)/*Error near IL_007d: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0080: Stack underflow*/ >= (nint)((IntPtr[])/*Error near IL_007e: Stack underflow*/)[/*Error near IL_007e: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0080: Metadata token must be either a methoddef, memberref or methodspec*/;
		IL_0034:
		/*Error near IL_0034: Invalid field token*/;
		IL_001e:
		if (/*Error near IL_0020: Stack underflow*/ == /*Error near IL_0020: Stack underflow*/)
		{
			if (/*Error near IL_0022: Stack underflow*/ >= /*Error near IL_0022: Stack underflow*/)
			{
				if ((int)/*Error near IL_0025: Stack underflow*/ == checked((ushort)/*Error near IL_0023: Stack underflow*/))
				{
					goto IL_005a;
				}
				if (/*Error near IL_002a: Stack underflow*/ != /*Error near IL_002a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_002c: Stack underflow*/ != /*Error near IL_002c: Stack underflow*/)
				{
					goto IL_0041;
				}
				if (/*Error near IL_002e: Stack underflow*/ != /*Error near IL_002e: Stack underflow*/)
				{
					if (/*Error near IL_0033: Stack underflow*/ != /*Error near IL_0033: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 8;
					goto IL_0034;
				}
				goto IL_0060;
			}
		}
		else
		{
			if (/*Error near IL_003c: Stack underflow*/ >= /*Error near IL_003c: Stack underflow*/)
			{
				if (/*Error near IL_003e: Stack underflow*/ < /*Error near IL_003e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((float[])/*Error near IL_003f: Stack underflow*/)[/*Error near IL_003f: Stack underflow*/] = (float)/*Error near IL_003f: Stack underflow*/;
				goto IL_003f;
			}
			_ = ((IntPtr[])/*Error near IL_0062: Stack underflow*/)[/*Error near IL_0062: Stack underflow*/];
		}
		goto IL_0062;
		IL_004b:
		if (/*Error near IL_004d: Stack underflow*/ < /*Error near IL_004d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (uint)/*Error near IL_004e: Stack underflow*/;
		goto IL_004e;
		IL_004e:
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_0051: Stack underflow*/ >= /*Error near IL_0051: Stack underflow*/)
		{
			*(_003F*)(nint)/*Error near IL_0052: Stack underflow*/ = /*Error near IL_0052: Stack underflow*/;
			((double[])/*Error near IL_0053: Stack underflow*/)[/*Error near IL_0053: Stack underflow*/] = (double)/*Error near IL_0053: Stack underflow*/;
			if (/*Error near IL_0055: Stack underflow*/ <= /*Error near IL_0055: Stack underflow*/)
			{
				/*Error near IL_0055: Invalid branch target*/;
			}
			goto IL_0085;
		}
		if (/*Error near IL_0086: Stack underflow*/ < /*Error near IL_0086: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		if (/*Error near IL_008a: Stack underflow*/ < /*Error near IL_008a: Stack underflow*/)
		{
			_ = 3;
			/*Error near IL_001b: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		if (7 > (int)/*Error near IL_008b: ldarg 51 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_008f;
		IL_005a:
		if (/*Error near IL_005c: Stack underflow*/ >= val || (int)/*Error near IL_005e: Stack underflow*/ != 0)
		{
			if (/*Error near IL_0060: Stack underflow*/ >= /*Error near IL_0060: Stack underflow*/)
			{
				if (/*Error near IL_0008: Stack underflow*/ == /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					return (Vector3)/*Error near IL_0010: Stack underflow*/;
				}
				((float[])/*Error near IL_003f: Stack underflow*/)[/*Error near IL_003f: Stack underflow*/] = (float)/*Error near IL_003f: Stack underflow*/;
				goto IL_003f;
			}
			goto IL_0060;
		}
		goto IL_008f;
	}
}
