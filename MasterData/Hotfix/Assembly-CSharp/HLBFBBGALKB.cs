using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class HLBFBBGALKB : global::IDMLPJNFGGC<HLBFBBGALKB>, EPHGNHELIJI
{
	private bool DLBMCFGOBAB;

	public uint IGFLOGDHBIE;

	public uint HADLJHNHFNC;

	[CompilerGenerated]
	private long NAOHFMAMAEN__BackingField;

	[CompilerGenerated]
	private long KCJKAALEAFC__BackingField;

	private readonly Dictionary<uint, bool> HPBCCOONBHM = new Dictionary<uint, bool>();

	private readonly Dictionary<uint, uint> KJCFEKCPIJF = new Dictionary<uint, uint>();

	private readonly Dictionary<uint, uint> BJPIPJJJABL = new Dictionary<uint, uint>();

	private readonly Dictionary<uint, uint> KDEJGALAICC = new Dictionary<uint, uint>();

	private readonly Dictionary<uint, uint> FAHMNKHKBFH = new Dictionary<uint, uint>();

	public long ONICPOLHFEP
	{
		[CompilerGenerated]
		get
		{
			return NAOHFMAMAEN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NAOHFMAMAEN__BackingField = value;
		}
	}

	public long INGKKACELNO
	{
		[CompilerGenerated]
		get
		{
			return KCJKAALEAFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KCJKAALEAFC__BackingField = value;
		}
	}

	public DICHBKPMNOC EGLPDPCLLEL => LKPKEOCIFAI.HMFIPOCOPNO.GetDataById(HADLJHNHFNC);

	private void LHHNLIMKJJO()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(IGFLOGDHBIE);
		if (dataById != null)
		{
			INGKKACELNO = dataById.INGKKACELNO;
			ONICPOLHFEP = dataById.ONICPOLHFEP;
		}
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (IGFLOGDHBIE != 0)
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
			DICHBKPMNOC dataById2 = LKPKEOCIFAI.HMFIPOCOPNO.GetDataById(uint.Parse(dataById.BIHHIMKLKGC));
			foreach (uint item in LKPKEOCIFAI.CPBAIFJILOF.GetDataById(dataById2.MBGCGHNLCCB).GICFPAGICGE)
			{
				AOPONOIBMIH dataById3 = LKPKEOCIFAI.NHDPBBIHNDA.GetDataById(item);
				uint num = MMPEBAHFKCC(item);
				int count = dataById3.IDECMBCPBOA.Count;
				int num2 = (1 << count) - 1;
				if (num != num2)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public Dictionary<uint, uint> HFKDJLBDDED()
	{
		return FAHMNKHKBFH;
	}

	public void CMEGDLFBICN(uint HLOPDBPOJAI, uint PAPNJOHELJJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GEHGKOMLBGM gEHGKOMLBGM = new GEHGKOMLBGM();
		gEHGKOMLBGM.KPHCPDGPJBC = HLOPDBPOJAI;
		gEHGKOMLBGM.GICFPAGICGE = PAPNJOHELJJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gEHGKOMLBGM, JJKNCOLEFOO);
	}

	public unsafe void LPGHBBNLIFA()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ > *(int*)(nint)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PAFDPLKGPAO(uint HLOPDBPOJAI, uint PAPNJOHELJJ, uint MKLGCENPBKL, uint CFPDINLKEEA, uint CLJAGNNBCDP, uint PLDNADKNAIA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AFNBOIGJCNA aFNBOIGJCNA = new AFNBOIGJCNA();
		aFNBOIGJCNA.KPHCPDGPJBC = HLOPDBPOJAI;
		aFNBOIGJCNA.GICFPAGICGE = PAPNJOHELJJ;
		aFNBOIGJCNA.FHGFCABIMMN = MKLGCENPBKL;
		aFNBOIGJCNA.OOPCDMFNNIE = CFPDINLKEEA;
		aFNBOIGJCNA.DDOLBPDKLFN = new AFNBOIGJCNA.ENBHJBMBDGE.MBGPFFLJPBB();
		aFNBOIGJCNA.DDOLBPDKLFN.DNGKFEIIPPF = CLJAGNNBCDP;
		aFNBOIGJCNA.DDOLBPDKLFN.KMJFHKHIHJC = PLDNADKNAIA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aFNBOIGJCNA, JJKNCOLEFOO);
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PGCFEBELDIH>(AFKDMDMGOAJ.MsgScOperationMiniGameInfo, LEMDFKONFLD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AHJGBCJDABI>(AFKDMDMGOAJ.MsgScOperationMiniGameStart, LIIIJDOGNNP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NMCJPGLPINM>(AFKDMDMGOAJ.MsgScOperationMiniGameFinish, JCALMPPPDBC);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/FlipCard", EILLGENKDDA);
	}

	public bool DGBDMECCNMH(uint PAPNJOHELJJ)
	{
		if (!DLBMCFGOBAB)
		{
			return false;
		}
		if (HPBCCOONBHM.ContainsKey(PAPNJOHELJJ))
		{
			return HPBCCOONBHM.get_Item(PAPNJOHELJJ);
		}
		return false;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PGCFEBELDIH>(AFKDMDMGOAJ.MsgScOperationMiniGameInfo, LEMDFKONFLD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AHJGBCJDABI>(AFKDMDMGOAJ.MsgScOperationMiniGameStart, LIIIJDOGNNP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NMCJPGLPINM>(AFKDMDMGOAJ.MsgScOperationMiniGameFinish, JCALMPPPDBC);
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/FlipCard");
	}

	public void HNDFANIKKLI(uint PGCEFKDEIDD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IGFLOGDHBIE = PGCEFKDEIDD;
		ADKLBIGEDKJ aDKLBIGEDKJ = new ADKLBIGEDKJ();
		aDKLBIGEDKJ.KPHCPDGPJBC = PGCEFKDEIDD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aDKLBIGEDKJ, JJKNCOLEFOO);
	}

	private int EILLGENKDDA(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		return (int)FIHBBJAHPIM(IGFLOGDHBIE);
	}

	public void KHKBLAPHDOF(uint HLOPDBPOJAI, uint BBADBPKMNDA)
	{
		IGFLOGDHBIE = HLOPDBPOJAI;
		HADLJHNHFNC = BBADBPKMNDA;
		LHHNLIMKJJO();
		HNDFANIKKLI(IGFLOGDHBIE);
	}

	public uint MMPEBAHFKCC(uint PAPNJOHELJJ)
	{
		if (!DLBMCFGOBAB)
		{
			return 0u;
		}
		if (KDEJGALAICC.ContainsKey(PAPNJOHELJJ))
		{
			return KDEJGALAICC.get_Item(PAPNJOHELJJ);
		}
		return 0u;
	}

	public uint OLAENDLDPNA(uint PAPNJOHELJJ)
	{
		if (!DLBMCFGOBAB)
		{
			return 0u;
		}
		if (BJPIPJJJABL.ContainsKey(PAPNJOHELJJ))
		{
			return BJPIPJJJABL.get_Item(PAPNJOHELJJ);
		}
		return 0u;
	}

	public bool AAIJGCGCEKM(uint PAPNJOHELJJ, int JFDBEBMJNEE)
	{
		uint num = MMPEBAHFKCC(PAPNJOHELJJ);
		switch (JFDBEBMJNEE)
		{
		case 0:
			if (num != 1 && num != 3 && num != 5)
			{
				return num == 7;
			}
			return true;
		case 1:
			if (num != 2 && num != 3 && num != 6)
			{
				return num == 7;
			}
			return true;
		case 2:
			if (num != 4 && num != 5 && num != 6)
			{
				return num == 7;
			}
			return true;
		default:
			Debug.LogError($"index:{JFDBEBMJNEE} > 2 in NetCmdCardFlipData.GetTargetFinished()!");
			return false;
		}
	}

	public override void FCJANODCMOJ()
	{
		List<ABODIJCIPCF> list = Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG();
		for (int i = 0; i < list.Count; i++)
		{
			ABODIJCIPCF aBODIJCIPCF = list.get_Item(i);
			if ((ulong)LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(aBODIJCIPCF.BJHIGAPDGBP).NLCEOGLCJCH == (ulong)BBEDDENLMAH())
			{
				HNDFANIKKLI(aBODIJCIPCF.BJHIGAPDGBP);
				break;
			}
		}
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		DICHBKPMNOC dataById2 = LKPKEOCIFAI.HMFIPOCOPNO.GetDataById(uint.Parse(dataById.BIHHIMKLKGC));
		JGGABICAJGB dataById3 = LKPKEOCIFAI.CPBAIFJILOF.GetDataById(dataById2.MBGCGHNLCCB);
		long num = dataById.INGKKACELNO;
		foreach (uint item in dataById3.GICFPAGICGE)
		{
			AOPONOIBMIH dataById4 = LKPKEOCIFAI.NHDPBBIHNDA.GetDataById(item);
			if (DGBDMECCNMH(item) && num + 3600 * dataById4.EAFGFACGJOP - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() <= 0 && !Singleton<AGGGDPHMFMI>.Instance.KDKLBKHGLCN(BBADBPKMNDA, item))
			{
				return 1u;
			}
		}
		return 0u;
	}

	public uint JJHMDBNFLGB(uint PAPNJOHELJJ)
	{
		if (!DLBMCFGOBAB)
		{
			return 0u;
		}
		if (KJCFEKCPIJF.ContainsKey(PAPNJOHELJJ))
		{
			return KJCFEKCPIJF.get_Item(PAPNJOHELJJ);
		}
		return 0u;
	}

	private void JCALMPPPDBC(NMCJPGLPINM LNDCGAJDHKF)
	{
		if (LNDCGAJDHKF.DDOLBPDKLFN == null)
		{
			return;
		}
		KJCFEKCPIJF.set_Item(LNDCGAJDHKF.GICFPAGICGE, LNDCGAJDHKF.JPHBINHCMEL);
		BJPIPJJJABL.set_Item(LNDCGAJDHKF.GICFPAGICGE, LNDCGAJDHKF.DDOLBPDKLFN.PLELILHFDON);
		KDEJGALAICC.set_Item(LNDCGAJDHKF.GICFPAGICGE, LNDCGAJDHKF.DDOLBPDKLFN.BMEIDPOBFAE);
		FAHMNKHKBFH.Clear();
		foreach (KeyValuePair<uint, uint> item in LNDCGAJDHKF.DDOLBPDKLFN.CDLGLPAMBLK)
		{
			FAHMNKHKBFH.set_Item(item.Key, item.Value);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/FlipCard");
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/FlipCard";
	}

	public unsafe override void HIEEPMPIBJD()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ > *(int*)(nint)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void LIIIJDOGNNP(AHJGBCJDABI ADBMFNPFDBH)
	{
	}

	public override void PDMONGPIPCG()
	{
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void LEMDFKONFLD(PGCFEBELDIH PCDMMJHAEDB)
	{
		if (PCDMMJHAEDB.EOPPDDPFHHN == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, BIJEFKJBKGI.FEJGOHGFLLM.JPBEJAFKCCE> item in PCDMMJHAEDB.EOPPDDPFHHN.HPOFMLPILJM)
		{
			HPBCCOONBHM.set_Item(item.Key, item.Value.IDHNKHMOEHN);
			KJCFEKCPIJF.set_Item(item.Key, item.Value.JPHBINHCMEL);
			BJPIPJJJABL.set_Item(item.Key, item.Value.PLELILHFDON);
			KDEJGALAICC.set_Item(item.Key, item.Value.BMEIDPOBFAE);
		}
		DLBMCFGOBAB = true;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/FlipCard");
	}

	public override void COOBIHKCEOJ(uint BBADBPKMNDA)
	{
		if ((ulong)LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA).NLCEOGLCJCH == (ulong)BBEDDENLMAH())
		{
			HNDFANIKKLI(BBADBPKMNDA);
		}
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
