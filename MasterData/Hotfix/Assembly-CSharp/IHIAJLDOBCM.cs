using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IHIAJLDOBCM
{
	[CompilerGenerated]
	private sealed class IJLGMDMOANI
	{
		public Dictionary<uint, GJGNLALBAMG> cmdPlaceIdDic;

		public IHIAJLDOBCM _003C_003E4__this;

		public IJLGMDMOANI()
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

		internal void ABAOLODOFEO(int no)
		{
			if (no == -1000001)
			{
				BOFNDGHBIFK.BLDLHGJONNI lCHDHKPOFMB = new BOFNDGHBIFK.BLDLHGJONNI
				{
					BJLHBOGENFC = cmdPlaceIdDic
				};
				Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomDispatchSettlementPanel, lCHDHKPOFMB);
				_003C_003E4__this.LANGPACDPED();
			}
		}
	}

	private uint JDFKIAJKFMN;

	private int PKMMLDBNLIH;

	private int OCBFIJCBENF;

	private uint BMIKNALLKNK;

	private List<EJLDPBHCAMJ> NCHFEFAPNOC = new List<EJLDPBHCAMJ>();

	private Transform AGDFMIPGEHJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform NNKHJGMFLNJ;

	private RectTransform OLKFKLLECGD;

	private Text FJEAONFIMDO;

	private RectTransform CHDCAEADDMG;

	private Image CKPNBJMJANJ;

	private Image KIILKCECNGG;

	private Text GAPBBEOBNKF;

	private RectTransform NJIAKJOJCJH;

	private RectTransform PLEABHMEACA;

	private RectTransform JBDFCNEJILA;

	private Image NEMOIPJBDPP;

	private Text IEJHDMILEGC;

	private Image MCGGFABGBEG;

	private GFButton NCJFDEGBNFI;

	private RectTransform FFEBMAPCJEA;

	private RectTransform CJOMHPOKMGA;

	private GFButton OAAKOFLAAKM;

	private Image MJOPHAPMBEM;

	private Image PKPJIPLBGHA;

	private Text KDEBBNAEHHI;

	private GFButton AGFHEEAPAMN;

	private RectTransform CAMIOIHEMGE;

	private GFButton OKIOLLCOJLG;

	private Button MFOACPGPPMN;

	private void AKALJJOLODJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomMainPanel);
	}

	private void CGGBOGNIMBF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComStaminaGetDialogV2);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void HHPNBELFEPN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomResPanel, 1);
	}

	public IHIAJLDOBCM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AGDFMIPGEHJ = MFOACPGPPMN.transform.Find("Root/Trans_RedPoint");
		MHCKECCEIAH.DCCGIKDBLPO(NCJFDEGBNFI).onClick = CGGBOGNIMBF;
		MHCKECCEIAH.DCCGIKDBLPO(OAAKOFLAAKM).onClick = HHPNBELFEPN;
		MHCKECCEIAH.DCCGIKDBLPO(AGFHEEAPAMN).onClick = BFIBDALBNHO;
		MHCKECCEIAH.DCCGIKDBLPO(OKIOLLCOJLG).onClick = OHPCOJHCFJM;
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = AKALJJOLODJ;
	}

	public void MHEEICBDOEE()
	{
	}

	private void BFIBDALBNHO(GameObject PJIBLJBPEAO)
	{
		if (BMIKNALLKNK == 0)
		{
			return;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(BMIKNALLKNK);
		long num = Singleton<MAIACLPCDLN>.Instance.CBOIJKANBII();
		if (num == 0L)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400131, oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE));
			return;
		}
		JJMJDLIJMJC dataById = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(BMIKNALLKNK);
		uint num2 = Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(dataById, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
		num = Math.Min(num, num2);
		if (Singleton<KPCJJPMADCP>.Instance.GDJPJPKHPOA(oIJFLKHENML.IHCHOJFOAAJ, (uint)num))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400132));
			return;
		}
		Singleton<MAIACLPCDLN>.Instance.AMLIBJBLKPP(BMIKNALLKNK, (uint)num, checked((int no) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (int)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC5*/;
		}));
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NNKHJGMFLNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrp_None");
		OLKFKLLECGD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrp_List");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_None");
		CHDCAEADDMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrp_ProBar");
		CKPNBJMJANJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProBarMax");
		KIILKCECNGG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProBarBefore");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		NJIAKJOJCJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpStamina");
		PLEABHMEACA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpRes");
		JBDFCNEJILA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpChr");
		NEMOIPJBDPP = EBPOFLJGDIC.GMBACJEEACH<Image>("mGrpStamina_ImgIcon");
		IEJHDMILEGC = EBPOFLJGDIC.GMBACJEEACH<Text>("mGrpStamina_TextNum");
		MCGGFABGBEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mGrpStamina_ProBar");
		NCJFDEGBNFI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mGrpStamina_BtnReward");
		FFEBMAPCJEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpRes_Using");
		CJOMHPOKMGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpRes_None");
		OAAKOFLAAKM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mGrpRes_None_BtnGoto");
		MJOPHAPMBEM = EBPOFLJGDIC.GMBACJEEACH<Image>("mGrpRes_Using_ImgIcon");
		PKPJIPLBGHA = EBPOFLJGDIC.GMBACJEEACH<Image>("mGrpRes_Using_ProBar");
		KDEBBNAEHHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mGrpRes_Using_TextNum");
		AGFHEEAPAMN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mGrpRes_Using_BtnReward");
		CAMIOIHEMGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpChr_State");
		OKIOLLCOJLG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mGrpChr_BtnReward");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
	}

	public void LANGPACDPED()
	{
		bool flag = Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(40000) == 1;
		bool flag2 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.ControlRoom);
		bool flag3 = flag & flag2;
		OLKFKLLECGD.gameObject.JMHGAPHAOEO(flag3);
		CHDCAEADDMG.gameObject.JMHGAPHAOEO(flag3);
		NNKHJGMFLNJ.gameObject.JMHGAPHAOEO(!flag3);
		if (!flag3)
		{
			uint num = 38003u;
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(num, ignoreEmpty: true);
			if (dataById == null)
			{
				return;
			}
			if (dataById.KAABCJHOAGA == 0)
			{
				LMJGDLHMDPO dataById2 = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num, ignoreEmpty: true);
				if (dataById2 != null)
				{
					FJEAONFIMDO.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.LFGKLDPELDJ);
				}
			}
			else
			{
				IOCMAIHBBPM dataById3 = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(num, ignoreEmpty: true);
				if (dataById3 != null)
				{
					FJEAONFIMDO.text = JPKBLHJDOAI.MEKONCAOKFG(dataById3.LFGKLDPELDJ);
				}
			}
		}
		else
		{
			if (Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG == null)
			{
				return;
			}
			JDFKIAJKFMN = Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE;
			GAPBBEOBNKF.text = JDFKIAJKFMN.ToString();
			Singleton<MAIACLPCDLN>.Instance.BFGDLCJNHGK();
			KIILKCECNGG.fillAmount = Singleton<MAIACLPCDLN>.Instance.NLHNOMGDCDH;
			bool flag4 = Singleton<MAIACLPCDLN>.Instance.IDGJGFOCDPD;
			bool flag5 = Singleton<MAIACLPCDLN>.Instance.AIFENDEHCOM;
			CKPNBJMJANJ.KJKHOEOBEPE(flag4 | flag5);
			KIILKCECNGG.KJKHOEOBEPE(!flag4 && !flag5);
			PKMMLDBNLIH = (int)Singleton<MAIACLPCDLN>.Instance.AFPKAGHEDDP();
			OCBFIJCBENF = (int)Singleton<MAIACLPCDLN>.Instance.INEHBDGDOEG();
			OCBFIJCBENF = Mathf.Min(OCBFIJCBENF, PKMMLDBNLIH);
			if (OCBFIJCBENF == 0)
			{
				MCGGFABGBEG.fillAmount = 0f;
			}
			else
			{
				MCGGFABGBEG.fillAmount = 1f * (float)OCBFIJCBENF / (float)PKMMLDBNLIH;
			}
			IEJHDMILEGC.text = $"<color=#f26c1c>{OCBFIJCBENF}</color>/{PKMMLDBNLIH}";
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(101L);
			if (oIJFLKHENML != null)
			{
				APCFNMEIDEM.KCDPEBICDPI((int)oIJFLKHENML.IHCHOJFOAAJ, NEMOIPJBDPP);
			}
			BMIKNALLKNK = Singleton<MAIACLPCDLN>.Instance.MMMLBKGCNDO.Key;
			CJOMHPOKMGA.gameObject.JMHGAPHAOEO(BMIKNALLKNK == 0);
			FFEBMAPCJEA.gameObject.JMHGAPHAOEO(BMIKNALLKNK != 0);
			if (BMIKNALLKNK != 0)
			{
				JJMJDLIJMJC dataById4 = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(BMIKNALLKNK);
				if (dataById4 != null)
				{
					uint num2 = Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(dataById4, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
					long num3 = Singleton<MAIACLPCDLN>.Instance.CBOIJKANBII();
					num3 = (long)Mathf.Min(num3, num2);
					KDEBBNAEHHI.text = $"<color=#f26c1c>{num3}</color>/{num2}";
					PKPJIPLBGHA.fillAmount = 1f * (float)num3 / (float)num2;
					APCFNMEIDEM.KCDPEBICDPI((int)BMIKNALLKNK, MJOPHAPMBEM);
				}
			}
			int num4 = (int)LKPKEOCIFAI.BJMMMPMHJKI.HKFDBADMANB;
			CAMIOIHEMGE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			int num5 = 0;
			if (Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG != null && Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.FOKGIECGNFO != null)
			{
				for (int i = 0; i < Singleton<MAIACLPCDLN>.Instance.IMFAPABLKJA.Count; i++)
				{
					if (num5 >= num4)
					{
						break;
					}
					GJGNLALBAMG gJGNLALBAMG = Singleton<MAIACLPCDLN>.Instance.IMFAPABLKJA.get_Item(i);
					if (gJGNLALBAMG.AJIKNEKEDEB != null)
					{
						EJLDPBHCAMJ eJLDPBHCAMJ = null;
						if (i >= NCHFEFAPNOC.Count && NCHFEFAPNOC.Count < num4)
						{
							eJLDPBHCAMJ = new EJLDPBHCAMJ(UnityEngine.Object.Instantiate(CAMIOIHEMGE, CAMIOIHEMGE.parent).transform);
							NCHFEFAPNOC.Add(eJLDPBHCAMJ);
						}
						else
						{
							eJLDPBHCAMJ = NCHFEFAPNOC.get_Item(num5);
						}
						eJLDPBHCAMJ.AGHHMENBCAK(IDJOLHPECMD: true);
						eJLDPBHCAMJ.PKBKGFGNFBL(gJGNLALBAMG);
						num5++;
					}
				}
			}
			for (int j = num5; j < num4; j++)
			{
				EJLDPBHCAMJ eJLDPBHCAMJ2 = null;
				if (j >= NCHFEFAPNOC.Count)
				{
					eJLDPBHCAMJ2 = new EJLDPBHCAMJ(UnityEngine.Object.Instantiate(CAMIOIHEMGE, CAMIOIHEMGE.parent).transform);
					NCHFEFAPNOC.Add(eJLDPBHCAMJ2);
				}
				else
				{
					eJLDPBHCAMJ2 = NCHFEFAPNOC.get_Item(num5);
				}
				eJLDPBHCAMJ2.AGHHMENBCAK(IDJOLHPECMD: true);
				eJLDPBHCAMJ2.PKBKGFGNFBL(null);
			}
			int num6 = 0;
			for (int k = 0; k < NCHFEFAPNOC.Count; k++)
			{
				NCHFEFAPNOC.get_Item(k).NAECGOCNPGL();
				if (NCHFEFAPNOC.get_Item(k).KELAGKMBLLE)
				{
					num6++;
				}
			}
			OKIOLLCOJLG.interactable = num6 > 0;
			if (null != AGDFMIPGEHJ)
			{
				AGDFMIPGEHJ.gameObject.JMHGAPHAOEO(Singleton<MAIACLPCDLN>.Instance.GGLIODGANBO());
			}
		}
	}

	private void OHPCOJHCFJM(GameObject PJIBLJBPEAO)
	{
		IJLGMDMOANI CS_0024_003C_003E8__locals5 = new IJLGMDMOANI();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		CS_0024_003C_003E8__locals5.cmdPlaceIdDic = new Dictionary<uint, GJGNLALBAMG>();
		List<GJGNLALBAMG> list = Singleton<MAIACLPCDLN>.Instance.IMFAPABLKJA;
		for (int i = 0; i < list.Count; i++)
		{
			GJGNLALBAMG gJGNLALBAMG = list.get_Item(i);
			if (gJGNLALBAMG.ANCLLGMIGPE)
			{
				GJGNLALBAMG value = new GJGNLALBAMG(list.get_Item(i));
				CS_0024_003C_003E8__locals5.cmdPlaceIdDic.Add(gJGNLALBAMG.BJHIGAPDGBP, value);
				repeatedField.Add(gJGNLALBAMG.BJHIGAPDGBP);
			}
		}
		Singleton<MAIACLPCDLN>.Instance.LCICALMBHPA(repeatedField, (int no) =>
		{
			if (no == -1000001)
			{
				BOFNDGHBIFK.BLDLHGJONNI lCHDHKPOFMB = new BOFNDGHBIFK.BLDLHGJONNI
				{
					BJLHBOGENFC = CS_0024_003C_003E8__locals5.cmdPlaceIdDic
				};
				Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomDispatchSettlementPanel, lCHDHKPOFMB);
				CS_0024_003C_003E8__locals5._003C_003E4__this.LANGPACDPED();
			}
		});
	}
}
