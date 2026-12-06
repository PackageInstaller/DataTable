using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NPKBCGIDHLG
{
	[CompilerGenerated]
	private sealed class FEJPHJMINND
	{
		public NPKBCGIDHLG _003C_003E4__this;

		public DLCGAOGPOJO param;

		public bool cannotJumpOut;

		internal void IONALCKIEOG()
		{
			_003C_003E4__this.PKBKGFGNFBL(param, cannotJumpOut);
		}

		public FEJPHJMINND()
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

	private DLCGAOGPOJO AJHLLEMEALB;

	private bool IOACOOONPAD;

	private int HHKKAAHIDGP;

	private bool ABBCPLJIBEG;

	private object GHCOJCPIIPL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IJBLDDGHOAI;

	private RectTransform AEJKHIPKDNJ;

	private RectTransform OIALDDAMEEM;

	private RectTransform COJDKIHCFBG;

	private RectTransform NGAHDLCHJLE;

	private Text CJNCJHJOPBM;

	private RectTransform EMFBHFFAOBC;

	private Text CHKADGJKMBK;

	private RectTransform BDBDCNCIHKE;

	private Text MBKOKEAPHLB;

	private RectTransform FBFBFCLIPFF;

	private Image BIPOEBGHDMA;

	private RectTransform NKLPNBDJGJE;

	private HIDInputBindPage BIACOBLHPHP;

	public bool KEAPCLHIBFO => IJBLDDGHOAI?.interactable ?? false;

	public void LIFGEAPPCNK(bool LIGNLLAANKI)
	{
		IJBLDDGHOAI.interactable = LIGNLLAANKI;
		Navigation navigation = IJBLDDGHOAI.navigation;
		navigation.mode = (LIGNLLAANKI ? Navigation.Mode.Automatic : Navigation.Mode.None);
		IJBLDDGHOAI.navigation = navigation;
	}

	public void PKBKGFGNFBL(DLCGAOGPOJO BLBAOLKJKLI, bool IOACOOONPAD)
	{
		FEJPHJMINND CS_0024_003C_003E8__locals30 = new FEJPHJMINND();
		CS_0024_003C_003E8__locals30._003C_003E4__this = this;
		CS_0024_003C_003E8__locals30.param = BLBAOLKJKLI;
		CS_0024_003C_003E8__locals30.cannotJumpOut = IOACOOONPAD;
		AJHLLEMEALB = CS_0024_003C_003E8__locals30.param;
		CS_0024_003C_003E8__locals30.cannotJumpOut = CS_0024_003C_003E8__locals30.cannotJumpOut;
		CJNCJHJOPBM.text = CS_0024_003C_003E8__locals30.param.FGEANDDHBBM;
		Action jJKNCOLEFOO = () =>
		{
			CS_0024_003C_003E8__locals30._003C_003E4__this.PKBKGFGNFBL(CS_0024_003C_003E8__locals30.param, CS_0024_003C_003E8__locals30.cannotJumpOut);
		};
		if (CS_0024_003C_003E8__locals30.param.IDIBFGAPEJE != null && CS_0024_003C_003E8__locals30.param.IDIBFGAPEJE.MJAMDLBELGC)
		{
			uint num = Convert.ToUInt32(CS_0024_003C_003E8__locals30.param.IDIBFGAPEJE.EAHFEBDIEJH);
			if (num != 0)
			{
				HHKKAAHIDGP = MHCKECCEIAH.DMPNODNJOJC(num, jJKNCOLEFOO);
			}
		}
		NIBDDEKOMCL nIBDDEKOMCL = null;
		if (AJHLLEMEALB.OEDJAIAEONJ != null)
		{
			nIBDDEKOMCL = LKPKEOCIFAI.IJPCIMBHPLN.GetDataById(AJHLLEMEALB.OEDJAIAEONJ.IHCHOJFOAAJ, ignoreEmpty: true);
		}
		if (nIBDDEKOMCL != null && Singleton<NAPNGFEDADM>.Instance.DKBLOCMJINJ(Singleton<FDBHFFLALCK>.Instance.FKGAHJNLFDI) != CDPIKJODCFN.CJOBGLMBHBN.Official)
		{
			HHKKAAHIDGP = -3;
		}
		if (CS_0024_003C_003E8__locals30.param.LBMGENDDBAI != null)
		{
			AEJKHIPKDNJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
			FBFBFCLIPFF.KJKHOEOBEPE(JLDANEKNAAH: false);
			EMFBHFFAOBC.KJKHOEOBEPE(JLDANEKNAAH: false);
			BDBDCNCIHKE.KJKHOEOBEPE(JLDANEKNAAH: false);
			LIFGEAPPCNK(LIGNLLAANKI: true);
			COJDKIHCFBG.KJKHOEOBEPE(JLDANEKNAAH: false);
			OIALDDAMEEM.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		if (CS_0024_003C_003E8__locals30.param.MONHIAFDPBF != null)
		{
			AEJKHIPKDNJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
			FBFBFCLIPFF.KJKHOEOBEPE(JLDANEKNAAH: false);
			uint num2 = CS_0024_003C_003E8__locals30.param.MONHIAFDPBF.LIEJAKDPGMJ;
			EMFBHFFAOBC.KJKHOEOBEPE(num2 != 0);
			if (CHKADGJKMBK != null)
			{
				CHKADGJKMBK.text = CS_0024_003C_003E8__locals30.param.MONHIAFDPBF.ANDIIOGBFIA;
			}
			BDBDCNCIHKE.KJKHOEOBEPE(CS_0024_003C_003E8__locals30.param.MONHIAFDPBF.CCOBLPIKEFE);
			if (MBKOKEAPHLB != null)
			{
				MBKOKEAPHLB.text = CS_0024_003C_003E8__locals30.param.MONHIAFDPBF.OEMMIPHLAGD;
			}
			if (CS_0024_003C_003E8__locals30.param.FDNGKGCIFJB != null)
			{
				bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Store) && !CS_0024_003C_003E8__locals30.param.MONHIAFDPBF.NGIAOPAAMNG();
				COJDKIHCFBG.KJKHOEOBEPE(!flag);
				OIALDDAMEEM.KJKHOEOBEPE(flag);
				LIFGEAPPCNK(flag);
			}
			if (CS_0024_003C_003E8__locals30.param.MMNGDJMEOIC)
			{
				bool flag2 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Store);
				COJDKIHCFBG.KJKHOEOBEPE(!flag2);
				OIALDDAMEEM.KJKHOEOBEPE(flag2);
				LIFGEAPPCNK((CS_0024_003C_003E8__locals30.param.MONHIAFDPBF.JFJCAGEAKFK < CS_0024_003C_003E8__locals30.param.MONHIAFDPBF.ADMFKLMEHJJ) & flag2);
				CJNCJHJOPBM.text += $" {CS_0024_003C_003E8__locals30.param.MONHIAFDPBF.JFJCAGEAKFK}/{CS_0024_003C_003E8__locals30.param.MONHIAFDPBF.ADMFKLMEHJJ}";
			}
			return;
		}
		EMFBHFFAOBC.KJKHOEOBEPE(JLDANEKNAAH: false);
		BDBDCNCIHKE.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (CS_0024_003C_003E8__locals30.param.IDIBFGAPEJE == null || !CS_0024_003C_003E8__locals30.param.IDIBFGAPEJE.MJAMDLBELGC || (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIActivityThemeBChapterPanel) && CS_0024_003C_003E8__locals30.param.PAPJDGEPNMB == 37))
		{
			AEJKHIPKDNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			OIALDDAMEEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			LIFGEAPPCNK(LIGNLLAANKI: false);
			FBFBFCLIPFF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		AEJKHIPKDNJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		LIFGEAPPCNK(LIGNLLAANKI: true);
		if (CS_0024_003C_003E8__locals30.param.IDIBFGAPEJE.EAHFEBDIEJH == null || HHKKAAHIDGP != 0)
		{
			NGAHDLCHJLE.KJKHOEOBEPE(HHKKAAHIDGP != -1);
			OIALDDAMEEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			COJDKIHCFBG.KJKHOEOBEPE(HHKKAAHIDGP == -1);
			FBFBFCLIPFF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			COJDKIHCFBG.KJKHOEOBEPE(JLDANEKNAAH: false);
			NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
			OIALDDAMEEM.KJKHOEOBEPE(JLDANEKNAAH: true);
			string[] array = AJHLLEMEALB.IDIBFGAPEJE.EAHFEBDIEJH.Split(':');
			OPIHILGFLLJ(int.Parse(array[0]));
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IJBLDDGHOAI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComAccessListItemV2");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		OIALDDAMEEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Open");
		COJDKIHCFBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Close");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		CJNCJHJOPBM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AccessName");
		EMFBHFFAOBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Refresh");
		CHKADGJKMBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RefreshTime");
		BDBDCNCIHKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TimeLimit");
		MBKOKEAPHLB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeLimit");
		FBFBFCLIPFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dropup");
		BIPOEBGHDMA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DropIcon");
		NKLPNBDJGJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSHint");
		BIACOBLHPHP = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mHIDInputBindPage_ComAccessListItemV2");
	}

	public bool CAAONKEBELF(uint PIKKLLGDAFK, out string FMEGPAFPPMG)
	{
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = Singleton<MKEEOCNKMMM>.Instance.JGDEDKIMMOI((int)PIKKLLGDAFK);
		if (num3 != 0)
		{
			num += num3;
			num2 += (uint)Singleton<MKEEOCNKMMM>.Instance.ACHCJLMAABI(PIKKLLGDAFK);
		}
		if (Singleton<FMGKANMIAHD>.Instance.JGDEDKIMMOI(PIKKLLGDAFK, out var HIDMHKCBMGC))
		{
			num += (uint)(int)HIDMHKCBMGC;
			num2 += (uint)(int)Singleton<FMGKANMIAHD>.Instance.IOHOOJBNLDO(PIKKLLGDAFK);
		}
		int hOPNIEACGGL = 100048;
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(hOPNIEACGGL) == 1)
		{
			uint iHCHOJFOAAJ = 9u;
			KHLHEMECDPM kHLHEMECDPM = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ).NDNLKANMBJF();
			uint num4 = 70000u;
			BLHDLDCLKNG dataById = LKPKEOCIFAI.AOPFAAMIJOP.GetDataById(num4);
			string[] array = kHLHEMECDPM.AGIAEBKPEIM.Substring(0, kHLHEMECDPM.AGIAEBKPEIM.Length - 1).Split(',');
			foreach (uint item in dataById.JOFKANPGNHN)
			{
				if (item != PIKKLLGDAFK)
				{
					continue;
				}
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					uint iHCHOJFOAAJ2 = uint.Parse(array2[i].Split(':')[0]);
					uint num5 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
					KDPAGOKLCAH kDPAGOKLCAH = Singleton<AccountNetCmdHandler>.Instance.BMCMJCACAKM(iHCHOJFOAAJ2);
					if (kDPAGOKLCAH != null && kDPAGOKLCAH.CDBNNOBMGMK > num5)
					{
						num += dataById.MFBIJCHNECN;
						num2 += (uint)(int)Singleton<FMGKANMIAHD>.Instance.ILDJNFAHIEI(PIKKLLGDAFK, num4);
					}
				}
			}
		}
		FMEGPAFPPMG = ((num2 != 0) ? "Icon_Dropup" : "Icon_Dropup_Grey");
		if (num == 0)
		{
			return HIDMHKCBMGC > 0;
		}
		return true;
	}

	[CompilerGenerated]
	private void GFDPBNLGFLE(HIDInputActionBinding PEGKPGKABMP)
	{
		IJBLDDGHOAI?.onClick?.Invoke();
	}

	private void LDGJOONFPNA()
	{
		KKEHPMPJPGB(JMIBAFKJDJF: false);
	}

	public void OPIHILGFLLJ(int JJBPJAPNEKF)
	{
		JIPGEIIMFKB dataById = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(JJBPJAPNEKF);
		uint num = 0u;
		if (dataById.MEEEPLDGHBJ == 1003)
		{
			num = 22u;
		}
		if (dataById.MEEEPLDGHBJ == 1004)
		{
			num = 21u;
		}
		if (dataById.MEEEPLDGHBJ == 1005)
		{
			num = 20u;
		}
		if (dataById.MEEEPLDGHBJ == 1013)
		{
			num = 31u;
		}
		if (dataById.MEEEPLDGHBJ == 1014)
		{
			num = 32u;
		}
		if (num != 0)
		{
			if (CAAONKEBELF(num, out var FMEGPAFPPMG))
			{
				FBFBFCLIPFF.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (BIPOEBGHDMA != null)
				{
					BIPOEBGHDMA.sprite = APCFNMEIDEM.ACHCGHOFJCD(FMEGPAFPPMG);
				}
			}
			else
			{
				FBFBFCLIPFF.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		else
		{
			FBFBFCLIPFF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public NPKBCGIDHLG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(IJBLDDGHOAI).onClick = MNOHMIDNMOJ;
		KKEHPMPJPGB(JMIBAFKJDJF: false);
	}

	public void NHGANGHNBGP()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, (HIDInputActionBinding PEGKPGKABMP) =>
			{
				IJBLDDGHOAI?.onClick?.Invoke();
			});
			if ((bool)IJBLDDGHOAI && !ABBCPLJIBEG)
			{
				ABBCPLJIBEG = true;
				IJBLDDGHOAI.KNAIEHMMJBM.AddListener(DEFFNCNPFEJ);
				IJBLDDGHOAI.JMEGNLBOCJG.AddListener(LDGJOONFPNA);
			}
			KKEHPMPJPGB(JMIBAFKJDJF: false);
		}
	}

	public void KHICNFFGEAK()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			EBPOFLJGDIC.MBCEAGGPGOL(IJBLDDGHOAI.transform);
			if ((bool)IJBLDDGHOAI && ABBCPLJIBEG)
			{
				ABBCPLJIBEG = false;
				IJBLDDGHOAI.KNAIEHMMJBM.RemoveListener(DEFFNCNPFEJ);
				IJBLDDGHOAI.JMEGNLBOCJG.RemoveListener(LDGJOONFPNA);
			}
			KKEHPMPJPGB(JMIBAFKJDJF: false);
		}
	}

	public void MOBOAFFKKIN(object BLBAOLKJKLI)
	{
		GHCOJCPIIPL = BLBAOLKJKLI;
	}

	private void KKEHPMPJPGB(bool JMIBAFKJDJF)
	{
		if (JMIBAFKJDJF)
		{
			BIACOBLHPHP?.JHPBPHNNDNB();
		}
		else
		{
			BIACOBLHPHP?.ILLIIPANEOH();
		}
	}

	public void MHEEICBDOEE()
	{
		KHICNFFGEAK();
		GHCOJCPIIPL = null;
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void MNOHMIDNMOJ(GameObject PJIBLJBPEAO)
	{
		if (AJHLLEMEALB.LBMGENDDBAI != null)
		{
			AJHLLEMEALB.LBMGENDDBAI();
			return;
		}
		if (AJHLLEMEALB.FDNGKGCIFJB != null)
		{
			PMHNEKNEIIC.AOHHKJIGLMJ(AJHLLEMEALB.FDNGKGCIFJB);
			return;
		}
		if (AJHLLEMEALB.MMNGDJMEOIC)
		{
			PMFKKOLKOEO.LEAPIPKKACH dMLAAAJAFLL = new PMFKKOLKOEO.LEAPIPKKACH(1u, 13u, AJHLLEMEALB.MONHIAFDPBF.MLJBDOFEPOG.LCHEENAAGGA);
			Singleton<OILGONAIODM>.Instance.IMMHCFCPLEN(dMLAAAJAFLL);
			MNFAIDGAPKG.CIFHNBGDJJJ cIFHNBGDJJJ = new MNFAIDGAPKG.CIFHNBGDJJJ(AJHLLEMEALB.MONHIAFDPBF, 0L, null, PIENLHHAGHK: true);
			if (AJHLLEMEALB.MONHIAFDPBF.GENMNOEKGOE())
			{
				cIFHNBGDJJJ.NIFGFLBFFHI = AJHLLEMEALB.MONHIAFDPBF.POBHPAHBBIA();
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, cIFHNBGDJJJ);
		}
		if (AJHLLEMEALB.IDIBFGAPEJE == null || !AJHLLEMEALB.IDIBFGAPEJE.MJAMDLBELGC || AJHLLEMEALB.IDIBFGAPEJE.EAHFEBDIEJH == null)
		{
			return;
		}
		if (IOACOOONPAD)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903334));
		}
		else if (HHKKAAHIDGP != 0)
		{
			JIPGEIIMFKB dataById = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(int.Parse(AJHLLEMEALB.IDIBFGAPEJE.EAHFEBDIEJH));
			string fCMKJABEDAA = "";
			if (HHKKAAHIDGP == -1)
			{
				fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.KNMNMJJOFFF), HOMJKCMHFCE.OEFJKLGKDEC(103054));
			}
			else if (HHKKAAHIDGP > 0)
			{
				fCMKJABEDAA = MHCKECCEIAH.HIGIFJNJEGD(LKPKEOCIFAI.KLJENOKHPAH.GetDataById(HHKKAAHIDGP));
			}
			else if (HHKKAAHIDGP == -2)
			{
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(193012);
			}
			else if (HHKKAAHIDGP == -3)
			{
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(150001);
			}
			PDOCNHDPILG.DLPJCGHFIBL(fCMKJABEDAA);
		}
		else if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			string[] array = AJHLLEMEALB.IDIBFGAPEJE.EAHFEBDIEJH.Split(':');
			Singleton<MessageSystemEx>.Instance.SendMessage(1093u, null);
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(int.Parse(array[0]), NKMHJCKPONM: false, null, null, null, null, GHCOJCPIIPL);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComItemDetailsPanelV2);
		}
	}

	private void DEFFNCNPFEJ()
	{
		KKEHPMPJPGB(JMIBAFKJDJF: true);
	}
}
