using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FDIAMBCNNBD
{
	private BNCAOIBMLMO.JIEGCODFJCK FIEAFCGBLIE;

	private uint JDELLKJPCJH;

	private bool BJPKAKADIDC;

	private int COACHGFPJNP;

	private Action<int> DIKAJLMNINI;

	private static readonly int AEKKIFDNCHB = Animator.StringToHash("Locked");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private Text MNPGFBDPMJC;

	private Text DAHMOOJFHIJ;

	private GFButton FFMKONOGMHJ;

	private Image JOHIBGPDAMP;

	private Animator IIELBLPBLKC;

	private RectTransform MKLLFHOCHEB;

	private RectTransform ECLICBCMDPP;

	public void MAIFJPCNBGP()
	{
		HDNOCBKKKCH.EJIOKCJNFOL(JMIBAFKJDJF: false);
		if (FIEAFCGBLIE.JBMMCODIEGF == null || !Singleton<BNCAOIBMLMO>.Instance.FCECHNHOKHL(JDELLKJPCJH, FIEAFCGBLIE.GLMHFKJLMDP).Item1)
		{
			return;
		}
		for (int i = 0; i < FIEAFCGBLIE.JBMMCODIEGF.Count; i++)
		{
			uint jBMMCODIEGF = FIEAFCGBLIE.JBMMCODIEGF.get_Item(i);
			if (Singleton<BNCAOIBMLMO>.Instance.DBPHNOBGOEE(JDELLKJPCJH, jBMMCODIEGF) && !Singleton<BNCAOIBMLMO>.Instance.OFKEPFDBLNP(JDELLKJPCJH, jBMMCODIEGF) && BNCAOIBMLMO.NCALNEMIPMI(JDELLKJPCJH, jBMMCODIEGF) == 0)
			{
				HDNOCBKKKCH.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
		}
		for (int j = 0; j < FIEAFCGBLIE.JBMMCODIEGF.Count; j++)
		{
			uint jBMMCODIEGF2 = FIEAFCGBLIE.JBMMCODIEGF.get_Item(j);
			if (Singleton<BNCAOIBMLMO>.Instance.OFKEPFDBLNP(JDELLKJPCJH, jBMMCODIEGF2) && !Singleton<BNCAOIBMLMO>.Instance.PFGLEFBBEPG(JDELLKJPCJH, jBMMCODIEGF2))
			{
				HDNOCBKKKCH.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
		}
	}

	public void DAICJNFOHJJ()
	{
		ECLICBCMDPP.EJIOKCJNFOL(JMIBAFKJDJF: false);
		(bool, long) tuple = Singleton<BNCAOIBMLMO>.Instance.FCECHNHOKHL(JDELLKJPCJH, FIEAFCGBLIE.GLMHFKJLMDP);
		bool item = tuple.Item1;
		long item2 = tuple.Item2;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (!item)
		{
			string text = HOMJKCMHFCE.OEFJKLGKDEC(260019, NJLJGIPKOMP.DPNHHMCGAOC(num + item2));
			if (item2 == 0L)
			{
				text = HOMJKCMHFCE.OEFJKLGKDEC(802710);
			}
			DAHMOOJFHIJ.text = text;
			IIELBLPBLKC.SetBool(AEKKIFDNCHB, value: false);
			return;
		}
		IIELBLPBLKC.SetBool(AEKKIFDNCHB, value: true);
		bool flag = true;
		for (int i = 0; i < FIEAFCGBLIE.JBMMCODIEGF.Count; i++)
		{
			uint jBMMCODIEGF = FIEAFCGBLIE.JBMMCODIEGF.get_Item(i);
			if (!Singleton<BNCAOIBMLMO>.Instance.PFGLEFBBEPG(JDELLKJPCJH, jBMMCODIEGF))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			ECLICBCMDPP.EJIOKCJNFOL(JMIBAFKJDJF: true);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MNPGFBDPMJC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chr");
		DAHMOOJFHIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name1");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		JOHIBGPDAMP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrHead");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
		ECLICBCMDPP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recived");
	}

	public void GHFBIPNAGJM(bool NMBFAHLNFFF)
	{
		FFMKONOGMHJ.interactable = NMBFAHLNFFF;
	}

	public void LKOLLIOIEBI()
	{
		var (flag, num) = Singleton<BNCAOIBMLMO>.Instance.FCECHNHOKHL(JDELLKJPCJH, FIEAFCGBLIE.GLMHFKJLMDP);
		if (!flag && num != 0L)
		{
			uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			string text = HOMJKCMHFCE.OEFJKLGKDEC(260019, NJLJGIPKOMP.DPNHHMCGAOC(num2 + num));
			DAHMOOJFHIJ.text = text;
		}
	}

	[CompilerGenerated]
	private void IIAKIKCFKMP(GameObject PJIBLJBPEAO)
	{
		DIKAJLMNINI?.Invoke(COACHGFPJNP);
	}

	public FDIAMBCNNBD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void PPLLHILLAJP()
	{
		if (FIEAFCGBLIE.JBMMCODIEGF == null || FIEAFCGBLIE.JBMMCODIEGF.Count == 0)
		{
			return;
		}
		DPMDPKJJOIC dataById = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(FIEAFCGBLIE.JBMMCODIEGF.get_Item(FIEAFCGBLIE.JBMMCODIEGF.Count - 1));
		foreach (uint item in FIEAFCGBLIE.JBMMCODIEGF)
		{
			if (!Singleton<BNCAOIBMLMO>.Instance.OFKEPFDBLNP(JDELLKJPCJH, item))
			{
				dataById = LKPKEOCIFAI.OKJEICMMHNM.GetDataById(item);
				break;
			}
		}
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.OMPKIALFHKL);
		JOHIBGPDAMP.sprite = APCFNMEIDEM.MGDHICNJGFG(dataById2.FKDGELDHGHP);
		DCLHIBHKHKB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		DAHMOOJFHIJ.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		if (!Singleton<BNCAOIBMLMO>.Instance.DBPHNOBGOEE(JDELLKJPCJH, dataById.BJHIGAPDGBP))
		{
			MNPGFBDPMJC.text = HOMJKCMHFCE.OEFJKLGKDEC(802707);
		}
		else if (dataById.JPLNIBLBCOI.EFBNCCHMFCE.Length > 7)
		{
			string text = dataById.JPLNIBLBCOI.EFBNCCHMFCE.Substring(0, 7);
			MNPGFBDPMJC.text = text + "...";
		}
		else
		{
			MNPGFBDPMJC.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.JPLNIBLBCOI);
		}
	}

	public void PKBKGFGNFBL(BNCAOIBMLMO.JIEGCODFJCK PDPNJFDEKGE, bool HPACDJGFHPC, uint JDOAEINPJFL, Action<int> PLCGFDNJJPI, int JFDBEBMJNEE)
	{
		FIEAFCGBLIE = PDPNJFDEKGE;
		BJPKAKADIDC = HPACDJGFHPC;
		JDELLKJPCJH = JDOAEINPJFL;
		COACHGFPJNP = JFDBEBMJNEE;
		DIKAJLMNINI = PLCGFDNJJPI;
		PPLLHILLAJP();
		MAIFJPCNBGP();
		DAICJNFOHJJ();
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DIKAJLMNINI?.Invoke(COACHGFPJNP);
		};
	}
}
