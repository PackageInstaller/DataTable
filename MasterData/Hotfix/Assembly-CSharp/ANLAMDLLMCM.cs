using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class ANLAMDLLMCM : Singleton<ANLAMDLLMCM>
{
	[CompilerGenerated]
	private sealed class OADHEPCJFPL
	{
		public OKELFHKEHOM res;

		public Func<AAINJJBBNDM, bool> _003C_003E9__0;

		public OADHEPCJFPL()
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

		internal bool KLAEOEFNFPI(AAINJJBBNDM c)
		{
			if (c.PAPJDGEPNMB == 1)
			{
				return c.BBFLKCKKNBP.Contains(res.HLGOBEKGCCA);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class DDDBOLLJMGB
	{
		public uint unlockAchieveId;

		public Func<AAINJJBBNDM, bool> _003C_003E9__0;

		public DDDBOLLJMGB()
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

		internal bool IFIMLEBKFPG(AAINJJBBNDM c)
		{
			if (c.PAPJDGEPNMB == 1)
			{
				return c.AKJFLNJEBCF.Contains(unlockAchieveId);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class AIJACDIIDKI
	{
		public uint battleGroupId;

		public AIJACDIIDKI()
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

		internal bool LPFLBGNBHJO(CNIHEGJDDHA s)
		{
			return s.JAOFDLKHIMD == battleGroupId;
		}
	}

	private readonly Dictionary<uint, uint> LLADNDBDNOF = new Dictionary<uint, uint>();

	private Dictionary<uint, NJKKILMJAPE> EJFPJHOGDCK = new Dictionary<uint, NJKKILMJAPE>();

	private Dictionary<uint, uint> GBPHBEAPIHA = new Dictionary<uint, uint>();

	public CNIHEGJDDHA LIFHJEMODJO;

	[CompilerGenerated]
	private bool EIDLIJAKAAB__BackingField;

	public const string CHJMIMFALEL = "_ChapterNewUnlockRedPointKey_";

	public bool EABJPFAKDGC;

	public bool EJGHMKMPEBN;

	public List<int> LNKAJHLGBKA = new List<int>();

	public int MPGNKLKLAMD = -1;

	[CompilerGenerated]
	private uint BBGGFBAIJIM__BackingField;

	[CompilerGenerated]
	private uint PIJDEFABEBB__BackingField = 1u;

	public uint LBPKEDKDJJB;

	public bool NAJDNDMGDKG
	{
		[CompilerGenerated]
		get
		{
			return EIDLIJAKAAB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EIDLIJAKAAB__BackingField = value;
		}
	}

	public uint FLBMOOLCBKI
	{
		[CompilerGenerated]
		get
		{
			return BBGGFBAIJIM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BBGGFBAIJIM__BackingField = value;
		}
	}

	public uint KDDGGPGNAAF
	{
		[CompilerGenerated]
		get
		{
			return PIJDEFABEBB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PIJDEFABEBB__BackingField = value;
		}
	}

	public void GOKOFBOMBJI(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HNFHLKAEHLA dKMPBDOFJNA = new HNFHLKAEHLA();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool DAKEIJFBBBD(uint FKCONNJNMAI)
	{
		bool result = false;
		if (JHIENMAPIJD(FKCONNJNMAI))
		{
			result = PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_ChapterNewUnlockRedPointKey_" + FKCONNJNMAI, 0) == 0;
		}
		return result;
	}

	public bool EGPBMIHPMAH(uint OGIILKBBGHL)
	{
		if (OGIILKBBGHL == 0)
		{
			return true;
		}
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(OGIILKBBGHL);
		if (dataById == null)
		{
			return false;
		}
		bool flag = PEFGEBGDCDB(dataById);
		bool flag2 = CKGDAKEKHOD(dataById);
		return flag & flag2;
	}

	public void NCONGCKJHDI(uint JBNLGMDCFFI, bool LHFCHANKKIK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ADJDEBOGGHO dKMPBDOFJNA = new ADJDEBOGGHO
		{
			HLGOBEKGCCA = JBNLGMDCFFI,
			PGGIPMNNIKI = LHFCHANKKIK
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int EDGBDBBBEHO(uint HLFBECJGMPA)
	{
		int num = 0;
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(HLFBECJGMPA);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).PAPJDGEPNMB == 2)
			{
				num++;
			}
		}
		return num;
	}

	public uint OHINDIJJHJD()
	{
		return IEHCFKOEMEI(1L);
	}

	public AAINJJBBNDM PGKNINPDOCC()
	{
		List<AAINJJBBNDM> list = IOMMMFIDGCC(2);
		AAINJJBBNDM result = list.get_Item(0);
		for (int i = 0; i < list.Count; i++)
		{
			if (JHIENMAPIJD(list.get_Item(i).IHCHOJFOAAJ))
			{
				result = list.get_Item(i);
			}
		}
		return result;
	}

	public uint AOPLMHFELJK(uint HLFBECJGMPA)
	{
		if (HLFBECJGMPA == 0)
		{
			return 0u;
		}
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(HLFBECJGMPA);
		if (dataById.BBFLKCKKNBP.Length == 0)
		{
			return 0u;
		}
		foreach (uint item in dataById.BBFLKCKKNBP)
		{
			if (!MOIJDFLEPMP(item))
			{
				return item;
			}
		}
		return 0u;
	}

	public void OBABNEKBAPJ(OJKLJBHFLLF DMLAAAJAFLL)
	{
		if (Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(DMLAAAJAFLL.PAPNJOHELJJ, NOFFPLPFIDD: false) == null)
		{
			Singleton<APJIDFBGOHG>.Instance.JMNIDONIJMN(DMLAAAJAFLL);
		}
	}

	public void PIPIGHJPGED(LJCPOEIIKAM DCAPJGFNDFA)
	{
		if (!EJFPJHOGDCK.ContainsKey(DCAPJGFNDFA.HLGOBEKGCCA))
		{
			NJKKILMJAPE value = FAEFIDOOOFP(DCAPJGFNDFA.HLGOBEKGCCA);
			EJFPJHOGDCK.Add(DCAPJGFNDFA.HLGOBEKGCCA, value);
		}
		foreach (uint item in DCAPJGFNDFA.FNBBNBMIJLN)
		{
			if (!EJFPJHOGDCK.get_Item(DCAPJGFNDFA.HLGOBEKGCCA).CDLGLPAMBLK.Contains(item))
			{
				EJFPJHOGDCK.get_Item(DCAPJGFNDFA.HLGOBEKGCCA).CDLGLPAMBLK.Add(item);
			}
		}
	}

	public uint BGENLCLAJLN(uint IFHOIPLNANF)
	{
		uint gPOJNFLOMPO = LFGGCMLBNPC(IFHOIPLNANF);
		return OBHJDJAFCBM(IFHOIPLNANF, gPOJNFLOMPO);
	}

	public void PNEDPIBAHPI(uint IILAMBOEJEK)
	{
		DDDBOLLJMGB CS_0024_003C_003E8__locals2 = new DDDBOLLJMGB();
		CS_0024_003C_003E8__locals2.unlockAchieveId = IILAMBOEJEK;
		List<int> list = MDOPAMJBALA();
		LKPKEOCIFAI.HGMFFMCAHOO.ForcePreLoadAll();
		foreach (AAINJJBBNDM item in from c in LKPKEOCIFAI.HGMFFMCAHOO.GetList()
			where c.PAPJDGEPNMB == 1 && c.AKJFLNJEBCF.Contains(CS_0024_003C_003E8__locals2.unlockAchieveId)
			select c)
		{
			if (JHIENMAPIJD(item.IHCHOJFOAAJ) && list.IndexOf((int)item.IHCHOJFOAAJ) == -1)
			{
				PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_ChapterNewUnlockRedPointKey_" + item.IHCHOJFOAAJ, 1);
				EABJPFAKDGC = true;
				if (MPGNKLKLAMD == -1)
				{
					MPGNKLKLAMD = (int)item.IHCHOJFOAAJ;
				}
				if (LNKAJHLGBKA.IndexOf((int)item.IHCHOJFOAAJ) == -1)
				{
					LNKAJHLGBKA.Add((int)item.IHCHOJFOAAJ);
				}
			}
		}
	}

	public uint FANDAEFKCAC(uint GPOJNFLOMPO)
	{
		List<AAINJJBBNDM> list = OHFCMOAGFMM(GPOJNFLOMPO);
		if (list == null || list.Count == 0)
		{
			return 0u;
		}
		uint num = 0u;
		foreach (AAINJJBBNDM item in list)
		{
			uint num2 = item.IHCHOJFOAAJ;
			if (EJFPJHOGDCK.ContainsKey(num2))
			{
				foreach (uint item2 in LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(item.MGKMNPILIHJ).BJHIGAPDGBP)
				{
					CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(item2);
					if ((dataById.PAPJDGEPNMB == 1 || dataById.PAPJDGEPNMB == 2) && !EJFPJHOGDCK.get_Item(num2).OHPIEKPACMG.Contains(item2))
					{
						return num2;
					}
				}
				num = num2;
				continue;
			}
			return JHIENMAPIJD(num2) ? num2 : num;
		}
		return list.get_Item(list.Count - 1).IHCHOJFOAAJ;
	}

	public int JOKJOCNLBGI()
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "-RecordUserChapter", 0);
	}

	public uint LFGGCMLBNPC(uint FIFBPMCHAIJ)
	{
		if (!LLADNDBDNOF.ContainsKey(FIFBPMCHAIJ))
		{
			int num = PGCDLFJOLEL.OOCOIBFDPPE("ChapterIdByGroup{0}", FIFBPMCHAIJ);
			if (num == 0)
			{
				num = 1;
			}
			LLADNDBDNOF.Add(FIFBPMCHAIJ, (uint)num);
		}
		return LLADNDBDNOF.get_Item(FIFBPMCHAIJ);
	}

	public bool AHKAFGDPDMG(uint OOLLMOJFMFI)
	{
		if (OOLLMOJFMFI == 0)
		{
			return true;
		}
		AFCKECHJEKA dataById = LKPKEOCIFAI.EOBCIONHJNF.GetDataById(OOLLMOJFMFI);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.FHGHOBHELNK == 0)
		{
			return true;
		}
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.FHGHOBHELNK, NOFFPLPFIDD: false);
		if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0)
		{
			return false;
		}
		return true;
	}

	public CNIHEGJDDHA GFCIPLILEJM(uint JBNLGMDCFFI)
	{
		HFHNELNBBGO dataById = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			return null;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			CNIHEGJDDHA dataById2 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 != null)
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById2.AKLDKDNDKIP, NOFFPLPFIDD: false);
				if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG == 0L)
				{
					return dataById2;
				}
			}
		}
		return null;
	}

	public void IIAHLCMIDBM(EOLOAEHMMFM DCAPJGFNDFA)
	{
		GBPHBEAPIHA.Clear();
	}

	public bool CJLBGANBOBI(uint PAPNJOHELJJ)
	{
		uint num = EGEKMMDHLGO.PFJKCMHFELJ(PAPNJOHELJJ, POAGNKEACJG.FIRST_ENTER_CHAPTER);
		LLPHMABKIKL dataById = LKPKEOCIFAI.JPFGLMGLLJH.GetDataById(num, ignoreEmpty: true);
		if (dataById != null && !string.IsNullOrEmpty(dataById.DJAJFGJAAFC))
		{
			return true;
		}
		return false;
	}

	public CNIHEGJDDHA KHHHDNEHNGH(long PAPJDGEPNMB, uint PFBJKALFJCM = 0u, bool FKGIIAFJCAB = false)
	{
		uint jBNLGMDCFFI = IEHCFKOEMEI(PAPJDGEPNMB, FKGIIAFJCAB);
		CNIHEGJDDHA cNIHEGJDDHA = null;
		if (PFBJKALFJCM == 0)
		{
			return DLILOIIKAGF(jBNLGMDCFFI);
		}
		return DLILOIIKAGF(jBNLGMDCFFI, PFBJKALFJCM);
	}

	public AAINJJBBNDM CPBDEJODHNC(uint FIFBPMCHAIJ, uint GJNMOOKPAPK)
	{
		if (FIFBPMCHAIJ == 0)
		{
			return null;
		}
		NIHGECKMCPF dataById = LKPKEOCIFAI.HOCKKHPDLDN.GetDataById(FIFBPMCHAIJ);
		if (dataById == null)
		{
			return null;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item);
			if (dataById2 != null && dataById2.LLCFCPHDLLG == GJNMOOKPAPK)
			{
				return dataById2;
			}
		}
		return null;
	}

	public int KFCABKNJNAI(uint JBNLGMDCFFI)
	{
		bool flag = true;
		int result = 0;
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI, ignoreEmpty: true);
		if (dataById == null)
		{
			return result;
		}
		int num = HGACKAHLJGL(JBNLGMDCFFI);
		for (uint num2 = 1u; num2 <= num; num2++)
		{
			int num3 = DAJMEAJJEFH(JBNLGMDCFFI, num2);
			if (num3 >= 2)
			{
				continue;
			}
			flag = false;
			if (dataById.OMDHGEBCLDK.ContainsKey(num2))
			{
				result = (int)num2;
				if (num3 == 0)
				{
					break;
				}
			}
		}
		if (!flag)
		{
			return result;
		}
		return -1;
	}

	private int NMNDMFNEPEA(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (Singleton<ANLAMDLLMCM>.Instance.LBPKEDKDJJB != 0)
		{
			if (Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(Singleton<ANLAMDLLMCM>.Instance.LBPKEDKDJJB) == 0)
			{
				return 0;
			}
			return 1;
		}
		return 0;
	}

	public uint IFFCBAACGOF(uint JBNLGMDCFFI)
	{
		AMHABFANAKA dataById = LKPKEOCIFAI.OLDIKGIMAAI.GetDataById(JBNLGMDCFFI, ignoreEmpty: true);
		int num = 0;
		if (dataById != null)
		{
			num = dataById.FMKJGOBEIFK.Count;
		}
		uint num2 = 0u;
		for (uint num3 = 1u; num3 <= num; num3++)
		{
			if (KIBPJBMHJPO(JBNLGMDCFFI, num3) == 1)
			{
				num2++;
				break;
			}
		}
		return num2;
	}

	public uint JDOCHIBBGDP(uint JBNLGMDCFFI)
	{
		uint num = 0u;
		for (uint num2 = 1u; num2 <= 3; num2++)
		{
			if (DAJMEAJJEFH(JBNLGMDCFFI, num2) == 1)
			{
				num++;
				break;
			}
		}
		return num;
	}

	public int PHCFHJNJEPF(uint HLFBECJGMPA)
	{
		int num = 0;
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(HLFBECJGMPA);
		List<uint> list2 = Singleton<APJIDFBGOHG>.Instance.KBCFFJFFLJK(11);
		for (int i = 0; i < list.Count; i++)
		{
			if ((list.get_Item(i).PAPJDGEPNMB == 2 || list.get_Item(i).PAPJDGEPNMB == 5) && list2.Contains(list.get_Item(i).AKLDKDNDKIP))
			{
				num++;
			}
		}
		return num;
	}

	public float LDNINLKLOLP(uint HLFBECJGMPA)
	{
		uint num = 0u;
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(HLFBECJGMPA);
		uint num2 = dataById.INJMNEOMHJB[dataById.INJMNEOMHJB.Count - 1];
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(HLFBECJGMPA);
		if (list.Count == 0)
		{
			return 0f;
		}
		for (int i = 0; i < list.Count; i++)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(list.get_Item(i).AKLDKDNDKIP, NOFFPLPFIDD: false);
			if (list.get_Item(i).PAPJDGEPNMB == 2)
			{
				num2++;
			}
			if (oJKLJBHFLLF == null)
			{
				continue;
			}
			if (list.get_Item(i).PAPJDGEPNMB == 2)
			{
				if (oJKLJBHFLLF.IGAHIEELFOG > 0)
				{
					num++;
				}
			}
			else
			{
				num += (uint)DICEOAAEAID((int)oJKLJBHFLLF.ILCLKEOEEBF);
			}
		}
		return (float)num / (float)num2;
	}

	public uint BEGHKJJJLPE(uint JBNLGMDCFFI)
	{
		return (uint)PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_ChapterNewUnlockRedPointKey_" + JBNLGMDCFFI);
	}

	public uint[] AIIDPMMIMHE(uint HLFBECJGMPA, bool NCCDLLEDNMM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		List<uint> list = new List<uint>();
		int num = HGACKAHLJGL(HLFBECJGMPA);
		for (uint num2 = 1u; num2 <= num; num2++)
		{
			if (DAJMEAJJEFH(HLFBECJGMPA, num2) == 1)
			{
				list.Add(num2);
			}
		}
		uint[] array = list.ToArray();
		if (array.Length != 0)
		{
			if (!NCCDLLEDNMM)
			{
				AHDGEKMHOHO(HLFBECJGMPA, array, JJKNCOLEFOO);
			}
			else
			{
				EEMIMGILPAB(HLFBECJGMPA, array, JJKNCOLEFOO);
			}
		}
		return array;
	}

	public void BDFDDCNONHH(int JBNLGMDCFFI)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "-RecordUserChapter", JBNLGMDCFFI);
	}

	public uint PAFJCLFLAAD(long PAPJDGEPNMB)
	{
		IKGAFMPCJGI dataById = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(PAPJDGEPNMB);
		List<uint> list = dataById.GILKJABBCCK.ToList();
		uint result = dataById.GILKJABBCCK[0];
		for (int i = 0; i < dataById.GILKJABBCCK.Length; i++)
		{
			if (EJFPJHOGDCK.ContainsKey(dataById.GILKJABBCCK[i]))
			{
				if (!EJFPJHOGDCK.get_Item(dataById.GILKJABBCCK[i]).HGOLLIJAOMA)
				{
					return dataById.GILKJABBCCK[i];
				}
				result = dataById.GILKJABBCCK[i];
				list.Remove(dataById.GILKJABBCCK[i]);
			}
		}
		if (list.Count > 0)
		{
			if (JHIENMAPIJD(list.get_Item(0)))
			{
				return list.get_Item(0);
			}
			return result;
		}
		if (JHIENMAPIJD(dataById.GILKJABBCCK[dataById.GILKJABBCCK.Count - 1]))
		{
			return dataById.GILKJABBCCK[dataById.GILKJABBCCK.Count - 1];
		}
		return dataById.GILKJABBCCK[dataById.GILKJABBCCK.Count - 2];
	}

	public List<AAINJJBBNDM> OHFCMOAGFMM(uint GPOJNFLOMPO)
	{
		List<AAINJJBBNDM> list = new List<AAINJJBBNDM>();
		foreach (uint item in LKPKEOCIFAI.FAANMFFIKHM.GetDataById(1L).GILKJABBCCK)
		{
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item);
			if (dataById == null)
			{
				continue;
			}
			if (dataById.LLCFCPHDLLG == GPOJNFLOMPO)
			{
				list.Add(dataById);
				continue;
			}
			uint num = OBHJDJAFCBM(dataById.OAKHFBNLBDF, GPOJNFLOMPO);
			AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(num);
			if (dataById2 != null)
			{
				list.Add(dataById2);
			}
		}
		return list;
	}

	public bool PEFGEBGDCDB(CNIHEGJDDHA DOIHOGIHGIF)
	{
		if (DOIHOGIHGIF == null)
		{
			LoggerHelper.Error("storyData is null!");
			return false;
		}
		if (!DOIHOGIHGIF.FHGHOBHELNK.Any((uint i) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}))
		{
			return true;
		}
		foreach (uint item in DOIHOGIHGIF.FHGHOBHELNK)
		{
			CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(item);
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.AKLDKDNDKIP, NOFFPLPFIDD: false);
			if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool JDLABKIOAKO(OBNDPEFMLBD BPLCBEMMOIE, uint IONAELEEDLN)
	{
		if (BPLCBEMMOIE == null)
		{
			return false;
		}
		if (IONAELEEDLN == 0)
		{
			return true;
		}
		if (BPLCBEMMOIE.GHNANCLMLEJ == 0)
		{
			return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(IONAELEEDLN);
		}
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(BPLCBEMMOIE.GHNANCLMLEJ);
		bool flag = false;
		if (dataById.GHNANCLMLEJ == 0)
		{
			flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(IONAELEEDLN);
		}
		if (flag)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(BPLCBEMMOIE.BJHIGAPDGBP, NOFFPLPFIDD: false);
			if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
			{
				return true;
			}
			return false;
		}
		OJKLJBHFLLF oJKLJBHFLLF2 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.BJHIGAPDGBP, NOFFPLPFIDD: false);
		if (oJKLJBHFLLF2 != null && oJKLJBHFLLF2.IGAHIEELFOG > 0)
		{
			return true;
		}
		return false;
	}

	private bool LIGDEOMJEDF(uint OAENJCJJELG)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
		if (dataById == null)
		{
			return false;
		}
		if (num >= dataById.INGKKACELNO)
		{
			return num < dataById.ONICPOLHFEP;
		}
		return false;
	}

	public int MCOPGGAFGHL(uint IPOPMAMCKGL)
	{
		if (GBPHBEAPIHA.ContainsKey(IPOPMAMCKGL))
		{
			return (int)GBPHBEAPIHA.get_Item(IPOPMAMCKGL);
		}
		return 0;
	}

	public uint IEHCFKOEMEI(long PAPJDGEPNMB, bool FKGIIAFJCAB = false, uint GPOJNFLOMPO = 1u)
	{
		if (PAPJDGEPNMB == 1)
		{
			return FANDAEFKCAC(GPOJNFLOMPO);
		}
		IKGAFMPCJGI dataById = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(PAPJDGEPNMB);
		List<uint> list = dataById.GILKJABBCCK.ToList();
		uint result = dataById.GILKJABBCCK[0];
		for (int i = 0; i < dataById.GILKJABBCCK.Length; i++)
		{
			if (EJFPJHOGDCK.ContainsKey(dataById.GILKJABBCCK[i]))
			{
				if (!EJFPJHOGDCK.get_Item(dataById.GILKJABBCCK[i]).HGOLLIJAOMA)
				{
					return dataById.GILKJABBCCK[i];
				}
				result = dataById.GILKJABBCCK[i];
				list.Remove(dataById.GILKJABBCCK[i]);
				continue;
			}
			if (JHIENMAPIJD(dataById.GILKJABBCCK[i]))
			{
				return dataById.GILKJABBCCK[i];
			}
			return result;
		}
		if (PAPJDGEPNMB == 3)
		{
			return dataById.GILKJABBCCK[dataById.GILKJABBCCK.Length - 1];
		}
		if (FKGIIAFJCAB)
		{
			return dataById.GILKJABBCCK[dataById.GILKJABBCCK.Length - 1];
		}
		return dataById.GILKJABBCCK[0];
	}

	public CNIHEGJDDHA GMPEJHFAEHI(uint JBNLGMDCFFI, uint LNDFGNBLIIM)
	{
		AIJACDIIDKI CS_0024_003C_003E8__locals2 = new AIJACDIIDKI();
		CS_0024_003C_003E8__locals2.battleGroupId = LNDFGNBLIIM;
		return HOMJKCMHFCE.DDIKJJEAFPH(JBNLGMDCFFI).FirstOrDefault((CNIHEGJDDHA s) => s.JAOFDLKHIMD == CS_0024_003C_003E8__locals2.battleGroupId);
	}

	public AAINJJBBNDM CPBDEJODHNC(AAINJJBBNDM IAODALOHIHI, uint GJNMOOKPAPK)
	{
		if (IAODALOHIHI == null)
		{
			return null;
		}
		if (IAODALOHIHI.LLCFCPHDLLG == GJNMOOKPAPK)
		{
			return IAODALOHIHI;
		}
		if (IAODALOHIHI.OAKHFBNLBDF == 0)
		{
			return null;
		}
		foreach (uint item in LKPKEOCIFAI.HOCKKHPDLDN.GetDataById(IAODALOHIHI.OAKHFBNLBDF).BJHIGAPDGBP)
		{
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item);
			if (dataById != null && dataById.LLCFCPHDLLG == GJNMOOKPAPK)
			{
				return dataById;
			}
		}
		return null;
	}

	public int GMHOHABAGEN(uint HLFBECJGMPA)
	{
		return HOMJKCMHFCE.ABBDJGLAEJA(HLFBECJGMPA).Count;
	}

	public uint OBHJDJAFCBM(uint FIFBPMCHAIJ, uint GPOJNFLOMPO)
	{
		return CPBDEJODHNC(FIFBPMCHAIJ, GPOJNFLOMPO)?.IHCHOJFOAAJ ?? 0;
	}

	public uint OGHADLEKMNL(uint JBNLGMDCFFI)
	{
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(JBNLGMDCFFI);
		uint num = 0u;
		if (list == null)
		{
			return num;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (Singleton<MGAKAMGODCN>.Instance.MKFCKDOBIEJ(list.get_Item(i).IHCHOJFOAAJ) && Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(list.get_Item(i).IHCHOJFOAAJ) != null)
			{
				num++;
			}
		}
		return num;
	}

	public List<int> MDOPAMJBALA()
	{
		string text = PlayerPrefs.GetString(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "-WriteUnlockData", "");
		if (text.Length <= 0)
		{
			return new List<int>();
		}
		string[] array = text.Split('#');
		List<int> list = new List<int>();
		for (int i = 0; i < array.Count(); i++)
		{
			list.Add(int.Parse(array[i]));
		}
		return list;
	}

	public bool LPACOIIFIKD(uint HLFBECJGMPA)
	{
		if (HLFBECJGMPA == 0)
		{
			return true;
		}
		AMHABFANAKA dataById = LKPKEOCIFAI.OLDIKGIMAAI.GetDataById(HLFBECJGMPA, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.AKJFLNJEBCF.Length == 0)
		{
			return true;
		}
		foreach (uint item in dataById.AKJFLNJEBCF)
		{
			if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool HNBBJMBNEAE()
	{
		bool result = true;
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(11002u))
		{
			result = PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DifficultSystem", 0) > 0;
		}
		return result;
	}

	public int HGACKAHLJGL(uint JBNLGMDCFFI)
	{
		int result = 0;
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			return result;
		}
		if (dataById.NLCEOGLCJCH == 1 || dataById.NLCEOGLCJCH == 3 || dataById.NLCEOGLCJCH == 4)
		{
			result = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI).INJMNEOMHJB.Count;
		}
		else if (dataById.NLCEOGLCJCH == 2)
		{
			result = LKPKEOCIFAI.OLDIKGIMAAI.GetDataById(JBNLGMDCFFI).INJMNEOMHJB.Count;
		}
		return result;
	}

	public void IOMMMFIDGCC(int GJNMOOKPAPK, List<AAINJJBBNDM> EHMCPJICCOL)
	{
		EHMCPJICCOL.Clear();
		foreach (uint item in LKPKEOCIFAI.KDIAAJEAMFE.GetDataById(1L).BJHIGAPDGBP)
		{
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item);
			if (dataById != null && dataById.IBHFENKJCOL == GJNMOOKPAPK && JKNODBLEBBK(dataById))
			{
				EHMCPJICCOL.Add(dataById);
			}
		}
		EHMCPJICCOL.Sort((AAINJJBBNDM x1, AAINJJBBNDM x2) => x1.LOODGNLKIJB.PEJFEFKAJNC().CompareTo(x2.LOODGNLKIJB.PEJFEFKAJNC()));
	}

	public bool ABDGOMMIJMF(uint JBNLGMDCFFI)
	{
		if (JBNLGMDCFFI == 0)
		{
			return false;
		}
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.PFINJNBFBFG != 0 && !LIGDEOMJEDF(dataById.PFINJNBFBFG))
		{
			return false;
		}
		return true;
	}

	public IList<AAINJJBBNDM> FMIHICFLIGD()
	{
		List<AAINJJBBNDM> list = new List<AAINJJBBNDM>();
		foreach (uint item in LKPKEOCIFAI.FAANMFFIKHM.GetDataById(1L).GILKJABBCCK)
		{
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item);
			if (dataById != null)
			{
				list.Add(dataById);
			}
		}
		return list;
	}

	public OJKLJBHFLLF CJFEDHMKPEP(uint OGIILKBBGHL)
	{
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(OGIILKBBGHL);
		if (dataById == null)
		{
			return null;
		}
		return Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.AKLDKDNDKIP, NOFFPLPFIDD: false);
	}

	public int BLNLCPMHLIN(uint HLFBECJGMPA)
	{
		int num = 0;
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(HLFBECJGMPA);
		if (list.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < list.Count; i++)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(list.get_Item(i).AKLDKDNDKIP, NOFFPLPFIDD: false);
			if (oJKLJBHFLLF != null)
			{
				num += (int)oJKLJBHFLLF.MHNFEKEJHOA;
			}
		}
		return num;
	}

	private void DACBMJGCAPK()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AEOAJOBDNPC>(AFKDMDMGOAJ.MsgScChapters, KHHNFLIIDFL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OKELFHKEHOM>(AFKDMDMGOAJ.MsgScChapterUpdate, AHOCCJOJCLC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LJCPOEIIKAM>(AFKDMDMGOAJ.MsgScChapterTakeReward, PIPIGHJPGED);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EOLOAEHMMFM>(AFKDMDMGOAJ.MsgScChapterRefreshed, IIAHLCMIDBM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NEJFKNPFJJH>(AFKDMDMGOAJ.MsgScChapterStoryTimesUpdate, LDBJCKFBKAC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FECNKACBMPF>(AFKDMDMGOAJ.MsgScChapterHeroMode, BKJANIHFCIO);
		LPODCIIGHID.GGBAEPMBPOH<PCOILLAMMGA>(AFKDMDMGOAJ.MsgScStageResult, AFAPKJAGJHA);
	}

	public int MJGGJMECLLG(uint JBNLGMDCFFI)
	{
		return HOMJKCMHFCE.DDIKJJEAFPH(JBNLGMDCFFI).Count - EDGBDBBBEHO(JBNLGMDCFFI);
	}

	public int DDBDNMAFLDF(uint JBNLGMDCFFI)
	{
		bool flag = true;
		int result = 0;
		AMHABFANAKA dataById = LKPKEOCIFAI.OLDIKGIMAAI.GetDataById(JBNLGMDCFFI, ignoreEmpty: true);
		int num = 0;
		if (dataById != null)
		{
			num = dataById.FMKJGOBEIFK.Count;
		}
		for (uint num2 = 1u; num2 <= num; num2++)
		{
			int num3 = KIBPJBMHJPO(JBNLGMDCFFI, num2);
			if (num3 >= 2)
			{
				continue;
			}
			flag = false;
			if (dataById.OMDHGEBCLDK.ContainsKey(num2))
			{
				result = (int)num2;
				if (num3 == 0)
				{
					break;
				}
			}
		}
		if (!flag)
		{
			return result;
		}
		return -1;
	}

	public IList<uint> PEHMPLECOIE()
	{
		List<uint> list = new List<uint>();
		foreach (uint item in LKPKEOCIFAI.FAANMFFIKHM.GetDataById(1L).GILKJABBCCK)
		{
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item);
			if (dataById != null && HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.Chapter))
			{
				list.Add(dataById.OAKHFBNLBDF);
			}
		}
		return list;
	}

	public void LDBJCKFBKAC(NEJFKNPFJJH DCAPJGFNDFA)
	{
		GBPHBEAPIHA.set_Item(DCAPJGFNDFA.LIIDPALFCAF, DCAPJGFNDFA.MCOPGGAFGHL);
	}

	public uint HABIJNHLHKH()
	{
		uint num = 0u;
		for (int i = 1; i < 4; i++)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.FMBLIOABJCM.GetDataById(i)?.BJHIGAPDGBP;
			if (repeatedField != null)
			{
				for (int j = 0; j < repeatedField.Count; j++)
				{
					if (JHIENMAPIJD(repeatedField[j]))
					{
						num += JDOCHIBBGDP(repeatedField[j]);
						num += BEGHKJJJLPE(repeatedField[j]);
						if (num != 0)
						{
							break;
						}
					}
				}
			}
			if (num != 0)
			{
				break;
			}
		}
		if (num == 0)
		{
			for (int k = 0; k < LKPKEOCIFAI.OLDIKGIMAAI.Count; k++)
			{
				AMHABFANAKA aMHABFANAKA = LKPKEOCIFAI.OLDIKGIMAAI[k];
				if (JHIENMAPIJD(aMHABFANAKA.IHCHOJFOAAJ))
				{
					num += IFFCBAACGOF(aMHABFANAKA.IHCHOJFOAAJ);
					if (Singleton<KILGDGPEMBF>.Instance.PMNKEIMHDFI(aMHABFANAKA.IHCHOJFOAAJ))
					{
						num++;
					}
					if (num != 0)
					{
						break;
					}
				}
			}
		}
		if (num == 0)
		{
			foreach (FAEHAADGHNP item in LKPKEOCIFAI.JGEBGIIMNHD.GetList())
			{
				if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(item.EEMDJMFNIJO))
				{
					continue;
				}
				List<DDGLJAGIPOG> list = Singleton<KILGDGPEMBF>.Instance.DIFIJAHBGON(item.IHCHOJFOAAJ);
				for (int l = 0; l < list.Count; l++)
				{
					DDGLJAGIPOG dDGLJAGIPOG = list.get_Item(l);
					if (dDGLJAGIPOG.ANCLLGMIGPE && !dDGLJAGIPOG.EDLALKJILIH)
					{
						num++;
					}
					if (num != 0)
					{
						break;
					}
				}
				if (num != 0)
				{
					break;
				}
			}
		}
		if (num == 0 && Singleton<KILGDGPEMBF>.Instance.ANIMFDKLFLF())
		{
			num++;
		}
		if (num == 0 && Singleton<KILGDGPEMBF>.Instance.GPGELEJNFHM())
		{
			num++;
		}
		if (num == 0 && Singleton<KILGDGPEMBF>.Instance.PDGBNAGGECM())
		{
			num++;
		}
		if (num == 0 && BMEJNEBGEFM())
		{
			num++;
		}
		if (num == 0 && !HNBBJMBNEAE())
		{
			num++;
		}
		if (num == 0)
		{
			num += Singleton<KILGDGPEMBF>.Instance.OAOMEHOOOPF();
		}
		if (num == 0)
		{
			num += Singleton<KILGDGPEMBF>.Instance.IEIIONMPAGP();
		}
		return num;
	}

	private void AFAPKJAGJHA(PCOILLAMMGA FKPAKAAAKIA)
	{
		if (FKPAKAAAKIA.AKKIOHAPEMJ == EGAHAJMOIEO.Win)
		{
			HLKODPCMKNO.ONHNBHAEBMH(FKPAKAAAKIA.GICFPAGICGE);
		}
	}

	public void PHOHLNFNHDP(uint JBNLGMDCFFI)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		if (dataById != null)
		{
			AGBJGKDBNMN(dataById.OAKHFBNLBDF, dataById.LLCFCPHDLLG);
		}
	}

	public uint IKIBADJOMFE(uint JBNLGMDCFFI)
	{
		uint num = 0u;
		foreach (AFCKECHJEKA item in HOMJKCMHFCE.ABBDJGLAEJA(JBNLGMDCFFI))
		{
			if (AHKAFGDPDMG(item.IHCHOJFOAAJ))
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(item.IHCHOJFOAAJ, NOFFPLPFIDD: false);
				if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0)
				{
					num++;
					break;
				}
			}
		}
		return num;
	}

	private NJKKILMJAPE FAEFIDOOOFP(uint JBNLGMDCFFI)
	{
		return new NJKKILMJAPE
		{
			BJHIGAPDGBP = JBNLGMDCFFI
		};
	}

	public bool IPBECCCBJOO(uint JBNLGMDCFFI)
	{
		if (EJFPJHOGDCK.TryGetValue(JBNLGMDCFFI, out var value))
		{
			return value.ALEJOOIMHCO;
		}
		return false;
	}

	public uint KDLEMIEGDMB(uint BDGGAGDOJOP)
	{
		if (BDGGAGDOJOP == 2)
		{
			return 0u;
		}
		IKGAFMPCJGI dataById = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(BDGGAGDOJOP);
		uint num = 0u;
		foreach (AAINJJBBNDM item in (dataById.IHCHOJFOAAJ == 1) ? HOMJKCMHFCE.PNJEHNMBAKO() : HOMJKCMHFCE.ILEKNGDBEPF())
		{
			num += JDOCHIBBGDP(item.IHCHOJFOAAJ);
			num += BEGHKJJJLPE(item.IHCHOJFOAAJ);
			if (num != 0)
			{
				break;
			}
		}
		return num;
	}

	public void AJKCKALDPBF()
	{
		string key = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "-WriteUnlockData";
		string text = PlayerPrefs.GetString(key, "");
		text = ((text.Length > 0) ? (text + "#" + string.Join("#", LNKAJHLGBKA)) : string.Join("#", LNKAJHLGBKA));
		PlayerPrefs.SetString(key, text);
	}

	public bool ENMJPBHILBL(OBNDPEFMLBD BPLCBEMMOIE)
	{
		if (BPLCBEMMOIE.GHNANCLMLEJ == 0)
		{
			return true;
		}
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(BPLCBEMMOIE.GHNANCLMLEJ);
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.BJHIGAPDGBP, NOFFPLPFIDD: false);
		if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
		{
			return true;
		}
		return false;
	}

	public bool IKBNPALEFDN(string GALOJCAMDMG)
	{
		for (int i = 1; i < 4; i++)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.FMBLIOABJCM.GetDataById(i)?.BJHIGAPDGBP;
			if (repeatedField == null)
			{
				continue;
			}
			for (int j = 0; j < repeatedField.Count; j++)
			{
				AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById((int)repeatedField[j]);
				if (JHIENMAPIJD(dataById.IHCHOJFOAAJ))
				{
					return true;
				}
			}
		}
		return false;
	}

	public uint[] KNDNJCPNBEN(uint HLFBECJGMPA, uint IHCHOJFOAAJ, bool NCCDLLEDNMM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		uint[] array = new List<uint> { IHCHOJFOAAJ }.ToArray();
		if (array.Length != 0)
		{
			if (!NCCDLLEDNMM)
			{
				AHDGEKMHOHO(HLFBECJGMPA, array, JJKNCOLEFOO);
			}
			else
			{
				EEMIMGILPAB(HLFBECJGMPA, array, JJKNCOLEFOO);
			}
		}
		return array;
	}

	public uint GHJCEPADBHA()
	{
		List<AMHABFANAKA> list = LKPKEOCIFAI.OLDIKGIMAAI.GetList();
		list.Sort((AMHABFANAKA a, AMHABFANAKA b) => (a.OPADFCOKLIM < b.OPADFCOKLIM) ? 1 : (-1));
		uint result = list.get_Item(0).IHCHOJFOAAJ;
		for (int num = 0; num < list.Count - 1; num++)
		{
			uint num2 = list.get_Item(num).IHCHOJFOAAJ;
			if (EJFPJHOGDCK.ContainsKey(num2))
			{
				if (!EJFPJHOGDCK.get_Item(num2).HGOLLIJAOMA)
				{
					return num2;
				}
				result = num2;
				continue;
			}
			if (JHIENMAPIJD(num2))
			{
				return num2;
			}
			return result;
		}
		return result;
	}

	public bool NDALCOLCBHF(uint FKCONNJNMAI)
	{
		bool result = false;
		if (LPACOIIFIKD(FKCONNJNMAI))
		{
			result = PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_ChapterNewUnlockRedPointKey_" + FKCONNJNMAI, 0) == 0;
		}
		return result;
	}

	public int KLBFIJCOENI(uint HLFBECJGMPA)
	{
		int num = 0;
		List<AFCKECHJEKA> list = HOMJKCMHFCE.ABBDJGLAEJA(HLFBECJGMPA);
		List<uint> list2 = Singleton<APJIDFBGOHG>.Instance.KBCFFJFFLJK(11);
		for (int i = 0; i < list.Count; i++)
		{
			if ((list.get_Item(i).PAPJDGEPNMB == 2 || list.get_Item(i).PAPJDGEPNMB == 5) && list2.Contains(list.get_Item(i).IHCHOJFOAAJ))
			{
				num++;
			}
		}
		return num;
	}

	public int DICEOAAEAID(int OHGNCLJIIIE)
	{
		/*Error: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public bool GPMNADGHKBE(uint HLFBECJGMPA)
	{
		if (HLFBECJGMPA == 0)
		{
			return true;
		}
		int num = MIAFKDBIJHB(HLFBECJGMPA);
		int num2 = LKPKEOCIFAI.MFAEGLHOIMK.GetDataById(HLFBECJGMPA).BJHIGAPDGBP.Length * 3;
		return num >= num2;
	}

	public int KBBJNLFKJOG(uint HLFBECJGMPA)
	{
		int num = 0;
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(HLFBECJGMPA);
		if (list.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < list.Count; i++)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(list.get_Item(i).AKLDKDNDKIP, NOFFPLPFIDD: false);
			if (oJKLJBHFLLF != null)
			{
				num += DICEOAAEAID((int)oJKLJBHFLLF.ILCLKEOEEBF);
			}
		}
		return num;
	}

	public void KHHNFLIIDFL(AEOAJOBDNPC DCAPJGFNDFA)
	{
		EJGHMKMPEBN = true;
		EJFPJHOGDCK.Clear();
		foreach (uint key in DCAPJGFNDFA.BHNMCKJEKOB.Keys)
		{
			EJFPJHOGDCK.Add(key, DCAPJGFNDFA.BHNMCKJEKOB[key]);
		}
		GBPHBEAPIHA.Clear();
		foreach (uint key2 in DCAPJGFNDFA.HBIDNAKKDHE.Keys)
		{
			GBPHBEAPIHA.Add(key2, DCAPJGFNDFA.HBIDNAKKDHE[key2]);
		}
	}

	public void FEDDPFCICKE(uint IHCHOJFOAAJ)
	{
		FLBMOOLCBKI = IHCHOJFOAAJ;
	}

	public uint MHPJNIEDAIJ(uint JBNLGMDCFFI)
	{
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(JBNLGMDCFFI);
		if (list == null)
		{
			return 0u;
		}
		uint num = 0u;
		for (int i = 0; i < list.Count; i++)
		{
			if (Singleton<MGAKAMGODCN>.Instance.MKFCKDOBIEJ(list.get_Item(i).IHCHOJFOAAJ))
			{
				OJKLJBHFLLF oJKLJBHFLLF = CJFEDHMKPEP(list.get_Item(i).IHCHOJFOAAJ);
				if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
				{
					num++;
				}
			}
		}
		return num;
	}

	public int MIAFKDBIJHB(uint HLFBECJGMPA)
	{
		int num = 0;
		List<AFCKECHJEKA> list = HOMJKCMHFCE.ABBDJGLAEJA(HLFBECJGMPA);
		for (int i = 0; i < list.Count; i++)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(list.get_Item(i).IHCHOJFOAAJ, NOFFPLPFIDD: false);
			if (oJKLJBHFLLF != null)
			{
				num += DICEOAAEAID((int)oJKLJBHFLLF.ILCLKEOEEBF);
			}
		}
		return num;
	}

	public uint GFOELIEJPID()
	{
		List<AAINJJBBNDM> list = OGDKCHEPMPN();
		if (list == null)
		{
			return 1u;
		}
		uint num = 1u;
		if (list.Count > 0)
		{
			num = list.get_Item(0).IHCHOJFOAAJ;
		}
		foreach (AAINJJBBNDM item in list)
		{
			if (item.IBHFENKJCOL == 2)
			{
				continue;
			}
			uint num2 = item.IHCHOJFOAAJ;
			if (EJFPJHOGDCK.TryGetValue(num2, out var value))
			{
				if (!value.HGOLLIJAOMA)
				{
					return num2;
				}
				num = num2;
			}
			else
			{
				num = (JHIENMAPIJD(num2) ? num2 : num);
			}
		}
		return num;
	}

	public bool MNBKJPKBHBC(AAINJJBBNDM IAODALOHIHI)
	{
		if (IAODALOHIHI == null)
		{
			return false;
		}
		return MNBKJPKBHBC(IAODALOHIHI.OAKHFBNLBDF);
	}

	public bool BBPENBOECFA(uint IPOPMAMCKGL)
	{
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(IPOPMAMCKGL, ignoreEmpty: true);
		if (dataById != null && dataById.ABJHPHDOJHB != 0)
		{
			return MCOPGGAFGHL(dataById.IHCHOJFOAAJ) < dataById.ABJHPHDOJHB;
		}
		return true;
	}

	public void AGBJGKDBNMN(uint FIFBPMCHAIJ, uint GPOJNFLOMPO)
	{
		if (!LLADNDBDNOF.ContainsKey(FIFBPMCHAIJ))
		{
			LLADNDBDNOF.Add(FIFBPMCHAIJ, GPOJNFLOMPO);
		}
		else
		{
			LLADNDBDNOF.set_Item(FIFBPMCHAIJ, GPOJNFLOMPO);
		}
		PGCDLFJOLEL.JLMFMPLFJFL("ChapterIdByGroup{0}", (int)GPOJNFLOMPO, FIFBPMCHAIJ);
	}

	public bool JKNODBLEBBK(AAINJJBBNDM IAODALOHIHI)
	{
		if (IAODALOHIHI == null)
		{
			return false;
		}
		if (IAODALOHIHI.PAPJDGEPNMB != 1)
		{
			return false;
		}
		if (!HOMJKCMHFCE.LCKCNCHCODK(IAODALOHIHI.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.Chapter))
		{
			return false;
		}
		return ABDGOMMIJMF(IAODALOHIHI.IHCHOJFOAAJ);
	}

	public int GBDFBGAHJFO(uint ACCGGGPIHAM, int FMDHHEJLPML)
	{
		int num = 1;
		int num2 = 0;
		while (ACCGGGPIHAM != 0 && FMDHHEJLPML > 0)
		{
			uint num3 = ACCGGGPIHAM % 2;
			int num4 = FMDHHEJLPML % 2;
			if (num3 + num4 > 1)
			{
				num2 += num;
			}
			ACCGGGPIHAM = (ACCGGGPIHAM - num3) / 2;
			FMDHHEJLPML = (FMDHHEJLPML - num4) / 2;
			num *= 2;
		}
		return num2;
	}

	public bool MOIJDFLEPMP(uint HLFBECJGMPA)
	{
		if (HLFBECJGMPA == 0)
		{
			return true;
		}
		if (EJFPJHOGDCK.ContainsKey(HLFBECJGMPA))
		{
			int count = HOMJKCMHFCE.IKFINAFLAEE(HLFBECJGMPA).Count;
			int num = 0;
			foreach (uint item in EJFPJHOGDCK.get_Item(HLFBECJGMPA).OHPIEKPACMG)
			{
				CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(item);
				if (dataById.PAPJDGEPNMB == 1 || dataById.PAPJDGEPNMB == 4)
				{
					num++;
				}
			}
			if (count <= num)
			{
				return true;
			}
		}
		return false;
	}

	public bool GMAAANMFEGG(uint PAPNJOHELJJ)
	{
		if (GMAAANMFEGG(PAPNJOHELJJ, POAGNKEACJG.PLOT_POINT))
		{
			return true;
		}
		if (GMAAANMFEGG(PAPNJOHELJJ, POAGNKEACJG.FIRST_ENTER_CHAPTER))
		{
			return true;
		}
		if (GMAAANMFEGG(PAPNJOHELJJ, POAGNKEACJG.EMBATTLE_BEFORE))
		{
			return true;
		}
		if (GMAAANMFEGG(PAPNJOHELJJ, POAGNKEACJG.EMBATTLE_AFTER))
		{
			return true;
		}
		if (GMAAANMFEGG(PAPNJOHELJJ, POAGNKEACJG.SETTLE_BEFORE_SUCCESS))
		{
			return true;
		}
		if (GMAAANMFEGG(PAPNJOHELJJ, POAGNKEACJG.SETTLE_BEFORE_FAILED))
		{
			return true;
		}
		if (GMAAANMFEGG(PAPNJOHELJJ, POAGNKEACJG.RESULT_BEFORE_SUCCESS))
		{
			return true;
		}
		if (GMAAANMFEGG(PAPNJOHELJJ, POAGNKEACJG.RESULT_BEFORE_FAILED))
		{
			return true;
		}
		return false;
	}

	public int HHACCOOMFLK(uint JBNLGMDCFFI)
	{
		uint num = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI).CJFJOPHNDBB;
		int num2 = 0;
		int num3 = 0;
		foreach (uint item in LKPKEOCIFAI.MJEFLIMHJJK.GetDataById(num).BJHIGAPDGBP)
		{
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item);
			if (dataById.PAPJDGEPNMB != 4)
			{
				continue;
			}
			num2 += BLNLCPMHLIN(dataById.BJHIGAPDGBP);
			if (dataById.LLCFCPHDLLG == 3)
			{
				HFHNELNBBGO dataById2 = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(dataById.IHCHOJFOAAJ);
				if (dataById2 != null)
				{
					num3 += dataById2.BJHIGAPDGBP.Count;
				}
			}
			else if (dataById.INJMNEOMHJB.Count > 0)
			{
				num3 += (int)dataById.INJMNEOMHJB[dataById.INJMNEOMHJB.Count - 1];
			}
		}
		return Mathf.Clamp(Mathf.RoundToInt((num3 != 0) ? ((float)num2 * 100f / (float)num3) : 0f), 0, 100);
	}

	public bool GMAAANMFEGG(uint PAPNJOHELJJ, POAGNKEACJG GAGAGBNMDCH)
	{
		uint num = EGEKMMDHLGO.PFJKCMHFELJ(PAPNJOHELJJ, GAGAGBNMDCH);
		return (LKPKEOCIFAI.JPFGLMGLLJH.GetDataById(num, ignoreEmpty: true)?.CJPAPMBMOFM ?? 0) != 0;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Chapters/Chapter/Reward", NMNDMFNEPEA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AEOAJOBDNPC>(AFKDMDMGOAJ.MsgScChapters, KHHNFLIIDFL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OKELFHKEHOM>(AFKDMDMGOAJ.MsgScChapterUpdate, AHOCCJOJCLC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LJCPOEIIKAM>(AFKDMDMGOAJ.MsgScChapterTakeReward, PIPIGHJPGED);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EOLOAEHMMFM>(AFKDMDMGOAJ.MsgScChapterRefreshed, IIAHLCMIDBM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NEJFKNPFJJH>(AFKDMDMGOAJ.MsgScChapterStoryTimesUpdate, LDBJCKFBKAC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FECNKACBMPF>(AFKDMDMGOAJ.MsgScChapterHeroMode, BKJANIHFCIO);
		LPODCIIGHID.LAJFHCIHOJL<PCOILLAMMGA>(AFKDMDMGOAJ.MsgScStageResult, AFAPKJAGJHA);
	}

	public void HIEEPMPIBJD()
	{
		FLBMOOLCBKI = 0u;
		KDDGGPGNAAF = 1u;
		EJFPJHOGDCK.Clear();
		PPKHPNKHIGJ();
	}

	public void EEMIMGILPAB(uint HLFBECJGMPA, uint[] IKFDAONOKLM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LMDBKLEDKJD lMDBKLEDKJD = new LMDBKLEDKJD();
		lMDBKLEDKJD.HLGOBEKGCCA = HLFBECJGMPA;
		foreach (uint item in IKFDAONOKLM)
		{
			lMDBKLEDKJD.FNBBNBMIJLN.Add(item);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lMDBKLEDKJD, JJKNCOLEFOO);
	}

	public List<CNIHEGJDDHA> CNFOJIADBDA(uint JBNLGMDCFFI)
	{
		List<CNIHEGJDDHA> list = new List<CNIHEGJDDHA>();
		foreach (CNIHEGJDDHA item in HOMJKCMHFCE.DDIKJJEAFPH(JBNLGMDCFFI))
		{
			if ((item.PAPJDGEPNMB == 1 || item.PAPJDGEPNMB == 4 || item.PAPJDGEPNMB == 11) && !item.HJHNKAMINNI)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool BMEJNEBGEFM()
	{
		bool result = false;
		foreach (AMHABFANAKA item in LKPKEOCIFAI.OLDIKGIMAAI.GetList())
		{
			if (NDALCOLCBHF(item.IHCHOJFOAAJ))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool KODODJLEEBG(uint HLFBECJGMPA)
	{
		List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(HLFBECJGMPA);
		if (list.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(list.get_Item(i).AKLDKDNDKIP, ignoreEmpty: true) != null && (list.get_Item(i).PAPJDGEPNMB == 1 || list.get_Item(i).PAPJDGEPNMB == 2))
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(list.get_Item(i).AKLDKDNDKIP, NOFFPLPFIDD: false);
				if (oJKLJBHFLLF == null)
				{
					return false;
				}
				if (oJKLJBHFLLF.MEFJMGAHFDG.HGJEANCIOHF <= 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	public uint MFOOKHGNMPH(uint JBNLGMDCFFI)
	{
		return LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI)?.LLCFCPHDLLG ?? 1;
	}

	public CNIHEGJDDHA DLILOIIKAGF(uint JBNLGMDCFFI)
	{
		uint num = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI).EKHBJHLEMNL;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(num).BJHIGAPDGBP;
		uint num2 = repeatedField[0];
		for (int i = 0; i < repeatedField.Count; i++)
		{
			CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(repeatedField[i]);
			if (dataById != null)
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.AKLDKDNDKIP, NOFFPLPFIDD: false);
				if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG == 0L)
				{
					return dataById;
				}
				num2 = repeatedField[i];
			}
		}
		return LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(num2);
	}

	public List<CNIHEGJDDHA> KKAOKJFIOCA()
	{
		List<CNIHEGJDDHA> list = new List<CNIHEGJDDHA>();
		foreach (uint item in LKPKEOCIFAI.NFHGNKKDPII.DGEFCFFDLKL)
		{
			CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(item);
			list.Add(dataById);
		}
		return list;
	}

	public CNIHEGJDDHA DLILOIIKAGF(uint JBNLGMDCFFI, uint PFBJKALFJCM = 1u)
	{
		uint num = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI).EKHBJHLEMNL;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(num).BJHIGAPDGBP;
		uint num2 = repeatedField[0];
		for (int i = 0; i < repeatedField.Count; i++)
		{
			CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(repeatedField[i]);
			if (dataById != null && dataById.PAPJDGEPNMB == PFBJKALFJCM)
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.AKLDKDNDKIP, NOFFPLPFIDD: false);
				if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG == 0L)
				{
					return dataById;
				}
				num2 = repeatedField[i];
			}
		}
		return LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(num2);
	}

	public bool FKJDKDIEJOC(uint EBOECFBDJOD)
	{
		bool result = true;
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(EBOECFBDJOD, NOFFPLPFIDD: false);
		if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0)
		{
			result = false;
		}
		return result;
	}

	public bool IEPLHBCMDFM(uint OGIILKBBGHL)
	{
		if (OGIILKBBGHL == 0)
		{
			return true;
		}
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(OGIILKBBGHL);
		if (dataById == null)
		{
			return false;
		}
		bool flag = PEFGEBGDCDB(dataById);
		bool flag2 = CKGDAKEKHOD(dataById);
		bool flag3 = Singleton<MGAKAMGODCN>.Instance.ICBMEGOGAGN(dataById, out var _) > 0;
		if (flag & flag2)
		{
			return !flag3;
		}
		return false;
	}

	public List<uint> PADNPPOPOLM(uint IPOPMAMCKGL)
	{
		List<uint> list = new List<uint>();
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(IPOPMAMCKGL);
		if (dataById.PAPJDGEPNMB == 1 || dataById.PAPJDGEPNMB == 2)
		{
			foreach (CNIHEGJDDHA item in HOMJKCMHFCE.DDIKJJEAFPH(dataById.DDEBGGPJONC))
			{
				if (item.PAPJDGEPNMB == 11 && item.FHGHOBHELNK.Contains(IPOPMAMCKGL))
				{
					list.Add(item.IHCHOJFOAAJ);
				}
			}
		}
		return list;
	}

	public CNIHEGJDDHA FGEGBIKBFHK()
	{
		uint num = PAFJCLFLAAD(1L);
		uint num2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(num).EKHBJHLEMNL;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(num2).BJHIGAPDGBP;
		uint num3 = repeatedField[0];
		for (int i = 0; i < repeatedField.Count; i++)
		{
			CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(repeatedField[i]);
			if (dataById.DDEBGGPJONC <= 100 && dataById.PAPJDGEPNMB == 1)
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.AKLDKDNDKIP, NOFFPLPFIDD: false);
				if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG == 0L)
				{
					return dataById;
				}
				num3 = repeatedField[i];
			}
		}
		return LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(num3);
	}

	public int KIBPJBMHJPO(uint HLFBECJGMPA, uint GEGHENLENEF)
	{
		AMHABFANAKA dataById = LKPKEOCIFAI.OLDIKGIMAAI.GetDataById(HLFBECJGMPA);
		int num = MIAFKDBIJHB(HLFBECJGMPA);
		int count = dataById.INJMNEOMHJB.Count;
		bool flag = GEGHENLENEF <= count;
		uint num2 = dataById.INJMNEOMHJB[(int)(GEGHENLENEF - 1)];
		if ((num >= num2) & flag)
		{
			List<uint> list = Singleton<KILGDGPEMBF>.Instance.FMCCLCADCJA(HLFBECJGMPA);
			if (list != null)
			{
				if (list.Contains(GEGHENLENEF))
				{
					return 2;
				}
				return 1;
			}
			return 1;
		}
		return 0;
	}

	public bool MNBKJPKBHBC(uint FIFBPMCHAIJ)
	{
		NIHGECKMCPF dataById = LKPKEOCIFAI.HOCKKHPDLDN.GetDataById(FIFBPMCHAIJ);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if (JDOCHIBBGDP(item) + BEGHKJJJLPE(item) != 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool KOJKIPNHJLC(uint JBNLGMDCFFI)
	{
		List<CNIHEGJDDHA> list = CNFOJIADBDA(JBNLGMDCFFI);
		return KBBJNLFKJOG(JBNLGMDCFFI) >= list.Count * 3;
	}

	public void AFBMAFOCKNK()
	{
		if (LIFHJEMODJO != null)
		{
			OJKLJBHFLLF oJKLJBHFLLF = CJFEDHMKPEP(LIFHJEMODJO.IHCHOJFOAAJ);
			NAJDNDMGDKG = oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0;
		}
	}

	public void AHOCCJOJCLC(OKELFHKEHOM DCAPJGFNDFA)
	{
		OADHEPCJFPL CS_0024_003C_003E8__locals13 = new OADHEPCJFPL();
		CS_0024_003C_003E8__locals13.res = DCAPJGFNDFA;
		if (!EJFPJHOGDCK.ContainsKey(CS_0024_003C_003E8__locals13.res.HLGOBEKGCCA))
		{
			EJFPJHOGDCK.Add(CS_0024_003C_003E8__locals13.res.HLGOBEKGCCA, FAEFIDOOOFP(CS_0024_003C_003E8__locals13.res.HLGOBEKGCCA));
		}
		if (!EJFPJHOGDCK.get_Item(CS_0024_003C_003E8__locals13.res.HLGOBEKGCCA).OHPIEKPACMG.Contains(CS_0024_003C_003E8__locals13.res.LIIDPALFCAF))
		{
			EJFPJHOGDCK.get_Item(CS_0024_003C_003E8__locals13.res.HLGOBEKGCCA).OHPIEKPACMG.Add(CS_0024_003C_003E8__locals13.res.LIIDPALFCAF);
		}
		bool flag = EJFPJHOGDCK.get_Item(CS_0024_003C_003E8__locals13.res.HLGOBEKGCCA).HGOLLIJAOMA;
		EJFPJHOGDCK.get_Item(CS_0024_003C_003E8__locals13.res.HLGOBEKGCCA).HGOLLIJAOMA = CS_0024_003C_003E8__locals13.res.HGOLLIJAOMA;
		List<int> list = MDOPAMJBALA();
		LKPKEOCIFAI.HGMFFMCAHOO.ForcePreLoadAll();
		foreach (AAINJJBBNDM item in from c in LKPKEOCIFAI.HGMFFMCAHOO.GetList()
			where c.PAPJDGEPNMB == 1 && c.BBFLKCKKNBP.Contains(CS_0024_003C_003E8__locals13.res.HLGOBEKGCCA)
			select c)
		{
			if (!flag && CS_0024_003C_003E8__locals13.res.HGOLLIJAOMA && JHIENMAPIJD(item.IHCHOJFOAAJ) && list.IndexOf((int)item.IHCHOJFOAAJ) == -1)
			{
				PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_ChapterNewUnlockRedPointKey_" + item.IHCHOJFOAAJ, 1);
				EABJPFAKDGC = true;
				if (MPGNKLKLAMD == -1)
				{
					MPGNKLKLAMD = (int)item.IHCHOJFOAAJ;
				}
				if (LNKAJHLGBKA.IndexOf((int)item.IHCHOJFOAAJ) == -1)
				{
					LNKAJHLGBKA.Add((int)item.IHCHOJFOAAJ);
				}
			}
		}
	}

	public int DAJMEAJJEFH(uint HLFBECJGMPA, uint GEGHENLENEF)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(HLFBECJGMPA, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0;
		}
		int num = KBBJNLFKJOG(HLFBECJGMPA);
		int count = dataById.INJMNEOMHJB.Count;
		bool flag = GEGHENLENEF <= count;
		if (GEGHENLENEF > dataById.INJMNEOMHJB.Count)
		{
			return 0;
		}
		uint num2 = dataById.INJMNEOMHJB[(int)(GEGHENLENEF - 1)];
		if ((num >= num2) & flag)
		{
			if (EJFPJHOGDCK.ContainsKey(HLFBECJGMPA))
			{
				if (EJFPJHOGDCK.get_Item(HLFBECJGMPA).CDLGLPAMBLK.Contains(GEGHENLENEF))
				{
					return 2;
				}
				return 1;
			}
			return 1;
		}
		return 0;
	}

	public uint ONLGEJBGLJP(uint JBNLGMDCFFI)
	{
		uint num = 0u;
		foreach (CNIHEGJDDHA item in HOMJKCMHFCE.DDIKJJEAFPH(JBNLGMDCFFI))
		{
			if (item.PAPJDGEPNMB == 1 && EGPBMIHPMAH(item.IHCHOJFOAAJ))
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(item.AKLDKDNDKIP, NOFFPLPFIDD: false);
				if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0)
				{
					num++;
					break;
				}
			}
		}
		return num;
	}

	public AFCKECHJEKA BKDDOBPDNKN(uint JBNLGMDCFFI)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.MFAEGLHOIMK.GetDataById(JBNLGMDCFFI).BJHIGAPDGBP;
		uint num = repeatedField[0];
		for (int i = 0; i < repeatedField.Count; i++)
		{
			AFCKECHJEKA dataById = LKPKEOCIFAI.EOBCIONHJNF.GetDataById(repeatedField[i]);
			if (dataById != null)
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.IHCHOJFOAAJ, NOFFPLPFIDD: false);
				if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG == 0L)
				{
					return dataById;
				}
				num = repeatedField[i];
			}
		}
		return LKPKEOCIFAI.EOBCIONHJNF.GetDataById(num);
	}

	public void AHDGEKMHOHO(uint HLFBECJGMPA, uint[] IKFDAONOKLM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OLHFHNPIOJP oLHFHNPIOJP = new OLHFHNPIOJP();
		oLHFHNPIOJP.HLGOBEKGCCA = HLFBECJGMPA;
		foreach (uint item in IKFDAONOKLM)
		{
			oLHFHNPIOJP.FNBBNBMIJLN.Add(item);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oLHFHNPIOJP, JJKNCOLEFOO);
	}

	public uint GELIKGMAGGH()
	{
		int num = PGCDLFJOLEL.OOCOIBFDPPE("StoryDifficultyId");
		if (num == 0)
		{
			num = 1;
		}
		return FANDAEFKCAC((uint)num);
	}

	public bool KKAJFOBEGII(uint JBNLGMDCFFI)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool CKGDAKEKHOD(CNIHEGJDDHA DOIHOGIHGIF)
	{
		if (DOIHOGIHGIF == null)
		{
			LoggerHelper.Error("storyData is null!");
			return false;
		}
		return Singleton<AccountNetCmdHandler>.Instance.GetLevel() >= DOIHOGIHGIF.LBMALCOBPLO;
	}

	private void BKJANIHFCIO(FECNKACBMPF DCAPJGFNDFA)
	{
		for (int i = 0; i < DCAPJGFNDFA.HLGOBEKGCCA.Count; i++)
		{
			uint num = DCAPJGFNDFA.HLGOBEKGCCA[i];
			if (!EJFPJHOGDCK.TryGetValue(num, out var value))
			{
				value = FAEFIDOOOFP(num);
				EJFPJHOGDCK.Add(num, value);
			}
			value.ALEJOOIMHCO = DCAPJGFNDFA.PGGIPMNNIKI;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1105u, null);
	}

	public List<AAINJJBBNDM> OGDKCHEPMPN()
	{
		List<AAINJJBBNDM> list = new List<AAINJJBBNDM>();
		foreach (AAINJJBBNDM item in FMIHICFLIGD())
		{
			uint num = BGENLCLAJLN(item.OAKHFBNLBDF);
			if (num == 0 || !JHIENMAPIJD(num))
			{
				num = item.IHCHOJFOAAJ;
			}
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(num);
			if (dataById != null)
			{
				list.Add(dataById);
			}
		}
		return list;
	}

	public bool JHIENMAPIJD(uint HLFBECJGMPA)
	{
		if (HLFBECJGMPA == 0)
		{
			return true;
		}
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(HLFBECJGMPA, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.AKJFLNJEBCF.Length == 0)
		{
			return true;
		}
		foreach (uint item in dataById.AKJFLNJEBCF)
		{
			if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(item))
			{
				return false;
			}
		}
		return true;
	}

	public void BDPBKOFBOMJ(uint IHCHOJFOAAJ)
	{
		KDDGGPGNAAF = IHCHOJFOAAJ;
	}

	public List<AAINJJBBNDM> IOMMMFIDGCC(int GJNMOOKPAPK)
	{
		List<AAINJJBBNDM> list = new List<AAINJJBBNDM>();
		IOMMMFIDGCC(GJNMOOKPAPK, list);
		return list;
	}

	public void MKDJBKJABEP()
	{
		LNKAJHLGBKA.Clear();
	}

	public void PPKHPNKHIGJ()
	{
		EABJPFAKDGC = false;
		MPGNKLKLAMD = -1;
		MKDJBKJABEP();
	}
}
