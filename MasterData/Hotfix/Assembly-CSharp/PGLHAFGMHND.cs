using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PGLHAFGMHND : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	private bool LBILIMEHOBG = true;

	private bool CJGIMJDDJJN;

	private uint LPMPFIIMOEI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Button MFOACPGPPMN;

	private ScrollListChild FAALMOIFKAC;

	private UICountdown AEAEMNGPIFA;

	private Text GCCECLGBNNO;

	private Text DOAJLEEHMAH;

	private RectTransform HFGHFMJGDEH;

	private Text KCDGAIEEALN;

	private Text KEKJKPILAFG;

	private RectTransform FADLIAOMDFA;

	private RectTransform NDKDJMEBOGA;

	private RectTransform KBGIIBCIKNJ;

	private RectTransform DLKGNKNFGEA;

	private RectTransform MAPPPADFFEB;

	private Text ALJFHHGLFLC;

	[CompilerGenerated]
	private void BJGBJAGJKML(GameObject BPHHALPPCME)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<EFEPLNMFCBB>.Instance.CDBCDEGKCPF(FNGJOOCFPDL);
		}
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
		OJEBPCEDGBL();
		CKPBDEODGMA();
		LHGDKOOMNDO();
	}

	private void CKPBDEODGMA()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num - LPMPFIIMOEI <= 5)
		{
			return;
		}
		LPMPFIIMOEI = num;
		Singleton<EFEPLNMFCBB>.Instance.EMEODMBMCJI(FNGJOOCFPDL);
		Singleton<EFEPLNMFCBB>.Instance.ELBKOLLNKKJ(FNGJOOCFPDL);
		Singleton<EFEPLNMFCBB>.Instance.DKCMOIBPACN(FNGJOOCFPDL, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001 && !CJGIMJDDJJN)
			{
				BLNADMDHGNK();
			}
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		GCCECLGBNNO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTip");
		DOAJLEEHMAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDes");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		KCDGAIEEALN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank");
		KEKJKPILAFG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Layer");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		KBGIIBCIKNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Appearance");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		MAPPPADFFEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Challenge");
		ALJFHHGLFLC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SettleTime");
	}

	private void LHGDKOOMNDO()
	{
		bool flag = Singleton<EFEPLNMFCBB>.Instance.ONEJMEOFALM(FNGJOOCFPDL);
		MAPPPADFFEB.EJIOKCJNFOL(flag);
		DLKGNKNFGEA.EJIOKCJNFOL(!flag);
		if (flag)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(Singleton<EFEPLNMFCBB>.Instance.OFAKLLKGLGI(FNGJOOCFPDL));
			ALJFHHGLFLC.text = dateTime.ToString("yyyy.MM.dd");
		}
	}

	public override void LKOLLIOIEBI()
	{
		if (LBILIMEHOBG)
		{
			Singleton<EFEPLNMFCBB>.Instance.LIBDKJANGHH = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			LBILIMEHOBG = false;
		}
		Singleton<EFEPLNMFCBB>.Instance.GPAMHOCGJKH(FNGJOOCFPDL);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private bool KEAPLLCELEG()
	{
		if (!Singleton<EFEPLNMFCBB>.Instance.ONEJMEOFALM(FNGJOOCFPDL))
		{
			return false;
		}
		uint num = EFEPLNMFCBB.BPCACCFGHPH(FNGJOOCFPDL);
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num == 0)
		{
			return false;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.BOCAGANMBAI(num, num2, 5) <= 0)
		{
			return false;
		}
		KBGIIBCIKNJ.EJIOKCJNFOL(JMIBAFKJDJF: true);
		return true;
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CJGIMJDDJJN = true;
	}

	private bool GCBLNJEMMJL()
	{
		if (!Singleton<EFEPLNMFCBB>.Instance.ONEJMEOFALM(FNGJOOCFPDL))
		{
			return false;
		}
		Transform transform = MFOACPGPPMN.transform.Find("Root/Trans_RedPoint");
		if ((object)transform != null)
		{
			transform.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		if (Singleton<EFEPLNMFCBB>.Instance.MKBJBKLBODP(FNGJOOCFPDL) == 0)
		{
			return false;
		}
		NDKDJMEBOGA.EJIOKCJNFOL(JMIBAFKJDJF: true);
		if ((object)transform != null)
		{
			transform.EJIOKCJNFOL(JMIBAFKJDJF: true);
		}
		if (transform != null && transform.childCount == 0)
		{
			transform.GetComponent<ScrollListChild>().GHHMGPGKEBD();
		}
		return true;
	}

	private bool KDBNHBHFGIE()
	{
		if (!Singleton<EFEPLNMFCBB>.Instance.ONEJMEOFALM(FNGJOOCFPDL))
		{
			return false;
		}
		Transform transform = MFOACPGPPMN.transform.Find("Root/Trans_RedPoint");
		if ((object)transform != null)
		{
			transform.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		if (Singleton<EFEPLNMFCBB>.Instance.PBBNFIHKLKC(FNGJOOCFPDL) != 0 || Singleton<EFEPLNMFCBB>.Instance.FEHPEEEEAPN(FNGJOOCFPDL) != 0)
		{
			FADLIAOMDFA.EJIOKCJNFOL(JMIBAFKJDJF: true);
			if ((object)transform != null)
			{
				transform.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
			if (transform != null && transform.childCount == 0)
			{
				transform.GetComponent<ScrollListChild>().GHHMGPGKEBD();
			}
			return true;
		}
		return false;
	}

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		DOAJLEEHMAH.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		BLNADMDHGNK();
		FFOIIHJFIBC();
		OKCIDFPCPOB();
	}

	public void BLNADMDHGNK()
	{
		EFEPLNMFCBB.HKHKOJCANEC hKHKOJCANEC = Singleton<EFEPLNMFCBB>.Instance.CFEBPAFDIIH(FNGJOOCFPDL);
		if (hKHKOJCANEC == null)
		{
			return;
		}
		if (hKHKOJCANEC.JHKAPJMIBFK == 0 && hKHKOJCANEC.BDCJPCCFAEL == 0)
		{
			KCDGAIEEALN.text = HOMJKCMHFCE.OEFJKLGKDEC(597007);
		}
		else if (hKHKOJCANEC.JHKAPJMIBFK != 0)
		{
			KCDGAIEEALN.text = HOMJKCMHFCE.OEFJKLGKDEC(597023, hKHKOJCANEC.JHKAPJMIBFK);
		}
		else
		{
			uint num = hKHKOJCANEC.BDCJPCCFAEL;
			if (num > 90)
			{
				num = 90u;
			}
			KCDGAIEEALN.text = HOMJKCMHFCE.OEFJKLGKDEC(597022, num);
		}
		if (hKHKOJCANEC.HIMCENGDGKE == 0)
		{
			KEKJKPILAFG.text = HOMJKCMHFCE.OEFJKLGKDEC(597009);
			return;
		}
		KEKJKPILAFG.text = HOMJKCMHFCE.OEFJKLGKDEC(597113, hKHKOJCANEC.HIMCENGDGKE);
	}

	private void OKCIDFPCPOB()
	{
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
				OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(array[i]);
				mJHJCPICCOD.GIPDDBFAEND(oEDJAIAEONJ);
				JHDGFPINPLC.Add(mJHJCPICCOD);
			}
		}
	}

	private void OJEBPCEDGBL()
	{
		NDKDJMEBOGA.EJIOKCJNFOL(JMIBAFKJDJF: false);
		FADLIAOMDFA.EJIOKCJNFOL(JMIBAFKJDJF: false);
		KBGIIBCIKNJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
		if (!KDBNHBHFGIE() && !GCBLNJEMMJL())
		{
			KEAPLLCELEG();
		}
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				Singleton<EFEPLNMFCBB>.Instance.CDBCDEGKCPF(FNGJOOCFPDL);
			}
		};
	}

	public PGLHAFGMHND(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LBILIMEHOBG = true;
	}

	[CompilerGenerated]
	private void FMAMCHCMAFN(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001 && !CJGIMJDDJJN)
		{
			BLNADMDHGNK();
		}
	}
}
