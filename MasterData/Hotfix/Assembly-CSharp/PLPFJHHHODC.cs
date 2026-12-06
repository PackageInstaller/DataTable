using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using Google.Protobuf.Collections;
using Sirenix.Utilities;

public static class PLPFJHHHODC
{
	[CompilerGenerated]
	private sealed class NCNHNFJECEA
	{
		public EFGBCNGCECE.DOPEEDDNIJF.MLKPCDNMHEN result;

		public Func<uint, bool> _003C_003E9__0;

		public NCNHNFJECEA()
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

		internal bool FGGHFBCPOBI(uint delId)
		{
			return !result.FDDEJNJBIID.MNHAHEHAOPG.Contains(delId);
		}
	}

	[CompilerGenerated]
	private sealed class DPCIMPJIPEB
	{
		public BDMBBEEBBJP humanoid;

		public DPCIMPJIPEB()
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

		internal void PBLHFHNPCNO(object o)
		{
			humanoid?.GPOLBJDHLIF?.GAAOABOKAPM();
		}
	}

	public const int BIKJBNBNNEF = 10;

	public static bool PJOEPJGFMPM(NIBLELJNBMD MEDPCNCAIFM)
	{
		CFLAKCGOBNF dataById = LKPKEOCIFAI.DINOEFBIMBH.GetDataById(MEDPCNCAIFM.BOEJKPDMCBH);
		if (dataById != null && dataById.FFPNENFMAIB == 0)
		{
			return AHLGODLBJLJ(MEDPCNCAIFM.MFNJDMDKFLP, MEDPCNCAIFM.CJFMKBOELMI);
		}
		return false;
	}

	public static bool IBMIGPLNAKJ(BDMBBEEBBJP PLJIMODMACH)
	{
		if (PLJIMODMACH.EOOGFICNNAN == CCPAMCMKACC.InteractObj)
		{
			if (PLJIMODMACH.EECLMFDFDOC.NMDDKOLKCLD.PAPJDGEPNMB != 34 && PLJIMODMACH.EECLMFDFDOC.NMDDKOLKCLD.PAPJDGEPNMB != 30)
			{
				return PLJIMODMACH.EECLMFDFDOC.NMDDKOLKCLD.PAPJDGEPNMB == 28;
			}
			return true;
		}
		return false;
	}

	private static void JMPBLLDDPIK(NIBLELJNBMD OJAMHDNNIOF, List<NIBLELJNBMD> LDOKFJHNLEL, HashSet<uint> NMGBINPAHCM, Dictionary<uint, float> LPFELOECPGM, HashSet<NCNLJOAEJGK> PNHFPBEGLPH)
	{
		Dictionary<uint, float> dictionary = OJAMHDNNIOF.PONJOMIKHGL();
		PNHFPBEGLPH.AddRange(OJAMHDNNIOF.HHFGOGEJKCN());
		foreach (KeyValuePair<uint, float> item in dictionary)
		{
			if (!DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(item.Key, out var PLJIMODMACH))
			{
				continue;
			}
			uint num = PLJIMODMACH.JMJGDAGECHD(DevelopProperty.Hp);
			float num2;
			if (LPFELOECPGM.TryGetValue(item.Key, out var value))
			{
				if (value >= (float)num)
				{
					continue;
				}
				num2 = LPFELOECPGM.get_Item(item.Key) + item.Value;
				LPFELOECPGM.set_Item(item.Key, num2);
			}
			else
			{
				num2 = item.Value;
				LPFELOECPGM.Add(item.Key, num2);
			}
			if ((float)num <= num2 && !NMGBINPAHCM.Contains(item.Key))
			{
				FOPGEKBLDLH(PLJIMODMACH, LDOKFJHNLEL, NMGBINPAHCM, LPFELOECPGM, PNHFPBEGLPH);
			}
		}
	}

	public static void NGKDOHBKJGJ(BDMBBEEBBJP JENCAPAELCK, int MNMPFGBEPLO, int CDNPBBCEPAO = 0)
	{
		if (JENCAPAELCK != null && JENCAPAELCK.JMJGDAGECHD(DevelopProperty.MaxHp) != 0)
		{
			switch (JENCAPAELCK.EOOGFICNNAN)
			{
			case CCPAMCMKACC.Character:
			case CCPAMCMKACC.Monster:
			case CCPAMCMKACC.Car:
				Singleton<MessageSystemEx>.Instance.SendMessage(1000004u, JENCAPAELCK, MNMPFGBEPLO, new Dictionary<string, object> { { "willDamage", CDNPBBCEPAO } });
				break;
			case CCPAMCMKACC.InteractObj:
				Singleton<MessageSystemEx>.Instance.SendMessage(2000053u, JENCAPAELCK, MNMPFGBEPLO);
				break;
			}
		}
	}

	public static NIBLELJNBMD OHLNEHAFAEH(BDMBBEEBBJP JKNJPNHNFMA, BDMBBEEBBJP GEEIOAEFEIG, uint CMIJCFHPPEM = 0u)
	{
		uint num = 0u;
		NAAGPBHAIKK nAAGPBHAIKK = JKNJPNHNFMA.GPOLBJDHLIF.FGIFBGMKINL();
		if (nAAGPBHAIKK != null)
		{
			num = nAAGPBHAIKK.BOEJKPDMCBH;
		}
		CMIJCFHPPEM = ((CMIJCFHPPEM == 0) ? num : CMIJCFHPPEM);
		switch (JKNJPNHNFMA.EOOGFICNNAN)
		{
		case CCPAMCMKACC.Character:
		case CCPAMCMKACC.Monster:
			return new NIBLELJNBMD
			{
				MFNJDMDKFLP = JKNJPNHNFMA,
				CJFMKBOELMI = GEEIOAEFEIG,
				BOEJKPDMCBH = CMIJCFHPPEM
			};
		case CCPAMCMKACC.InteractObj:
			return new BOGIDJAAGBB
			{
				MFNJDMDKFLP = JKNJPNHNFMA,
				CJFMKBOELMI = GEEIOAEFEIG,
				BOEJKPDMCBH = CMIJCFHPPEM
			};
		default:
			return null;
		}
	}

	public static bool IBGNNHOOPDC(uint JLNAJDLIMNC, uint CMIJCFHPPEM)
	{
		if (!DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(JLNAJDLIMNC, out var PLJIMODMACH))
		{
			return true;
		}
		uint hPOLCJAAJLM = PLJIMODMACH.GPOLBJDHLIF.FHDAGNCLMFK(CMIJCFHPPEM).HPOLCJAAJLM;
		if (LKPKEOCIFAI.DINOEFBIMBH.GetDataById(CMIJCFHPPEM).KOEGFMJFHOB.Count == 0)
		{
			return false;
		}
		return LKPKEOCIFAI.DINOEFBIMBH.GetDataById(CMIJCFHPPEM).KOEGFMJFHOB.First() == hPOLCJAAJLM;
	}

	private static void CBCLEOAFKOB(List<MKHECBNKFHP> DCAPJGFNDFA)
	{
		Dictionary<(uint, int), int> dictionary = new Dictionary<(uint, int), int>();
		List<EFGBCNGCECE.DOPEEDDNIJF.IFGONIBCFOF> list = new List<EFGBCNGCECE.DOPEEDDNIJF.IFGONIBCFOF>();
		foreach (MKHECBNKFHP item in DCAPJGFNDFA)
		{
			foreach (EFGBCNGCECE item2 in item.GJPPMAPDKKF)
			{
				List<uint> list2 = new List<uint>();
				foreach (EFGBCNGCECE.DOPEEDDNIJF.MLKPCDNMHEN item3 in item2.FDAHKFEJPBI)
				{
					if (item3?.JEHLDNKADFH?.CABMPIEELCM == null)
					{
						continue;
					}
					foreach (EFGBCNGCECE.DOPEEDDNIJF.IFGONIBCFOF item4 in item3.JEHLDNKADFH.CABMPIEELCM)
					{
						if (item4.NAIBLNPMDLM == null)
						{
							continue;
						}
						foreach (KeyValuePair<int, int> item5 in item4.NAIBLNPMDLM.OPPJLAANDMD.ToList())
						{
							if (dictionary.ContainsKey((item4.BJHIGAPDGBP, item5.Key)))
							{
								if (dictionary.get_Item((item4.BJHIGAPDGBP, item5.Key)) > 0 && DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(item4.BJHIGAPDGBP, out var PLJIMODMACH))
								{
									int num = PLJIMODMACH.FLFNLCDFADB(item5.Key) - item5.Value;
									int num2 = dictionary.get_Item((item4.BJHIGAPDGBP, item5.Key)) - num;
									MapField<int, int> mapField = item4.NAIBLNPMDLM.OPPJLAANDMD;
									int key = item5.Key;
									int value;
									dictionary.set_Item((item4.BJHIGAPDGBP, item5.Key), value = num2);
									mapField[key] = value;
									if (num2 <= 0)
									{
										item4.NAIBLNPMDLM.OPPJLAANDMD[item5.Key] = 0;
										list2.Add(item4.BJHIGAPDGBP);
									}
								}
								else
								{
									item4.NAIBLNPMDLM.OPPJLAANDMD.Remove(item5.Key);
									if (item4.NAIBLNPMDLM.OPPJLAANDMD.Count == 0)
									{
										list.Add(item4);
									}
								}
							}
							else
							{
								dictionary.Add((item4.BJHIGAPDGBP, item5.Key), item5.Value);
							}
						}
					}
					foreach (EFGBCNGCECE.DOPEEDDNIJF.IFGONIBCFOF item6 in list)
					{
						item3.JEHLDNKADFH.CABMPIEELCM.Remove(item6);
					}
				}
				using IEnumerator<EFGBCNGCECE.DOPEEDDNIJF.MLKPCDNMHEN> enumerator3 = item2.FDAHKFEJPBI.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					NCNHNFJECEA CS_0024_003C_003E8__locals4 = new NCNHNFJECEA();
					CS_0024_003C_003E8__locals4.result = enumerator3.Current;
					if (CS_0024_003C_003E8__locals4.result.FDDEJNJBIID == null)
					{
						continue;
					}
					foreach (uint item7 in list2.Where((uint delId) => !CS_0024_003C_003E8__locals4.result.FDDEJNJBIID.MNHAHEHAOPG.Contains(delId)))
					{
						CS_0024_003C_003E8__locals4.result.FDDEJNJBIID.MNHAHEHAOPG.Add(item7);
					}
				}
			}
		}
	}

	private static bool AHLGODLBJLJ(BDMBBEEBBJP JKNJPNHNFMA, BDMBBEEBBJP IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null || IEELGIJIDAL.EOOGFICNNAN != CCPAMCMKACC.Monster || IEELGIJIDAL.BEFNDFPBKPC.EHOCJDMHENJ.KAACBCNIFFE == 3)
		{
			return false;
		}
		if (!BADMHDJFNBB.IOCBFKLHFKH(JKNJPNHNFMA, IEELGIJIDAL))
		{
			return false;
		}
		return true;
	}

	private static void OAGBIJMMAPC(List<MKHECBNKFHP> DCAPJGFNDFA)
	{
		List<DGJLFHADLFC> list = new List<DGJLFHADLFC>();
		foreach (MKHECBNKFHP item in DCAPJGFNDFA)
		{
			foreach (EFGBCNGCECE item2 in item.GJPPMAPDKKF)
			{
				foreach (EFGBCNGCECE.DOPEEDDNIJF.MLKPCDNMHEN item3 in item2.FDAHKFEJPBI)
				{
					if (item3.CDNIGNNHPKN == null)
					{
						continue;
					}
					for (int num = item3.CDNIGNNHPKN.KFNMHJOJCOP.Count - 1; num >= 0; num--)
					{
						DGJLFHADLFC dGJLFHADLFC = item3.CDNIGNNHPKN.KFNMHJOJCOP[num];
						bool flag = false;
						foreach (DGJLFHADLFC item4 in list)
						{
							if (OCNBIAFDLJA(item4, dGJLFHADLFC))
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							item3.CDNIGNNHPKN.KFNMHJOJCOP.RemoveAt(num);
						}
						else
						{
							list.Add(dGJLFHADLFC);
						}
					}
				}
			}
		}
	}

	public static void DOPEAOCAKPP(List<NIBLELJNBMD> LNPNMGBAGGC, in HashSet<(int, int)> PDHIFDHLGLG)
	{
		PDHIFDHLGLG.Clear();
		foreach (NIBLELJNBMD item in LNPNMGBAGGC)
		{
			PDHIFDHLGLG.AddRange(item.IALDKOPKDHO);
		}
	}

	public static void HDKLOGKOANF(BDMBBEEBBJP CJFMKBOELMI)
	{
		if (CJFMKBOELMI != null)
		{
			switch (CJFMKBOELMI.EOOGFICNNAN)
			{
			case CCPAMCMKACC.Character:
			case CCPAMCMKACC.Monster:
			case CCPAMCMKACC.Car:
				CJFMKBOELMI.LIFAOOOJAKP?.KHDONKCMHDL(KGLHBNLBMMA: true);
				Singleton<MessageSystemEx>.Instance.SendMessage(2000050u, CJFMKBOELMI);
				break;
			case CCPAMCMKACC.InteractObj:
				CJFMKBOELMI.DIMLPEDMIBI.BLLHJBNHJEN?.KHDONKCMHDL(KGLHBNLBMMA: true);
				Singleton<MessageSystemEx>.Instance.SendMessage(2000052u, CJFMKBOELMI);
				break;
			case CCPAMCMKACC.None:
				break;
			}
		}
	}

	private static void FOPGEKBLDLH(BDMBBEEBBJP PLJIMODMACH, List<NIBLELJNBMD> LDOKFJHNLEL, HashSet<uint> NMGBINPAHCM, Dictionary<uint, float> AFAMNONPIGD, HashSet<NCNLJOAEJGK> PNHFPBEGLPH)
	{
		if (IBMIGPLNAKJ(PLJIMODMACH) && NMGBINPAHCM.Count <= 6)
		{
			NIBLELJNBMD nIBLELJNBMD = OHLNEHAFAEH(PLJIMODMACH, null);
			LDOKFJHNLEL.Add(nIBLELJNBMD);
			NMGBINPAHCM.Add(PLJIMODMACH.EJNJEKKMDMC);
			JMPBLLDDPIK(nIBLELJNBMD, LDOKFJHNLEL, NMGBINPAHCM, AFAMNONPIGD, PNHFPBEGLPH);
		}
	}

	private static void OKOFHIAAFGL(List<MKHECBNKFHP> DCAPJGFNDFA)
	{
		List<uint> list = new List<uint>();
		foreach (MKHECBNKFHP item2 in DCAPJGFNDFA)
		{
			foreach (EFGBCNGCECE item3 in item2.GJPPMAPDKKF)
			{
				foreach (EFGBCNGCECE.DOPEEDDNIJF.MLKPCDNMHEN item4 in item3.FDAHKFEJPBI)
				{
					if (item4.FDDEJNJBIID == null)
					{
						continue;
					}
					for (int num = item4.FDDEJNJBIID.MNHAHEHAOPG.Count - 1; num >= 0; num--)
					{
						uint item = item4.FDDEJNJBIID.MNHAHEHAOPG[num];
						if (list.Contains(item))
						{
							item4.FDDEJNJBIID.MNHAHEHAOPG.RemoveAt(num);
						}
						else
						{
							list.Add(item);
						}
					}
				}
			}
		}
	}

	public static void GFNFJEJONLC(List<NIBLELJNBMD> CHANIIHADLD, in List<MKHECBNKFHP> DCAPJGFNDFA)
	{
		DCAPJGFNDFA.Clear();
		foreach (NIBLELJNBMD item in CHANIIHADLD)
		{
			DCAPJGFNDFA.Add(item.APDBCEIAPGF());
		}
		CBCLEOAFKOB(DCAPJGFNDFA);
		OKOFHIAAFGL(DCAPJGFNDFA);
		OAGBIJMMAPC(DCAPJGFNDFA);
	}

	public static void JLHIHPCCPAD(BDMBBEEBBJP DFJAEEODCFH)
	{
		DPCIMPJIPEB CS_0024_003C_003E8__locals5 = new DPCIMPJIPEB();
		CS_0024_003C_003E8__locals5.humanoid = DFJAEEODCFH;
		CS_0024_003C_003E8__locals5.humanoid.MOMHFPHDGEO?.BHMFPGBDHBB();
		CS_0024_003C_003E8__locals5.humanoid.DIMLPEDMIBI.DABMFHCKJLB<NMHIMGJJDFL>()?.DCKJFOOFMOF();
		if (IBMIGPLNAKJ(CS_0024_003C_003E8__locals5.humanoid))
		{
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object o) =>
			{
				CS_0024_003C_003E8__locals5.humanoid?.GPOLBJDHLIF?.GAAOABOKAPM();
			});
		}
	}

	public static bool IBGNNHOOPDC(uint JLNAJDLIMNC)
	{
		if (!DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(JLNAJDLIMNC, out var PLJIMODMACH))
		{
			return true;
		}
		NAAGPBHAIKK nAAGPBHAIKK = PLJIMODMACH.GPOLBJDHLIF.FGIFBGMKINL();
		return IBGNNHOOPDC(JLNAJDLIMNC, nAAGPBHAIKK.BOEJKPDMCBH);
	}

	public static List<NIBLELJNBMD> JMPBLLDDPIK(NIBLELJNBMD APPPNBFMJHG, in Dictionary<uint, float> AFAMNONPIGD, in HashSet<NCNLJOAEJGK> PNHFPBEGLPH)
	{
		AFAMNONPIGD.Clear();
		List<NIBLELJNBMD> list = new List<NIBLELJNBMD> { APPPNBFMJHG };
		HashSet<uint> nMGBINPAHCM = new HashSet<uint> { APPPNBFMJHG.MFNJDMDKFLP.EJNJEKKMDMC };
		JMPBLLDDPIK(APPPNBFMJHG, list, nMGBINPAHCM, AFAMNONPIGD, PNHFPBEGLPH);
		return list;
	}

	private static bool OCNBIAFDLJA(DGJLFHADLFC ACCGGGPIHAM, DGJLFHADLFC FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.EJKEKIMBJLB == FMDHHEJLPML.EJKEKIMBJLB)
		{
			return ACCGGGPIHAM.BMPKMJAHGJB.HLOMMDLCDJI().Equals(FMDHHEJLPML.BMPKMJAHGJB.HLOMMDLCDJI());
		}
		return false;
	}

	public static void NGKDOHBKJGJ(NIBLELJNBMD APPPNBFMJHG, BDMBBEEBBJP IEELGIJIDAL)
	{
		if (IEELGIJIDAL.JMJGDAGECHD(DevelopProperty.MaxHp) != 0)
		{
			float num = APPPNBFMJHG.NFJJDOMADCN(IEELGIJIDAL);
			NGKDOHBKJGJ(IEELGIJIDAL, (int)num);
		}
	}

	public static GPIKGFFKJMB CEDLMLFFGAI(NIBLELJNBMD DMLAAAJAFLL, Queue<OKFDNLAHEJO> MFHPDOLGMOB)
	{
		return new GPIKGFFKJMB(DMLAAAJAFLL, MFHPDOLGMOB);
	}
}
