using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class NAPNGFEDADM : Singleton<NAPNGFEDADM>
{
	public class IPNCBPOCKJO
	{
		public uint KOKKEMABOMA;

		public uint INBEPFFJIJG;

		public IPNCBPOCKJO(uint KOKKEMABOMA, uint INBEPFFJIJG)
		{
			this.KOKKEMABOMA = KOKKEMABOMA;
			this.INBEPFFJIJG = INBEPFFJIJG;
		}
	}

	private Dictionary<uint, IIEPDANBDNC> OCNDFOPPGCO = new Dictionary<uint, IIEPDANBDNC>();

	private List<uint> BNKECLOMEAH = new List<uint>();

	private List<uint> DNPBEFNBHAL = new List<uint>();

	private MapField<uint, uint> CHLBOGGCHEM = new MapField<uint, uint>();

	private List<IPNCBPOCKJO> PDHDKEAABOI = new List<IPNCBPOCKJO>();

	public uint DJJMOAGGBOH = 1u;

	[CompilerGenerated]
	private uint EFNMNEDOCHH__BackingField;

	[CompilerGenerated]
	private uint KIOBFCIKAIM__BackingField = 30u;

	public uint EHNOAMEJGOC
	{
		[CompilerGenerated]
		get
		{
			return EFNMNEDOCHH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EFNMNEDOCHH__BackingField = value;
		}
	}

	public uint LDCLJDKLIOG
	{
		[CompilerGenerated]
		get
		{
			return KIOBFCIKAIM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIOBFCIKAIM__BackingField = value;
		}
	}

	public bool JFDJPDIBFBN(uint FJGOPDGHPHJ, uint IMMJDDPMPDO)
	{
		bool flag = NIOPHPDKINE(FJGOPDGHPHJ);
		bool flag2 = KNKJBCBNCEG(FJGOPDGHPHJ);
		uint aMBEGJFIDFJ = EECNIGMFAAM(IMMJDDPMPDO, FJGOPDGHPHJ);
		bool flag3 = ACEDAEPMGNM(aMBEGJFIDFJ);
		return flag & flag2 & flag3;
	}

	public void AFIHGKGOFDJ(PGPFKAJBGHN IHIJNGMLPPK)
	{
		CHLBOGGCHEM.Clear();
		CHLBOGGCHEM = IHIJNGMLPPK.BGOBEEDFHOL;
		PDHDKEAABOI.Clear();
		foreach (KeyValuePair<uint, uint> item in CHLBOGGCHEM)
		{
			if (LKPKEOCIFAI.IJPCIMBHPLN.GetDataById(item.Key, ignoreEmpty: true) != null)
			{
				PDHDKEAABOI.Add(new IPNCBPOCKJO(item.Key, item.Value));
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PGPFKAJBGHN>(AFKDMDMGOAJ.MsgScDarkZoneRaid, AFIHGKGOFDJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GDLBNPGDLIM>(AFKDMDMGOAJ.MsgScDarkZoneStageInfo, BJBALINFKNK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OLHHALNDCGH>(AFKDMDMGOAJ.MsgScDarkZoneCarInfo, EPOJJBFMNNC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EHNPJLIEACC>(AFKDMDMGOAJ.MsgScDarkZoneCarLevelUp, FFFEPGHDCHJ);
	}

	public void HIEEPMPIBJD()
	{
		BNKECLOMEAH.Clear();
		DNPBEFNBHAL.Clear();
		CHLBOGGCHEM.Clear();
		PDHDKEAABOI.Clear();
	}

	public List<LEPDNFFINIH> EMFLHLMMDOF(uint JCHCGIMHCJB, bool LBOHAHPMCJI = true)
	{
		List<LEPDNFFINIH> list = LKPKEOCIFAI.EBNPHPCEDJJ.GetList();
		foreach (LEPDNFFINIH item in list)
		{
			if (item.KAHGELLCBMA == JCHCGIMHCJB)
			{
				list.Add(item);
			}
		}
		if (LBOHAHPMCJI)
		{
			list.Sort((LEPDNFFINIH l, LEPDNFFINIH r) => (int)(l.IHCHOJFOAAJ - r.IHCHOJFOAAJ));
		}
		return list;
	}

	public List<uint> JCONKGCMDFB()
	{
		return DNPBEFNBHAL;
	}

	public bool ACEDAEPMGNM(uint AMBEGJFIDFJ)
	{
		bool flag = PGDIAPIFKNB(AMBEGJFIDFJ);
		bool flag2 = FPKHBAGHJNK(AMBEGJFIDFJ);
		return flag & flag2;
	}

	public void IMHAEAOELBO(uint IMMJDDPMPDO)
	{
		uint num = ICFLMLPCGLO(OABCBKACBDC.ActivityDarkzone, IMMJDDPMPDO);
		if (num == 0)
		{
			LoggerHelper.Error("当前暗区活动阶段异常,所属活动ID为0");
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DBACNBKLCML.GetDataById(num).BJHIGAPDGBP;
		for (int num2 = repeatedField.Count - 1; num2 >= 0; num2--)
		{
			LEPDNFFINIH dataById = LKPKEOCIFAI.EBNPHPCEDJJ.GetDataById(repeatedField[num2]);
			for (int i = 0; i < dataById.ENGFHMBAOPF.Count; i++)
			{
				if (JFDJPDIBFBN(dataById.ENGFHMBAOPF[i], IMMJDDPMPDO))
				{
					BNKECLOMEAH.Add(dataById.ENGFHMBAOPF[i]);
				}
			}
		}
	}

	public void POABNMMNMHN(uint FCOKPLKDGLF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LIHGCGODAFB lIHGCGODAFB = new LIHGCGODAFB();
		lIHGCGODAFB.HADLJHNHFNC = FCOKPLKDGLF;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lIHGCGODAFB, JJKNCOLEFOO);
	}

	public void DJMFFAOEPIC(uint IMMJDDPMPDO)
	{
		if (BNKECLOMEAH.Count == 0)
		{
			IMHAEAOELBO(IMMJDDPMPDO);
		}
		uint num = ICFLMLPCGLO(OABCBKACBDC.ActivityDarkzone, IMMJDDPMPDO);
		if (num == 0)
		{
			LoggerHelper.Error("当前暗区活动阶段异常,所属活动ID为0");
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DBACNBKLCML.GetDataById(num).BJHIGAPDGBP;
		for (int num2 = repeatedField.Count - 1; num2 >= 0; num2--)
		{
			LEPDNFFINIH dataById = LKPKEOCIFAI.EBNPHPCEDJJ.GetDataById(repeatedField[num2]);
			for (int i = 0; i < dataById.ENGFHMBAOPF.Count; i++)
			{
				if (!BNKECLOMEAH.Contains(dataById.ENGFHMBAOPF[i]) && JFDJPDIBFBN(dataById.ENGFHMBAOPF[i], IMMJDDPMPDO))
				{
					BNKECLOMEAH.Add(dataById.ENGFHMBAOPF[i]);
					DNPBEFNBHAL.Add(dataById.ENGFHMBAOPF[i]);
				}
			}
		}
	}

	public IIEPDANBDNC MHOBKENEOLJ(uint FJGOPDGHPHJ)
	{
		if (OCNDFOPPGCO.TryGetValue(FJGOPDGHPHJ, out var value))
		{
			return value;
		}
		return null;
	}

	public EEBBCFGHCNF NIIKJEOAFPM(HFDGLKCLBDM HDJIJGPCHHM)
	{
		IIEPDANBDNC iIEPDANBDNC = MHOBKENEOLJ(HDJIJGPCHHM.JBCIIOFOBAC);
		int num = 0;
		if (iIEPDANBDNC != null)
		{
			num = iIEPDANBDNC.OOPCDMFNNIE;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.BBIALHCNJFP.GetDataById(HDJIJGPCHHM.OLDJBOELFOL).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			EEBBCFGHCNF dataById = LKPKEOCIFAI.JDADLIONFBJ.GetDataById(repeatedField[i]);
			if (dataById.PLBJLNMMDCI.Count == 1)
			{
				if (num >= dataById.PLBJLNMMDCI[0])
				{
					return dataById;
				}
			}
			else if (dataById.PLBJLNMMDCI.Count == 2 && num >= dataById.PLBJLNMMDCI[0] && num <= dataById.PLBJLNMMDCI[1])
			{
				return dataById;
			}
		}
		return null;
	}

	public void OCCOCMNGFOJ()
	{
		DNPBEFNBHAL.Clear();
	}

	public int DFECANMOOHG(FIIHKPPPKLA OBEPKIONOOC)
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < OBEPKIONOOC.PJGLDKEOBNI)
		{
			return -1;
		}
		if (num >= OBEPKIONOOC.INGKKACELNO && num <= OBEPKIONOOC.ONICPOLHFEP)
		{
			return 0;
		}
		if (num > OBEPKIONOOC.ONICPOLHFEP)
		{
			return 1;
		}
		return -1;
	}

	public void LMHLCKHBCDE(uint JJDBINEHHEK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AJMPGDCHCHG aJMPGDCHCHG = new AJMPGDCHCHG();
		aJMPGDCHCHG.CBLHHMLLKCE = JJDBINEHHEK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aJMPGDCHCHG, JJKNCOLEFOO);
	}

	public CDPIKJODCFN.CJOBGLMBHBN FBLMGPNOEKF(uint IMMJDDPMPDO, uint KDABBICNPDJ)
	{
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(IMMJDDPMPDO);
		if (dataById == null || dataById.DJLAMPPNPGE.Count < 3)
		{
			return CDPIKJODCFN.CJOBGLMBHBN.NotOpen;
		}
		if (KDABBICNPDJ == dataById.DJLAMPPNPGE[0])
		{
			return CDPIKJODCFN.CJOBGLMBHBN.WarmUp;
		}
		if (KDABBICNPDJ == dataById.DJLAMPPNPGE[1])
		{
			return CDPIKJODCFN.CJOBGLMBHBN.Official;
		}
		if (KDABBICNPDJ == dataById.DJLAMPPNPGE[2])
		{
			return CDPIKJODCFN.CJOBGLMBHBN.End;
		}
		return CDPIKJODCFN.CJOBGLMBHBN.NotOpen;
	}

	public uint NPIHFANDIDC(OABCBKACBDC PAPJDGEPNMB, uint IMMJDDPMPDO)
	{
		uint num = ICFLMLPCGLO(PAPJDGEPNMB, IMMJDDPMPDO);
		if (num == 0)
		{
			return 0u;
		}
		return LKPKEOCIFAI.HNGKHKHEJIF.GetDataById(num)?.NBEHGAGCKEG ?? 0;
	}

	public uint LLEIBKGIJPM()
	{
		return 1u;
	}

	public void OOHNHCFNMLO()
	{
		PDHDKEAABOI.Clear();
	}

	public bool OCECJLIOJKB(uint AMBEGJFIDFJ, uint IMMJDDPMPDO)
	{
		if (CEIIFLHKDLP(AMBEGJFIDFJ, IMMJDDPMPDO) == 0 && ACEDAEPMGNM(AMBEGJFIDFJ))
		{
			return true;
		}
		return false;
	}

	public RepeatedField<uint> MMDGLEBNCBH(uint FJGOPDGHPHJ)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public bool IKEFCPBNLJP()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public int CMNAKKAGEJG(uint BDEGDFOMCGA)
	{
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(BDEGDFOMCGA);
		FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.PFINJNBFBFG);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById2.PJGLDKEOBNI)
		{
			return -1;
		}
		if (num >= dataById2.INGKKACELNO && num <= dataById2.ONICPOLHFEP)
		{
			return 0;
		}
		if (num > dataById2.ONICPOLHFEP)
		{
			return 1;
		}
		return -1;
	}

	public void FDDMECIENCK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AAAGJGHNOLP dKMPBDOFJNA = new AAAGJGHNOLP();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool KNKJBCBNCEG(uint FJGOPDGHPHJ)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void FFFEPGHDCHJ(EHNPJLIEACC IHIJNGMLPPK)
	{
		EHNOAMEJGOC = IHIJNGMLPPK.CBLHHMLLKCE;
	}

	public bool BPAEGBEKECN(uint FJGOPDGHPHJ)
	{
		IIEPDANBDNC iIEPDANBDNC = MHOBKENEOLJ(FJGOPDGHPHJ);
		if (iIEPDANBDNC == null || iIEPDANBDNC.BFNMHCFDELN == 0)
		{
			return false;
		}
		return true;
	}

	public KCGABDGICPG IJJPLJFIKJF(uint IMMJDDPMPDO, CDPIKJODCFN.CJOBGLMBHBN DCNCKLOKFJM)
	{
		DALANANJKPD dALANANJKPD = JGIAOACHANF(IMMJDDPMPDO);
		if (dALANANJKPD == null)
		{
			return null;
		}
		bool flag = dALANANJKPD.FOPMADAGIDE.Count == 1;
		foreach (uint item in dALANANJKPD.FOPMADAGIDE)
		{
			KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(item);
			if (dataById != null)
			{
				MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
				if (dataById2 != null && (flag || dataById2.BHOIKAIOJIH == (uint)DCNCKLOKFJM))
				{
					return dataById;
				}
			}
		}
		return null;
	}

	public uint ICFLMLPCGLO(OABCBKACBDC PAPJDGEPNMB, uint IMMJDDPMPDO, CDPIKJODCFN.CJOBGLMBHBN HPEBKADCKGA = CDPIKJODCFN.CJOBGLMBHBN.NotOpen)
	{
		DALANANJKPD dALANANJKPD = JGIAOACHANF(IMMJDDPMPDO);
		if (dALANANJKPD == null)
		{
			return 0u;
		}
		CDPIKJODCFN.CJOBGLMBHBN cJOBGLMBHBN = DKBLOCMJINJ(IMMJDDPMPDO);
		if (HPEBKADCKGA != CDPIKJODCFN.CJOBGLMBHBN.NotOpen)
		{
			cJOBGLMBHBN = HPEBKADCKGA;
		}
		KCGABDGICPG kCGABDGICPG = null;
		switch (cJOBGLMBHBN)
		{
		case CDPIKJODCFN.CJOBGLMBHBN.WarmUp:
			kCGABDGICPG = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dALANANJKPD.FOPMADAGIDE[0]);
			break;
		case CDPIKJODCFN.CJOBGLMBHBN.Official:
			kCGABDGICPG = ((dALANANJKPD.FOPMADAGIDE.Count != 1 && dALANANJKPD.FOPMADAGIDE.Count != 2) ? LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dALANANJKPD.FOPMADAGIDE[1]) : LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dALANANJKPD.FOPMADAGIDE[0]));
			break;
		case CDPIKJODCFN.CJOBGLMBHBN.OfficialDown:
			kCGABDGICPG = ((dALANANJKPD.FOPMADAGIDE.Count != 1) ? LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dALANANJKPD.FOPMADAGIDE[2]) : LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dALANANJKPD.FOPMADAGIDE[0]));
			break;
		case CDPIKJODCFN.CJOBGLMBHBN.End:
			kCGABDGICPG = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dALANANJKPD.FOPMADAGIDE[dALANANJKPD.FOPMADAGIDE.Length - 1]);
			break;
		}
		MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(kCGABDGICPG.FNFIJGALEAC);
		if (dataById != null && dataById.JFGMAJNDNND.TryGetValue((uint)PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return 0u;
	}

	public void EPOJJBFMNNC(OLHHALNDCGH IHIJNGMLPPK)
	{
		EHNOAMEJGOC = IHIJNGMLPPK.CBLHHMLLKCE;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PGPFKAJBGHN>(AFKDMDMGOAJ.MsgScDarkZoneRaid, AFIHGKGOFDJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GDLBNPGDLIM>(AFKDMDMGOAJ.MsgScDarkZoneRaid, BJBALINFKNK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OLHHALNDCGH>(AFKDMDMGOAJ.MsgScDarkZoneCarInfo, EPOJJBFMNNC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EHNPJLIEACC>(AFKDMDMGOAJ.MsgScDarkZoneCarLevelUp, FFFEPGHDCHJ);
	}

	public uint LELEBMAEPBJ(uint IMMJDDPMPDO)
	{
		uint num = ICFLMLPCGLO(OABCBKACBDC.ActivityDarkzone, IMMJDDPMPDO);
		if (num == 0)
		{
			LoggerHelper.Error("当前暗区活动阶段异常,所属活动ID为0,如果是跨阶段时提示可忽略");
			return 0u;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DBACNBKLCML.GetDataById(num).BJHIGAPDGBP;
		uint result = 1u;
		for (int num2 = repeatedField.Count - 1; num2 >= 0; num2--)
		{
			LEPDNFFINIH dataById = LKPKEOCIFAI.EBNPHPCEDJJ.GetDataById(repeatedField[num2]);
			for (int i = 0; i < dataById.ENGFHMBAOPF.Count; i++)
			{
				if (JFDJPDIBFBN(dataById.ENGFHMBAOPF[i], IMMJDDPMPDO))
				{
					return dataById.IHCHOJFOAAJ;
				}
			}
		}
		return result;
	}

	public void GOGBBNOHLPF(uint AMBEGJFIDFJ, uint IMMJDDPMPDO)
	{
		if (ACEDAEPMGNM(AMBEGJFIDFJ))
		{
			PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_CarrierPhase_" + AMBEGJFIDFJ + "_" + IMMJDDPMPDO, 1);
		}
	}

	public DALANANJKPD JGIAOACHANF(uint IMMJDDPMPDO)
	{
		DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(IMMJDDPMPDO, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		KCGABDGICPG kCGABDGICPG = null;
		KCGABDGICPG kCGABDGICPG2 = null;
		if (dataById.FOPMADAGIDE.Count == 1)
		{
			KCGABDGICPG dataById2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById.FOPMADAGIDE[0]);
			FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.JCBIJCJMMHJ);
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num >= dataById3.PJGLDKEOBNI && num <= dataById3.DPNEGCDHJHI)
			{
				return dataById;
			}
		}
		else
		{
			kCGABDGICPG = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById.FOPMADAGIDE[0]);
			kCGABDGICPG2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById.FOPMADAGIDE[dataById.FOPMADAGIDE.Count - 1]);
			FIIHKPPPKLA dataById4 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(kCGABDGICPG.JCBIJCJMMHJ);
			FIIHKPPPKLA dataById5 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(kCGABDGICPG2.JCBIJCJMMHJ);
			long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num2 >= dataById4.PJGLDKEOBNI && num2 <= dataById5.DPNEGCDHJHI)
			{
				return dataById;
			}
		}
		return null;
	}

	public int CEIIFLHKDLP(uint AMBEGJFIDFJ, uint IMMJDDPMPDO)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_CarrierPhase_" + AMBEGJFIDFJ + "_" + IMMJDDPMPDO, 0);
	}

	public long PJEKPBJKBIN(uint LLNKCKNAAMD)
	{
		CDPIKJODCFN.CJOBGLMBHBN dCNCKLOKFJM = Singleton<NAPNGFEDADM>.Instance.DKBLOCMJINJ(Singleton<FDBHFFLALCK>.Instance.FKGAHJNLFDI);
		KCGABDGICPG kCGABDGICPG = Singleton<NAPNGFEDADM>.Instance.IJJPLJFIKJF(Singleton<FDBHFFLALCK>.Instance.FKGAHJNLFDI, dCNCKLOKFJM);
		return LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(kCGABDGICPG.JCBIJCJMMHJ).INGKKACELNO + LKPKEOCIFAI.EBNPHPCEDJJ.GetDataById(LLNKCKNAAMD).DJJAOGCGMCE * 60;
	}

	public uint EECNIGMFAAM(uint IMMJDDPMPDO, uint JIIPEPEMJPO)
	{
		uint num = ICFLMLPCGLO(OABCBKACBDC.ActivityDarkzone, IMMJDDPMPDO);
		if (num == 0)
		{
			LoggerHelper.Error("当前暗区活动阶段异常,所属活动ID为0");
			return 1u;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DBACNBKLCML.GetDataById(num).BJHIGAPDGBP;
		uint result = 1u;
		for (int num2 = repeatedField.Count - 1; num2 >= 0; num2--)
		{
			LEPDNFFINIH dataById = LKPKEOCIFAI.EBNPHPCEDJJ.GetDataById(repeatedField[num2]);
			if (dataById.ENGFHMBAOPF.Contains(JIIPEPEMJPO))
			{
				return dataById.IHCHOJFOAAJ;
			}
		}
		return result;
	}

	public bool NIOPHPDKINE(uint FJGOPDGHPHJ)
	{
		return true;
	}

	public bool FPKHBAGHJNK(uint LLNKCKNAAMD)
	{
		long num = PJEKPBJKBIN(LLNKCKNAAMD);
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= num;
	}

	public bool PGDIAPIFKNB(uint LLNKCKNAAMD)
	{
		uint num = Singleton<NAPNGFEDADM>.Instance.LLEIBKGIJPM();
		LEPDNFFINIH dataById = LKPKEOCIFAI.EBNPHPCEDJJ.GetDataById(LLNKCKNAAMD);
		return num >= dataById.AHEIHDIPCHF;
	}

	public void HLMMEDCLDFI(int KBCJCGAFNKB, uint FJGOPDGHPHJ, uint FCOKPLKDGLF, uint NKBBNGPFBGD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BNFONJJPAOJ bNFONJJPAOJ = new BNFONJJPAOJ();
		bNFONJJPAOJ.JPBCIDJEJIH = KBCJCGAFNKB;
		bNFONJJPAOJ.GICFPAGICGE = FJGOPDGHPHJ;
		bNFONJJPAOJ.HADLJHNHFNC = FCOKPLKDGLF;
		bNFONJJPAOJ.HKPCCJADGAE = NKBBNGPFBGD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bNFONJJPAOJ, JJKNCOLEFOO);
	}

	public void BJBALINFKNK(GDLBNPGDLIM IHIJNGMLPPK)
	{
		OCNDFOPPGCO = IHIJNGMLPPK.LCKPJBPHNOJ.ToDictionary((IIEPDANBDNC item) => item.GICFPAGICGE);
		DJMFFAOEPIC(Singleton<FDBHFFLALCK>.Instance.FKGAHJNLFDI);
	}

	public bool HBMDKPCMDCP(OABCBKACBDC PAPJDGEPNMB, uint IMMJDDPMPDO)
	{
		DALANANJKPD dALANANJKPD = Singleton<NAPNGFEDADM>.Instance.JGIAOACHANF(IMMJDDPMPDO);
		if (dALANANJKPD == null)
		{
			return false;
		}
		DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < dALANANJKPD.FOPMADAGIDE.Count; i++)
		{
			uint num = dALANANJKPD.FOPMADAGIDE[i];
			if (CMNAKKAGEJG(num) == 0)
			{
				KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(num);
				if (LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC).IHKPHLFBMKJ.ContainsKey((uint)PAPJDGEPNMB))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void NNBIGPAHLAC(RepeatedField<PGCEMCDNEJI> JPFCMHEDDEJ, bool LCLMAJGCADD = true)
	{
		if (LCLMAJGCADD)
		{
			PDHDKEAABOI.Clear();
		}
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			IPNCBPOCKJO item = new IPNCBPOCKJO(JPFCMHEDDEJ[i].HFECNFHCGGM, JPFCMHEDDEJ[i].MBDABOECGJH);
			if (LKPKEOCIFAI.IJPCIMBHPLN.GetDataById(JPFCMHEDDEJ[i].HFECNFHCGGM, ignoreEmpty: true) != null)
			{
				PDHDKEAABOI.Add(item);
			}
		}
	}

	public List<IPNCBPOCKJO> FLNPBBDBDGO()
	{
		return PDHDKEAABOI;
	}

	public bool OFEMMKHHMMP(uint IGPGKHAHNBI)
	{
		return Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.SimCafeGrade, IGPGKHAHNBI);
	}

	public string LHJAIFEPPIE(uint FJGOPDGHPHJ)
	{
		return string.Empty;
	}

	public CDPIKJODCFN.CJOBGLMBHBN DKBLOCMJINJ(uint IMMJDDPMPDO)
	{
		DALANANJKPD dALANANJKPD = JGIAOACHANF(IMMJDDPMPDO);
		CDPIKJODCFN.CJOBGLMBHBN result = CDPIKJODCFN.CJOBGLMBHBN.NotOpen;
		if (dALANANJKPD == null)
		{
			return result;
		}
		if (dALANANJKPD.FOPMADAGIDE.Count == 1)
		{
			result = CDPIKJODCFN.CJOBGLMBHBN.Official;
		}
		else if (dALANANJKPD.FOPMADAGIDE.Count == 2)
		{
			int num = CMNAKKAGEJG(dALANANJKPD.FOPMADAGIDE[0]);
			int num2 = CMNAKKAGEJG(dALANANJKPD.FOPMADAGIDE[1]);
			if (num == 0)
			{
				KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dALANANJKPD.FOPMADAGIDE[0]);
				if (dataById != null)
				{
					MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
					if (dataById2 != null)
					{
						result = (CDPIKJODCFN.CJOBGLMBHBN)dataById2.BHOIKAIOJIH;
					}
				}
			}
			if (num2 == 0)
			{
				KCGABDGICPG dataById3 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dALANANJKPD.FOPMADAGIDE[1]);
				if (dataById3 != null)
				{
					MFNFLIEADHP dataById4 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById3.FNFIJGALEAC);
					if (dataById4 != null)
					{
						result = (CDPIKJODCFN.CJOBGLMBHBN)dataById4.BHOIKAIOJIH;
					}
				}
			}
		}
		else
		{
			int num3 = CMNAKKAGEJG(dALANANJKPD.FOPMADAGIDE[0]);
			int num4 = CMNAKKAGEJG(dALANANJKPD.FOPMADAGIDE[dALANANJKPD.FOPMADAGIDE.Count - 1]);
			if (num3 == -1 || num4 == 1)
			{
				result = CDPIKJODCFN.CJOBGLMBHBN.NotOpen;
			}
			if (num3 == 0)
			{
				result = CDPIKJODCFN.CJOBGLMBHBN.WarmUp;
			}
			if (num4 == 0)
			{
				result = CDPIKJODCFN.CJOBGLMBHBN.End;
			}
			if (CMNAKKAGEJG(dALANANJKPD.FOPMADAGIDE[1]) == 0)
			{
				result = CDPIKJODCFN.CJOBGLMBHBN.Official;
			}
			if (dALANANJKPD.FOPMADAGIDE.Count == 4 && CMNAKKAGEJG(dALANANJKPD.FOPMADAGIDE[2]) == 0)
			{
				result = CDPIKJODCFN.CJOBGLMBHBN.OfficialDown;
			}
		}
		return result;
	}

	public uint AAAOPEBADGF(uint IMMJDDPMPDO)
	{
		uint num = ICFLMLPCGLO(OABCBKACBDC.ActivityDarkzone, IMMJDDPMPDO);
		if (num == 0)
		{
			return 0u;
		}
		NOGLOCMNNPG dataById = LKPKEOCIFAI.HNGKHKHEJIF.GetDataById(num);
		if (dataById == null)
		{
			return 0u;
		}
		uint bIHGBDDFFIH = dataById.IDHNKHMOEHN;
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(bIHGBDDFFIH) || DKBLOCMJINJ(IMMJDDPMPDO) == CDPIKJODCFN.CJOBGLMBHBN.End)
		{
			return 0u;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DBACNBKLCML.GetDataById(num).BJHIGAPDGBP;
		uint num2 = 0u;
		for (int num3 = repeatedField.Count - 1; num3 >= 0; num3--)
		{
			uint aMBEGJFIDFJ = LKPKEOCIFAI.EBNPHPCEDJJ.GetDataById(repeatedField[num3]).IHCHOJFOAAJ;
			if (ACEDAEPMGNM(aMBEGJFIDFJ) && CEIIFLHKDLP(aMBEGJFIDFJ, IMMJDDPMPDO) == 0)
			{
				num2++;
			}
		}
		return num2;
	}
}
