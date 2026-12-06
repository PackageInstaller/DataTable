using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;
using UnityEngine;

public class CBKFICBBIIB : Singleton<CBKFICBBIIB>
{
	[CompilerGenerated]
	private sealed class PPLHJGGKCON
	{
		public CBKFICBBIIB _003C_003E4__this;

		public EOICOPLMKAL gunCmdData;

		internal int MFEIFBCDIID(KeyValuePair<uint, int> x, KeyValuePair<uint, int> y)
		{
			float num = _003C_003E4__this.HMIMAHOIEIH(gunCmdData.OMPKIALFHKL, x.Key);
			float num2 = _003C_003E4__this.HMIMAHOIEIH(gunCmdData.OMPKIALFHKL, y.Key);
			if (num == num2)
			{
				HIDAINNGJCG dataById = LKPKEOCIFAI.CNACEGOHHBG.GetDataById(x.Key);
				HIDAINNGJCG dataById2 = LKPKEOCIFAI.CNACEGOHHBG.GetDataById(y.Key);
				if (dataById == null)
				{
					return -1;
				}
				if (dataById2 == null)
				{
					return 1;
				}
				if (dataById.EGNKMFPPLDL == dataById2.EGNKMFPPLDL)
				{
					return -x.Key.CompareTo(y.Key);
				}
				return -dataById.EGNKMFPPLDL.CompareTo(dataById2.EGNKMFPPLDL);
			}
			return -num.CompareTo(num2);
		}

		public PPLHJGGKCON()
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
	private sealed class IPMCEOFJIJD
	{
		public bool isUse;

		public CBKFICBBIIB _003C_003E4__this;

		public IPMCEOFJIJD()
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

		internal void LJKFKDLIHPL(int ret)
		{
			if (ret == -1000001)
			{
				OABADMEPJPL();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormCommandCenterBgSetDialog);
			}
		}

		internal void HCIFBBDAHDL()
		{
			isUse = true;
			Singleton<EBENCENPCAO>.Instance.LMCBIKNFMDJ(_003C_003E4__this.ENMLPKKEFDF, (int ret) =>
			{
				if (ret == -1000001)
				{
					OABADMEPJPL();
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormCommandCenterBgSetDialog);
				}
			});
		}

		internal void OABADMEPJPL()
		{
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.CameraFocusObj.OFLKADAAIFJ();
			Singleton<CBKFICBBIIB>.Instance.MJGJOOFCACN = true;
			if (isUse)
			{
				Singleton<EBENCENPCAO>.Instance.JMJBOPOFNGL(Singleton<CBKFICBBIIB>.Instance.ENMLPKKEFDF);
				Singleton<EBENCENPCAO>.Instance.ODGHLAEHJIJ(Singleton<CBKFICBBIIB>.Instance.ENMLPKKEFDF);
				Singleton<CBKFICBBIIB>.Instance.HDDJKACPHJB();
				Singleton<CBKFICBBIIB>.Instance.GJGOHCDDCFH();
			}
			else if (_003C_003E4__this.IJNOENNNCEH())
			{
				_003C_003E4__this.LIHGBGDJEII();
				Singleton<AccountNetCmdHandler>.Instance.CFOFOOGPNDD();
				if (_003C_003E4__this.NEPCJCNHLLG == _003C_003E4__this.AGABAINNCEO)
				{
					_003C_003E4__this.PGGECNCCKLA();
				}
			}
			else
			{
				Singleton<CBKFICBBIIB>.Instance.HDDJKACPHJB();
				Singleton<CBKFICBBIIB>.Instance.GJGOHCDDCFH();
			}
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormCommandCenterBgSetDialog);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(113008));
			_003C_003E4__this.AGABAINNCEO = _003C_003E4__this.NEPCJCNHLLG;
		}

		internal void HKIGKKOIFOC(object obj)
		{
			HCIFBBDAHDL();
		}
	}

	[CompilerGenerated]
	private sealed class BNBFGENOKOE
	{
		public bool needBlack;

		public CBKFICBBIIB _003C_003E4__this;

		public int index;

		public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF basePanelUI;

		public Action callback;

		public Action _003C_003E9__2;

		internal void GFJFNLPJDLF()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(MCNJLOMGIPL.MKFECPCLLOE, () =>
			{
				basePanelUI?.DLODMMBEMDK(NGADOECMJMP: true);
				callback?.Invoke();
			});
		}

		internal void CLHJMBHLKGA()
		{
			if (needBlack)
			{
				_003C_003E4__this.HJCEFCAMGHG(index, () =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(MCNJLOMGIPL.MKFECPCLLOE, () =>
					{
						basePanelUI?.DLODMMBEMDK(NGADOECMJMP: true);
						callback?.Invoke();
					});
				});
			}
			else
			{
				_003C_003E4__this.HJCEFCAMGHG(index);
				basePanelUI?.DLODMMBEMDK(NGADOECMJMP: true);
				callback?.Invoke();
			}
		}

		public BNBFGENOKOE()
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

		internal void EAPPCKAINAD()
		{
			basePanelUI?.DLODMMBEMDK(NGADOECMJMP: true);
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class MCCOEIICPJG
	{
		public Action callback;

		public CBKFICBBIIB _003C_003E4__this;

		public MCCOEIICPJG()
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

		internal void IPBOBMBCDNN()
		{
			if (LoungeHelper.IMEHFOJFKKB == null)
			{
				callback?.Invoke();
				return;
			}
			_003C_003E4__this.HKNCGGICMOB(_003C_003E4__this.KDBIAGCGPFM());
			FacilityLoungeModelHide loungeModelHide = LoungeHelper.JPDJAOLLJPE.loungeModelHide;
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.HDOJAHIEOAE(loungeModelHide.BJGMANCPMDE(), loungeModelHide.CDHOBBLIFHF());
			callback?.Invoke();
		}

		internal void MOAMPOCFMDC(PAKFDMOIIFN o)
		{
			IPBOBMBCDNN();
		}
	}

	private uint GFJBLABKFPD = 1017u;

	private EOICOPLMKAL BGPFNGIMGCP;

	private uint FDPKGAEKABO;

	private MapField<uint, FAKFJMABKGD> DKBCHKPNLNE = new MapField<uint, FAKFJMABKGD>();

	private MapField<uint, bool> NMBKMJOMPCE = new MapField<uint, bool>();

	private MapField<uint, bool> LPKOMANFKFA = new MapField<uint, bool>();

	private uint OPDKADHMFJI;

	private OPAIOHOAACK GIOHKNCJDNE = OPAIOHOAACK.HallScene;

	private Dictionary<uint, List<uint>> ABEBNMAKHAL = new Dictionary<uint, List<uint>>();

	private float NFJAAOJPCPD = 5f;

	private float NEEIGMHLPLF = 5f;

	private LNBJJEKLKHM MMOENNDHOLF;

	private int BDLDMMBNFLA = -1;

	private bool IGCDEGGNGCA;

	private bool EDECAJJOOGE;

	private uint EMFGBJNGMMO;

	private Vector3 EGEMEOOKDLE = Vector3.zero;

	private Quaternion PKPCEINNFIL = Quaternion.identity;

	private bool MPBIPPCJJDB = true;

	private bool EHBJECAAKJF;

	public uint ENMLPKKEFDF = 999u;

	private int LONACLJFGCH = -1;

	private bool OFBNPEPHBOM;

	public uint JLMNIBHEDFF;

	public bool KCNOFKEIFLM;

	public bool LDCLLOCGMFG;

	public bool MPCGILOFKPH;

	public bool ADCMHIKNFII;

	public uint FEFEDPMMKCH;

	public uint LNPOPBEFFDP;

	public long ABPLBJCBFAJ;

	public uint FJDOFNAHGKO;

	public bool GPMMANACECE;

	public bool CEIIPPLLHKO;

	public uint MGNJLPBGFIN;

	public bool GJNCGEKHEFP;

	[CompilerGenerated]
	private bool DMDPCENJGJG__BackingField;

	[CompilerGenerated]
	private uint OLMNMJHDMDO__BackingField;

	[CompilerGenerated]
	private uint JMNHFCPENCN__BackingField;

	private bool NGJNHJKAEHD;

	private bool KPJLLMIIEHM;

	public bool GGJMKBAOFNF;

	public bool JODKNCIENOE;

	public bool HNAMHMKIOGL;

	public bool NCILKNIAGJD;

	public bool EMKDBNAFNNJ = true;

	public uint KDNNEGKAPKC;

	private List<string> EJJKLNNNJKO = new List<string>();

	private List<string> HMOBEDDAFIM = new List<string>();

	private List<DOJMNCEFIOO> IEPCGNKAJMH;

	private Dictionary<uint, Dictionary<uint, bool>> BDOKMMBFIAD = new Dictionary<uint, Dictionary<uint, bool>>();

	public const int FMBBKOPJPFA = 1;

	private Dictionary<uint, bool> OJLFEEGFAHJ = new Dictionary<uint, bool>();

	private List<uint> KBLOOOFEFMC = new List<uint>();

	private List<uint> OCBGHPPAEHN = new List<uint>();

	public bool PDPKLBOKENI;

	private int PINEACGICOF;

	private bool JOPGPPINHCG;

	public bool DFAPHOHCEJD = true;

	public bool LAECOJEMGMH;

	[CompilerGenerated]
	private bool GGPHNNCKMKF__BackingField;

	[CompilerGenerated]
	private long DGIPKDIDHHM__BackingField;

	[CompilerGenerated]
	private uint KGBBLHGEDDH__BackingField;

	[CompilerGenerated]
	private uint ILAFNBKDEEK__BackingField;

	private static int LBLLCHJIDNN = 3;

	private int AGABAINNCEO;

	private int NEPCJCNHLLG;

	private int ECMDIEMPPGK = -1;

	private List<RepeatedField<int>> ADDFPINLFOL = new List<RepeatedField<int>>();

	public static int CPPLLPJENKN = 8;

	private uint PEKLIKODMKC;

	private uint DMBMACOLPAG;

	private Vector3 BABMCGELCOE = Vector3.zero;

	private Vector3 FOPBFAMFNAF = Vector3.zero;

	private float EMOJOFPKKDL = -1f;

	private AJKNCHEJGEA DDFPJOAEEFL;

	public uint EBDAJHPEPAB
	{
		get
		{
			return Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(OPDKADHMFJI);
		}
		private set
		{
			OPDKADHMFJI = value;
		}
	}

	public bool BCCCNDPPDIA
	{
		[CompilerGenerated]
		get
		{
			return DMDPCENJGJG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DMDPCENJGJG__BackingField = value;
		}
	}

	public uint LLDAKPCFNLF
	{
		[CompilerGenerated]
		get
		{
			return OLMNMJHDMDO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OLMNMJHDMDO__BackingField = value;
		}
	}

	public uint HALJHAMNNMJ
	{
		[CompilerGenerated]
		get
		{
			return JMNHFCPENCN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JMNHFCPENCN__BackingField = value;
		}
	}

	public bool KMGOFAIELJB
	{
		get
		{
			return OFBNPEPHBOM;
		}
		set
		{
			OFBNPEPHBOM = value;
		}
	}

	public bool OKNJGAMIAAF
	{
		get
		{
			return NGJNHJKAEHD;
		}
		set
		{
			NGJNHJKAEHD = value;
			CriWareAudioController.LGGFONINDIG(NGJNHJKAEHD);
		}
	}

	public bool MJGJOOFCACN
	{
		get
		{
			return KPJLLMIIEHM;
		}
		set
		{
			KPJLLMIIEHM = value;
		}
	}

	public bool OAOIOBPIPME
	{
		get
		{
			return JOPGPPINHCG;
		}
		set
		{
			JOPGPPINHCG = value;
		}
	}

	public bool OAMNPJGAKCG
	{
		[CompilerGenerated]
		get
		{
			return GGPHNNCKMKF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GGPHNNCKMKF__BackingField = value;
		}
	}

	public long MJICPCGJODB
	{
		[CompilerGenerated]
		get
		{
			return DGIPKDIDHHM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DGIPKDIDHHM__BackingField = value;
		}
	}

	public uint DIDHCFCCOKO
	{
		[CompilerGenerated]
		get
		{
			return KGBBLHGEDDH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KGBBLHGEDDH__BackingField = value;
		}
	}

	public uint HDPCGCHOGOD
	{
		[CompilerGenerated]
		get
		{
			return ILAFNBKDEEK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ILAFNBKDEEK__BackingField = value;
		}
	}

	public int AKCLPGOAGCC => AGABAINNCEO;

	public int JGELOKIHLDD => NEPCJCNHLLG;

	private RepeatedField<int> JFPHPHHKJOM
	{
		get
		{
			if (ADDFPINLFOL.Count > AGABAINNCEO)
			{
				return ADDFPINLFOL.get_Item(AGABAINNCEO);
			}
			if (ADDFPINLFOL.Count > 0)
			{
				return ADDFPINLFOL.get_Item(0);
			}
			return null;
		}
	}

	public uint KFLLADBDNCA()
	{
		return EMFGBJNGMMO;
	}

	public void OJKGJDMCGOB(bool LFPGDIIJMKF)
	{
		EDECAJJOOGE = LFPGDIIJMKF;
	}

	public uint KJGEPIGAFFL()
	{
		if (BGPFNGIMGCP == null || BGPFNGIMGCP.GNJKHHNHNDO == null)
		{
			return 0u;
		}
		return BGPFNGIMGCP.GNJKHHNHNDO.IKFEJIEOGIP;
	}

	public void HKJGFPBNLAN(uint OPOPAOCPOBN)
	{
		BGPFNGIMGCP = Singleton<JPNCPBHPNLA>.Instance.ADGMEBHAHPF(OPOPAOCPOBN);
		GFJBLABKFPD = OPOPAOCPOBN;
		LoggerHelper.Info($"[Lounge] 设置休息室场景GunId = {GFJBLABKFPD}");
	}

	public void HIEEPMPIBJD()
	{
		BDFHPABDAFO();
		JLMNIBHEDFF = 0u;
	}

	public void CNNIKNKOHKP(int JFDBEBMJNEE)
	{
		switch (JFDBEBMJNEE)
		{
		case 0:
		{
			GNGCAGBBAIF dataById2 = LKPKEOCIFAI.DMCMFOPOBJH.GetDataById(BGPFNGIMGCP.OMPKIALFHKL, ignoreEmpty: true);
			if (dataById2 == null)
			{
				return;
			}
			for (int j = 0; j < dataById2.BJHIGAPDGBP.Count; j++)
			{
				if (GENBHBIHKDN(1u, (uint)(j + 1)) <= BGPFNGIMGCP.GNJKHHNHNDO.IKFEJIEOGIP)
				{
					IMODNKONHHK(BGPFNGIMGCP.OMPKIALFHKL, dataById2.BJHIGAPDGBP[j]);
				}
			}
			return;
		}
		case 1:
		{
			NPCIKLEEOKF dataById = LKPKEOCIFAI.FDADHNMHKKK.GetDataById(BGPFNGIMGCP.OMPKIALFHKL, ignoreEmpty: true);
			if (dataById == null)
			{
				return;
			}
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				if (GENBHBIHKDN(2u, (uint)(i + 1)) <= BGPFNGIMGCP.GNJKHHNHNDO.IKFEJIEOGIP)
				{
					IMODNKONHHK(BGPFNGIMGCP.OMPKIALFHKL, dataById.BJHIGAPDGBP[i]);
				}
			}
			return;
		}
		}
		CPFDLBKCFFP dataById3 = LKPKEOCIFAI.OPMHHDCPGAC.GetDataById(BGPFNGIMGCP.OMPKIALFHKL, ignoreEmpty: true);
		if (dataById3 == null)
		{
			return;
		}
		for (int k = 0; k < dataById3.BJHIGAPDGBP.Count; k++)
		{
			NPMNHFOAPPF dataById4 = LKPKEOCIFAI.MKHIFNEBIPF.GetDataById(dataById3.BJHIGAPDGBP[k], ignoreEmpty: true);
			if (GENBHBIHKDN(3u, dataById4.CFOCGEJILOI) <= BGPFNGIMGCP.GNJKHHNHNDO.IKFEJIEOGIP)
			{
				IMODNKONHHK(BGPFNGIMGCP.OMPKIALFHKL, dataById3.BJHIGAPDGBP[k]);
			}
		}
	}

	public void HJDJCHGOFNE(int IMBDBDFDNLH)
	{
		LONACLJFGCH = IMBDBDFDNLH;
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "FormSetRedState", IMBDBDFDNLH);
	}

	public void ILCJKHFJCGK(uint KANBFHACCCK, int IMBDBDFDNLH)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "DormAvgData_" + KANBFHACCCK, IMBDBDFDNLH);
	}

	public List<AHBNJLPOPOA> ABOKGJPCGCH(uint GLMHFKJLMDP)
	{
		List<AHBNJLPOPOA> list = new List<AHBNJLPOPOA>();
		NPCIKLEEOKF dataById = LKPKEOCIFAI.FDADHNMHKKK.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return list;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (i == 4)
			{
				list.Add(LKPKEOCIFAI.DFOBLFAIPFH.GetDataById(dataById.BJHIGAPDGBP[i]));
			}
		}
		return list;
	}

	public bool HHEHBJAEBOM(uint GLMHFKJLMDP, uint JACONMNICNN)
	{
		if (JACONMNICNN == 0)
		{
			return true;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById != null && dataById.LOOJIMMPAKK == JACONMNICNN)
		{
			return true;
		}
		return false;
	}

	public CELIGHEOLLK CDGBJADDODI()
	{
		CELIGHEOLLK cELIGHEOLLK = new CELIGHEOLLK();
		int num = ADDFPINLFOL.get_Item(AGABAINNCEO)[0];
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
		cELIGHEOLLK.BJHIGAPDGBP = AGABAINNCEO;
		cELIGHEOLLK.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(280030 + AGABAINNCEO + 1) + " " + eOICOPLMKAL.GOPBIHCCKAD.LOFOELMBDBM.EFBNCCHMFCE;
		return cELIGHEOLLK;
	}

	public void KGFPNLDIBIE(uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AFHFGCECGCD aFHFGCECGCD = new AFHFGCECGCD();
		aFHFGCECGCD.OMPKIALFHKL = GLMHFKJLMDP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aFHFGCECGCD, JJKNCOLEFOO);
	}

	public void MCNMBNMMNOD()
	{
		ECMDIEMPPGK = -1;
	}

	private void HDGPAGLOPGI(RepeatedField<int> DMLAAAJAFLL)
	{
		if (KGPBIHFHGKA(DMLAAAJAFLL))
		{
			return;
		}
		HJBIJMGFCDL();
		int count = DMLAAAJAFLL.Count;
		bool flag = count == CPPLLPJENKN;
		if (!flag && (count <= CPPLLPJENKN || count > CPPLLPJENKN * LBLLCHJIDNN + 1 || (count - 1) % CPPLLPJENKN != 0))
		{
			throw new FormatException("Invalid Lounge save structure.");
		}
		int num = count / CPPLLPJENKN;
		for (int i = 0; i < num; i++)
		{
			RepeatedField<int> repeatedField = ADDFPINLFOL.get_Item(i);
			repeatedField.Clear();
			for (int j = 0; j < CPPLLPJENKN; j++)
			{
				repeatedField.Add(DMLAAAJAFLL[i * CPPLLPJENKN + j]);
			}
		}
		AGABAINNCEO = ((!flag) ? DMLAAAJAFLL[count - 1] : 0);
		if (AGABAINNCEO >= 0 && AGABAINNCEO < LBLLCHJIDNN)
		{
			return;
		}
		throw new FormatException($"Invalid active Lounge record index: {AGABAINNCEO}.");
	}

	public void CDECODDOCON()
	{
		if (BGPFNGIMGCP != null)
		{
			GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_LoveVowRedPoint_{BGPFNGIMGCP.KHPNDKKKENF.IHCHOJFOAAJ}", 1);
		}
	}

	public bool ICNEDOHFOAF()
	{
		PFBGCEMMBHO dataById = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM);
		if (dataById == null)
		{
			return false;
		}
		return dataById.PAPJDGEPNMB == 4;
	}

	public void NFILMEDBOAF(uint DAMMIMMIHNO)
	{
		if (OJLFEEGFAHJ.ContainsKey(DAMMIMMIHNO))
		{
			OJLFEEGFAHJ.Remove(DAMMIMMIHNO);
		}
	}

	public void HKNCGGICMOB(uint GOEMFIPNADH)
	{
		FDPKGAEKABO = GOEMFIPNADH;
		MGNJLPBGFIN = 0u;
		MMOENNDHOLF = LKPKEOCIFAI.NFCAJAPGDIF.GetDataById(GOEMFIPNADH, ignoreEmpty: true);
		LoungeHelper.JPDJAOLLJPE.PKECJAGGODP();
	}

	public List<EBOKHIFNPPP> FICPIDJGBEA()
	{
		List<EBOKHIFNPPP> list = new List<EBOKHIFNPPP>();
		for (int i = 0; i < LKPKEOCIFAI.MDMCPGJELFF.Count; i++)
		{
			list.Add(LKPKEOCIFAI.MDMCPGJELFF[i]);
		}
		return list;
	}

	public void EAJFFJJNPDC(int MAAAEGGLGON)
	{
		ECMDIEMPPGK = MAAAEGGLGON;
	}

	public bool BGHFHKPBNFP(RepeatedField<int> JFPHPHHKJOM)
	{
		HJBIJMGFCDL();
		try
		{
			if (JFPHPHHKJOM == null)
			{
				throw new FormatException("Lounge save data is null.");
			}
			if (JFPHPHHKJOM.Count > 0)
			{
				HDGPAGLOPGI(JFPHPHHKJOM);
				for (int i = 0; i < ADDFPINLFOL.Count; i++)
				{
					if (!FEPKKBMMNLG(ADDFPINLFOL.get_Item(i), out var _))
					{
						throw new FormatException($"Invalid Lounge record: index={i}.");
					}
				}
			}
			NEPCJCNHLLG = AGABAINNCEO;
			CFMOCGKNIGA(ADDFPINLFOL.get_Item(AGABAINNCEO));
			return false;
		}
		catch (Exception arg)
		{
			HJBIJMGFCDL();
			KJONAHLNDOH();
			LoggerHelper.Error($"[Lounge] Failed to restore save data. Records have been reset. Length={JFPHPHHKJOM?.Count}, error={arg}");
			return true;
		}
	}

	public void KFOLHNNMLDJ(uint GLMHFKJLMDP, uint JEOKPCNNIPI)
	{
		if (!ABEBNMAKHAL.ContainsKey(GLMHFKJLMDP))
		{
			ABEBNMAKHAL.set_Item(GLMHFKJLMDP, new List<uint>());
		}
		ABEBNMAKHAL.get_Item(GLMHFKJLMDP).Add(JEOKPCNNIPI);
	}

	public bool KJOAFJPIJEI(uint GLMHFKJLMDP)
	{
		if (!Singleton<JPNCPBHPNLA>.Instance.FKNCOHJIEIO())
		{
			return false;
		}
		if (PEKLIKODMKC != 0)
		{
			return false;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null || eOICOPLMKAL.OGDPLLNIDOE)
		{
			return false;
		}
		return LONACLJFGCH != 1;
	}

	public void LFAFPLGDOGJ(int IMBDBDFDNLH)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "LoveAvgGuide", IMBDBDFDNLH);
		PINEACGICOF = IMBDBDFDNLH;
	}

	public bool HLIAJLOEGJE(EOICOPLMKAL KHPNDKKKENF)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.DormVow))
		{
			return false;
		}
		return FMGEAHCJOCF(KHPNDKKKENF);
	}

	public bool OOAHAHHKHAG()
	{
		LNBJJEKLKHM dataById = LKPKEOCIFAI.NFCAJAPGDIF.GetDataById(DMBMACOLPAG, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		return dataById.NFNNCOGKONI != 0;
	}

	public void GOIKIFGFMKA(int JFDBEBMJNEE, Action JJKNCOLEFOO = null, bool LDMPKKKGCEJ = true)
	{
		BNBFGENOKOE CS_0024_003C_003E8__locals18 = new BNBFGENOKOE();
		CS_0024_003C_003E8__locals18.needBlack = LDMPKKKGCEJ;
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals18.callback = JJKNCOLEFOO;
		if (AGABAINNCEO == CS_0024_003C_003E8__locals18.index)
		{
			return;
		}
		CS_0024_003C_003E8__locals18.basePanelUI = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
		CS_0024_003C_003E8__locals18.basePanelUI?.DLODMMBEMDK(NGADOECMJMP: false);
		if (CS_0024_003C_003E8__locals18.needBlack)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(MCNJLOMGIPL.MKFECPCLLOE, () =>
			{
				if (CS_0024_003C_003E8__locals18.needBlack)
				{
					CS_0024_003C_003E8__locals18._003C_003E4__this.HJCEFCAMGHG(CS_0024_003C_003E8__locals18.index, () =>
					{
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(MCNJLOMGIPL.MKFECPCLLOE, () =>
						{
							CS_0024_003C_003E8__locals18.basePanelUI?.DLODMMBEMDK(NGADOECMJMP: true);
							CS_0024_003C_003E8__locals18.callback?.Invoke();
						});
					});
				}
				else
				{
					CS_0024_003C_003E8__locals18._003C_003E4__this.HJCEFCAMGHG(CS_0024_003C_003E8__locals18.index);
					CS_0024_003C_003E8__locals18.basePanelUI?.DLODMMBEMDK(NGADOECMJMP: true);
					CS_0024_003C_003E8__locals18.callback?.Invoke();
				}
			});
		}
		else
		{
			CS_0024_003C_003E8__locals18.CLHJMBHLKGA();
		}
	}

	public List<uint> BLINFIKNOML(EBOKHIFNPPP GBABMABCIOM)
	{
		KBLOOOFEFMC = GBABMABCIOM.OABAEIPIPHE.Keys.ToList();
		OCBGHPPAEHN = GBABMABCIOM.OABAEIPIPHE.Values.ToList();
		AJCEGLMBBPF dataById = LKPKEOCIFAI.EKGJDEEFFGE.GetDataById(BGPFNGIMGCP.OMPKIALFHKL);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				CLCBDIAMJNJ dataById2 = LKPKEOCIFAI.JIIBEHMEEEI.GetDataById(dataById.BJHIGAPDGBP[i]);
				if (dataById2.HFPBPPFINMM != GBABMABCIOM.HFPBPPFINMM)
				{
					continue;
				}
				foreach (KeyValuePair<uint, uint> item in dataById2.JFGHHJELNNG)
				{
					int num = KBLOOOFEFMC.IndexOf(item.Key);
					if (num == -1)
					{
						KBLOOOFEFMC.Add(item.Key);
						OCBGHPPAEHN.Add(item.Value);
					}
					else
					{
						OCBGHPPAEHN.get_Item(num) += item.Value;
					}
				}
				break;
			}
		}
		return KBLOOOFEFMC;
	}

	public void BDBGNAJGLGG(MCNJDPHFPBL FJIJPJEHALB)
	{
		BGPFNGIMGCP.GNJKHHNHNDO.IKFEJIEOGIP = FJIJPJEHALB.FAPKFNKKECK;
		Singleton<MessageSystemEx>.Instance.SendMessage(41600u, this);
		BGPFNGIMGCP.GNJKHHNHNDO.AOOEAKNIMKB = FJIJPJEHALB.AOOEAKNIMKB;
		BGPFNGIMGCP.JBJDOJKKFHL();
		Singleton<MAIACLPCDLN>.Instance.JIAIGKNMLJO = true;
	}

	public void IMODNKONHHK(uint GLMHFKJLMDP, uint KANBFHACCCK)
	{
		if (!BDOKMMBFIAD.ContainsKey(GLMHFKJLMDP))
		{
			BDOKMMBFIAD.set_Item(GLMHFKJLMDP, new Dictionary<uint, bool>());
		}
		if (!BDOKMMBFIAD.get_Item(GLMHFKJLMDP).ContainsKey(KANBFHACCCK))
		{
			BDOKMMBFIAD.get_Item(GLMHFKJLMDP).Add(KANBFHACCCK, value: false);
			return;
		}
		BDOKMMBFIAD.get_Item(GLMHFKJLMDP).set_Item(KANBFHACCCK, false);
		ILCJKHFJCGK(KANBFHACCCK, 1);
	}

	public uint MHEAOAACHEJ()
	{
		return FDPKGAEKABO;
	}

	public GPAFMOJAGAI.AGDNFPLAJBD ALFKMFGHMDE()
	{
		GPAFMOJAGAI.AGDNFPLAJBD aGDNFPLAJBD = new GPAFMOJAGAI.AGDNFPLAJBD();
		PFBGCEMMBHO dataById = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(Singleton<CBKFICBBIIB>.Instance.ENMLPKKEFDF, ignoreEmpty: true);
		aGDNFPLAJBD.BLLCEAEBIGO = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		aGDNFPLAJBD.NPCLPGFHFGO = (bool CCIOFBBPPBH, int JFNDMDNJODH) =>
		{
			IPMCEOFJIJD CS_0024_003C_003E8__locals6 = new IPMCEOFJIJD();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			CS_0024_003C_003E8__locals6.isUse = CCIOFBBPPBH;
			AGABAINNCEO = JFNDMDNJODH;
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				if (CS_0024_003C_003E8__locals6.isUse)
				{
					CS_0024_003C_003E8__locals6.HCIFBBDAHDL();
				}
				else if (Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == ENMLPKKEFDF && JFNDMDNJODH == NEPCJCNHLLG)
				{
					MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(280038), (object obj) =>
					{
						CS_0024_003C_003E8__locals6.HCIFBBDAHDL();
					}, (object obj) =>
					{
					});
				}
				else
				{
					CS_0024_003C_003E8__locals6.OABADMEPJPL();
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormCommandCenterBgSetDialog);
				}
			}
		};
		aGDNFPLAJBD.NHFBOLLACCB = new List<MPLJONDBJPN.FNOJNLNEGFK>();
		if (ADDFPINLFOL.Count == 0)
		{
			AGABAINNCEO = 0;
			for (int num = 0; num < LBLLCHJIDNN; num++)
			{
				ADDFPINLFOL.Add(new RepeatedField<int>());
			}
			LIHGBGDJEII();
		}
		for (int num2 = 0; num2 < LBLLCHJIDNN; num2++)
		{
			MPLJONDBJPN.FNOJNLNEGFK fNOJNLNEGFK = new MPLJONDBJPN.FNOJNLNEGFK();
			fNOJNLNEGFK.JGHOMMNALCB = num2;
			fNOJNLNEGFK.JGOFGBGIEGH = HOMJKCMHFCE.OEFJKLGKDEC(280030 + num2 + 1);
			string iDBHMFEEAAF = "";
			if (ADDFPINLFOL.get_Item(num2).Count != 0 && ADDFPINLFOL.get_Item(num2)[0] != 0)
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(ADDFPINLFOL.get_Item(num2)[0]);
				if (eOICOPLMKAL != null)
				{
					iDBHMFEEAAF = eOICOPLMKAL.GOPBIHCCKAD.LOFOELMBDBM.EFBNCCHMFCE;
				}
			}
			fNOJNLNEGFK.IDBHMFEEAAF = iDBHMFEEAAF;
			aGDNFPLAJBD.NHFBOLLACCB.Add(fNOJNLNEGFK);
		}
		aGDNFPLAJBD.JGHOMMNALCB = ECMDIEMPPGK;
		return aGDNFPLAJBD;
	}

	public Quaternion DHPLJFJDGKG()
	{
		return Quaternion.Euler(FOPBFAMFNAF);
	}

	public void BHGOAOJMDHL(uint GLMHFKJLMDP, uint GLMELCHINHI)
	{
		if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) != null)
		{
			PDPKLBOKENI = true;
			FFFEOHGFKFF(NNGPNIPJDPC: false);
			HKJGFPBNLAN(GLMHFKJLMDP);
			JODKNCIENOE = true;
			object[] lCHDHKPOFMB = new object[2] { BGPFNGIMGCP, GLMELCHINHI };
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormSkinChangePanel, lCHDHKPOFMB);
		}
	}

	public List<string> KPDALLMGIGI()
	{
		return HMOBEDDAFIM;
	}

	public void BDDKCBONNCC(uint GLMHFKJLMDP, uint PHBNMLDOHAM, uint LPIFLLLNFCA)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL?.GNJKHHNHNDO == null)
		{
			LoggerHelper.Error($"[Lounge] Love level update failed, gunId={GLMHFKJLMDP}");
			return;
		}
		eOICOPLMKAL.GNJKHHNHNDO.IKFEJIEOGIP = PHBNMLDOHAM;
		eOICOPLMKAL.GNJKHHNHNDO.AOOEAKNIMKB = LPIFLLLNFCA;
		eOICOPLMKAL.JBJDOJKKFHL();
		Singleton<MAIACLPCDLN>.Instance.JIAIGKNMLJO = true;
		JLMNIBHEDFF = GLMHFKJLMDP;
		if (BGPFNGIMGCP != null && BGPFNGIMGCP.OMPKIALFHKL == GLMHFKJLMDP)
		{
			BGPFNGIMGCP = eOICOPLMKAL;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(41600u, this);
	}

	[CompilerGenerated]
	private void IHELOCKJAGL(object JJKNCOLEFOO)
	{
		KCNOFKEIFLM = true;
	}

	public Vector3 PKHILNMLPNI()
	{
		return EGEMEOOKDLE;
	}

	public void EIIDELNOANF()
	{
		if (FAACJNEEKPB.FGPAGJDCKDG() != NEEIGMHLPLF)
		{
			NFJAAOJPCPD = FAACJNEEKPB.FGPAGJDCKDG();
		}
		FAACJNEEKPB.EJEGKPANDLI(NEEIGMHLPLF);
	}

	public List<uint> FPOKJMNDGJJ()
	{
		return OCBGHPPAEHN;
	}

	public List<MLIJHIJMPPP> OGLBNCGNBDC(uint GLMHFKJLMDP)
	{
		List<MLIJHIJMPPP> list = new List<MLIJHIJMPPP>();
		GNGCAGBBAIF dataById = LKPKEOCIFAI.DMCMFOPOBJH.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById == null)
		{
			return list;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			list.Add(LKPKEOCIFAI.JIDHCCMNLDD.GetDataById(dataById.BJHIGAPDGBP[i]));
		}
		return list;
	}

	public uint LDLDLIHHHBI(uint GLMHFKJLMDP)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public FAKFJMABKGD KDHIFBBHDKO(uint PAKJNBLLJEJ)
	{
		FAKFJMABKGD fAKFJMABKGD = null;
		if (DKBCHKPNLNE.ContainsKey(PAKJNBLLJEJ))
		{
			fAKFJMABKGD = DKBCHKPNLNE[PAKJNBLLJEJ];
			if (fAKFJMABKGD.FEPEGPBNILB < 0)
			{
				fAKFJMABKGD.FEPEGPBNILB = 0u;
			}
		}
		if (fAKFJMABKGD == null)
		{
			FAKFJMABKGD fAKFJMABKGD2 = new FAKFJMABKGD();
			fAKFJMABKGD2.CIABAKDFDMN = PAKJNBLLJEJ;
			fAKFJMABKGD2.FEPEGPBNILB = 0u;
			DKBCHKPNLNE.Add(PAKJNBLLJEJ, fAKFJMABKGD2);
			fAKFJMABKGD = fAKFJMABKGD2;
		}
		return fAKFJMABKGD;
	}

	public void IJFGAADNEPD(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MDDOLHELPAD dKMPBDOFJNA = new MDDOLHELPAD();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void KDFLCFKDMMM(uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PFPJAIMNFFC pFPJAIMNFFC = new PFPJAIMNFFC();
		pFPJAIMNFFC.OMPKIALFHKL = GLMHFKJLMDP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pFPJAIMNFFC, JJKNCOLEFOO);
	}

	public bool DIMKCIDADFG()
	{
		LKPKEOCIFAI.JOAHDCIJHAP.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.JOAHDCIJHAP.Count; i++)
		{
			JKCEEGNPDOH jKCEEGNPDOH = LKPKEOCIFAI.JOAHDCIJHAP[i];
			if (jKCEEGNPDOH.GFNPNMCMJDJ)
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(jKCEEGNPDOH.KOPEKKOAHAD);
				if (eOICOPLMKAL != null && FMGEAHCJOCF(eOICOPLMKAL))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ACNJDJLOOEB()
	{
		EGEMEOOKDLE = Vector3.zero;
		PKPCEINNFIL = Quaternion.identity;
	}

	public unsafe Color KFBALINEKEE(uint MFMILBNKCPM)
	{
		//IL_0007: Invalid comparison between Unknown and Obj
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		object obj = Unsafe.Read<object>((void*)checked((long)/*Error near IL_0006: Stack underflow*/));
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_000c: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (long)/*Error near IL_000d: Stack underflow*/;
			/*Error near IL_000d: ldloc 3 (out-of-bounds)*/;
			_ = 4;
			/*Error near IL_0010: Unknown opcode: 0xBD*/;
		}
	}

	public List<uint> BCBECHGEIGO(uint GLMHFKJLMDP)
	{
		if (ABEBNMAKHAL.ContainsKey(GLMHFKJLMDP))
		{
			return ABEBNMAKHAL.get_Item(GLMHFKJLMDP);
		}
		return new List<uint>();
	}

	public void HDDJKACPHJB()
	{
		NEPCJCNHLLG = AGABAINNCEO;
	}

	public void PANCDFPLDCL(bool DFGFJDHNCMG, EOICOPLMKAL HFFBNOLPGEK, uint OLKCFONOIGK)
	{
		OAMNPJGAKCG = DFGFJDHNCMG;
		if (HFFBNOLPGEK == null)
		{
			MJICPCGJODB = 0L;
			DIDHCFCCOKO = 0u;
		}
		else
		{
			MJICPCGJODB = HFFBNOLPGEK.BJHIGAPDGBP;
			DIDHCFCCOKO = HFFBNOLPGEK.BHPPBAAOGMK;
		}
		HDPCGCHOGOD = OLKCFONOIGK;
	}

	public float HMIMAHOIEIH(uint GLMHFKJLMDP, uint KOKKEMABOMA)
	{
		float result = 1f;
		LMHCFAKKJLJ dataById = LKPKEOCIFAI.OMOHBEGOKKA.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return result;
		}
		if (dataById.HOJCIKPLGHJ.IndexOf(KOKKEMABOMA) != -1)
		{
			result = (float)LKPKEOCIFAI.EKOLJCJLCJM.MJFPOACMJHK * 0.01f + 1f;
		}
		else if (dataById.GPACBIMFMCC.IndexOf(KOKKEMABOMA) != -1)
		{
			result = (float)LKPKEOCIFAI.EKOLJCJLCJM.ENCJIGPCAII * 0.01f + 1f;
		}
		else if (dataById.BPKCHDAFHKF.IndexOf(KOKKEMABOMA) != -1)
		{
			result = (float)LKPKEOCIFAI.EKOLJCJLCJM.MAKGGDBFAIH * 0.01f + 1f;
		}
		return result;
	}

	public void JMCOEJPPOCK(uint BODLNHOBCBP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MLMKPPLKLNL mLMKPPLKLNL = new MLMKPPLKLNL();
		mLMKPPLKLNL.BJHIGAPDGBP = BODLNHOBCBP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mLMKPPLKLNL, JJKNCOLEFOO);
	}

	public Vector3 CJHIEPLPCKA()
	{
		return BABMCGELCOE;
	}

	public MLIJHIJMPPP IELFNKBFFPE(uint GLMHFKJLMDP, uint JJDBINEHHEK)
	{
		List<MLIJHIJMPPP> list = OGLBNCGNBDC(GLMHFKJLMDP);
		for (int i = 0; i < list.Count; i++)
		{
			if (JJDBINEHHEK == list.get_Item(i).IHLBHNFAMGG)
			{
				return list.get_Item(i);
			}
		}
		return null;
	}

	public int CBIGGNLFLNH(uint OPOPAOCPOBN)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "DormLoveVowRed_" + OPOPAOCPOBN, -1);
	}

	public bool DHIJDCFNNED()
	{
		if (BGPFNGIMGCP == null)
		{
			return false;
		}
		int num = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(LKPKEOCIFAI.EKOLJCJLCJM.DMGKLAEJKEA, KAFGHMIAFED: true, 0L);
		int num2 = 1;
		return num >= num2;
	}

	public (bool hasMax, uint maxLv, uint maxExp) LHKFHFBCIJK(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null || eOICOPLMKAL.GNJKHHNHNDO == null)
		{
			return (hasMax: true, maxLv: 1u, maxExp: 1u);
		}
		bool item;
		uint item2;
		uint item3;
		if (LIMEBACAPIC(eOICOPLMKAL.OMPKIALFHKL))
		{
			EBOKHIFNPPP dataById = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL - 1);
			item = eOICOPLMKAL.GNJKHHNHNDO.KEBPCGHDCNO >= dataById.KEBPCGHDCNO;
			item2 = LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL;
			item3 = dataById.KEBPCGHDCNO;
		}
		else
		{
			EBOKHIFNPPP dataById2 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.BONBNPEBLOM - 1);
			item = eOICOPLMKAL.GNJKHHNHNDO.KEBPCGHDCNO >= dataById2.KEBPCGHDCNO;
			item2 = LKPKEOCIFAI.EKOLJCJLCJM.BONBNPEBLOM;
			item3 = dataById2.KEBPCGHDCNO;
		}
		return (hasMax: item, maxLv: item2, maxExp: item3);
	}

	public void OEBODJAEJBB(OPAIOHOAACK IHDOLLGDFEG)
	{
		GIOHKNCJDNE = IHDOLLGDFEG;
	}

	public void GGMBBFPLMHH()
	{
		AGABAINNCEO = NEPCJCNHLLG;
		if (OAMNPJGAKCG)
		{
			Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(MJICPCGJODB)?.OLHGCOAIJDH(DIDHCFCCOKO);
		}
		PANCDFPLDCL(DFGFJDHNCMG: false, null, 0u);
		PJNEALHHFCE(-1);
		if (AGABAINNCEO >= 0 && AGABAINNCEO < ADDFPINLFOL.Count)
		{
			CFMOCGKNIGA(ADDFPINLFOL.get_Item(AGABAINNCEO));
		}
	}

	public CLHFHGJABNF JBMPKKPDEFD(uint OPOPAOCPOBN = 0u)
	{
		OPOPAOCPOBN = ((OPOPAOCPOBN == 0) ? GFJBLABKFPD : OPOPAOCPOBN);
		CLHFHGJABNF result = null;
		LKPKEOCIFAI.DBHBPOIKAPB.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.DBHBPOIKAPB.Count; i++)
		{
			CLHFHGJABNF cLHFHGJABNF = LKPKEOCIFAI.DBHBPOIKAPB[i];
			if (cLHFHGJABNF.NMELFILMEOH.Count > 0 && cLHFHGJABNF.NMELFILMEOH[0] == OPOPAOCPOBN)
			{
				result = cLHFHGJABNF;
				break;
			}
		}
		return result;
	}

	private bool FEPKKBMMNLG(RepeatedField<int> HBPIDIGCCAA, out uint GBEAOCFCNKE)
	{
		GBEAOCFCNKE = 0u;
		if (HBPIDIGCCAA == null || HBPIDIGCCAA.Count < CPPLLPJENKN || HBPIDIGCCAA[0] < 0 || HBPIDIGCCAA[1] < 0)
		{
			return false;
		}
		if (HBPIDIGCCAA[0] == 0)
		{
			for (int i = 1; i < HBPIDIGCCAA.Count; i++)
			{
				if (HBPIDIGCCAA[i] != 0)
				{
					return false;
				}
			}
			return true;
		}
		uint num = (uint)HBPIDIGCCAA[0];
		if (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num, ignoreEmpty: true) == null)
		{
			return false;
		}
		HGJGOLEJDJI dataById = LKPKEOCIFAI.EDPEDOKNIHC.GetDataById(num, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return false;
		}
		GBEAOCFCNKE = ((HBPIDIGCCAA[1] == 0) ? dataById.BJHIGAPDGBP[0] : ((uint)HBPIDIGCCAA[1]));
		if (GBEAOCFCNKE == 0 || !dataById.BJHIGAPDGBP.Contains(GBEAOCFCNKE) || LKPKEOCIFAI.NFCAJAPGDIF.GetDataById(GBEAOCFCNKE, ignoreEmpty: true) == null)
		{
			return false;
		}
		return true;
	}

	public bool JKDBAODPHJE(uint GLMHFKJLMDP)
	{
		return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_lovevow_demand_1_{GLMHFKJLMDP}") == 0;
	}

	public int JMHBABDFIPA()
	{
		int result = 0;
		if (!LIMEBACAPIC(BGPFNGIMGCP.OMPKIALFHKL))
		{
			return result;
		}
		if (BGPFNGIMGCP.GNJKHHNHNDO.HJHIMCMNHJD)
		{
			return 3;
		}
		if (DHIJDCFNNED() && NPPHENJKDIA())
		{
			return 2;
		}
		return 1;
	}

	public bool GCEOAKCLJFO(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL.GNJKHHNHNDO == null)
		{
			return false;
		}
		uint item = LHKFHFBCIJK(GLMHFKJLMDP).maxLv;
		return eOICOPLMKAL.GNJKHHNHNDO.IKFEJIEOGIP >= item;
	}

	private bool KGPBIHFHGKA(RepeatedField<int> DMLAAAJAFLL)
	{
		int num = 0;
		int num2 = DMLAAAJAFLL.Count - 1;
		bool[] array = new bool[LBLLCHJIDNN];
		for (int i = 0; i < LBLLCHJIDNN; i++)
		{
			if (num2 - num < 2)
			{
				return false;
			}
			int num3 = DMLAAAJAFLL[num++];
			int num4 = DMLAAAJAFLL[num++];
			if (num3 < 0 || num3 >= LBLLCHJIDNN || array[num3])
			{
				return false;
			}
			if (num4 < 0 || (num4 > 0 && num4 < CPPLLPJENKN) || num4 > num2 - num)
			{
				return false;
			}
			array[num3] = true;
			if (num4 != 0)
			{
				RepeatedField<int> repeatedField = ADDFPINLFOL.get_Item(num3);
				repeatedField.Clear();
				for (int j = 0; j < num4; j++)
				{
					repeatedField.Add(DMLAAAJAFLL[num++]);
				}
			}
		}
		if (num != num2 || DMLAAAJAFLL[num2] < 0 || DMLAAAJAFLL[num2] >= LBLLCHJIDNN)
		{
			return false;
		}
		AGABAINNCEO = DMLAAAJAFLL[num2];
		return true;
	}

	public bool MNNMOAFBDGA()
	{
		return IGCDEGGNGCA;
	}

	public int GMKFAFLGHPB(uint DAMMIMMIHNO)
	{
		if (OJLFEEGFAHJ.ContainsKey(DAMMIMMIHNO))
		{
			if (!OJLFEEGFAHJ.get_Item(DAMMIMMIHNO))
			{
				return 0;
			}
			return 1;
		}
		return 0;
	}

	public List<string> KCILCJMKPKK(uint DJNFPLOFLIE)
	{
		EJJKLNNNJKO.Clear();
		HMOBEDDAFIM.Clear();
		if (IEPCGNKAJMH == null)
		{
			IEPCGNKAJMH = HOMJKCMHFCE.PJINIDGHPHA();
		}
		uint num = 0u;
		ILPGEDGCJEI dataById = LKPKEOCIFAI.KCBLIMGDMOE.GetDataById(BGPFNGIMGCP.OMPKIALFHKL);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				JFAAHOMLJBK dataById2 = LKPKEOCIFAI.GDIEGEAGLGD.GetDataById(dataById.BJHIGAPDGBP[i]);
				if (dataById2.FKHILEHKBOL == DJNFPLOFLIE)
				{
					num = dataById2.IHCHOJFOAAJ;
					break;
				}
			}
		}
		if (num == 0)
		{
			LoggerHelper.Info("当前人形好感度升级没有配置对应的属性" + DJNFPLOFLIE);
			return EJJKLNNNJKO;
		}
		foreach (DOJMNCEFIOO item in IEPCGNKAJMH)
		{
			DevelopProperty developProperty = item.MGAHHAMNLIM.FGGNFGFHFCG();
			int num2 = DHCBOKOAOOE.DBCGCFFKLEO(num, developProperty);
			if (num2 > 0)
			{
				EJJKLNNNJKO.Add(item.JNBNDPLPCHO.EFBNCCHMFCE);
				if (HOMJKCMHFCE.FFGJHANDLLH(developProperty))
				{
					HMOBEDDAFIM.Add((double)num2 * 0.1 + "%");
				}
				else
				{
					HMOBEDDAFIM.Add(num2.ToString());
				}
			}
		}
		return EJJKLNNNJKO;
	}

	public void LDMKKIHJFAG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HNHEOELDELO dKMPBDOFJNA = new HNHEOELDELO();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public Quaternion EMKHPPKPLCF()
	{
		return PKPCEINNFIL;
	}

	public void KOOPBNNMMAP(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	public bool HKBPGGCLPLO(uint GLMHFKJLMDP, uint KANBFHACCCK)
	{
		if (!BDOKMMBFIAD.ContainsKey(GLMHFKJLMDP))
		{
			return false;
		}
		if (!BDOKMMBFIAD.get_Item(GLMHFKJLMDP).ContainsKey(KANBFHACCCK))
		{
			return true;
		}
		return BDOKMMBFIAD.get_Item(GLMHFKJLMDP).get_Item(KANBFHACCCK);
	}

	public AHBNJLPOPOA INLGGIDPBDK(uint GLMHFKJLMDP, uint JJDBINEHHEK)
	{
		List<AHBNJLPOPOA> list = ABOKGJPCGCH(GLMHFKJLMDP);
		for (int i = 0; i < list.Count; i++)
		{
			if (JJDBINEHHEK == list.get_Item(i).LLDNGHMDOKF)
			{
				return list.get_Item(i);
			}
		}
		return null;
	}

	public NPMNHFOAPPF OHCKBOKICBP(uint GLMHFKJLMDP, uint JJDBINEHHEK)
	{
		List<NPMNHFOAPPF> list = NNIKAGMOBBB(GLMHFKJLMDP);
		for (int i = 0; i < list.Count; i++)
		{
			if (JJDBINEHHEK == list.get_Item(i).CFOCGEJILOI)
			{
				return list.get_Item(i);
			}
		}
		return null;
	}

	public LECNNBLJJMF BFALLLAMFMO()
	{
		POPAJIOIOEA dataById = LKPKEOCIFAI.ADOGMOIAHCC.GetDataById(GFJBLABKFPD);
		if (dataById == null)
		{
			return null;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			LECNNBLJJMF dataById2 = LKPKEOCIFAI.EABKGIKFBHI.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2.KLBPMFNKIEI == BGPFNGIMGCP.GNJKHHNHNDO.AOOEAKNIMKB)
			{
				return dataById2;
			}
		}
		return null;
	}

	public uint OLJJFBLKAHE(uint GLMHFKJLMDP)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void LCNCFPIEJHL()
	{
		FFFEOHGFKFF(NNGPNIPJDPC: false);
		KMGOFAIELJB = true;
		if (EBDAJHPEPAB != 0)
		{
			HKJGFPBNLAN(EBDAJHPEPAB);
		}
		else
		{
			HKJGFPBNLAN(1017u);
		}
		HJKOBMIENGD();
	}

	public uint GENBHBIHKDN(uint PAPJDGEPNMB, uint DONIJOKCEHD)
	{
		uint result = 0u;
		for (int i = 0; i < LKPKEOCIFAI.MDMCPGJELFF.Count; i++)
		{
			EBOKHIFNPPP eBOKHIFNPPP = LKPKEOCIFAI.MDMCPGJELFF[i];
			switch (PAPJDGEPNMB)
			{
			case 1u:
				if (eBOKHIFNPPP.IHLBHNFAMGG != DONIJOKCEHD)
				{
					continue;
				}
				result = eBOKHIFNPPP.IKFEJIEOGIP;
				break;
			case 2u:
				if (eBOKHIFNPPP.LLDNGHMDOKF != DONIJOKCEHD)
				{
					continue;
				}
				result = eBOKHIFNPPP.IKFEJIEOGIP;
				break;
			default:
				if (eBOKHIFNPPP.CFOCGEJILOI != DONIJOKCEHD)
				{
					continue;
				}
				result = eBOKHIFNPPP.IKFEJIEOGIP;
				break;
			}
			break;
		}
		return result;
	}

	public void GFLEEOFFDPP(uint FDNAICEJNCO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BJBIBODHKLL bJBIBODHKLL = new BJBIBODHKLL();
		bJBIBODHKLL.DBDDOHAJMDM = FDNAICEJNCO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bJBIBODHKLL, JJKNCOLEFOO);
	}

	public void BBHJLJFLFOP(bool NFGFOJEIDEJ)
	{
		EHBJECAAKJF = NFGFOJEIDEJ;
	}

	public void IDAEPHGKFKM(HJIHCKOALGH FJIJPJEHALB)
	{
		BDDKCBONNCC(FJIJPJEHALB.OMPKIALFHKL, FJIJPJEHALB.FAPKFNKKECK, FJIJPJEHALB.AOOEAKNIMKB);
	}

	public bool EJEAJJLJEKO()
	{
		if (BGPFNGIMGCP == null)
		{
			return false;
		}
		bool flag = BGPFNGIMGCP.GNJKHHNHNDO.HJHIMCMNHJD;
		if (DHIJDCFNNED() && NPPHENJKDIA() && !flag)
		{
			return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_LoveVowRedPoint_{BGPFNGIMGCP.KHPNDKKKENF.IHCHOJFOAAJ}") <= 0;
		}
		return false;
	}

	public EOICOPLMKAL HBIKIDDDINF()
	{
		if (BCCCNDPPDIA && Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM != null)
		{
			return Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL;
		}
		if (BGPFNGIMGCP == null)
		{
			if (GFJBLABKFPD != 0)
			{
				BGPFNGIMGCP = Singleton<JPNCPBHPNLA>.Instance.ADGMEBHAHPF(GFJBLABKFPD);
			}
			else
			{
				BGPFNGIMGCP = Singleton<JPNCPBHPNLA>.Instance.ADGMEBHAHPF(Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL.OMPKIALFHKL);
			}
		}
		return BGPFNGIMGCP;
	}

	public void GLFKIMOBKFA(uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FMPJBKNCLDE fMPJBKNCLDE = new FMPJBKNCLDE();
		fMPJBKNCLDE.OMPKIALFHKL = GLMHFKJLMDP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fMPJBKNCLDE, JJKNCOLEFOO);
	}

	private void HAKEJDOKBPB(ENJGIDHCPIL FJIJPJEHALB)
	{
		LPKOMANFKFA = FJIJPJEHALB.JMMHIKCPODH;
	}

	public (uint nowShowExp, uint maxShowExp) JNHEPGOODEC(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL.GNJKHHNHNDO == null)
		{
			return (nowShowExp: 0u, maxShowExp: 0u);
		}
		bool flag = LIMEBACAPIC(eOICOPLMKAL.OMPKIALFHKL);
		if (flag && eOICOPLMKAL.OCKHIGMCDLE >= LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL)
		{
			EBOKHIFNPPP dataById = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL - 1);
			return (nowShowExp: dataById.KEBPCGHDCNO, maxShowExp: dataById.KEBPCGHDCNO);
		}
		if (flag && !eOICOPLMKAL.GNJKHHNHNDO.HJHIMCMNHJD && eOICOPLMKAL.OCKHIGMCDLE >= LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF)
		{
			EBOKHIFNPPP dataById2 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF - 2);
			uint num = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF - 1).KEBPCGHDCNO - dataById2.KEBPCGHDCNO;
			return (nowShowExp: num, maxShowExp: num);
		}
		if (!flag && eOICOPLMKAL.OCKHIGMCDLE >= LKPKEOCIFAI.EKOLJCJLCJM.BONBNPEBLOM)
		{
			EBOKHIFNPPP dataById3 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF - 2);
			uint num2 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF - 1).KEBPCGHDCNO - dataById3.KEBPCGHDCNO;
			return (nowShowExp: num2, maxShowExp: num2);
		}
		if (eOICOPLMKAL.OCKHIGMCDLE == 1)
		{
			EBOKHIFNPPP dataById4 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(eOICOPLMKAL.OCKHIGMCDLE);
			return (nowShowExp: (uint)eOICOPLMKAL.GNJKHHNHNDO.KEBPCGHDCNO, maxShowExp: dataById4.KEBPCGHDCNO);
		}
		EBOKHIFNPPP dataById5 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(eOICOPLMKAL.OCKHIGMCDLE - 1);
		uint item = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(eOICOPLMKAL.OCKHIGMCDLE).KEBPCGHDCNO - dataById5.KEBPCGHDCNO;
		return (nowShowExp: (uint)(int)eOICOPLMKAL.GNJKHHNHNDO.KEBPCGHDCNO - dataById5.KEBPCGHDCNO, maxShowExp: item);
	}

	public void FFFEOHGFKFF(bool NNGPNIPJDPC)
	{
		MPBIPPCJJDB = NNGPNIPJDPC;
	}

	public bool LPMPMGEDEHC(uint GLMHFKJLMDP)
	{
		if (HOMJKCMHFCE.LCKCNCHCODK(GLMHFKJLMDP, HOMJKCMHFCE.AMIMOHLAOML.LoveArchive))
		{
			return LKPKEOCIFAI.JOAHDCIJHAP.GetDataById(GLMHFKJLMDP, ignoreEmpty: true)?.ANPPCAEEICO ?? false;
		}
		return false;
	}

	public void LKNDMLLFEOM(bool ONMEDFCHEMJ)
	{
		IGCDEGGNGCA = ONMEDFCHEMJ;
		LoungeHelper.JPDJAOLLJPE.HAKIGOJEICK();
	}

	public void AFFIJGLOAEC(CLEOLCCCFDN FJIJPJEHALB)
	{
		if (BGPFNGIMGCP.BJHIGAPDGBP != FJIJPJEHALB.OMPKIALFHKL)
		{
			LoggerHelper.Error($"OnMsgScLoveVow error curGunId:{BGPFNGIMGCP.BJHIGAPDGBP}, cmdGunId:{FJIJPJEHALB.OMPKIALFHKL}");
			return;
		}
		BDDKCBONNCC(FJIJPJEHALB.OMPKIALFHKL, FJIJPJEHALB.FAPKFNKKECK, FJIJPJEHALB.AOOEAKNIMKB);
		BGPFNGIMGCP.JBJDOJKKFHL();
	}

	public void FOCLEFFEIPI(uint GLMHFKJLMDP, MapField<uint, uint> GAJNEFPAGLC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PAIPICEPPNM pAIPICEPPNM = new PAIPICEPPNM();
		pAIPICEPPNM.OMPKIALFHKL = GLMHFKJLMDP;
		pAIPICEPPNM.CAOKPNGEJDF.Add(GAJNEFPAGLC);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pAIPICEPPNM, JJKNCOLEFOO);
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NIGADOAPEJM>(AFKDMDMGOAJ.MsgScDormSkinChange, ANOEJEOEOJD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JOGDHDDHPCM>(AFKDMDMGOAJ.MsgScDormGetCharacterReward, KMCGNAIONKP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FMOAMGKABMD>(AFKDMDMGOAJ.MsgScDormInfo, CEHDECPIBAF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ILIOJLGNOKH>(AFKDMDMGOAJ.MsgScGetDormFormationInfo, CLCOHCDBGMD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BDNOBGLCOCE>(AFKDMDMGOAJ.MsgScBuyGunPerformance, CMAICBNLLKA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ENJGIDHCPIL>(AFKDMDMGOAJ.MsgScGetCharacterDailyInfo, HAKEJDOKBPB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MMKJCGEAOCG>(AFKDMDMGOAJ.MsgScDormSetLove, LOAKFNGLOND);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GLFCGMJINBD>(AFKDMDMGOAJ.MsgScEnterDorm, BELJBCIIJIA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CHBHCLIOBAP>(AFKDMDMGOAJ.MsgScLoveSendGift, DNNMIPALPHL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MCNJDPHFPBL>(AFKDMDMGOAJ.MsgScLoveSendEventGift, BDBGNAJGLGG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HJIHCKOALGH>(AFKDMDMGOAJ.MsgScLoveLevelUpdate, IDAEPHGKFKM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BFAEJEBLALB>(AFKDMDMGOAJ.MsgScLoveVow, KFEPCHIGIMA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CLEOLCCCFDN>(AFKDMDMGOAJ.MsgScLoveUpgradeDirectly, AFFIJGLOAEC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1960u, KOOPBNNMMAP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(3001u, DNMCCHNOIBF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(660u, HPCBJLILJFO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(678u, HPCBJLILJFO);
	}

	public bool JIGEKCDAPMG(uint GLMHFKJLMDP)
	{
		if (ADDFPINLFOL == null || ADDFPINLFOL.Count == 0)
		{
			return false;
		}
		foreach (RepeatedField<int> item in ADDFPINLFOL)
		{
			if (item.Length >= 1 && item[0] == GLMHFKJLMDP)
			{
				LNBJJEKLKHM dataById = LKPKEOCIFAI.NFCAJAPGDIF.GetDataById(item[1], ignoreEmpty: true);
				if (dataById != null && dataById.NFNNCOGKONI != 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CCKMLEKLIOA(uint GLMHFKJLMDP)
	{
		return LKPKEOCIFAI.JOAHDCIJHAP.GetDataById(GLMHFKJLMDP, ignoreEmpty: true)?.ALIAGALJODG ?? false;
	}

	public void DCFENOPGAOB(uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MIIJBGKKHOE mIIJBGKKHOE = new MIIJBGKKHOE();
		mIIJBGKKHOE.OMPKIALFHKL = GLMHFKJLMDP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mIIJBGKKHOE, JJKNCOLEFOO);
	}

	public void HJCEFCAMGHG(int JFDBEBMJNEE, Action JJKNCOLEFOO = null)
	{
		MCCOEIICPJG CS_0024_003C_003E8__locals7 = new MCCOEIICPJG();
		CS_0024_003C_003E8__locals7.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (AGABAINNCEO == JFDBEBMJNEE)
		{
			CS_0024_003C_003E8__locals7.callback?.Invoke();
			return;
		}
		AGABAINNCEO = JFDBEBMJNEE;
		if (null == LoungeHelper.IMEHFOJFKKB || ADDFPINLFOL == null || ADDFPINLFOL.Count <= AGABAINNCEO || ADDFPINLFOL.get_Item(AGABAINNCEO).Length == 0)
		{
			CS_0024_003C_003E8__locals7.callback?.Invoke();
			return;
		}
		int num = ADDFPINLFOL.get_Item(AGABAINNCEO)[0];
		if (num == 0)
		{
			return;
		}
		HKJGFPBNLAN((uint)num);
		CFMOCGKNIGA(ADDFPINLFOL.get_Item(AGABAINNCEO));
		DKNDONLGHBH dKNDONLGHBH = LoungeHelper.JNODPEICECO.JGEMOIFMFNM;
		if (dKNDONLGHBH == null)
		{
			CS_0024_003C_003E8__locals7.callback?.Invoke();
			return;
		}
		uint num2 = LoungeHelper.JNODPEICECO.DOJDKECEBAL(GFJBLABKFPD);
		if (GFJBLABKFPD == dKNDONLGHBH.EOICOPLMKAL.OMPKIALFHKL && num2 == dKNDONLGHBH.GALMEHJOKJL)
		{
			CS_0024_003C_003E8__locals7.IPBOBMBCDNN();
			return;
		}
		Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(GFJBLABKFPD, (PAKFDMOIIFN o) =>
		{
			CS_0024_003C_003E8__locals7.IPBOBMBCDNN();
		});
	}

	public uint FBAGOHPHENI()
	{
		return PEKLIKODMKC;
	}

	public void CPODCPEPGHJ(uint GLMHFKJLMDP)
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_lovevow_demand_1_{GLMHFKJLMDP}", 1);
	}

	public bool APNGDCKKDHG(uint GLMHFKJLMDP, uint KJGJFGCHFHL)
	{
		CPFDLBKCFFP dataById = LKPKEOCIFAI.OPMHHDCPGAC.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (!BDOKMMBFIAD.ContainsKey(GLMHFKJLMDP))
		{
			BDOKMMBFIAD.set_Item(GLMHFKJLMDP, new Dictionary<uint, bool>());
		}
		bool result = false;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			NPMNHFOAPPF dataById2 = LKPKEOCIFAI.MKHIFNEBIPF.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.OJJBAEICBJF > KJGJFGCHFHL)
			{
				continue;
			}
			if (BDOKMMBFIAD.get_Item(GLMHFKJLMDP).ContainsKey(dataById.BJHIGAPDGBP[i]))
			{
				if (BDOKMMBFIAD.get_Item(GLMHFKJLMDP).get_Item(dataById.BJHIGAPDGBP[i]))
				{
					result = true;
				}
			}
			else if (BFACPAEJKLN(dataById.BJHIGAPDGBP[i]) < 1)
			{
				BDOKMMBFIAD.get_Item(GLMHFKJLMDP).Add(dataById.BJHIGAPDGBP[i], value: true);
				result = true;
			}
			else
			{
				BDOKMMBFIAD.get_Item(GLMHFKJLMDP).Add(dataById.BJHIGAPDGBP[i], value: false);
			}
		}
		return result;
	}

	public void HJKOBMIENGD(uint GLMHFKJLMDP = 0u)
	{
		if (GLMHFKJLMDP != 0)
		{
			HKJGFPBNLAN(GLMHFKJLMDP);
		}
		if (Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM != null && Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL.OMPKIALFHKL != GLMHFKJLMDP && GLMHFKJLMDP != 0)
		{
			Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(GLMHFKJLMDP, (PAKFDMOIIFN o) =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xED*/;
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormMainPanelV2);
		}
	}

	public AHBNJLPOPOA AJNCDBKJGNE(uint GLMHFKJLMDP, uint JJDBINEHHEK)
	{
		List<AHBNJLPOPOA> list = MFIGOMFKGIP(GLMHFKJLMDP);
		for (int i = 0; i < list.Count; i++)
		{
			if (JJDBINEHHEK == list.get_Item(i).LLDNGHMDOKF)
			{
				return list.get_Item(i);
			}
		}
		return null;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NIGADOAPEJM>(AFKDMDMGOAJ.MsgScDormSkinChange, ANOEJEOEOJD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JOGDHDDHPCM>(AFKDMDMGOAJ.MsgScDormGetCharacterReward, KMCGNAIONKP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FMOAMGKABMD>(AFKDMDMGOAJ.MsgScDormInfo, CEHDECPIBAF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ILIOJLGNOKH>(AFKDMDMGOAJ.MsgScGetDormFormationInfo, CLCOHCDBGMD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BDNOBGLCOCE>(AFKDMDMGOAJ.MsgScBuyGunPerformance, CMAICBNLLKA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ENJGIDHCPIL>(AFKDMDMGOAJ.MsgScGetCharacterDailyInfo, HAKEJDOKBPB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MMKJCGEAOCG>(AFKDMDMGOAJ.MsgScDormSetLove, LOAKFNGLOND);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GLFCGMJINBD>(AFKDMDMGOAJ.MsgScEnterDorm, BELJBCIIJIA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CHBHCLIOBAP>(AFKDMDMGOAJ.MsgScLoveSendGift, DNNMIPALPHL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MCNJDPHFPBL>(AFKDMDMGOAJ.MsgScLoveSendEventGift, BDBGNAJGLGG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HJIHCKOALGH>(AFKDMDMGOAJ.MsgScLoveLevelUpdate, IDAEPHGKFKM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BFAEJEBLALB>(AFKDMDMGOAJ.MsgScLoveVow, KFEPCHIGIMA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CLEOLCCCFDN>(AFKDMDMGOAJ.MsgScLoveUpgradeDirectly, AFFIJGLOAEC);
		Singleton<MessageSystemEx>.Instance.AddListener(1960u, KOOPBNNMMAP);
		Singleton<MessageSystemEx>.Instance.AddListener(3001u, DNMCCHNOIBF);
		Singleton<MessageSystemEx>.Instance.AddListener(660u, HPCBJLILJFO);
		Singleton<MessageSystemEx>.Instance.AddListener(678u, HPCBJLILJFO);
	}

	public int DDMLJDALPEN()
	{
		if (PINEACGICOF == 0)
		{
			string key = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "LoveAvgGuide";
			PINEACGICOF = PlayerPrefs.GetInt(key, -1);
		}
		return PINEACGICOF;
	}

	public void LOAKFNGLOND(MMKJCGEAOCG FJIJPJEHALB)
	{
		EBDAJHPEPAB = FJIJPJEHALB.OMPKIALFHKL;
	}

	public List<KeyValuePair<uint, int>> MONLMDHPBFN(EOICOPLMKAL HFFBNOLPGEK)
	{
		PPLHJGGKCON CS_0024_003C_003E8__locals6 = new PPLHJGGKCON();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.gunCmdData = HFFBNOLPGEK;
		List<KeyValuePair<uint, int>> list = Singleton<EEDEOLNDCFF>.Instance.NNFGCJBDKME(LGKMAACCKOO.LoveGift);
		if (list.Count > 1)
		{
			list.Sort((KeyValuePair<uint, int> x, KeyValuePair<uint, int> y) =>
			{
				float num = CS_0024_003C_003E8__locals6._003C_003E4__this.HMIMAHOIEIH(CS_0024_003C_003E8__locals6.gunCmdData.OMPKIALFHKL, x.Key);
				float num2 = CS_0024_003C_003E8__locals6._003C_003E4__this.HMIMAHOIEIH(CS_0024_003C_003E8__locals6.gunCmdData.OMPKIALFHKL, y.Key);
				if (num == num2)
				{
					HIDAINNGJCG dataById = LKPKEOCIFAI.CNACEGOHHBG.GetDataById(x.Key);
					HIDAINNGJCG dataById2 = LKPKEOCIFAI.CNACEGOHHBG.GetDataById(y.Key);
					if (dataById == null)
					{
						return -1;
					}
					if (dataById2 == null)
					{
						return 1;
					}
					if (dataById.EGNKMFPPLDL == dataById2.EGNKMFPPLDL)
					{
						return -x.Key.CompareTo(y.Key);
					}
					return -dataById.EGNKMFPPLDL.CompareTo(dataById2.EGNKMFPPLDL);
				}
				return -num.CompareTo(num2);
			});
		}
		return list;
	}

	public uint DKIGAHEKDIH()
	{
		if (!BCCCNDPPDIA)
		{
			return GFJBLABKFPD;
		}
		return LLDAKPCFNLF;
	}

	private void ANOEJEOEOJD(NIGADOAPEJM ODHNIPOCKJL)
	{
		LoungeHelper.JPDJAOLLJPE?.NLMILKLHCBO();
		Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(ODHNIPOCKJL.OMPKIALFHKL)?.OLHGCOAIJDH(ODHNIPOCKJL.OKKOOLHAJIJ);
		if (OAMNPJGAKCG && MJICPCGJODB == ODHNIPOCKJL.OMPKIALFHKL && DIDHCFCCOKO != ODHNIPOCKJL.OKKOOLHAJIJ && HDPCGCHOGOD == ODHNIPOCKJL.OKKOOLHAJIJ)
		{
			PANCDFPLDCL(DFGFJDHNCMG: false, null, 0u);
		}
	}

	public bool NPPHENJKDIA()
	{
		if (BGPFNGIMGCP == null)
		{
			return false;
		}
		uint num = BGPFNGIMGCP.GNJKHHNHNDO.IKFEJIEOGIP;
		uint num2 = LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF;
		return num >= num2;
	}

	public bool NCGHMAOHMAB(int JFDBEBMJNEE)
	{
		if (BGPFNGIMGCP.GNJKHHNHNDO == null)
		{
			return false;
		}
		EBOKHIFNPPP dataById = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(BGPFNGIMGCP.GNJKHHNHNDO.IKFEJIEOGIP);
		if (dataById == null)
		{
			return false;
		}
		switch (JFDBEBMJNEE)
		{
		case 0:
			if (!LPMPMGEDEHC(BGPFNGIMGCP.OMPKIALFHKL))
			{
				return false;
			}
			if (NHNMALKIACD(BGPFNGIMGCP.OMPKIALFHKL, dataById.IHLBHNFAMGG))
			{
				return true;
			}
			return false;
		case 1:
			if (!LPMPMGEDEHC(BGPFNGIMGCP.OMPKIALFHKL))
			{
				return false;
			}
			if (BEAHPPPHGIN(BGPFNGIMGCP.OMPKIALFHKL, dataById.LLDNGHMDOKF))
			{
				return true;
			}
			return false;
		default:
			return APNGDCKKDHG(BGPFNGIMGCP.OMPKIALFHKL, dataById.CFOCGEJILOI);
		}
	}

	public void HPJMPCCACBG()
	{
		EMFGBJNGMMO = FDPKGAEKABO;
		EGEMEOOKDLE = LoungeHelper.OKCIGDAPKMO.CameraPreObj.transform.position;
		PKPCEINNFIL = LoungeHelper.OKCIGDAPKMO.CameraPreObj.transform.rotation;
	}

	public void OLPHDPFJFCM(uint OPOPAOCPOBN, int IMBDBDFDNLH)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "DormLoveVowRed_" + OPOPAOCPOBN, IMBDBDFDNLH);
	}

	public string OICOKIPIFCC(uint GLMHFKJLMDP, uint KOKKEMABOMA)
	{
		string result = "";
		LMHCFAKKJLJ dataById = LKPKEOCIFAI.OMOHBEGOKKA.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return result;
		}
		if (dataById.HOJCIKPLGHJ.IndexOf(KOKKEMABOMA) != -1)
		{
			result = "Icon_DormLove_3";
		}
		else if (dataById.GPACBIMFMCC.IndexOf(KOKKEMABOMA) != -1)
		{
			result = "Icon_DormLove_2";
		}
		else if (dataById.BPKCHDAFHKF.IndexOf(KOKKEMABOMA) != -1)
		{
			result = "Icon_DormLove_1";
		}
		return result;
	}

	public int KNOIJBPDCOI()
	{
		return BDLDMMBNFLA;
	}

	public bool LIMEBACAPIC(uint GLMHFKJLMDP)
	{
		if (HOMJKCMHFCE.LCKCNCHCODK(GLMHFKJLMDP, HOMJKCMHFCE.AMIMOHLAOML.LoveVow))
		{
			return LKPKEOCIFAI.JOAHDCIJHAP.GetDataById(GLMHFKJLMDP, ignoreEmpty: true)?.ECKPOGNFDEA ?? false;
		}
		return false;
	}

	public void PGGECNCCKLA()
	{
		PEKLIKODMKC = GFJBLABKFPD;
		DMBMACOLPAG = FDPKGAEKABO;
		BABMCGELCOE = LoungeHelper.OKCIGDAPKMO.CameraPreObj.transform.position;
		FOPBFAMFNAF = LoungeHelper.OKCIGDAPKMO.CameraPreObj.transform.rotation.eulerAngles;
		EMOJOFPKKDL = LoungeHelper.OKCIGDAPKMO.NKHPFEJAKMB;
	}

	public bool PIGKHMPKHDA()
	{
		return EDECAJJOOGE;
	}

	public void HPCBJLILJFO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ICHBEEFDBBP();
	}

	public OPAIOHOAACK HAHBHLHJLOO()
	{
		return GIOHKNCJDNE;
	}

	private void KMCGNAIONKP(JOGDHDDHPCM FJIJPJEHALB)
	{
		uint key = FJIJPJEHALB.BJHIGAPDGBP;
		if (!LPKOMANFKFA.ContainsKey(key))
		{
			LPKOMANFKFA[key] = false;
		}
		LPKOMANFKFA[key] = true;
	}

	[CompilerGenerated]
	private void IFDCGADEJEC(bool CCIOFBBPPBH, int JFNDMDNJODH)
	{
		IPMCEOFJIJD CS_0024_003C_003E8__locals6 = new IPMCEOFJIJD();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.isUse = CCIOFBBPPBH;
		AGABAINNCEO = JFNDMDNJODH;
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (CS_0024_003C_003E8__locals6.isUse)
		{
			CS_0024_003C_003E8__locals6.HCIFBBDAHDL();
		}
		else if (Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == ENMLPKKEFDF && JFNDMDNJODH == NEPCJCNHLLG)
		{
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(280038), (object obj) =>
			{
				CS_0024_003C_003E8__locals6.HCIFBBDAHDL();
			}, (object obj) =>
			{
			});
		}
		else
		{
			CS_0024_003C_003E8__locals6.OABADMEPJPL();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormCommandCenterBgSetDialog);
		}
	}

	public bool JILOHLPEJEL(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL.GNJKHHNHNDO == null)
		{
			return true;
		}
		bool flag = LIMEBACAPIC(eOICOPLMKAL.OMPKIALFHKL);
		if ((flag && eOICOPLMKAL.OCKHIGMCDLE >= LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL) || (!flag && eOICOPLMKAL.OCKHIGMCDLE >= LKPKEOCIFAI.EKOLJCJLCJM.BONBNPEBLOM))
		{
			return false;
		}
		EBOKHIFNPPP dataById = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(eOICOPLMKAL.GNJKHHNHNDO.IKFEJIEOGIP);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.KEBPCGHDCNO <= eOICOPLMKAL.GNJKHHNHNDO.KEBPCGHDCNO)
		{
			return true;
		}
		return false;
	}

	public void INNLOCDDGNN(uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HOPFPPLIFEO hOPFPPLIFEO = new HOPFPPLIFEO();
		hOPFPPLIFEO.OMPKIALFHKL = GLMHFKJLMDP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hOPFPPLIFEO, JJKNCOLEFOO);
	}

	public void GNMDMLHOAHH()
	{
		FDPKGAEKABO = 0u;
	}

	public bool AICPJPGOGIK(uint GLMHFKJLMDP, uint JACONMNICNN)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN, ignoreEmpty: true);
		if (dataById != null && dataById.FLDHOOJKOOH == 2)
		{
			return true;
		}
		return false;
	}

	public void PJNEALHHFCE(int DCNCKLOKFJM)
	{
		BDLDMMBNFLA = DCNCKLOKFJM;
	}

	public bool AGKEKLPDOEH()
	{
		return EHBJECAAKJF;
	}

	public bool KGLJMOMEECM(uint GLMHFKJLMDP)
	{
		return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_lovevow_demand_2_{GLMHFKJLMDP}") == 0;
	}

	public List<CELIGHEOLLK> HJJPHEJDNDJ()
	{
		List<CELIGHEOLLK> list = new List<CELIGHEOLLK>();
		for (int i = 0; i < ADDFPINLFOL.Count; i++)
		{
			RepeatedField<int> repeatedField = ADDFPINLFOL.get_Item(i);
			if (repeatedField.Length > 0 && repeatedField[0] != 0)
			{
				int num = repeatedField[0];
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
				CELIGHEOLLK cELIGHEOLLK = new CELIGHEOLLK();
				cELIGHEOLLK.BJHIGAPDGBP = i;
				cELIGHEOLLK.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(280030 + i + 1) + " " + eOICOPLMKAL.GOPBIHCCKAD.LOFOELMBDBM.EFBNCCHMFCE;
				list.Add(cELIGHEOLLK);
			}
		}
		return list;
	}

	public CELIGHEOLLK BLJIHGGKJML()
	{
		CELIGHEOLLK cELIGHEOLLK = new CELIGHEOLLK();
		int num = ADDFPINLFOL.get_Item(NEPCJCNHLLG)[0];
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
		cELIGHEOLLK.BJHIGAPDGBP = NEPCJCNHLLG;
		cELIGHEOLLK.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(280030 + NEPCJCNHLLG + 1) + " " + eOICOPLMKAL.GOPBIHCCKAD.LOFOELMBDBM.EFBNCCHMFCE;
		return cELIGHEOLLK;
	}

	private void CLCOHCDBGMD(ILIOJLGNOKH FJIJPJEHALB)
	{
		NMBKMJOMPCE = FJIJPJEHALB.GLHDHIHJKHJ;
	}

	private void KJONAHLNDOH()
	{
		PEKLIKODMKC = 0u;
		DMBMACOLPAG = 0u;
		BABMCGELCOE = Vector3.zero;
		FOPBFAMFNAF = Vector3.zero;
		EMOJOFPKKDL = -1f;
	}

	public float FONNCDPDEJF()
	{
		return EMOJOFPKKDL;
	}

	public uint FHKFENKEPBG()
	{
		return BGPFNGIMGCP?.GNJKHHNHNDO?.AOOEAKNIMKB ?? 0;
	}

	public bool NHNMALKIACD(uint GLMHFKJLMDP, uint EOCPBJOOHEH)
	{
		GNGCAGBBAIF dataById = LKPKEOCIFAI.DMCMFOPOBJH.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (!BDOKMMBFIAD.ContainsKey(GLMHFKJLMDP))
		{
			BDOKMMBFIAD.set_Item(GLMHFKJLMDP, new Dictionary<uint, bool>());
		}
		bool result = false;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			MLIJHIJMPPP dataById2 = LKPKEOCIFAI.JIDHCCMNLDD.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.IHLBHNFAMGG > EOCPBJOOHEH)
			{
				continue;
			}
			if (BDOKMMBFIAD.get_Item(GLMHFKJLMDP).ContainsKey(dataById.BJHIGAPDGBP[i]))
			{
				if (BDOKMMBFIAD.get_Item(GLMHFKJLMDP).get_Item(dataById.BJHIGAPDGBP[i]))
				{
					result = true;
				}
			}
			else if (BFACPAEJKLN(dataById.BJHIGAPDGBP[i]) < 1)
			{
				BDOKMMBFIAD.get_Item(GLMHFKJLMDP).Add(dataById.BJHIGAPDGBP[i], value: true);
				result = true;
			}
			else
			{
				BDOKMMBFIAD.get_Item(GLMHFKJLMDP).Add(dataById.BJHIGAPDGBP[i], value: false);
			}
		}
		return result;
	}

	public string GCEGHPHMLOD(uint OPOPAOCPOBN = 0u, bool AHGOMJBNFGM = true)
	{
		string text = "";
		OPOPAOCPOBN = ((OPOPAOCPOBN == 0) ? GFJBLABKFPD : OPOPAOCPOBN);
		for (int i = 0; i < LKPKEOCIFAI.DBHBPOIKAPB.Count; i++)
		{
			CLHFHGJABNF cLHFHGJABNF = LKPKEOCIFAI.DBHBPOIKAPB[i];
			if (cLHFHGJABNF.NMELFILMEOH.Count > 0 && cLHFHGJABNF.NMELFILMEOH[0] == OPOPAOCPOBN)
			{
				text = cLHFHGJABNF.KDOFGHLOOCC;
				break;
			}
		}
		if (AHGOMJBNFGM)
		{
			return text + "Dorm";
		}
		return text;
	}

	public void BIOLPLNOJDC()
	{
		ABEBNMAKHAL.Clear();
	}

	public void EJEGKPANDLI()
	{
		FAACJNEEKPB.EJEGKPANDLI(NFJAAOJPCPD);
	}

	private void CFMOCGKNIGA(RepeatedField<int> JIOLGMBDOKF)
	{
		if (LAECOJEMGMH)
		{
			LoggerHelper.Info("[Lounge] Keep background data when returning from the love vow battle.");
			return;
		}
		if (!FEPKKBMMNLG(JIOLGMBDOKF, out var GBEAOCFCNKE))
		{
			throw new FormatException("Invalid Lounge background record.");
		}
		string key = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "FormSetRedState";
		LONACLJFGCH = PlayerPrefs.GetInt(key, -1);
		if (JIOLGMBDOKF[0] == 0)
		{
			KJONAHLNDOH();
			return;
		}
		LoggerHelper.Info($"[Lounge] Restore background: gunId={JIOLGMBDOKF[0]}, animId={GBEAOCFCNKE}.");
		PEKLIKODMKC = (uint)JIOLGMBDOKF[0];
		DMBMACOLPAG = GBEAOCFCNKE;
		BABMCGELCOE = new Vector3((float)JIOLGMBDOKF[2] * 1E-06f, (float)JIOLGMBDOKF[3] * 1E-06f, (float)JIOLGMBDOKF[4] * 1E-06f);
		FOPBFAMFNAF = new Vector3((float)JIOLGMBDOKF[5] * 1E-06f, (float)JIOLGMBDOKF[6] * 1E-06f, (float)JIOLGMBDOKF[7] * 1E-06f);
		EMOJOFPKKDL = ((JIOLGMBDOKF.Count > CPPLLPJENKN) ? ((float)JIOLGMBDOKF[8] * 1E-06f) : (-1f));
		HKJGFPBNLAN(PEKLIKODMKC);
	}

	public bool BEAHPPPHGIN(uint GLMHFKJLMDP, uint BNOGNIFAJLH)
	{
		NPCIKLEEOKF dataById = LKPKEOCIFAI.FDADHNMHKKK.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (!BDOKMMBFIAD.ContainsKey(GLMHFKJLMDP))
		{
			BDOKMMBFIAD.set_Item(GLMHFKJLMDP, new Dictionary<uint, bool>());
		}
		bool result = false;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			AHBNJLPOPOA dataById2 = LKPKEOCIFAI.DFOBLFAIPFH.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.LLDNGHMDOKF > BNOGNIFAJLH)
			{
				continue;
			}
			if (BDOKMMBFIAD.get_Item(GLMHFKJLMDP).ContainsKey(dataById.BJHIGAPDGBP[i]))
			{
				if (BDOKMMBFIAD.get_Item(GLMHFKJLMDP).get_Item(dataById.BJHIGAPDGBP[i]))
				{
					result = true;
				}
			}
			else if (BFACPAEJKLN(dataById.BJHIGAPDGBP[i]) < 1)
			{
				result = true;
				BDOKMMBFIAD.get_Item(GLMHFKJLMDP).Add(dataById.BJHIGAPDGBP[i], value: true);
			}
			else
			{
				BDOKMMBFIAD.get_Item(GLMHFKJLMDP).Add(dataById.BJHIGAPDGBP[i], value: false);
			}
		}
		return result;
	}

	public uint FKPBBLLPLKM(uint GLMHFKJLMDP)
	{
		LKPKEOCIFAI.DNAILGKOLMK.ForcePreLoadAll();
		foreach (JIPGEIIMFKB item in LKPKEOCIFAI.DNAILGKOLMK.GetList())
		{
			if (item.MEEEPLDGHBJ == 1310 && !string.IsNullOrEmpty(item.FJOHFBDLKDH) && item.FJOHFBDLKDH.KBPCOLMMOPB() == GLMHFKJLMDP)
			{
				return item.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public List<NPMNHFOAPPF> NNIKAGMOBBB(uint GLMHFKJLMDP)
	{
		List<NPMNHFOAPPF> list = new List<NPMNHFOAPPF>();
		CPFDLBKCFFP dataById = LKPKEOCIFAI.OPMHHDCPGAC.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById == null)
		{
			return list;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			list.Add(LKPKEOCIFAI.MKHIFNEBIPF.GetDataById(dataById.BJHIGAPDGBP[i]));
		}
		return list;
	}

	public bool BEBJNAPLKGO()
	{
		if (DIMKCIDADFG())
		{
			return true;
		}
		List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.LAEOEPCIFMP();
		if (list == null || list.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (KJOAFJPIJEI(list.get_Item(i).OMPKIALFHKL))
			{
				return true;
			}
		}
		return false;
	}

	public void PGGGNINONCD(uint GLMHFKJLMDP, uint JACONMNICNN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById != null && dataById.LOOJIMMPAKK == JACONMNICNN)
		{
			JACONMNICNN = 0u;
		}
		if (JACONMNICNN != 0)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN);
			if (dataById2 != null && dataById2.FLDHOOJKOOH == 1)
			{
				JACONMNICNN = 0u;
			}
		}
		BNNHFNLLKGN dKMPBDOFJNA = new BNNHFNLLKGN
		{
			OMPKIALFHKL = GLMHFKJLMDP,
			OKKOOLHAJIJ = JACONMNICNN
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void ICHBEEFDBBP()
	{
		FEFEDPMMKCH = 0u;
		LNPOPBEFFDP = 0u;
		ABPLBJCBFAJ = 0L;
		FJDOFNAHGKO = 0u;
		GPMMANACECE = false;
	}

	public int BFACPAEJKLN(uint KANBFHACCCK)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "DormAvgData_" + KANBFHACCCK, -1);
	}

	public uint PKOKPPMGBAH(uint GLMHFKJLMDP)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public uint HHENHCHACJD(uint GLMHFKJLMDP)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool LPLCEHLBPLL(uint BODLNHOBCBP)
	{
		bool result = false;
		if (LPKOMANFKFA.ContainsKey(BODLNHOBCBP))
		{
			result = LPKOMANFKFA[BODLNHOBCBP];
		}
		return result;
	}

	public bool DBFMPIKKPGE()
	{
		return NEPCJCNHLLG == AGABAINNCEO;
	}

	public void DNMCCHNOIBF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		object[] array = DKMPBDOFJNA.NGKDJOAJPGD as object[];
		if (array.Length >= 2)
		{
			uint key = (uint)array[0];
			bool value = (bool)array[1];
			if (OJLFEEGFAHJ.ContainsKey(key))
			{
				OJLFEEGFAHJ.set_Item(key, value);
			}
			else
			{
				OJLFEEGFAHJ.Add(key, value);
			}
		}
	}

	public void GHHBNGADGJL()
	{
		Screen.orientation = ScreenOrientation.AutoRotation;
		Screen.autorotateToLandscapeRight = true;
		Screen.autorotateToLandscapeLeft = true;
		Screen.autorotateToPortrait = true;
		Screen.autorotateToPortraitUpsideDown = true;
		HNAMHMKIOGL = false;
		NCILKNIAGJD = true;
	}

	public bool FMGEAHCJOCF(EOICOPLMKAL KHPNDKKKENF)
	{
		if (KHPNDKKKENF == null || KHPNDKKKENF.GNJKHHNHNDO == null)
		{
			return false;
		}
		if (KHPNDKKKENF.GNJKHHNHNDO.HJHIMCMNHJD)
		{
			return false;
		}
		if (KHPNDKKKENF.GNJKHHNHNDO.IKFEJIEOGIP < LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF)
		{
			return false;
		}
		if (!LIMEBACAPIC(KHPNDKKKENF.OMPKIALFHKL))
		{
			return false;
		}
		return CBIGGNLFLNH(KHPNDKKKENF.OMPKIALFHKL) < 0;
	}

	public void BDFHPABDAFO()
	{
		PEKLIKODMKC = 0u;
		DMBMACOLPAG = 0u;
		BABMCGELCOE = Vector3.zero;
		FOPBFAMFNAF = Vector3.zero;
		OFBNPEPHBOM = false;
		KCNOFKEIFLM = false;
		MPCGILOFKPH = false;
		BDOKMMBFIAD.Clear();
		OJLFEEGFAHJ.Clear();
		PINEACGICOF = 0;
		CEIIPPLLHKO = false;
		MGNJLPBGFIN = 0u;
	}

	private void CEHDECPIBAF(FMOAMGKABMD FJIJPJEHALB)
	{
		DKBCHKPNLNE = FJIJPJEHALB.GNFCOGGNDKE.KMOADEHGHGO;
		EBDAJHPEPAB = FJIJPJEHALB.GNFCOGGNDKE.NLKNPEBCMBB;
	}

	public void GJGOHCDDCFH()
	{
		LIHGBGDJEII();
		PGGECNCCKLA();
		Singleton<AccountNetCmdHandler>.Instance.CFOFOOGPNDD();
	}

	public uint NDGGPLBKJPE()
	{
		return BGPFNGIMGCP.BHPPBAAOGMK;
	}

	public void EOOODGEJEOF(uint GLMHFKJLMDP, uint GLMELCHINHI)
	{
		BCCCNDPPDIA = true;
		LLDAKPCFNLF = GLMHFKJLMDP;
		HALJHAMNNMJ = GLMELCHINHI;
		FFFEOHGFKFF(NNGPNIPJDPC: false);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormChrSkinViewPanel);
	}

	public uint KDBIAGCGPFM()
	{
		return DMBMACOLPAG;
	}

	public bool LKFOKFDEBBA(uint BODLNHOBCBP)
	{
		bool result = false;
		BGHLHDGGANB dataById = LKPKEOCIFAI.EBEMCMFFEDP.GetDataById(BODLNHOBCBP, ignoreEmpty: true);
		if (dataById != null)
		{
			result = true;
			if (dataById.FJPEDDJOIPP != 0)
			{
				result = Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.FJPEDDJOIPP);
			}
		}
		return result;
	}

	public RepeatedField<int> MFNDPPJGPKM()
	{
		if (JFPHPHHKJOM.Count == 0)
		{
			LIHGBGDJEII();
		}
		RepeatedField<int> repeatedField = new RepeatedField<int>();
		for (int i = 0; i < ADDFPINLFOL.Count; i++)
		{
			repeatedField.Add(i);
			repeatedField.Add(ADDFPINLFOL.get_Item(i).Length);
			repeatedField.AddRange(ADDFPINLFOL.get_Item(i));
		}
		repeatedField.Add(NEPCJCNHLLG);
		return repeatedField;
	}

	public LNBJJEKLKHM OEODMDCMPED()
	{
		return MMOENNDHOLF;
	}

	public void KFEPCHIGIMA(BFAEJEBLALB FJIJPJEHALB)
	{
		if (BGPFNGIMGCP.BJHIGAPDGBP != FJIJPJEHALB.OMPKIALFHKL)
		{
			LoggerHelper.Error($"OnMsgScLoveVow error curGunId:{BGPFNGIMGCP.BJHIGAPDGBP}, cmdGunId:{FJIJPJEHALB.OMPKIALFHKL}");
			return;
		}
		BGPFNGIMGCP.GNJKHHNHNDO.HJHIMCMNHJD = true;
		BGPFNGIMGCP.GNJKHHNHNDO.LJNEHPNEOLD = FJIJPJEHALB.LJNEHPNEOLD;
		BGPFNGIMGCP.JBJDOJKKFHL();
		Singleton<MessageSystemEx>.Instance.SendMessage(41600u, this);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object JJKNCOLEFOO) =>
		{
			KCNOFKEIFLM = true;
		});
	}

	public void DNNMIPALPHL(CHBHCLIOBAP FJIJPJEHALB)
	{
		DNGADFMMIEE dNGADFMMIEE = ((BGPFNGIMGCP != null && FJIJPJEHALB.OMPKIALFHKL == BGPFNGIMGCP.BJHIGAPDGBP) ? BGPFNGIMGCP.GNJKHHNHNDO : Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FJIJPJEHALB.OMPKIALFHKL).GNJKHHNHNDO);
		dNGADFMMIEE.IKFEJIEOGIP = FJIJPJEHALB.FAPKFNKKECK;
		Singleton<MessageSystemEx>.Instance.SendMessage(41600u, this);
		dNGADFMMIEE.AOOEAKNIMKB = FJIJPJEHALB.AOOEAKNIMKB;
		dNGADFMMIEE.KEBPCGHDCNO = FJIJPJEHALB.MIJAPCNLCFN;
		Singleton<MAIACLPCDLN>.Instance.JIAIGKNMLJO = true;
	}

	public int JMHBABDFIPA(EOICOPLMKAL AODHMFGGAJN)
	{
		int result = 0;
		if (!LIMEBACAPIC(AODHMFGGAJN.OMPKIALFHKL))
		{
			return result;
		}
		if (AODHMFGGAJN.GNJKHHNHNDO.HJHIMCMNHJD)
		{
			return 3;
		}
		int num = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(LKPKEOCIFAI.EKOLJCJLCJM.DMGKLAEJKEA, KAFGHMIAFED: true, 0L);
		int num2 = 1;
		bool flag = num >= num2;
		uint num3 = AODHMFGGAJN.GNJKHHNHNDO.IKFEJIEOGIP;
		uint num4 = LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF;
		bool flag2 = num3 >= num4;
		if (flag & flag2)
		{
			return 2;
		}
		return 1;
	}

	public bool INPHGNPMMBC()
	{
		return MPBIPPCJJDB;
	}

	public bool BLHGPLBHEAI(uint GLMHFKJLMDP)
	{
		JKCEEGNPDOH dataById = LKPKEOCIFAI.JOAHDCIJHAP.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (!dataById.ALIAGALJODG)
		{
			return false;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		EBOKHIFNPPP dataById2 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(eOICOPLMKAL.GNJKHHNHNDO.IKFEJIEOGIP);
		if (dataById2 == null)
		{
			return false;
		}
		if (NHNMALKIACD(GLMHFKJLMDP, dataById2.IHLBHNFAMGG))
		{
			return true;
		}
		if (BEAHPPPHGIN(GLMHFKJLMDP, dataById2.LLDNGHMDOKF))
		{
			return true;
		}
		return APNGDCKKDHG(GLMHFKJLMDP, dataById2.CFOCGEJILOI);
	}

	public bool HFOEEIKJINK()
	{
		bool flag = false;
		bool[] array = new bool[ADDFPINLFOL.Count];
		for (int i = 0; i < ADDFPINLFOL.Count; i++)
		{
			RepeatedField<int> repeatedField = ADDFPINLFOL.get_Item(i);
			if (!(array[i] = repeatedField.Count >= CPPLLPJENKN && repeatedField[0] > 0 && Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(repeatedField[0]) != null) && (repeatedField.Count != CPPLLPJENKN || !repeatedField.All((int value) => value == 0)))
			{
				flag = true;
				repeatedField.Clear();
				for (int num = 0; num < CPPLLPJENKN; num++)
				{
					repeatedField.Add(0);
				}
			}
		}
		if (NEPCJCNHLLG >= 0 && NEPCJCNHLLG < array.Length && array[NEPCJCNHLLG])
		{
			return flag;
		}
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			if (array[num2])
			{
				AGABAINNCEO = num2;
				NEPCJCNHLLG = num2;
				CFMOCGKNIGA(ADDFPINLFOL.get_Item(num2));
				return true;
			}
		}
		flag |= NEPCJCNHLLG != 0;
		HJBIJMGFCDL();
		KJONAHLNDOH();
		return flag;
	}

	public void EIJGNABMMJJ(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ANNOOHEMKOH dKMPBDOFJNA = new ANNOOHEMKOH();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void CMAICBNLLKA(BDNOBGLCOCE FJIJPJEHALB)
	{
		uint key = FJIJPJEHALB.DBDDOHAJMDM;
		if (!NMBKMJOMPCE.ContainsKey(key))
		{
			NMBKMJOMPCE[key] = false;
		}
		NMBKMJOMPCE[key] = true;
	}

	public void MDFNHKNPMFN(uint GLMHFKJLMDP)
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_lovevow_demand_2_{GLMHFKJLMDP}", 1);
	}

	public List<AHBNJLPOPOA> MFIGOMFKGIP(uint GLMHFKJLMDP)
	{
		List<AHBNJLPOPOA> list = new List<AHBNJLPOPOA>();
		NPCIKLEEOKF dataById = LKPKEOCIFAI.FDADHNMHKKK.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById == null)
		{
			return list;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (i != 4)
			{
				list.Add(LKPKEOCIFAI.DFOBLFAIPFH.GetDataById(dataById.BJHIGAPDGBP[i]));
			}
		}
		return list;
	}

	public string FBLNLCPNIHC(uint ELBLGJCPGHO)
	{
		return LKPKEOCIFAI.NFCAJAPGDIF.GetDataById(ELBLGJCPGHO, ignoreEmpty: true)?.LPGLJLFKGKP;
	}

	public bool EBHCIGHNKMH(uint NBOCOKIIJDP)
	{
		bool result = false;
		if (NMBKMJOMPCE.ContainsKey(NBOCOKIIJDP))
		{
			result = NMBKMJOMPCE[NBOCOKIIJDP];
		}
		return result;
	}

	private void HJBIJMGFCDL()
	{
		AGABAINNCEO = 0;
		NEPCJCNHLLG = 0;
		ECMDIEMPPGK = -1;
		ADDFPINLFOL.Clear();
		for (int i = 0; i < LBLLCHJIDNN; i++)
		{
			RepeatedField<int> repeatedField = new RepeatedField<int>();
			for (int j = 0; j < CPPLLPJENKN; j++)
			{
				repeatedField.Add(0);
			}
			ADDFPINLFOL.Add(repeatedField);
		}
	}

	private void LIHGBGDJEII()
	{
		if (!(LoungeHelper.OKCIGDAPKMO == null) && !(LoungeHelper.OKCIGDAPKMO.CameraPreObj == null))
		{
			LoungeCameraPreObj cameraPreObj = LoungeHelper.OKCIGDAPKMO.CameraPreObj;
			ADDFPINLFOL.get_Item(AGABAINNCEO).Clear();
			ADDFPINLFOL.get_Item(AGABAINNCEO).Add((int)GFJBLABKFPD);
			ADDFPINLFOL.get_Item(AGABAINNCEO).Add((int)FDPKGAEKABO);
			ADDFPINLFOL.get_Item(AGABAINNCEO).Add(Convert.ToInt32(cameraPreObj.transform.position.x * 1000000f));
			ADDFPINLFOL.get_Item(AGABAINNCEO).Add(Convert.ToInt32(cameraPreObj.transform.position.y * 1000000f));
			ADDFPINLFOL.get_Item(AGABAINNCEO).Add(Convert.ToInt32(cameraPreObj.transform.position.z * 1000000f));
			ADDFPINLFOL.get_Item(AGABAINNCEO).Add(Convert.ToInt32(cameraPreObj.transform.rotation.eulerAngles.x * 1000000f));
			ADDFPINLFOL.get_Item(AGABAINNCEO).Add(Convert.ToInt32(cameraPreObj.transform.rotation.eulerAngles.y * 1000000f));
			ADDFPINLFOL.get_Item(AGABAINNCEO).Add(Convert.ToInt32(cameraPreObj.transform.rotation.eulerAngles.z * 1000000f));
			ADDFPINLFOL.get_Item(AGABAINNCEO).Add(Convert.ToInt32(LoungeHelper.OKCIGDAPKMO.NKHPFEJAKMB * 1000000f));
		}
	}

	public bool IJNOENNNCEH()
	{
		return PEKLIKODMKC != 0;
	}

	public void BELJBCIIJIA(GLFCGMJINBD FJIJPJEHALB)
	{
	}
}
