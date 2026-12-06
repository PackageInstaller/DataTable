using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GFALDNMCFOL
{
	private MFPBCEEADJK JPCDKDEOKMG;

	private int JFDBEBMJNEE;

	private IPJEBGDPLAL BHFGMBLMAEE;

	private Action<uint, uint, int> LEHCDOMIJKO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ABFJBFIIGFE;

	private RectTransform MAMDEAANJID;

	private RectTransform PCCKGMKFIFD;

	private Text PJOOPJLKHHJ;

	private Text MDFEKKDOKCN;

	private Text EHMNJHLPHFP;

	private Text LDIMAGLOLCN;

	private GFButton FFMKONOGMHJ;

	private Image FOBCCEGPHCE;

	private Image GCLAMIDCKEG;

	private RectTransform CGKOAIFALPC;

	private RectTransform OEFCOEKLHDI;

	private RectTransform HIKGKINGCHD;

	private Text KLHPLJKOFMF;

	private Text OCDMEKAODLH;

	private RectTransform HDNOCBKKKCH;

	private Text NKFLLBODAHL;

	private GFButton DILCLGDGLPF;

	private Text LLAAMKMDIEP;

	private Image MODEGPBFIEM;

	private void ELJEJGBLLNI()
	{
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(JPCDKDEOKMG.AKJFLNJEBCF);
		ABFJBFIIGFE.gameObject.JMHGAPHAOEO(!flag);
		PCCKGMKFIFD.gameObject.JMHGAPHAOEO(flag);
		if (!flag)
		{
			PJOOPJLKHHJ.text = JPCDKDEOKMG.EAFMFBELFEA.EFBNCCHMFCE;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject BPNAMLNEDMJ)
	{
		LEHCDOMIJKO?.Invoke(JPCDKDEOKMG.IHCHOJFOAAJ, JPCDKDEOKMG.AKJFLNJEBCF, JFDBEBMJNEE);
	}

	[CompilerGenerated]
	private void EEPJIFJEEFL(GameObject BPNAMLNEDMJ)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDropUpDialog, new HAFHJLGFFCN
		{
			JOFKANPGNHN = JPCDKDEOKMG.IHCHOJFOAAJ
		});
	}

	private void IKFELELHHEO()
	{
		int num = HNPDKPBBNJF.PKJPHFKJKFG(IPJEBGDPLAL.DutyStage);
		if (JPCDKDEOKMG.IHCHOJFOAAJ != 22 && JPCDKDEOKMG.IHCHOJFOAAJ != num)
		{
			return;
		}
		Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ((uint)EAOCDGOHLLM.PlanFunctionSimDailyopen.GetHashCode(), (int FBALCCPOKGO) =>
		{
			HIKGKINGCHD.gameObject.JMHGAPHAOEO(Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(JPCDKDEOKMG.AKJFLNJEBCF));
			RepeatedField<uint> repeatedField = Singleton<KILGDGPEMBF>.Instance.EDCBMGDOMME.JJJJFNFNCAI;
			RepeatedField<uint> repeatedField2 = JPCDKDEOKMG.FBCOBKDKNDG;
			for (int i = 0; i < repeatedField2.Count; i++)
			{
				for (int j = 0; j < repeatedField.Count; j++)
				{
					if (repeatedField2[i] == repeatedField[j])
					{
						HIKGKINGCHD.GetChild(i).Find("Off").gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
						HIKGKINGCHD.GetChild(i).Find("On").gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
						break;
					}
					HIKGKINGCHD.GetChild(i).Find("Off").gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
					HIKGKINGCHD.GetChild(i).Find("On").gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				}
			}
		});
	}

	internal void PKBKGFGNFBL(MFPBCEEADJK DMLAAAJAFLL, int JFDBEBMJNEE)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		BHFGMBLMAEE = (IPJEBGDPLAL)DMLAAAJAFLL.IHCHOJFOAAJ;
		LDIMAGLOLCN.text = ECEFHFBDCPF(DMLAAAJAFLL);
		EHMNJHLPHFP.text = DMLAAAJAFLL.PJGLDKEOBNI.EFBNCCHMFCE;
		FOBCCEGPHCE.sprite = APCFNMEIDEM.JHNAGPKCIKA(DMLAAAJAFLL.HOLIGFLIEDK);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.JHNAGPKCIKA(DMLAAAJAFLL.HJANMMINPGN);
		ELJEJGBLLNI();
		IJKOPKLMCCO();
		IKFELELHHEO();
		DKCKKKAJNDN();
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(FIHBBJAHPIM());
		if (JPCDKDEOKMG.IHCHOJFOAAJ == 26)
		{
			HDNOCBKKKCH.gameObject.JMHGAPHAOEO(Singleton<KILGDGPEMBF>.Instance.ANIMFDKLFLF() || Singleton<KILGDGPEMBF>.Instance.HCFDCLNFDFI() || Singleton<KILGDGPEMBF>.Instance.GPGELEJNFHM() || Singleton<KILGDGPEMBF>.Instance.PDGBNAGGECM());
		}
		else if (JPCDKDEOKMG.IHCHOJFOAAJ == 30)
		{
			if ((int)Singleton<IPEDFCLPJCD>.Instance.LJNDBIKCIFK <= 0)
			{
				EHMNJHLPHFP.text = HOMJKCMHFCE.OEFJKLGKDEC(150001);
				HDNOCBKKKCH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			else
			{
				string arg = Singleton<IPEDFCLPJCD>.Instance.MMIOPELJKIA(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), Singleton<IPEDFCLPJCD>.Instance.OKJCFKMOBAJ);
				EHMNJHLPHFP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103129), arg);
				HDNOCBKKKCH.gameObject.JMHGAPHAOEO(Singleton<IPEDFCLPJCD>.Instance.AMDDGFJPBCD() != 0);
			}
		}
		else if (JPCDKDEOKMG.IHCHOJFOAAJ == 25)
		{
			bool eCACABAAFDJ = Singleton<HNKJJLDNLFI>.Instance.NJDMPAIDLJC() || Singleton<LMKIDGKIIJK>.Instance.NJDMPAIDLJC();
			HDNOCBKKKCH.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
			NKFLLBODAHL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			NKFLLBODAHL.text = Singleton<HNKJJLDNLFI>.Instance.LNNAIBKJDME();
			int num = (int)Singleton<HNKJJLDNLFI>.Instance.MGMFHBALOHL();
			if (LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(num).MOCPBJJIDNB == 1)
			{
				int num2 = Singleton<HNKJJLDNLFI>.Instance.EOHADGLFNDF();
				if (num2 > 0)
				{
					string arg2 = NJLJGIPKOMP.GALPPFGJDPA(num2);
					EHMNJHLPHFP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103130), arg2);
				}
			}
			if (Singleton<LMKIDGKIIJK>.Instance.EKFAAIENOBO())
			{
				uint num3 = Singleton<LMKIDGKIIJK>.Instance.OPCKGEOCIDD();
				int num4 = 0;
				FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num3, ignoreEmpty: true);
				if (dataById != null)
				{
					num4 = (int)dataById.DPNEGCDHJHI;
				}
				string arg3 = NJLJGIPKOMP.DPNHHMCGAOC(num4);
				EHMNJHLPHFP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(560001), arg3);
			}
		}
		else if (JPCDKDEOKMG.IHCHOJFOAAJ == IPJEBGDPLAL.DifficultStage.GetHashCode())
		{
			bool flag = false;
			List<AMHABFANAKA> list = HOMJKCMHFCE.JCHDCDNMEND();
			bool flag2 = Singleton<ANLAMDLLMCM>.Instance.HNBBJMBNEAE();
			for (int i = 0; i < list.Count; i++)
			{
				uint num5 = list.get_Item(i).IHCHOJFOAAJ;
				flag = flag || Singleton<ANLAMDLLMCM>.Instance.IFFCBAACGOF(num5) != 0 || Singleton<KILGDGPEMBF>.Instance.PMNKEIMHDFI(num5) || Singleton<ANLAMDLLMCM>.Instance.DAKEIJFBBBD(num5);
			}
			HDNOCBKKKCH.gameObject.JMHGAPHAOEO(flag || !flag2);
		}
		else if (BHFGMBLMAEE == IPJEBGDPLAL.WeeklyStage)
		{
			HOLDFJCGOMP hOLDFJCGOMP = Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG();
			if (hOLDFJCGOMP != null)
			{
				int num6 = (int)hOLDFJCGOMP.MGILIJKDDPP();
				string arg4 = NJLJGIPKOMP.GALPPFGJDPA(num6);
				if (num6 > 0)
				{
					EHMNJHLPHFP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103130), arg4);
				}
				else
				{
					EHMNJHLPHFP.text = $"{NJLJGIPKOMP.GALPPFGJDPA(hOLDFJCGOMP.ENOCMJGKHGL())}{HOMJKCMHFCE.OEFJKLGKDEC(180168)}";
				}
				bool flag3 = hOLDFJCGOMP.PDACHFLOANE || hOLDFJCGOMP.CMBPCPIGDOH();
				NKFLLBODAHL.gameObject.JMHGAPHAOEO(flag3);
				if (flag3)
				{
					NKFLLBODAHL.text = HOMJKCMHFCE.OEFJKLGKDEC(108155);
				}
			}
		}
		else if (BHFGMBLMAEE == IPJEBGDPLAL.ExpandStage)
		{
			JDENBPILABA jDENBPILABA = Singleton<KILGDGPEMBF>.Instance.EEACBDHKFNO();
			uint num7 = 0u;
			if (jDENBPILABA != null)
			{
				num7 = jDENBPILABA.PFINJNBFBFG;
			}
			int num8 = 0;
			FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num7, ignoreEmpty: true);
			if (dataById2 != null)
			{
				num8 = (int)dataById2.DPNEGCDHJHI;
			}
			string arg5 = NJLJGIPKOMP.DPNHHMCGAOC(num8);
			EHMNJHLPHFP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310019), arg5);
			bool flag4 = Singleton<KILGDGPEMBF>.Instance.OAOMEHOOOPF() != 0 || Singleton<KILGDGPEMBF>.Instance.IEIIONMPAGP() != 0;
			bool flag5 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(JPCDKDEOKMG.AKJFLNJEBCF);
			HDNOCBKKKCH.gameObject.JMHGAPHAOEO(flag4 & flag5);
		}
	}

	private void IJKOPKLMCCO()
	{
	}

	[CompilerGenerated]
	private void NFAGBNNFPAF(int FBALCCPOKGO)
	{
		HIKGKINGCHD.gameObject.JMHGAPHAOEO(Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(JPCDKDEOKMG.AKJFLNJEBCF));
		RepeatedField<uint> repeatedField = Singleton<KILGDGPEMBF>.Instance.EDCBMGDOMME.JJJJFNFNCAI;
		RepeatedField<uint> repeatedField2 = JPCDKDEOKMG.FBCOBKDKNDG;
		for (int i = 0; i < repeatedField2.Count; i++)
		{
			for (int j = 0; j < repeatedField.Count; j++)
			{
				if (repeatedField2[i] == repeatedField[j])
				{
					HIKGKINGCHD.GetChild(i).Find("Off").gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
					HIKGKINGCHD.GetChild(i).Find("On").gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
					break;
				}
				HIKGKINGCHD.GetChild(i).Find("Off").gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				HIKGKINGCHD.GetChild(i).Find("On").gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private string ECEFHFBDCPF(MFPBCEEADJK DMLAAAJAFLL)
	{
		if (BHFGMBLMAEE == IPJEBGDPLAL.WeeklyStage)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(900026);
		}
		return DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
	}

	internal void BIAOPJMJOEO(Action<uint, uint, int> AGPMFBONJIE)
	{
		LEHCDOMIJKO = AGPMFBONJIE;
	}

	public GFALDNMCFOL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			LEHCDOMIJKO?.Invoke(JPCDKDEOKMG.IHCHOJFOAAJ, JPCDKDEOKMG.AKJFLNJEBCF, JFDBEBMJNEE);
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ABFJBFIIGFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLocked");
		MAMDEAANJID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpClose");
		PCCKGMKFIFD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpOpen");
		PJOOPJLKHHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Locked");
		MDFEKKDOKCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Close");
		EHMNJHLPHFP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Open");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		CGKOAIFALPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpExtraReward");
		OEFCOEKLHDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTimes");
		HIKGKINGCHD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDuty");
		KLHPLJKOFMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpExtraReward");
		OCDMEKAODLH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpTimes");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		NKFLLBODAHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleName");
		DILCLGDGLPF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpDropup");
		LLAAMKMDIEP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DropupTimes");
		MODEGPBFIEM = EBPOFLJGDIC.GMBACJEEACH<Image>("mText_DropupIcon");
	}

	private bool FIHBBJAHPIM()
	{
		if (BHFGMBLMAEE == IPJEBGDPLAL.WeeklyStage)
		{
			return Singleton<KILGDGPEMBF>.Instance.OFODEDLMNFH();
		}
		return false;
	}

	private void DKCKKKAJNDN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DILCLGDGLPF).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDropUpDialog, new HAFHJLGFFCN
			{
				JOFKANPGNHN = JPCDKDEOKMG.IHCHOJFOAAJ
			});
		};
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = Singleton<MKEEOCNKMMM>.Instance.JGDEDKIMMOI((int)JPCDKDEOKMG.IHCHOJFOAAJ);
		if (num3 != 0)
		{
			num += num3;
			num2 += (uint)Singleton<MKEEOCNKMMM>.Instance.ACHCJLMAABI(JPCDKDEOKMG.IHCHOJFOAAJ);
		}
		bool flag = Singleton<FMGKANMIAHD>.Instance.JGDEDKIMMOI(JPCDKDEOKMG.IHCHOJFOAAJ, out var HIDMHKCBMGC);
		if (flag)
		{
			num += (uint)(int)HIDMHKCBMGC;
			num2 += (uint)(int)Singleton<FMGKANMIAHD>.Instance.IOHOOJBNLDO(JPCDKDEOKMG.IHCHOJFOAAJ);
		}
		bool flag2 = Singleton<FMGKANMIAHD>.Instance.CCCLMOHJMAK(JPCDKDEOKMG.IHCHOJFOAAJ);
		DILCLGDGLPF.gameObject.JMHGAPHAOEO((num != 0) | flag);
		LLAAMKMDIEP.text = num2 + "/" + num;
		string cLPIBAHMDDP = (((num2 != 0) | flag2) ? "Icon_DropupL" : "Icon_Dropup_GreyL");
		MODEGPBFIEM.sprite = APCFNMEIDEM.ACHCGHOFJCD(cLPIBAHMDDP);
	}
}
