using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Logic.Oversea;
using GF2.Message;
using Google.Protobuf.Collections;
using Playstation.SDKBridge;
using UnityEngine;

public class AFAFONNFOPA : Singleton<AFAFONNFOPA>
{
	[CompilerGenerated]
	private sealed class LKDACOPKDLP
	{
		public MKMCNLGKGJO battlePlan;

		public AFAFONNFOPA _003C_003E4__this;

		public LKDACOPKDLP()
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

		internal void DFJEAJCHHKO(int errorCodeNo)
		{
			if (errorCodeNo == -1000001)
			{
				battlePlan = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass);
				if (battlePlan != null)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1904u, _003C_003E4__this);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class IKOFGOGHIAP
	{
		public DMJJIABFEMB msg;

		internal bool CHGMMPFGBOJ(LHHIEGEICOE t)
		{
			return t.BJHIGAPDGBP == msg.LKENPCMGGMN.MCGAGLHLLPG;
		}

		public IKOFGOGHIAP()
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

	private EIMLCDNCGCF AHFJFIGMGNN;

	public string KHGGJJIGLBB = "BPTask";

	public const string HBAGDKOOKBN = "BPRefreshTime";

	public List<ulong> JEAEPKGOJNP = new List<ulong>();

	public bool FKDCICCNLKE;

	public bool OCAFLBFPDHJ;

	private long ELMDJJHBADK;

	private List<LHHIEGEICOE> ANGGDABIGGP = new List<LHHIEGEICOE>();

	private List<LHHIEGEICOE> JILDNOILHKC = new List<LHHIEGEICOE>();

	private List<LHHIEGEICOE> ICPINGFBEKD = new List<LHHIEGEICOE>();

	private uint JCLNMKAKLOJ;

	private int HDKBBGMMAJJ;

	private int GKIPKGFALJP;

	private List<ulong> EIDLFBEODFP = new List<ulong>();

	public RepeatedField<uint> FLBAIDNNLKK;

	public MapField<uint, bool> MKFOHBBDMIH;

	public RepeatedField<uint> PJNENGCPIBO = new RepeatedField<uint>();

	public RepeatedField<uint> CEOPIDMFMIP = new RepeatedField<uint>();

	public RepeatedField<uint> KDIGABLBJDN = new RepeatedField<uint>();

	public RepeatedField<uint> JHPFIMANMGI = new RepeatedField<uint>();

	public RepeatedField<uint> NPHCNJALDOI = new RepeatedField<uint>();

	public RepeatedField<PLAHKNKKOLD> EIHMJOHGBEC = new RepeatedField<PLAHKNKKOLD>();

	public RepeatedField<GBFLNFOBJED> MAPJBBHDHKL = new RepeatedField<GBFLNFOBJED>();

	public int JEFDJCFGLPM = -1;

	public int NGCPGDBBLPG = -1;

	private bool BFJBINFICPJ;

	public uint BNAJPBCBOFP;

	private ANCOEHKJIEO PFGDCIPCCAO;

	private RepeatedField<FAKAOGGEFPN> LJDFBDOJFOF;

	public long FLPCDLGECJM;

	public Dictionary<ulong, long> EKGMMDFEJCI = new Dictionary<ulong, long>();

	private int MOFKNJAEEHI;

	public int DFDEBEMANIM;

	public long PKMGFHIGOMJ => ELMDJJHBADK;

	public bool CPFDFBDLDFF => AHFJFIGMGNN != null;

	public uint KLKFILKBPDC
	{
		get
		{
			if (AHFJFIGMGNN == null)
			{
				return 0u;
			}
			return AHFJFIGMGNN.LPMEMDJCHND;
		}
	}

	public int IKPADEMPFIM => MAPJBBHDHKL.Length;

	public uint BBMHAJNMJMA => AHFJFIGMGNN.LDGIGHCJCIM;

	public uint NAOHOCOFNIP
	{
		get
		{
			if (JEFDJCFGLPM == -1)
			{
				return AHFJFIGMGNN.LDGIGHCJCIM;
			}
			return (uint)JEFDJCFGLPM;
		}
		set
		{
			JEFDJCFGLPM = (int)value;
		}
	}

	public int LLFCBMABAKH
	{
		get
		{
			if (NGCPGDBBLPG == -1)
			{
				return IAJPMJFHICB;
			}
			return NGCPGDBBLPG;
		}
		set
		{
			NGCPGDBBLPG = value;
		}
	}

	public INCOCGJCMFI OCJNIGJJBJF
	{
		get
		{
			if (AHFJFIGMGNN == null)
			{
				return INCOCGJCMFI.None;
			}
			return AHFJFIGMGNN.OFCHBADIANN;
		}
		set
		{
			if (AHFJFIGMGNN != null)
			{
				AHFJFIGMGNN.OFCHBADIANN = value;
			}
		}
	}

	public MapField<uint, uint> NLDIEBOKMDP => AHFJFIGMGNN.NLDIEBOKMDP;

	public int IAJPMJFHICB => AHFJFIGMGNN.NLDIEBOKMDP.Count;

	public bool NOIDDLAGKFM
	{
		get
		{
			if (MBIOLPEPLBM == null)
			{
				return false;
			}
			return Singleton<AFAFONNFOPA>.Instance.IEEBNAPNGMO(BPLAIKECKJD: false, MBIOLPEPLBM.BNMOFKOHMOO);
		}
		set
		{
			BFJBINFICPJ = value;
		}
	}

	public int FELMJGBFOOG => PJNENGCPIBO.Count;

	public int JMDCIBDKCCJ => CEOPIDMFMIP.Count + KBDGIJGFNHL;

	public int KBDGIJGFNHL => EIHMJOHGBEC.Count;

	public int ODMDBDIBCJH => MAPJBBHDHKL.Count;

	public int PCFJKCFCCKO
	{
		get
		{
			return HDKBBGMMAJJ;
		}
		set
		{
			HDKBBGMMAJJ = value;
		}
	}

	public int NFLKEFIOIKA
	{
		get
		{
			return GKIPKGFALJP;
		}
		set
		{
			GKIPKGFALJP = value;
		}
	}

	public bool CEACAKHIHKN
	{
		get
		{
			if (BNAJPBCBOFP == 0)
			{
				if (MBIOLPEPLBM != null && IAJPMJFHICB >= MBIOLPEPLBM.BNMOFKOHMOO)
				{
					return BBMHAJNMJMA / MBIOLPEPLBM.PGKGOLIALCN >= 1;
				}
				return false;
			}
			return true;
		}
	}

	public AMONOMMLEJI MBIOLPEPLBM
	{
		get
		{
			if (KLKFILKBPDC == 0)
			{
				return null;
			}
			return LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(KLKFILKBPDC);
		}
	}

	public ANCOEHKJIEO AAHGNPDJABD => PFGDCIPCCAO;

	public RepeatedField<FAKAOGGEFPN> HOFGCJHHAMB => LJDFBDOJFOF;

	public int JFPCICMFNOC
	{
		get
		{
			return MOFKNJAEEHI;
		}
		set
		{
			MOFKNJAEEHI = value;
		}
	}

	public float MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP PAPJDGEPNMB, uint HDBFGMFFHOE)
	{
		//IL_0002: Expected I8, but got I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((long[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 5L;
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0008: Stack underflow*/* /*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Invalid calli metadata token*/;
	}

	public bool ILHHHFJDEOA(LHHIEGEICOE DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.EPOFLGPKPBM)
		{
			return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassAccept, DMLAAAJAFLL.HPBMEAHPKOB) >= DMLAAAJAFLL.JFGFCAEPGNK;
		}
		if (DMLAAAJAFLL.POFBLAEFCND || DMLAAAJAFLL.MGEGOFEHKFH || DMLAAAJAFLL.BJHIGAPDGBP == 0)
		{
			return false;
		}
		return Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(DMLAAAJAFLL.NKBCJCNDMPF, DMLAAAJAFLL.BJHIGAPDGBP);
	}

	private void JBPHHMHFACC(DMJJIABFEMB IHIJNGMLPPK)
	{
		IKOFGOGHIAP CS_0024_003C_003E8__locals8 = new IKOFGOGHIAP();
		CS_0024_003C_003E8__locals8.msg = IHIJNGMLPPK;
		LHHIEGEICOE lHHIEGEICOE = ANGGDABIGGP.FirstOrDefault((LHHIEGEICOE t) => t.BJHIGAPDGBP == CS_0024_003C_003E8__locals8.msg.LKENPCMGGMN.MCGAGLHLLPG);
		if (lHHIEGEICOE != null)
		{
			if (lHHIEGEICOE.IGBDEHGIBJE == null)
			{
				EIHMJOHGBEC.Add(CS_0024_003C_003E8__locals8.msg.LKENPCMGGMN);
				CEOPIDMFMIP.Remove(CS_0024_003C_003E8__locals8.msg.LKENPCMGGMN.MCGAGLHLLPG);
				Singleton<MessageSystemEx>.Instance.SendMessage(1154u, null, null);
			}
			lHHIEGEICOE.IGBDEHGIBJE = CS_0024_003C_003E8__locals8.msg.LKENPCMGGMN;
			lHHIEGEICOE.HLANHNLGGHI = CS_0024_003C_003E8__locals8.msg.NOBCGCNBKJE;
		}
		if (CS_0024_003C_003E8__locals8.msg.EEKPIJAHOFK == 0L)
		{
			EKGMMDFEJCI.set_Item(CS_0024_003C_003E8__locals8.msg.LKENPCMGGMN.NCJEBBJBGDG, (long)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		}
	}

	public int PPEEMJBINLP()
	{
		return OKFDMBDEFGI() + CCBMGALAJEO() + CFBHFCBJDHA();
	}

	public void LOANIGKMDIL(int PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OMLDGOHLMEJ oMLDGOHLMEJ = new OMLDGOHLMEJ();
		if (PAPJDGEPNMB != 2 && PAPJDGEPNMB == 3)
		{
			oMLDGOHLMEJ.HHAOMBCNEJN = JLNOABDODAE.Share;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oMLDGOHLMEJ, JJKNCOLEFOO);
	}

	private void NHHECFNPGDD(CFLMIFDGAFH IHIJNGMLPPK)
	{
		string text = null;
		if (IHIJNGMLPPK.HHAOMBCNEJN == JLNOABDODAE.Daily)
		{
			KDIGABLBJDN[(int)IHIJNGMLPPK.DLEKOMJHMGP] = IHIJNGMLPPK.MCGAGLHLLPG;
			PCFJKCFCCKO = (int)IHIJNGMLPPK.FGGEABAEABB;
		}
		else if (IHIJNGMLPPK.HHAOMBCNEJN == JLNOABDODAE.Weekly)
		{
			JHPFIMANMGI[(int)IHIJNGMLPPK.DLEKOMJHMGP] = IHIJNGMLPPK.MCGAGLHLLPG;
			NFLKEFIOIKA = (int)IHIJNGMLPPK.FGGEABAEABB;
		}
		text = HOMJKCMHFCE.OEFJKLGKDEC(901060);
		JEAEPKGOJNP.Remove(JCLNMKAKLOJ);
		JEAEPKGOJNP.Add(IHIJNGMLPPK.MCGAGLHLLPG);
		LHHIEGEICOE lHHIEGEICOE = new LHHIEGEICOE(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(IHIJNGMLPPK.MCGAGLHLLPG), (int)IHIJNGMLPPK.DLEKOMJHMGP);
		lHHIEGEICOE.APLJBEBEKEL = true;
		if (IHIJNGMLPPK.HHAOMBCNEJN == JLNOABDODAE.Weekly)
		{
			for (int i = 0; i < JILDNOILHKC.Count; i++)
			{
				if (JILDNOILHKC.get_Item(i).BJHIGAPDGBP == JCLNMKAKLOJ)
				{
					JILDNOILHKC.set_Item(i, lHHIEGEICOE);
				}
			}
		}
		else
		{
			for (int j = 0; j < ANGGDABIGGP.Count; j++)
			{
				if (ANGGDABIGGP.get_Item(j).BJHIGAPDGBP == JCLNMKAKLOJ)
				{
					ANGGDABIGGP.set_Item(j, lHHIEGEICOE);
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1154u, text, null);
	}

	public long CIGEOFECDEB(ulong HNPMAKOFEGO)
	{
		long value = 0L;
		EKGMMDFEJCI.TryGetValue(HNPMAKOFEGO, out value);
		return value;
	}

	private void GIDAHNOMBCM(PBMCFNFEJNN IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1157u, IHIJNGMLPPK.BFNMHCFDELN, IHIJNGMLPPK.LKENPCMGGMN);
		if (IHIJNGMLPPK.BFNMHCFDELN != BJADCFOKLJF.Full && IHIJNGMLPPK.BFNMHCFDELN != BJADCFOKLJF.ReAccept)
		{
			GBFLNFOBJED gBFLNFOBJED = new GBFLNFOBJED();
			PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + KHGGJJIGLBB + IHIJNGMLPPK.LKENPCMGGMN.MCGAGLHLLPG.ToString(), 1);
			gBFLNFOBJED.OAMJEAIBFKL = IHIJNGMLPPK.LKENPCMGGMN;
			MAPJBBHDHKL.Add(gBFLNFOBJED);
			LHHIEGEICOE lHHIEGEICOE = new LHHIEGEICOE(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(IHIJNGMLPPK.LKENPCMGGMN.MCGAGLHLLPG), MAPJBBHDHKL.Count - 1);
			GBFLNFOBJED gBFLNFOBJED2 = new GBFLNFOBJED();
			gBFLNFOBJED2.OAMJEAIBFKL = IHIJNGMLPPK.LKENPCMGGMN;
			lHHIEGEICOE.MGAHONGEDDF = gBFLNFOBJED2;
			lHHIEGEICOE.DHHGHKBONAK = true;
			lHHIEGEICOE.APLJBEBEKEL = true;
			JEAEPKGOJNP.Add(IHIJNGMLPPK.LKENPCMGGMN.NCJEBBJBGDG);
			ANGGDABIGGP.Add(lHHIEGEICOE);
			Singleton<MessageSystemEx>.Instance.SendMessage(1154u, null, null);
		}
	}

	public void GFHEIICKMBM(CDKFNDHBLJH FJIJPJEHALB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(FJIJPJEHALB, JJKNCOLEFOO);
	}

	public void OOAKHDOBMIH(FENJNPDICPK FJIJPJEHALB)
	{
		string sender = null;
		for (int i = 0; i < FJIJPJEHALB.EGBEIKFJMBO.Count; i++)
		{
			if (!JEAEPKGOJNP.Contains(FJIJPJEHALB.EGBEIKFJMBO[i]) && !CEOPIDMFMIP.Contains(FJIJPJEHALB.EGBEIKFJMBO[i]) && !PJNENGCPIBO.Contains(FJIJPJEHALB.EGBEIKFJMBO[i]))
			{
				JEAEPKGOJNP.Add(FJIJPJEHALB.EGBEIKFJMBO[i]);
			}
		}
		if (FJIJPJEHALB.HHAOMBCNEJN == JLNOABDODAE.Share)
		{
			for (int j = 0; j < FJIJPJEHALB.EGBEIKFJMBO.Count; j++)
			{
				if (!CEOPIDMFMIP.Contains(FJIJPJEHALB.EGBEIKFJMBO[j]))
				{
					PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + KHGGJJIGLBB + FJIJPJEHALB.EGBEIKFJMBO[j].ToString(), 1);
					CEOPIDMFMIP.Add(FJIJPJEHALB.EGBEIKFJMBO[j]);
				}
			}
			sender = HOMJKCMHFCE.OEFJKLGKDEC(192070);
		}
		IKCEGGBGECA(DBAFOIJIEJH: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(1154u, sender, null);
	}

	public bool LDMKMAAJFIE()
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassUnlockPanelV4);
			return true;
		}
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			Debug.LogError("是海外服");
			if (Singleton<OverseaManager>.Instance.LMBKDOPMMJF())
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassUnlockPanelV4);
				return true;
			}
		}
		PlaystationSDKBridge.IMEHFOJFKKB.OBBFGHGHGON(PlaystationSDKBridge.BMFIDNPKPBC.Ok, HOMJKCMHFCE.OEFJKLGKDEC(60087));
		return false;
	}

	public void JJFNGIMNJJM()
	{
		for (int i = 0; i < CEOPIDMFMIP.Count; i++)
		{
			string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + KHGGJJIGLBB + CEOPIDMFMIP[i].ToString();
			if (PlayerPrefs.HasKey(key))
			{
				PlayerPrefs.DeleteKey(key);
			}
		}
		for (int j = 0; j < MAPJBBHDHKL.Count; j++)
		{
			string key2 = Singleton<AccountNetCmdHandler>.Instance.GetUID() + KHGGJJIGLBB + MAPJBBHDHKL[j].OAMJEAIBFKL.MCGAGLHLLPG.ToString();
			if (PlayerPrefs.HasKey(key2))
			{
				PlayerPrefs.DeleteKey(key2);
			}
		}
	}

	public bool LKGHDPDFPGJ()
	{
		LKDACOPKDLP CS_0024_003C_003E8__locals11 = new LKDACOPKDLP();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.battlePlan = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass);
		if (CS_0024_003C_003E8__locals11.battlePlan == null)
		{
			Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(3u, (int errorCodeNo) =>
			{
				if (errorCodeNo == -1000001)
				{
					CS_0024_003C_003E8__locals11.battlePlan = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass);
					if (CS_0024_003C_003E8__locals11.battlePlan != null)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(1904u, CS_0024_003C_003E8__locals11._003C_003E4__this);
					}
				}
			});
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (CS_0024_003C_003E8__locals11.battlePlan.ONICPOLHFEP > num && CS_0024_003C_003E8__locals11.battlePlan.INGKKACELNO < num)
		{
			return true;
		}
		if (CS_0024_003C_003E8__locals11.battlePlan.INGKKACELNO > num)
		{
			if (AHFJFIGMGNN != null && CS_0024_003C_003E8__locals11.battlePlan.BJHIGAPDGBP != AHFJFIGMGNN.LPMEMDJCHND && AHFJFIGMGNN.LPMEMDJCHND != 0)
			{
				EBBHFEOAHFE(LKDOPCMKDKB: false);
				AHFJFIGMGNN.LPMEMDJCHND = 0u;
			}
		}
		else if (CS_0024_003C_003E8__locals11.battlePlan.ONICPOLHFEP < num)
		{
			Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(3u);
		}
		return false;
	}

	public void IEFFJBFOMHA()
	{
		DFDEBEMANIM = 0;
		foreach (KeyValuePair<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<LHHIEGEICOE>> item in FJOGCONCJJI())
		{
			List<LHHIEGEICOE> list = item.Value.Distinct().ToList();
			uint[] array = new uint[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				array[i] = list.get_Item(i).BJHIGAPDGBP;
				DFDEBEMANIM++;
			}
			KHDBCLJDKGA(item.Key, array);
		}
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
	}

	public void OIAAFJGKNEH(KAPEOJDHDGH FJIJPJEHALB)
	{
		OCJNIGJJBJF = INCOCGJCMFI.Base;
	}

	private void JIFGDHKKPED(Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<LHHIEGEICOE>> DMLAAAJAFLL)
	{
		if (JILDNOILHKC == null)
		{
			return;
		}
		for (int i = 0; i < JILDNOILHKC.Count; i++)
		{
			if (JILDNOILHKC.get_Item(i).PNPKGJGDIMB && !JILDNOILHKC.get_Item(i).CEBFNMDHFAA)
			{
				if (!DMLAAAJAFLL.TryGetValue(JILDNOILHKC.get_Item(i).NKBCJCNDMPF, out var value))
				{
					value = new List<LHHIEGEICOE>();
					DMLAAAJAFLL.Add(JILDNOILHKC.get_Item(i).NKBCJCNDMPF, value);
				}
				value.Add(JILDNOILHKC.get_Item(i));
			}
		}
	}

	public bool IGKBINKEEOH(ulong HNPMAKOFEGO)
	{
		bool result = false;
		foreach (GBFLNFOBJED item in MAPJBBHDHKL)
		{
			if ((item.OAMJEAIBFKL.NCJEBBJBGDG == HNPMAKOFEGO && item.OAMJEAIBFKL.OLHCEDOOEKK > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()) || item.OAMJEAIBFKL.OLHCEDOOEKK == 0L)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void GOODEMGPHNB(IIGDGFPKFJP FJIJPJEHALB)
	{
		NAOHOCOFNIP = AHFJFIGMGNN.LDGIGHCJCIM;
		AHFJFIGMGNN.LDGIGHCJCIM = FJIJPJEHALB.LDGIGHCJCIM;
		Singleton<MessageSystemEx>.Instance.SendMessage(1185u, null, null);
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HFHPHJBLEJG>(AFKDMDMGOAJ.MsgScGetBattlepassInfo, CMIMNPCHBNE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PEIKCMEJHJH>(AFKDMDMGOAJ.MsgScBattlepassAcquire, PJGKMGABHBB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KAPEOJDHDGH>(AFKDMDMGOAJ.MsgScBattlepassFirstIn, OIAAFJGKNEH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CDFFCAEHINN>(AFKDMDMGOAJ.MsgScGetBattlepassReward, CBAMDBEKOBH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GEIIPADNHCA>(AFKDMDMGOAJ.MsgScBattlepassLvUp, JEIIHFLNHEM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IIGDGFPKFJP>(AFKDMDMGOAJ.MsgScBattlepassGetExtraReward, GOODEMGPHNB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NBKPMDPOIMC>(AFKDMDMGOAJ.MsgScBattlepassStatusChange, JCDHNCOEIGL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FENJNPDICPK>(AFKDMDMGOAJ.MsgScBattlepassGetDailyTask, OOAKHDOBMIH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NAENPHNNHGN>(AFKDMDMGOAJ.MsgScBattlepassGetShareTaskReward, KCBIEGHABCN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CFLMIFDGAFH>(AFKDMDMGOAJ.MsgScBattlepassRefreshTask, NHHECFNPGDD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PBMCFNFEJNN>(AFKDMDMGOAJ.MsgScBattlepassAcceptTask, GIDAHNOMBCM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DMJJIABFEMB>(AFKDMDMGOAJ.MsgScBattlepassReleaseTask, JBPHHMHFACC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EMPCJHILENN>(AFKDMDMGOAJ.MsgScBattlepassWeeklyTaskRefresh, BNDMKKKHHLD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ANCOEHKJIEO>(AFKDMDMGOAJ.MsgScBattlepassTaskDetail, BIKGCENKBBA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DKCDBIHHOPC>(AFKDMDMGOAJ.MsgScBattlepassTaskRewardGetNotice, GGBJMMEMJJC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ABKCOKFHONA>(AFKDMDMGOAJ.MsgScBattlepassShareJoin, JMKCPGPPFIG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6001u, AFNFGDEDMIL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, AGAJLEOLIGO);
	}

	public void ODMLCFMFOKJ(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JFBFLGMBCBD dKMPBDOFJNA = new JFBFLGMBCBD();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void LPGHBBNLIFA()
	{
		AHFJFIGMGNN = new EIMLCDNCGCF();
		AHFJFIGMGNN.OFCHBADIANN = INCOCGJCMFI.None;
		AHFJFIGMGNN.LPMEMDJCHND = 0u;
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HFHPHJBLEJG>(AFKDMDMGOAJ.MsgScGetBattlepassInfo, CMIMNPCHBNE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PEIKCMEJHJH>(AFKDMDMGOAJ.MsgScBattlepassAcquire, PJGKMGABHBB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KAPEOJDHDGH>(AFKDMDMGOAJ.MsgScBattlepassFirstIn, OIAAFJGKNEH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CDFFCAEHINN>(AFKDMDMGOAJ.MsgScGetBattlepassReward, CBAMDBEKOBH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GEIIPADNHCA>(AFKDMDMGOAJ.MsgScBattlepassLvUp, JEIIHFLNHEM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IIGDGFPKFJP>(AFKDMDMGOAJ.MsgScBattlepassGetExtraReward, GOODEMGPHNB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NBKPMDPOIMC>(AFKDMDMGOAJ.MsgScBattlepassStatusChange, JCDHNCOEIGL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FENJNPDICPK>(AFKDMDMGOAJ.MsgScBattlepassGetDailyTask, OOAKHDOBMIH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NAENPHNNHGN>(AFKDMDMGOAJ.MsgScBattlepassGetShareTaskReward, KCBIEGHABCN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CFLMIFDGAFH>(AFKDMDMGOAJ.MsgScBattlepassRefreshTask, NHHECFNPGDD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PBMCFNFEJNN>(AFKDMDMGOAJ.MsgScBattlepassAcceptTask, GIDAHNOMBCM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DMJJIABFEMB>(AFKDMDMGOAJ.MsgScBattlepassReleaseTask, JBPHHMHFACC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EMPCJHILENN>(AFKDMDMGOAJ.MsgScBattlepassWeeklyTaskRefresh, BNDMKKKHHLD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ANCOEHKJIEO>(AFKDMDMGOAJ.MsgScBattlepassTaskDetail, BIKGCENKBBA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DKCDBIHHOPC>(AFKDMDMGOAJ.MsgScBattlepassTaskRewardGetNotice, GGBJMMEMJJC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ABKCOKFHONA>(AFKDMDMGOAJ.MsgScBattlepassShareJoin, JMKCPGPPFIG);
		Singleton<MessageSystemEx>.Instance.AddListener(6001u, AFNFGDEDMIL);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, AGAJLEOLIGO);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/BattlePass", OFJJFCKCHGJ);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/BattlePass/Main", COFHJFHNKIP);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/BattlePass/Task", KJBFENDINNK);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/BattlePass/Collection", LFIDGKENDHA);
	}

	public List<LHHIEGEICOE> GGNKEKKJFPH(GFBBFMPFIAP BNJIKNCBJFD)
	{
		List<LHHIEGEICOE> list = new List<LHHIEGEICOE>();
		switch (BNJIKNCBJFD)
		{
		case GFBBFMPFIAP.TaskDaily:
			list = ANGGDABIGGP;
			break;
		case GFBBFMPFIAP.TaskWeekly:
			list = JILDNOILHKC;
			break;
		case GFBBFMPFIAP.TaskSeason:
			list = ICPINGFBEKD;
			break;
		}
		list.Sort((LHHIEGEICOE left, LHHIEGEICOE right) =>
		{
			if (left.JJJALFFELEN() > right.JJJALFFELEN())
			{
				return 1;
			}
			if (left.JJJALFFELEN() == right.JJJALFFELEN())
			{
				if (left.AJOAACDBOFH && !right.AJOAACDBOFH)
				{
					return -1;
				}
				if (!left.AJOAACDBOFH && right.AJOAACDBOFH)
				{
					return 1;
				}
				if (left.EPOFLGPKPBM && right.LCBKLHMIHLP)
				{
					return 1;
				}
				if (left.LCBKLHMIHLP && right.EPOFLGPKPBM)
				{
					return -1;
				}
				if (left.MOLNONHGCHJ && !right.MOLNONHGCHJ)
				{
					return -1;
				}
				if (!left.MOLNONHGCHJ && right.MOLNONHGCHJ)
				{
					return 1;
				}
				if (left.OGDJMLEPNMA > right.OGDJMLEPNMA)
				{
					return -1;
				}
				if (left.OGDJMLEPNMA < right.OGDJMLEPNMA)
				{
					return 1;
				}
				return 0;
			}
			return -1;
		});
		return list;
	}

	public void EBBHFEOAHFE(bool LKDOPCMKDKB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
	}

	public void JCDHNCOEIGL(NBKPMDPOIMC FJIJPJEHALB)
	{
		bool flag = OCJNIGJJBJF != FJIJPJEHALB.OFCHBADIANN;
		OCJNIGJJBJF = FJIJPJEHALB.OFCHBADIANN;
		BNAJPBCBOFP = FJIJPJEHALB.JOGOJKHFGPD;
		if (flag)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/BattlePass");
			Singleton<MessageSystemEx>.Instance.SendMessage(1158u, null, null);
		}
	}

	private void ONAIGKKGBDD(Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<LHHIEGEICOE>> DMLAAAJAFLL)
	{
		if (ICPINGFBEKD == null)
		{
			return;
		}
		for (int i = 0; i < ICPINGFBEKD.Count; i++)
		{
			if (ICPINGFBEKD.get_Item(i).PNPKGJGDIMB && !ICPINGFBEKD.get_Item(i).CEBFNMDHFAA)
			{
				if (!DMLAAAJAFLL.TryGetValue(ICPINGFBEKD.get_Item(i).NKBCJCNDMPF, out var value))
				{
					value = new List<LHHIEGEICOE>();
					DMLAAAJAFLL.Add(ICPINGFBEKD.get_Item(i).NKBCJCNDMPF, value);
				}
				value.Add(ICPINGFBEKD.get_Item(i));
			}
		}
	}

	public int JBHBOBPKLGJ()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<LHHIEGEICOE>> FJOGCONCJJI()
	{
		Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<LHHIEGEICOE>> dictionary = new Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<LHHIEGEICOE>>();
		for (int i = 0; i < CBLGHACLOKH.PDLHKCHCCJC.Count; i++)
		{
			if (CBLGHACLOKH.PDLHKCHCCJC.get_Item(i) == GFBBFMPFIAP.TaskDaily || CBLGHACLOKH.PDLHKCHCCJC.get_Item(i) == GFBBFMPFIAP.TaskNew || CBLGHACLOKH.PDLHKCHCCJC.get_Item(i) == GFBBFMPFIAP.TaskCooperation)
			{
				HFMGGFMIALG(dictionary);
			}
			else if (CBLGHACLOKH.PDLHKCHCCJC.get_Item(i) == GFBBFMPFIAP.TaskSeason)
			{
				ONAIGKKGBDD(dictionary);
			}
			else
			{
				JIFGDHKKPED(dictionary);
			}
		}
		return dictionary;
	}

	public void CGKBMACAGLB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LIFLNIJBLHO dKMPBDOFJNA = new LIFLNIJBLHO();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void JMDDHEKOIGP(LHHIEGEICOE CANPGEICLGP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		int num = 0;
		JLNOABDODAE iMBDBDFDNLH = JLNOABDODAE.Daily;
		if (CANPGEICLGP.PAPJDGEPNMB == GFBBFMPFIAP.TaskDaily)
		{
			iMBDBDFDNLH = JLNOABDODAE.Daily;
		}
		else if (CANPGEICLGP.PAPJDGEPNMB != GFBBFMPFIAP.TaskNew)
		{
			if (CANPGEICLGP.PAPJDGEPNMB == GFBBFMPFIAP.TaskCooperation)
			{
				iMBDBDFDNLH = JLNOABDODAE.Share;
			}
			else if (CANPGEICLGP.PAPJDGEPNMB == GFBBFMPFIAP.TaskWeekly)
			{
				iMBDBDFDNLH = JLNOABDODAE.Weekly;
			}
		}
		num = CANPGEICLGP.OGDJMLEPNMA;
		JCLNMKAKLOJ = CANPGEICLGP.BJHIGAPDGBP;
		GCIMOALPICD gCIMOALPICD = new GCIMOALPICD();
		gCIMOALPICD.DLEKOMJHMGP = (uint)num;
		gCIMOALPICD.HHAOMBCNEJN = iMBDBDFDNLH;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gCIMOALPICD, JJKNCOLEFOO);
	}

	public string KEFIPOBKKBI()
	{
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(16L, ignoreEmpty: true);
		string[] array = dataById.JAEAJPOPOIN.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		int num = int.Parse(dataById.MIPEEHACPHH);
		int num2 = 0;
		int dayOfWeek = (int)dateTime.DayOfWeek;
		if (dayOfWeek > num)
		{
			num2 = 7 - dayOfWeek + num;
		}
		else
		{
			num2 = ((dayOfWeek < num) ? (num - dayOfWeek) : ((dateTime.Hour >= int.Parse(array[0]) && (dateTime.Hour != int.Parse(array[0]) || dateTime.Minute >= int.Parse(array[1])) && (dateTime.Hour != int.Parse(array[0]) || dateTime.Minute != int.Parse(array[1]) || dateTime.Second >= 0)) ? 7 : 0));
		}
		DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, int.Parse(array[0]), int.Parse(array[1]), 0).AddDays(num2);
		TimeSpan timeSpan = dateTime2 - dateTime;
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass);
		if (mKMCNLGKGJO != null)
		{
			if (DKPKAKAEJLO.ODOGCFLNIEM(mKMCNLGKGJO.ONICPOLHFEP) - dateTime < timeSpan)
			{
				return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(192066L).EIMFKKINHMG);
			}
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192054), NJLJGIPKOMP.DPNHHMCGAOC((long)((double)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() + timeSpan.TotalSeconds)));
		}
		return string.Empty;
	}

	public bool MMKIDMIHOAF()
	{
		if (AHFJFIGMGNN == null)
		{
			return false;
		}
		int num;
		switch (OCJNIGJJBJF)
		{
		case INCOCGJCMFI.AdvanceTwo:
			return false;
		default:
			num = LKPKEOCIFAI.NFHGNKKDPII.JLAFJELPOHM;
			break;
		case INCOCGJCMFI.AdvanceOne:
			num = LKPKEOCIFAI.NFHGNKKDPII.KLBCJGMNILB;
			break;
		}
		uint iHCHOJFOAAJ = (uint)num;
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ);
		if (lDLDDKKCPLH == null)
		{
			return false;
		}
		return lDLDDKKCPLH.KFLGEBPKECI() == GMALPIDMFKE.DiscountTicket;
	}

	public bool BLKGONCJDEO(RolePublicCmdData PBBINNJAJLF, LHHIEGEICOE DMLAAAJAFLL)
	{
		if (HOFGCJHHAMB == null)
		{
			return false;
		}
		bool result = false;
		foreach (FAKAOGGEFPN item in HOFGCJHHAMB)
		{
			if (item.EEKPIJAHOFK == PBBINNJAJLF.FMMHLGLPKKM)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public DateTime GMOJLPKNMAG()
	{
		string[] array = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(15L, ignoreEmpty: true).JAEAJPOPOIN.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		int.Parse(array[0]);
		int.Parse(array[1]);
		DateTime result;
		if (dateTime.Hour < int.Parse(array[0]) || (dateTime.Hour == int.Parse(array[0]) && dateTime.Minute < int.Parse(array[1])) || (dateTime.Hour == int.Parse(array[0]) && dateTime.Minute == int.Parse(array[1]) && dateTime.Second < 0))
		{
			result = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, int.Parse(array[0]), int.Parse(array[1]), 0);
		}
		else
		{
			DateTime dateTime2 = dateTime.AddDays(1.0);
			result = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, int.Parse(array[0]), int.Parse(array[1]), 0);
		}
		return result;
	}

	private void AGAJLEOLIGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA == null)
		{
			return;
		}
		JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP eCDGNHPHMDP = (JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP)DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(0u);
		if (eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassDaily || eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassShare || eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassAccept || eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassWeekly || eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassSeason)
		{
			DFDEBEMANIM--;
			if (DFDEBEMANIM <= 0 && FKDCICCNLKE)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1151u, this, LLFCBMABAKH);
				LLFCBMABAKH = IAJPMJFHICB;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(1153u, null, null);
		}
	}

	private void CMIMNPCHBNE(HFHPHJBLEJG FJIJPJEHALB)
	{
		AHFJFIGMGNN = FJIJPJEHALB.MMCNOFGHDEP;
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass);
		if (mKMCNLGKGJO == null)
		{
			return;
		}
		_ = AHFJFIGMGNN;
		if (AHFJFIGMGNN != null && AHFJFIGMGNN.LPMEMDJCHND != 0)
		{
			if (mKMCNLGKGJO.BJHIGAPDGBP != AHFJFIGMGNN.LPMEMDJCHND)
			{
				EBBHFEOAHFE(LKDOPCMKDKB: false);
			}
			BNAJPBCBOFP = FJIJPJEHALB.MMCNOFGHDEP.JOGOJKHFGPD;
			MOFKNJAEEHI = IAJPMJFHICB;
		}
		else
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (mKMCNLGKGJO.ONICPOLHFEP > num && mKMCNLGKGJO.INGKKACELNO < num)
			{
				EBBHFEOAHFE(LKDOPCMKDKB: true);
			}
		}
		ELMDJJHBADK = FJIJPJEHALB.PKMGFHIGOMJ;
		IKCEGGBGECA();
		Singleton<MessageSystemEx>.Instance.SendMessage(1158u, null, null);
	}

	public void JMKCPGPPFIG(ABKCOKFHONA IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1181u, IHIJNGMLPPK.NCJEBBJBGDG, IHIJNGMLPPK.ELNACDAMPEL);
	}

	public KOBCEEDIILF JPMCGOIBOKE()
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	private void AFNFGDEDMIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<PAHMPADHKFO>.Instance.BACDOINBNCC)
		{
			JJFNGIMNJJM();
		}
	}

	public uint DAPAANOBLBO(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP PAPJDGEPNMB, uint JIIPEPEMJPO)
	{
		((IntPtr[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = (IntPtr)4;
		/*Error near IL_0002: Invalid branch target*/;
	}

	public int CFBHFCBJDHA()
	{
		int num = 0;
		if (ICPINGFBEKD != null)
		{
			for (int i = 0; i < ICPINGFBEKD.Count; i++)
			{
				if (ICPINGFBEKD.get_Item(i).PNPKGJGDIMB && !ICPINGFBEKD.get_Item(i).CEBFNMDHFAA)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void KCBIEGHABCN(NAENPHNNHGN IHIJNGMLPPK)
	{
		LHHIEGEICOE lHHIEGEICOE = PNGIMPCKOEF(IHIJNGMLPPK.NCJEBBJBGDG);
		if (lHHIEGEICOE != null)
		{
			lHHIEGEICOE.IGBDEHGIBJE.BFNMHCFDELN = IHIJNGMLPPK.BFNMHCFDELN;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1153u, null, null);
	}

	public LHHIEGEICOE EAMMGNCEPGF(int JFDBEBMJNEE)
	{
		LHHIEGEICOE result = null;
		foreach (LHHIEGEICOE item in ANGGDABIGGP)
		{
			if (item.OGDJMLEPNMA == JFDBEBMJNEE)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	private int KJBFENDINNK(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		return PPEEMJBINLP();
	}

	public void CBAMDBEKOBH(CDFFCAEHINN FJIJPJEHALB)
	{
		uint num = ((FJIJPJEHALB.NLCEOGLCJCH == INCOCGJCMFI.Base) ? 1u : 2u);
		if (FJIJPJEHALB.MJCJGJMKAGE == HBDLCJFLECG.GetTypeNone)
		{
			NLDIEBOKMDP[FJIJPJEHALB.BPFEPODOAGF] |= num;
		}
		else if (FJIJPJEHALB.MJCJGJMKAGE == HBDLCJFLECG.GetTypeAll)
		{
			for (uint num2 = 1u; num2 <= FJIJPJEHALB.BPFEPODOAGF; num2++)
			{
				NLDIEBOKMDP[num2] |= 1u;
				if (OCJNIGJJBJF != INCOCGJCMFI.Base)
				{
					NLDIEBOKMDP[num2] |= 2u;
				}
			}
		}
		BNAJPBCBOFP = FJIJPJEHALB.JOGOJKHFGPD;
	}

	public bool LGFOFLHBBGN(LHHIEGEICOE DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.EPOFLGPKPBM)
		{
			return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassAccept, DMLAAAJAFLL.HPBMEAHPKOB);
		}
		if (DMLAAAJAFLL.LCBKLHMIHLP)
		{
			return DMLAAAJAFLL.IGBDEHGIBJE.BFNMHCFDELN == 2;
		}
		if (DMLAAAJAFLL.POFBLAEFCND || DMLAAAJAFLL.MGEGOFEHKFH || DMLAAAJAFLL.BJHIGAPDGBP == 0)
		{
			return false;
		}
		return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(DMLAAAJAFLL.NKBCJCNDMPF, DMLAAAJAFLL.BJHIGAPDGBP);
	}

	public bool EIFJHKHAKLF(uint PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case 1u:
		case 3u:
		case 4u:
			return CCBMGALAJEO() > 0;
		case 2u:
			return OKFDMBDEFGI() > 0;
		case 5u:
			return CFBHFCBJDHA() > 0;
		default:
			return false;
		}
	}

	public void JEIIHFLNHEM(GEIIPADNHCA FJIJPJEHALB)
	{
		if (NGCPGDBBLPG == -1)
		{
			LLFCBMABAKH = IAJPMJFHICB;
		}
		BNAJPBCBOFP = FJIJPJEHALB.JOGOJKHFGPD;
		foreach (uint item in FJIJPJEHALB.FFKCGDEGCHJ)
		{
			AHFJFIGMGNN.NLDIEBOKMDP[item] = 0u;
		}
		if (LLFCBMABAKH != IAJPMJFHICB && IAJPMJFHICB != 1)
		{
			FKDCICCNLKE = true;
			if (DFDEBEMANIM <= 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1151u, this);
			}
		}
		NAOHOCOFNIP = AHFJFIGMGNN.LDGIGHCJCIM;
		AHFJFIGMGNN.LDGIGHCJCIM = FJIJPJEHALB.LDGIGHCJCIM;
		Singleton<MessageSystemEx>.Instance.SendMessage(1185u, null, null);
	}

	public uint BFLCOJIICLO()
	{
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass);
		if (mKMCNLGKGJO == null)
		{
			return 0u;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (mKMCNLGKGJO.INGKKACELNO < num)
		{
			return mKMCNLGKGJO.BJHIGAPDGBP;
		}
		return 0u;
	}

	private void BIKGCENKBBA(ANCOEHKJIEO FJIJPJEHALB)
	{
		PFGDCIPCCAO = FJIJPJEHALB;
		LJDFBDOJFOF = AccountNetCmdHandler.BFIAAPAFBHL(FJIJPJEHALB.FDADICAIGDD);
		Singleton<MessageSystemEx>.Instance.SendMessage(1155u, FJIJPJEHALB.LKENPCMGGMN.BJHIGAPDGBP);
	}

	public void HIONFFBFJFE(LHHIEGEICOE CALAGKJPPDG)
	{
		ANGGDABIGGP.Remove(CALAGKJPPDG);
		foreach (GBFLNFOBJED item in MAPJBBHDHKL)
		{
			if (item.OAMJEAIBFKL.NCJEBBJBGDG == CALAGKJPPDG.NCJEBBJBGDG)
			{
				MAPJBBHDHKL.Remove(item);
				break;
			}
		}
	}

	private int COFHJFHNKIP(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		return PAADBPIMBJK();
	}

	public LHHIEGEICOE PNGIMPCKOEF(ulong HNPMAKOFEGO)
	{
		LHHIEGEICOE result = null;
		foreach (LHHIEGEICOE item in ANGGDABIGGP)
		{
			if (item.NCJEBBJBGDG == HNPMAKOFEGO)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	public unsafe void CCHEEELPFOM(uint FGBALLEPPIP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		((sbyte[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 4;
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_000a: Stack underflow*/ = /*Error near IL_000a: Stack underflow*/;
		if (/*Error near IL_000e: Stack underflow*/ <= /*Error near IL_000a: ldloc 17 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	public void FOBIBJIIIBH(INCOCGJCMFI PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null, JDJKFDGCPJN JIKMHHMOFHD = null)
	{
		int num = ((PAPJDGEPNMB == INCOCGJCMFI.AdvanceOne) ? LKPKEOCIFAI.NFHGNKKDPII.IGHEDGIKLDA : LKPKEOCIFAI.NFHGNKKDPII.JLAFJELPOHM);
		if (OCJNIGJJBJF == INCOCGJCMFI.AdvanceOne)
		{
			num = LKPKEOCIFAI.NFHGNKKDPII.KLBCJGMNILB;
		}
		if (LKPKEOCIFAI.GFPDNAOJING.GetDataById(num) != null)
		{
			Singleton<OILGONAIODM>.Instance.CJNEAPGJKBL((uint)num, JJKNCOLEFOO, JIKMHHMOFHD);
		}
	}

	public bool MBEMLIKEBBB(uint IHCHOJFOAAJ)
	{
		for (int i = 0; i < EIHMJOHGBEC.Count; i++)
		{
			if (IHCHOJFOAAJ == EIHMJOHGBEC[i].MCGAGLHLLPG)
			{
				return false;
			}
		}
		return true;
	}

	public int FKGAKODAEJD(LHHIEGEICOE CANPGEICLGP)
	{
		ulong num = 0uL;
		bool flag = false;
		if (CANPGEICLGP.EPOFLGPKPBM)
		{
			flag = true;
			num = CANPGEICLGP.MGAHONGEDDF.OAMJEAIBFKL.NCJEBBJBGDG;
		}
		else if (CANPGEICLGP.LCBKLHMIHLP)
		{
			flag = true;
			num = CANPGEICLGP.IGBDEHGIBJE.NCJEBBJBGDG;
		}
		else
		{
			num = CANPGEICLGP.BJHIGAPDGBP;
		}
		if (flag)
		{
			for (int i = 0; i < ANGGDABIGGP.Count; i++)
			{
				if (ANGGDABIGGP.get_Item(i).NCJEBBJBGDG == num)
				{
					return i;
				}
			}
		}
		else
		{
			for (int j = 0; j < ANGGDABIGGP.Count; j++)
			{
				if (ANGGDABIGGP.get_Item(j).BJHIGAPDGBP == num)
				{
					return j;
				}
			}
		}
		Debug.LogError("下标出错");
		return -1;
	}

	public unsafe string GJGICODNEGL()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_004e: Unsupported input type for neg.
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		//IL_00d2: Invalid comparison between Unknown and Obj
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected F4, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and F4
		//IL_009e->IL00dd: Incompatible stack heights: 0 vs 1
		if ((int)/*Error near IL_0006: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ == /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ == /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0013: Stack underflow*/ <= -1)
		{
			_ = *(IntPtr*)(nint)/*Error near IL_0014: Stack underflow*/;
			/*Error near IL_0014: stloc 62 (out-of-bounds)*/;
			if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
			{
				_ = /*Error near IL_0019: Stack underflow*/% /*Error near IL_0019: Stack underflow*/;
				/*Error near IL_0019: Unknown opcode: 0xEE*/;
			}
			if (/*Error near IL_0057: Stack underflow*/ == /*Error near IL_0057: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0091: Stack underflow*/ < 7)
			{
				_003F val;
				if (/*Error near IL_0093: Stack underflow*/ == /*Error near IL_0093: Stack underflow*/)
				{
					if ((int)/*Error near IL_0098: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					int num = (int)/*Error near IL_0099: Stack underflow*/;
					if ((nuint)8u <= (nuint)unchecked((nint)null))
					{
						if (!((float)/*Error near IL_00a5: Stack underflow*/ <= 1.6021564E-19f))
						{
							goto IL_00a5;
						}
						goto IL_00bf;
					}
				}
				else
				{
					object obj = ((object[])2.310455181863431E-52)[5];
					if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_00d4: Stack underflow*/) > Unsafe.As<object, UIntPtr>(ref obj))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_00d9: Stack underflow*/ < /*Error near IL_00d9: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_00dc: Stack underflow*/ < (int)(ushort)/*Error near IL_00da: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					val = /*Error near IL_00dd: Stack underflow*/% /*Error near IL_00dd: Stack underflow*/;
				}
				((float[])/*Error near IL_00de: Stack underflow*/)[/*Error near IL_00de: Stack underflow*/] = (float)val;
				if (/*Error near IL_00e1: Stack underflow*/ <= checked(/*Error near IL_00df: Stack underflow*/ - /*Error near IL_00df: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_00e6: Stack underflow*/ > /*Error near IL_00e6: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if ((int)/*Error near IL_00e9: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_00ee: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_00ef: Stack underflow*/)[/*Error near IL_00ef: Stack underflow*/] = (short)/*Error near IL_00ef: Stack underflow*/;
				if (/*Error near IL_00f1: Stack underflow*/ >= /*Error near IL_00f1: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_00f1: Read out of bounds.*/;
			}
			if (/*Error near IL_00a5: Stack underflow*/ > /*Error near IL_00a5: Stack underflow*/)
			{
				goto IL_00a5;
			}
			goto IL_00bf;
		}
		_ = 0 - /*Error near IL_004f: Stack underflow*/;
		/*Error near IL_004f: Metadata token must be either a methoddef, memberref or methodspec*/;
		IL_00a5:
		/*Error near IL_00a5: Metadata token must be either a methoddef, memberref or methodspec*/;
		IL_00bf:
		if (/*Error near IL_00c1: Stack underflow*/ > /*Error near IL_00c1: Stack underflow*/)
		{
			/*Error near IL_00c1: Unknown opcode: 0xA8*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if ((int)/*Error near IL_00e9: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_00ee: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_00ef: Stack underflow*/)[/*Error near IL_00ef: Stack underflow*/] = (short)/*Error near IL_00ef: Stack underflow*/;
		if (/*Error near IL_00f1: Stack underflow*/ >= /*Error near IL_00f1: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_00f1: Read out of bounds.*/;
	}

	public bool HHOBLMLCIGE(ulong HNPMAKOFEGO, ulong FJLPDJOIEAI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			_ = -103;
			/*Error near IL_0004: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void IKCEGGBGECA(bool DBAFOIJIEJH = true)
	{
		if (ANGGDABIGGP != null)
		{
			ANGGDABIGGP.Clear();
		}
		else
		{
			PCFJKCFCCKO = 0;
			ANGGDABIGGP = new List<LHHIEGEICOE>();
		}
		if (JILDNOILHKC != null)
		{
			JILDNOILHKC.Clear();
		}
		else
		{
			NFLKEFIOIKA = 0;
			JILDNOILHKC = new List<LHHIEGEICOE>();
		}
		if (ICPINGFBEKD != null)
		{
			ICPINGFBEKD.Clear();
		}
		else
		{
			ICPINGFBEKD = new List<LHHIEGEICOE>();
		}
		if (DBAFOIJIEJH)
		{
			EOOKNJLJFJG();
		}
		for (int i = 0; i < KDIGABLBJDN.Count; i++)
		{
			if (KDIGABLBJDN[i] != 0)
			{
				ANGGDABIGGP.Add(new LHHIEGEICOE(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(KDIGABLBJDN[i]), i));
			}
		}
		for (int j = 0; j < JHPFIMANMGI.Count; j++)
		{
			if (JHPFIMANMGI[j] != 0)
			{
				JILDNOILHKC.Add(new LHHIEGEICOE(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(JHPFIMANMGI[j]), j));
				LHHIEGEICOE lHHIEGEICOE = JILDNOILHKC.get_Item(JILDNOILHKC.Count - 1);
				if (JEAEPKGOJNP.Contains(lHHIEGEICOE.BJHIGAPDGBP))
				{
					lHHIEGEICOE.APLJBEBEKEL = true;
				}
			}
		}
		for (int k = 0; k < NPHCNJALDOI.Count; k++)
		{
			if (NPHCNJALDOI[k] != 0)
			{
				ICPINGFBEKD.Add(new LHHIEGEICOE(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(NPHCNJALDOI[k]), k));
				LHHIEGEICOE lHHIEGEICOE2 = ICPINGFBEKD.get_Item(ICPINGFBEKD.Count - 1);
				if (JEAEPKGOJNP.Contains(lHHIEGEICOE2.BJHIGAPDGBP))
				{
					lHHIEGEICOE2.APLJBEBEKEL = true;
				}
			}
		}
		for (int l = 0; l < PJNENGCPIBO.Count; l++)
		{
			if (PJNENGCPIBO[l] != 0)
			{
				ANGGDABIGGP.Add(new LHHIEGEICOE(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(PJNENGCPIBO[l]), l));
				LHHIEGEICOE lHHIEGEICOE3 = ANGGDABIGGP.get_Item(ANGGDABIGGP.Count - 1);
				if (JEAEPKGOJNP.Contains(lHHIEGEICOE3.BJHIGAPDGBP))
				{
					lHHIEGEICOE3.APLJBEBEKEL = true;
				}
			}
		}
		for (int m = 0; m < CEOPIDMFMIP.Count; m++)
		{
			ANGGDABIGGP.Add(new LHHIEGEICOE(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(CEOPIDMFMIP[m]), m));
			if (PlayerPrefs.HasKey(Singleton<AccountNetCmdHandler>.Instance.GetUID() + KHGGJJIGLBB + CEOPIDMFMIP[m].ToString()))
			{
				ANGGDABIGGP.get_Item(ANGGDABIGGP.Count - 1).DHHGHKBONAK = true;
			}
			LHHIEGEICOE lHHIEGEICOE4 = ANGGDABIGGP.get_Item(ANGGDABIGGP.Count - 1);
			if (JEAEPKGOJNP.Contains(lHHIEGEICOE4.BJHIGAPDGBP))
			{
				lHHIEGEICOE4.APLJBEBEKEL = true;
			}
		}
		for (int n = 0; n < EIHMJOHGBEC.Count; n++)
		{
			LHHIEGEICOE lHHIEGEICOE5 = new LHHIEGEICOE(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(EIHMJOHGBEC[n].MCGAGLHLLPG), -1);
			lHHIEGEICOE5.IGBDEHGIBJE = EIHMJOHGBEC[n];
			ANGGDABIGGP.Add(lHHIEGEICOE5);
		}
		for (int num = 0; num < MAPJBBHDHKL.Count; num++)
		{
			LHHIEGEICOE lHHIEGEICOE6 = new LHHIEGEICOE(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(MAPJBBHDHKL[num].OAMJEAIBFKL.MCGAGLHLLPG), -1);
			if (PlayerPrefs.HasKey(Singleton<AccountNetCmdHandler>.Instance.GetUID() + KHGGJJIGLBB + MAPJBBHDHKL[num].OAMJEAIBFKL.MCGAGLHLLPG.ToString()))
			{
				lHHIEGEICOE6.DHHGHKBONAK = true;
			}
			if (JEAEPKGOJNP.Contains(MAPJBBHDHKL[num].OAMJEAIBFKL.NCJEBBJBGDG))
			{
				lHHIEGEICOE6.APLJBEBEKEL = true;
			}
			lHHIEGEICOE6.MGAHONGEDDF = MAPJBBHDHKL[num];
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(lHHIEGEICOE6.MGAHONGEDDF.OAMJEAIBFKL.OLHCEDOOEKK);
			if (DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()) <= dateTime || lHHIEGEICOE6.PNPKGJGDIMB)
			{
				ANGGDABIGGP.Add(lHHIEGEICOE6);
			}
		}
		_ = LKPKEOCIFAI.HJEOEEHIBHG.MKIHMJBKKPH;
	}

	public bool CFGBLENOMJM()
	{
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass);
		if (mKMCNLGKGJO == null)
		{
			return false;
		}
		if (AHFJFIGMGNN == null)
		{
			return false;
		}
		if (mKMCNLGKGJO.BJHIGAPDGBP != AHFJFIGMGNN.LPMEMDJCHND)
		{
			return false;
		}
		if (AHFJFIGMGNN.OFCHBADIANN == INCOCGJCMFI.None)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (mKMCNLGKGJO.ONICPOLHFEP > num && mKMCNLGKGJO.INGKKACELNO < num)
		{
			return true;
		}
		return false;
	}

	public void MOLDMDJLGOC(uint INBEPFFJIJG, bool IJHECKOLGMO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		int num = LKPKEOCIFAI.NFHGNKKDPII.AOIIKNBKLFM;
		if (!IJHECKOLGMO)
		{
			num = LKPKEOCIFAI.NFHGNKKDPII.FCBOHMEELBF;
		}
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(num);
		if (dataById != null)
		{
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK((uint)num, dataById.IAFBGHFNOMM, INBEPFFJIJG, null, JJKNCOLEFOO);
		}
	}

	public void POIPADNFMPF()
	{
		if (KLKFILKBPDC != 0 && MMKIDMIHOAF() && !AJMLPLMDMHM())
		{
			PlayerPrefs.SetInt(PGJAKNBNFJP(), 1);
			PlayerPrefs.Save();
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/BattlePass");
			if (Singleton<EDKIFPKEJCF>.Instance.OCBFCECEKHL("Main:MainBattlePass") != null)
			{
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main:MainBattlePass");
			}
		}
	}

	private void EOOKNJLJFJG()
	{
		KDIGABLBJDN.Clear();
		JHPFIMANMGI.Clear();
		NPHCNJALDOI.Clear();
		PJNENGCPIBO.Clear();
		CEOPIDMFMIP.Clear();
		MAPJBBHDHKL.Clear();
		EIHMJOHGBEC.Clear();
		if (AHFJFIGMGNN == null)
		{
			return;
		}
		for (int i = 0; i < AHFJFIGMGNN.KBEEOGBPCDB.Count; i++)
		{
			KDIGABLBJDN.Add(AHFJFIGMGNN.KBEEOGBPCDB[i]);
		}
		for (int j = 0; j < AHFJFIGMGNN.OOFADGICAED.Count; j++)
		{
			JHPFIMANMGI.Add(AHFJFIGMGNN.OOFADGICAED[j]);
		}
		for (int k = 0; k < AHFJFIGMGNN.DHONJPKPHJC.Count; k++)
		{
			NPHCNJALDOI.Add(AHFJFIGMGNN.DHONJPKPHJC[k]);
		}
		CBLGHACLOKH.MGEDNPPIFKA(KDIGABLBJDN.Count > 0, JHPFIMANMGI.Count > 0, NPHCNJALDOI.Count > 0);
		for (int l = 0; l < AHFJFIGMGNN.CBFPHLDAGHD.Count; l++)
		{
			PJNENGCPIBO.Add(AHFJFIGMGNN.CBFPHLDAGHD[l]);
		}
		for (int m = 0; m < AHFJFIGMGNN.IIKMFLDAPEN.Count; m++)
		{
			EIHMJOHGBEC.Add(AHFJFIGMGNN.IIKMFLDAPEN[m]);
		}
		for (int n = 0; n < AHFJFIGMGNN.LOIFBEHKCKP.Count; n++)
		{
			MAPJBBHDHKL.Add(AHFJFIGMGNN.LOIFBEHKCKP[n]);
		}
		for (int num = 0; num < AHFJFIGMGNN.MIAJNINONNH.Count; num++)
		{
			bool flag = false;
			bool flag2 = false;
			for (int num2 = 0; num2 < EIHMJOHGBEC.Count; num2++)
			{
				if (EIHMJOHGBEC[num2].MCGAGLHLLPG == AHFJFIGMGNN.MIAJNINONNH[num])
				{
					flag2 = true;
					break;
				}
			}
			if (!flag && !flag2)
			{
				CEOPIDMFMIP.Add(AHFJFIGMGNN.MIAJNINONNH[num]);
			}
		}
		PCFJKCFCCKO = (int)(AHFJFIGMGNN.IAOOMKHPKAL & (uint)(Math.Pow(2.0, 4.0) - 1.0));
		NFLKEFIOIKA = (int)AHFJFIGMGNN.IAOOMKHPKAL >> 4;
	}

	public void JHNLMAPOJPH(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ABAEIFGPJNP dKMPBDOFJNA = new ABAEIFGPJNP();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int PAADBPIMBJK()
	{
		if (!CEACAKHIHKN)
		{
			return 0;
		}
		return 1;
	}

	public int OJOPPOIKCMA(ulong HNPMAKOFEGO)
	{
		LHHIEGEICOE lHHIEGEICOE = PNGIMPCKOEF(HNPMAKOFEGO);
		if (lHHIEGEICOE != null && lHHIEGEICOE.EPOFLGPKPBM)
		{
			if (LGFOFLHBBGN(lHHIEGEICOE))
			{
				return 2;
			}
			if (ILHHHFJDEOA(lHHIEGEICOE))
			{
				return 1;
			}
			return 0;
		}
		return -1;
	}

	private int LFIDGKENDHA(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		return JBHBOBPKLGJ();
	}

	private void GGBJMMEMJJC(DKCDBIHHOPC FJIJPJEHALB)
	{
		LHHIEGEICOE lHHIEGEICOE = PNGIMPCKOEF(FJIJPJEHALB.NCJEBBJBGDG);
		if (lHHIEGEICOE != null)
		{
			if (lHHIEGEICOE.IGBDEHGIBJE.BFNMHCFDELN == 1)
			{
				lHHIEGEICOE.IGBDEHGIBJE.BFNMHCFDELN = 2u;
			}
			else if (lHHIEGEICOE.IGBDEHGIBJE.BFNMHCFDELN == 0)
			{
				lHHIEGEICOE.IGBDEHGIBJE.BFNMHCFDELN = 1u;
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1182u, FJIJPJEHALB.NCJEBBJBGDG, FJIJPJEHALB.ELNACDAMPEL);
	}

	public bool AJMLPLMDMHM()
	{
		return PlayerPrefs.GetInt(PGJAKNBNFJP(), 0) == 1;
	}

	public void MOADEHGPGLG(ulong HNPMAKOFEGO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JDPOBLOHMKA jDPOBLOHMKA = new JDPOBLOHMKA();
		jDPOBLOHMKA.NCJEBBJBGDG = HNPMAKOFEGO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jDPOBLOHMKA, JJKNCOLEFOO);
	}

	public int CCBMGALAJEO()
	{
		int num = 0;
		if (ANGGDABIGGP != null)
		{
			for (int i = 0; i < ANGGDABIGGP.Count; i++)
			{
				if (ANGGDABIGGP.get_Item(i).EPOFLGPKPBM || ANGGDABIGGP.get_Item(i).LCBKLHMIHLP)
				{
					if (ANGGDABIGGP.get_Item(i).EPOFLGPKPBM && ANGGDABIGGP.get_Item(i).PNPKGJGDIMB && !ANGGDABIGGP.get_Item(i).CEBFNMDHFAA)
					{
						num++;
					}
					else if (ANGGDABIGGP.get_Item(i).LCBKLHMIHLP && ANGGDABIGGP.get_Item(i).IGBDEHGIBJE.BFNMHCFDELN == 1)
					{
						num++;
					}
					else if (ANGGDABIGGP.get_Item(i).DHHGHKBONAK)
					{
						num++;
					}
				}
				else if (ANGGDABIGGP.get_Item(i).PNPKGJGDIMB && !ANGGDABIGGP.get_Item(i).CEBFNMDHFAA && !ANGGDABIGGP.get_Item(i).AJOAACDBOFH)
				{
					num++;
				}
				else if (ANGGDABIGGP.get_Item(i).DHHGHKBONAK)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void IOHGEMLAIPN(uint OBAGOAPHPDK, ulong FJLPDJOIEAI = 0uL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ELBFCIAGHEO eLBFCIAGHEO = new ELBFCIAGHEO();
		eLBFCIAGHEO.MCGAGLHLLPG = OBAGOAPHPDK;
		eLBFCIAGHEO.EEKPIJAHOFK = FJLPDJOIEAI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eLBFCIAGHEO, JJKNCOLEFOO);
	}

	public int OKFDMBDEFGI()
	{
		int num = 0;
		if (JILDNOILHKC != null)
		{
			for (int i = 0; i < JILDNOILHKC.Count; i++)
			{
				if (JILDNOILHKC.get_Item(i).PNPKGJGDIMB && !JILDNOILHKC.get_Item(i).CEBFNMDHFAA)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void HIEEPMPIBJD()
	{
		BNAJPBCBOFP = 0u;
	}

	private void BNDMKKKHHLD(EMPCJHILENN IHIJNGMLPPK)
	{
		JHPFIMANMGI.Clear();
		JEAEPKGOJNP.Clear();
		for (int i = 0; i < IHIJNGMLPPK.OOFADGICAED.Count; i++)
		{
			if (!JHPFIMANMGI.Contains(IHIJNGMLPPK.OOFADGICAED[i]) && !JEAEPKGOJNP.Contains(IHIJNGMLPPK.OOFADGICAED[i]))
			{
				JHPFIMANMGI.Add(IHIJNGMLPPK.OOFADGICAED[i]);
				JEAEPKGOJNP.Add(IHIJNGMLPPK.OOFADGICAED[i]);
			}
		}
		IKCEGGBGECA(DBAFOIJIEJH: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(1154u, null, null);
	}

	private int OFJJFCKCHGJ(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		return FIPOEBEAPNJ();
	}

	public CDKFNDHBLJH ALKLAIBJAFB()
	{
		return new CDKFNDHBLJH();
	}

	public void ABJKMBAHODO(ulong HNPMAKOFEGO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BKOLKGKGACC bKOLKGKGACC = new BKOLKGKGACC();
		bKOLKGKGACC.NCJEBBJBGDG = HNPMAKOFEGO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bKOLKGKGACC, JJKNCOLEFOO);
	}

	public void OGKDINCOPNM(ulong HNPMAKOFEGO, ulong FJLPDJOIEAI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			_ = -103;
			/*Error near IL_0004: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public void HAIOFEPBHKH()
	{
		if (PlayerPrefs.GetInt(CBLGHACLOKH.JLPMLPHJHHO + Singleton<AFAFONNFOPA>.Instance.KLKFILKBPDC + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK, 0) == 1)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassPanelV4);
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassPromotionPanel, new NOJFDMMAJIA
		{
			LHDBHFGNLEJ = FGGJKGEPHKN.FirstTime
		});
	}

	public bool NCAKLDJNFDC(uint IHCHOJFOAAJ)
	{
		foreach (uint item in FLBAIDNNLKK)
		{
			if (item == IHCHOJFOAAJ)
			{
				return true;
			}
		}
		return false;
	}

	public void PJGKMGABHBB(PEIKCMEJHJH FJIJPJEHALB)
	{
		if (FJIJPJEHALB.MMCNOFGHDEP != null)
		{
			AHFJFIGMGNN = FJIJPJEHALB.MMCNOFGHDEP;
			BNAJPBCBOFP = FJIJPJEHALB.MMCNOFGHDEP.JOGOJKHFGPD;
		}
		IKCEGGBGECA();
	}

	public void KHDBCLJDKGA(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP PAPJDGEPNMB, uint[] JBCIIOFOBAC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		((short[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 4;
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ != /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Invalid branch target*/;
	}

	public int FIPOEBEAPNJ()
	{
		if (AHFJFIGMGNN == null || !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Battlepass))
		{
			return 0;
		}
		if (!LKGHDPDFPGJ())
		{
			return 0;
		}
		if (AHFJFIGMGNN.LPMEMDJCHND == 0)
		{
			return 0;
		}
		int num = 0;
		if (OCJNIGJJBJF == INCOCGJCMFI.None)
		{
			num = 1;
		}
		if (MMKIDMIHOAF() && !AJMLPLMDMHM())
		{
			num++;
		}
		num += PAADBPIMBJK();
		num += JBHBOBPKLGJ();
		num += JBHBOBPKLGJ();
		return num + PPEEMJBINLP();
	}

	public bool BACDOINBNCC()
	{
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ == 51)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ == /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ < /*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ >= /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0016: Stack underflow*/% /*Error near IL_0016: Stack underflow*/;
		/*Error near IL_0016: Not a type handle*/;
	}

	private void HFMGGFMIALG(Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<LHHIEGEICOE>> DMLAAAJAFLL)
	{
		if (ANGGDABIGGP == null)
		{
			return;
		}
		for (int i = 0; i < ANGGDABIGGP.Count; i++)
		{
			if (ANGGDABIGGP.get_Item(i).EPOFLGPKPBM || ANGGDABIGGP.get_Item(i).LCBKLHMIHLP)
			{
				if (ANGGDABIGGP.get_Item(i).EPOFLGPKPBM && ANGGDABIGGP.get_Item(i).PNPKGJGDIMB && !ANGGDABIGGP.get_Item(i).CEBFNMDHFAA)
				{
					if (!DMLAAAJAFLL.TryGetValue(ANGGDABIGGP.get_Item(i).NKBCJCNDMPF, out var value))
					{
						value = new List<LHHIEGEICOE>();
						DMLAAAJAFLL.Add(ANGGDABIGGP.get_Item(i).NKBCJCNDMPF, value);
					}
					value.Add(ANGGDABIGGP.get_Item(i));
				}
				else if (ANGGDABIGGP.get_Item(i).LCBKLHMIHLP && ANGGDABIGGP.get_Item(i).IGBDEHGIBJE.BFNMHCFDELN == 1)
				{
					if (!DMLAAAJAFLL.TryGetValue(ANGGDABIGGP.get_Item(i).NKBCJCNDMPF, out var value2))
					{
						value2 = new List<LHHIEGEICOE>();
						DMLAAAJAFLL.Add(ANGGDABIGGP.get_Item(i).NKBCJCNDMPF, value2);
					}
					value2.Add(ANGGDABIGGP.get_Item(i));
				}
				else if (!ANGGDABIGGP.get_Item(i).DHHGHKBONAK)
				{
				}
			}
			else if (ANGGDABIGGP.get_Item(i).PNPKGJGDIMB && !ANGGDABIGGP.get_Item(i).CEBFNMDHFAA && !ANGGDABIGGP.get_Item(i).AJOAACDBOFH)
			{
				if (!DMLAAAJAFLL.TryGetValue(ANGGDABIGGP.get_Item(i).NKBCJCNDMPF, out var value3))
				{
					value3 = new List<LHHIEGEICOE>();
					DMLAAAJAFLL.Add(ANGGDABIGGP.get_Item(i).NKBCJCNDMPF, value3);
				}
				value3.Add(ANGGDABIGGP.get_Item(i));
			}
			else
			{
				_ = ANGGDABIGGP.get_Item(i).DHHGHKBONAK;
			}
		}
	}

	public void ENFFFLPFOKI(ulong HNPMAKOFEGO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JHDJPMPDINL jHDJPMPDINL = new JHDJPMPDINL();
		jHDJPMPDINL.NCJEBBJBGDG = HNPMAKOFEGO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jHDJPMPDINL, JJKNCOLEFOO);
	}

	public void OOOFIFJDEME(INCOCGJCMFI PAPJDGEPNMB, uint EDNOKBOKMFC, HBDLCJFLECG AKBHANODDHK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CDKFNDHBLJH cDKFNDHBLJH = new CDKFNDHBLJH();
		cDKFNDHBLJH.NLCEOGLCJCH = PAPJDGEPNMB;
		cDKFNDHBLJH.BPFEPODOAGF = EDNOKBOKMFC;
		cDKFNDHBLJH.MJCJGJMKAGE = AKBHANODDHK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cDKFNDHBLJH, JJKNCOLEFOO);
	}

	public bool IEEBNAPNGMO(bool BPLAIKECKJD, uint JJDBINEHHEK)
	{
		uint num = (BPLAIKECKJD ? 1u : 2u);
		if (NLDIEBOKMDP.TryGetValue(JJDBINEHHEK, out var value))
		{
			return (value &= num) != 0;
		}
		return false;
	}

	private string PGJAKNBNFJP()
	{
		return Singleton<AccountNetCmdHandler>.Instance.GetUID() + "BpUpgradationDiscountRedPoint_" + KLKFILKBPDC;
	}
}
