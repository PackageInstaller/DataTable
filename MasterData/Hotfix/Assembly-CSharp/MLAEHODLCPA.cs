using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MLAEHODLCPA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IFCBJHGEEJM
	{
		public GCDNGNEODAI item;

		public MLAEHODLCPA _003C_003E4__this;

		internal void OALFHAHKPGB()
		{
			_003C_003E4__this.CFHIPHDPNFF(item);
		}

		public IFCBJHGEEJM()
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
	private sealed class IKOOGICDAJG
	{
		public int index;

		public MLAEHODLCPA _003C_003E4__this;

		public IKOOGICDAJG()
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

		internal void EMCKPJMIHAH(GameObject o)
		{
			_003C_003E4__this.JANJCJEIHJC(index);
		}
	}

	private PJOKPBJCEIJ.ELLHDKLOAAF CPICOCDCKBF = PJOKPBJCEIJ.ELLHDKLOAAF.Gun;

	private EOICOPLMKAL KHPNDKKKENF;

	private bool AFJBHENALFN;

	private GCDNGNEODAI ALFDJPOEEPC;

	private bool LNFKLKEPINO;

	private int[] LJOFGMNKIMP = new int[2] { 102287, 102288 };

	private List<DOJMNCEFIOO> IBAKGCENDDH = new List<DOJMNCEFIOO>();

	private List<DOJMNCEFIOO> CPOCBDHKOPF = new List<DOJMNCEFIOO>();

	private List<DOJMNCEFIOO> GAAGPJHCLNI = new List<DOJMNCEFIOO>();

	private Dictionary<int, int> PIIBIPJJELE = new Dictionary<int, int>();

	private int NCDGKCPOGIL;

	private int MPCJCJHCFDP;

	private LuaBindingNew LDACHIEHMGH;

	private bool KGNBHMJEKDA;

	private List<GCDNGNEODAI> DLBDGDMKDDN = new List<GCDNGNEODAI>();

	private LuaBindingNew EPLBKIECHJE;

	private JJNGNGJOOLA AAIHONDHEGA;

	private List<LuaBindingNew> GBLGNOBFEOG = new List<LuaBindingNew>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform HFGHFMJGDEH;

	private RectTransform BNMPJJOHGOG;

	private RectTransform AFDLKEMGLPD;

	private ScrollListChild PMNCIEIPNME;

	private RectTransform OBOEPKHJEBJ;

	private ScrollRect OLIIPDMBPGG;

	private RectTransform AKLOOBCMJHG;

	private RectTransform GMINIBNNHIO;

	[CompilerGenerated]
	private void BAEOBGLNAMF(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private double OMLHKIHMEBF(string IIJNDKDAHHF)
	{
		if (CPICOCDCKBF == PJOKPBJCEIJ.ELLHDKLOAAF.Gun)
		{
			return KHPNDKKKENF.MKGCPFHEHME(IIJNDKDAHHF);
		}
		return 0.0;
	}

	private bool NBCCNADPJFL()
	{
		int num = 0;
		for (int i = 0; i < GAAGPJHCLNI.Count; i++)
		{
			DOJMNCEFIOO dOJMNCEFIOO = GAAGPJHCLNI.get_Item(i);
			double iMBDBDFDNLH = OMLHKIHMEBF(dOJMNCEFIOO.MGAHHAMNLIM);
			GCDNGNEODAI gCDNGNEODAI = DLBDGDMKDDN.get_Item(i);
			PIIBIPJJELE.TryGetValue((int)dOJMNCEFIOO.IHCHOJFOAAJ, out var value);
			if (gCDNGNEODAI.CJECPNGLLIJ(KHPNDKKKENF, dOJMNCEFIOO, iMBDBDFDNLH, value))
			{
				num++;
			}
		}
		string[] nDKLMMPKCBI = KHPNDKKKENF.GOPBIHCCKAD.FCMPFBFIEEH.Split(',');
		CIPFFEMMJAP(nDKLMMPKCBI);
		return num > 0;
	}

	[CompilerGenerated]
	private void MIMAGOFKPJD(GameObject BPHHALPPCME)
	{
		ALFDJPOEEPC?.FALCDMCOLAO();
		ALFDJPOEEPC = null;
		MCFBHAHMEJN(!EPLBKIECHJE.GMBACJEEACH<RectTransform>("mTrans_BaseFrom").gameObject.activeSelf);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		BNMPJJOHGOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttributeList");
		AFDLKEMGLPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaknessDescribe");
		PMNCIEIPNME = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TopTab");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		OLIIPDMBPGG = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_AttributeList");
		AKLOOBCMJHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NavGrid");
		GMINIBNNHIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrasn_PsOpen");
	}

	private void PFLGCBICIII()
	{
		if (IBAKGCENDDH.Count > 0)
		{
			return;
		}
		for (int i = 0; i <= LKPKEOCIFAI.GFJAIFMDLKN.Count - 1; i++)
		{
			DOJMNCEFIOO dOJMNCEFIOO = LKPKEOCIFAI.GFJAIFMDLKN[i];
			if (dOJMNCEFIOO == null || dOJMNCEFIOO.NJGKOJLPPHE != 0)
			{
				NCDGKCPOGIL++;
				if (dOJMNCEFIOO.ODFNCEPBJJP)
				{
					CPOCBDHKOPF.Add(dOJMNCEFIOO);
				}
				else
				{
					IBAKGCENDDH.Add(dOJMNCEFIOO);
				}
			}
		}
		RepeatedField<uint> repeatedField = KHPNDKKKENF.GOPBIHCCKAD.CAKLKCDIPOC;
		for (int j = 0; j < repeatedField.Count; j++)
		{
			PIIBIPJJELE.Add((int)repeatedField[j], j + 1);
		}
		IBAKGCENDDH.Sort((DOJMNCEFIOO ACCGGGPIHAM, DOJMNCEFIOO FMDHHEJLPML) =>
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				_ = /*Error near IL_004b: Stack underflow*/^ /*Error near IL_004b: Stack underflow*/;
				_ = 2;
				/*Error: End of method reached without returning.*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCD*/;
		});
		CPOCBDHKOPF.Sort((DOJMNCEFIOO ACCGGGPIHAM, DOJMNCEFIOO FMDHHEJLPML) =>
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				_ = /*Error near IL_004b: Stack underflow*/^ /*Error near IL_004b: Stack underflow*/;
				_ = 2;
				/*Error: End of method reached without returning.*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCD*/;
		});
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void FHJPCCNPIND()
	{
		GAAGPJHCLNI = ((MPCJCJHCFDP == 0) ? IBAKGCENDDH : CPOCBDHKOPF);
	}

	private void GDAMIGPHLJO(bool IDFFHLDMBCL)
	{
		AFDLKEMGLPD.KJKHOEOBEPE(IDFFHLDMBCL);
	}

	[CompilerGenerated]
	private int MJEDKCGFGGD(DOJMNCEFIOO ACCGGGPIHAM, DOJMNCEFIOO FMDHHEJLPML)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xCD*/;
		}
		_ = /*Error near IL_004b: Stack underflow*/^ /*Error near IL_004b: Stack underflow*/;
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void HDKFNBFFECH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(EPLBKIECHJE.GMBACJEEACH<Button>("mBtn_AttributeNum")).onClick = (GameObject BPHHALPPCME) =>
		{
			ALFDJPOEEPC?.FALCDMCOLAO();
			ALFDJPOEEPC = null;
			MCFBHAHMEJN(!EPLBKIECHJE.GMBACJEEACH<RectTransform>("mTrans_BaseFrom").gameObject.activeSelf);
		};
	}

	private void PCPPIAALODP()
	{
		PFLGCBICIII();
		DLBDGDMKDDN.Clear();
		for (int i = 0; i < NCDGKCPOGIL; i++)
		{
			IFCBJHGEEJM CS_0024_003C_003E8__locals6 = new IFCBJHGEEJM();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			CS_0024_003C_003E8__locals6.item = new GCDNGNEODAI(FAALMOIFKAC.GHHMGPGKEBD(), BNMPJJOHGOG.gameObject);
			DLBDGDMKDDN.Add(CS_0024_003C_003E8__locals6.item);
			CS_0024_003C_003E8__locals6.item.BENMEDLNAMJ(() =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals6.item);
			});
		}
		EPLBKIECHJE = AFDLKEMGLPD.GetComponent<LuaBindingNew>();
		OLIIPDMBPGG.verticalNormalizedPosition = 1f;
		EOIPKLACGPO();
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		MPCJCJHCFDP = JFDBEBMJNEE;
		if (LDACHIEHMGH != null)
		{
			LDACHIEHMGH.GMBACJEEACH<Button>("mBtn_Tab").interactable = true;
		}
		ALFDJPOEEPC?.FALCDMCOLAO();
		LDACHIEHMGH = GBLGNOBFEOG.get_Item(JFDBEBMJNEE);
		LDACHIEHMGH.GMBACJEEACH<Button>("mBtn_Tab").interactable = false;
		FHJPCCNPIND();
		HBOKCGBPPEL();
		if (CPICOCDCKBF == PJOKPBJCEIJ.ELLHDKLOAAF.Gun && JFDBEBMJNEE == 0)
		{
			string[] nDKLMMPKCBI = KHPNDKKKENF.GOPBIHCCKAD.FCMPFBFIEEH.Split(',');
			CIPFFEMMJAP(nDKLMMPKCBI);
		}
		else
		{
			GDAMIGPHLJO(IDFFHLDMBCL: false);
		}
		EBPOFLJGDIC.KNLHDKELCAF(AKLOOBCMJHG);
	}

	private void FMHLHDFLJEB()
	{
		CIPFFEMMJAP();
		foreach (GCDNGNEODAI item in DLBDGDMKDDN)
		{
			item.BGKHPMLHGDK();
		}
		KGNBHMJEKDA = false;
		if (CPICOCDCKBF == PJOKPBJCEIJ.ELLHDKLOAAF.Gun)
		{
			KGNBHMJEKDA = NBCCNADPJFL();
		}
	}

	public MLAEHODLCPA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		AAIHONDHEGA = BLBAOLKJKLI.CEGOMBCLFEM as JJNGNGJOOLA;
		EIJFLKEIEOB = false;
	}

	private void CIPFFEMMJAP(string[] NDKLMMPKCBI = null)
	{
		RectTransform rectTransform = EPLBKIECHJE.GMBACJEEACH<RectTransform>("mTrans_Element");
		RectTransform original = EPLBKIECHJE.GMBACJEEACH<RectTransform>("mTrans_Weakness1");
		for (int i = 0; i < rectTransform.childCount; i++)
		{
			rectTransform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		List<OGPIJOIFLLB> list = HCMNLKAONJG.ICNNJJELKJN((int)KHPNDKKKENF.IHCHOJFOAAJ, rectTransform);
		int num = 0;
		if (list != null)
		{
			num = list.Count;
		}
		int num2 = 0;
		if (NDKLMMPKCBI == null || NDKLMMPKCBI.Length == 0)
		{
			num2 = 0;
		}
		else
		{
			if (rectTransform.childCount < NDKLMMPKCBI.Length + num)
			{
				Object.Instantiate(original, rectTransform, worldPositionStays: false);
			}
			string[] array = HCMNLKAONJG.HPPAIHKIEEI((int)KHPNDKKKENF.IHCHOJFOAAJ, rectTransform, JDBNPOCDIAA: false, num);
			if (array != null)
			{
				num2 = array.Length;
			}
		}
		if (num + num2 == 0)
		{
			GDAMIGPHLJO(IDFFHLDMBCL: false);
			return;
		}
		HDKFNBFFECH();
		GDAMIGPHLJO(IDFFHLDMBCL: true);
	}

	[CompilerGenerated]
	private int OIHCJHAMILL(DOJMNCEFIOO ACCGGGPIHAM, DOJMNCEFIOO FMDHHEJLPML)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xCD*/;
		}
		_ = /*Error near IL_004b: Stack underflow*/^ /*Error near IL_004b: Stack underflow*/;
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void CFHIPHDPNFF(GCDNGNEODAI OIAPNLFMIFI)
	{
		if (ALFDJPOEEPC?.AHIJDPKOADO?.IHCHOJFOAAJ != OIAPNLFMIFI.AHIJDPKOADO.IHCHOJFOAAJ)
		{
			ALFDJPOEEPC?.FALCDMCOLAO();
		}
		if (LNFKLKEPINO)
		{
			MCFBHAHMEJN(HAGLNLAFGNA: false);
		}
		ALFDJPOEEPC = OIAPNLFMIFI;
	}

	private void DFCLAJHAKPH()
	{
		GBLGNOBFEOG.Clear();
		for (int i = 0; i < LJOFGMNKIMP.Length; i++)
		{
			IKOOGICDAJG CS_0024_003C_003E8__locals4 = new IKOOGICDAJG();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			CS_0024_003C_003E8__locals4.index = i;
			int iPHIGCPAMGO = LJOFGMNKIMP[i];
			LuaBindingNew component = PMNCIEIPNME.GHHMGPGKEBD().GetComponent<LuaBindingNew>();
			GBLGNOBFEOG.Add(component);
			component.GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO);
			MHCKECCEIAH.DCCGIKDBLPO(component.GMBACJEEACH<Button>("mBtn_Tab")).onClick = (GameObject o) =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.JANJCJEIHJC(CS_0024_003C_003E8__locals4.index);
			};
		}
	}

	private void MCFBHAHMEJN(bool HAGLNLAFGNA)
	{
		EPLBKIECHJE.GMBACJEEACH<RectTransform>("mTrans_BaseFrom").KJKHOEOBEPE(HAGLNLAFGNA);
		LNFKLKEPINO = HAGLNLAFGNA;
		Singleton<NNHAJKKJGGJ>.Instance.MAOKHGLOKKB(EPLBKIECHJE.gameObject, BNMPJJOHGOG.gameObject);
		EOIPKLACGPO();
	}

	private void EOIPKLACGPO()
	{
		EPLBKIECHJE.BOMPAAMLPKN();
		if (LNFKLKEPINO)
		{
			EPLBKIECHJE.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, EPLBKIECHJE.GMBACJEEACH<Button>("mBtn_AttributeNum"), null, PPMBNIEFEDN.Common_Submit, 398024);
		}
		else
		{
			EPLBKIECHJE.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, EPLBKIECHJE.GMBACJEEACH<Button>("mBtn_AttributeNum"), null, PPMBNIEFEDN.Common_Submit, 398023);
		}
	}

	[CompilerGenerated]
	private void EKAEFMCBKGJ(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void HBOKCGBPPEL()
	{
		FMHLHDFLJEB();
		BNMPJJOHGOG.KJKHOEOBEPE(KGNBHMJEKDA);
		OBOEPKHJEBJ.KJKHOEOBEPE(!KGNBHMJEKDA);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (AAIHONDHEGA != null)
		{
			CPICOCDCKBF = AAIHONDHEGA.DBEJDOKCFCO;
		}
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ.gameObject).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		if (CPICOCDCKBF == PJOKPBJCEIJ.ELLHDKLOAAF.Gun)
		{
			KHPNDKKKENF = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(AAIHONDHEGA.GLMHFKJLMDP);
			if (KHPNDKKKENF == null)
			{
				AFJBHENALFN = true;
				KHPNDKKKENF = Singleton<JPNCPBHPNLA>.Instance.JDDCMJIBDFD(AAIHONDHEGA.GLMHFKJLMDP);
			}
		}
		bool flag = PJOKPBJCEIJ.FNNMFMEDHIM() == PJOKPBJCEIJ.IBHEFAGGOHF.UIChrBattlePass;
		bool flag2 = PJOKPBJCEIJ.FNNMFMEDHIM() == PJOKPBJCEIJ.IBHEFAGGOHF.UIChrBattlePassCollection;
		if (flag | flag2)
		{
			KHPNDKKKENF = Singleton<JPNCPBHPNLA>.Instance.JDDCMJIBDFD(AAIHONDHEGA.GLMHFKJLMDP, GLOELFEHPNK: true, PJOKPBJCEIJ.EMLLKGHJHNN);
		}
		PCPPIAALODP();
		DFCLAJHAKPH();
		JANJCJEIHJC(0);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FALCDMCOLAO()
	{
		HFGHFMJGDEH.anchoredPosition = Vector2.zero;
		foreach (GCDNGNEODAI item in DLBDGDMKDDN)
		{
			item.FALCDMCOLAO();
		}
		if (LNFKLKEPINO)
		{
			MCFBHAHMEJN(HAGLNLAFGNA: false);
		}
		ALFDJPOEEPC?.FALCDMCOLAO();
		ALFDJPOEEPC = null;
		MPCJCJHCFDP = 0;
		if (LDACHIEHMGH != null)
		{
			LDACHIEHMGH.GMBACJEEACH<Button>("mBtn_Tab").interactable = true;
		}
		LDACHIEHMGH = null;
	}
}
