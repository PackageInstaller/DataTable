using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ONFNGGELFAE
{
	private CANGFAFCLFG FIBLPNDOBLK;

	private int JFDBEBMJNEE;

	private int HDMKLIHONJN;

	private Action KIPECMAAOED;

	private List<MJHJCPICCOD> CPFJIIBIPEJ = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BMIBOPANLAG;

	private Button NMLEDDFACCG;

	private RectTransform MMCHBCCBLJP;

	private RectTransform GMJGMENDLDL;

	private ScrollListChild CGFFAJGAFAK;

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		if (CPFJIIBIPEJ != null)
		{
			for (int i = 0; i < CPFJIIBIPEJ.Count; i++)
			{
				CPFJIIBIPEJ.get_Item(i)?.MHEEICBDOEE();
			}
			CPFJIIBIPEJ.Clear();
		}
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, CANGFAFCLFG FIBLPNDOBLK, int HDMKLIHONJN, Action KIPECMAAOED)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		this.FIBLPNDOBLK = FIBLPNDOBLK;
		this.HDMKLIHONJN = HDMKLIHONJN;
		this.KIPECMAAOED = KIPECMAAOED;
		OOBMAFNFHCM();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void MJOIPNPBIKH(GameObject PJIBLJBPEAO)
	{
		Singleton<MGPGAIFINMN>.Instance.KAKCJILEFJA(new uint[1] { FIBLPNDOBLK.BJHIGAPDGBP }, IKCMKAFOPIP);
	}

	public void OOBMAFNFHCM()
	{
		if (CPFJIIBIPEJ == null)
		{
			CPFJIIBIPEJ = new List<MJHJCPICCOD>();
		}
		for (int i = 0; i < CPFJIIBIPEJ.Count; i++)
		{
			CPFJIIBIPEJ.get_Item(i)?.MHEEICBDOEE();
		}
		CPFJIIBIPEJ.Clear();
		List<Tuple<uint, uint>> list = new List<Tuple<uint, uint>>();
		foreach (KeyValuePair<uint, uint> item in FIBLPNDOBLK.EMPMEEGDDMO)
		{
			list.Add(Tuple.Create(item.Key, item.Value));
		}
		list.Sort((Tuple<uint, uint> a, Tuple<uint, uint> b) => b.Item1.CompareTo(a.Item1));
		foreach (Tuple<uint, uint> item2 in list)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(CGFFAJGAFAK.transform, OCGOGGDCOFE: true);
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(item2.Item1);
			mJHJCPICCOD.AGBIEHDPONB(oEDJAIAEONJ, (int)item2.Item2, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			mJHJCPICCOD.HOODHEPCCMM.transform.SetAsFirstSibling();
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(mJHJCPICCOD.HOODHEPCCMM.gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
			CPFJIIBIPEJ.Add(mJHJCPICCOD);
		}
		HNPDKPBBNJF.BOCNBCKMHOI(NMLEDDFACCG.gameObject, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(MMCHBCCBLJP.gameObject, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(GMJGMENDLDL.gameObject, ECACABAAFDJ: false);
		if (HDMKLIHONJN >= FIBLPNDOBLK.DNKINNAGKKE)
		{
			if (Singleton<MGPGAIFINMN>.Instance.KFGPGBIBILG(FIBLPNDOBLK.BJHIGAPDGBP))
			{
				HNPDKPBBNJF.BOCNBCKMHOI(GMJGMENDLDL.gameObject, ECACABAAFDJ: true);
			}
			else
			{
				HNPDKPBBNJF.BOCNBCKMHOI(NMLEDDFACCG.gameObject, ECACABAAFDJ: true);
			}
		}
		else
		{
			HNPDKPBBNJF.BOCNBCKMHOI(MMCHBCCBLJP.gameObject, ECACABAAFDJ: true);
		}
		BMIBOPANLAG.text = FIBLPNDOBLK.DNKINNAGKKE.ToString();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BMIBOPANLAG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PointNum");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		MMCHBCCBLJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinished");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		CGFFAJGAFAK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollIItem_Atom");
	}

	private void IKCMKAFOPIP(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			OOBMAFNFHCM();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			KIPECMAAOED?.Invoke();
		}
	}

	public ONFNGGELFAE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = MJOIPNPBIKH;
	}
}
