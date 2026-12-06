using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LLNMHHHFFGB
{
	public class APDIAJLGGBA
	{
		private Image OKIBCJPDNPI;

		private Text BFDBOIFOODE;

		private Text DNDDAJEEANN;

		private Image LDHNMOIDCIM;

		private Image OMBAGPOHDJN;

		private uint PLBJLNMMDCI;

		private Transform HPEHIAOAKDC;

		public void KCICKABIJBJ()
		{
			Object.Destroy(HPEHIAOAKDC.gameObject);
		}

		public APDIAJLGGBA(Transform KMJIHGABOMM, uint PLBJLNMMDCI, string HJANMMINPGN, long LKJLCHBAMMH, int FHHHHHIMABG)
		{
			HPEHIAOAKDC = KMJIHGABOMM;
			LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
			OKIBCJPDNPI = component.GMBACJEEACH<Image>("m_Icon");
			BFDBOIFOODE = component.GMBACJEEACH<Text>("m_Text");
			LDHNMOIDCIM = component.GMBACJEEACH<Image>("m_IconCompleted");
			OMBAGPOHDJN = component.GMBACJEEACH<Image>("m_ImgFail");
			DNDDAJEEANN = component.GMBACJEEACH<Text>("m_TextNotCompleted");
			if (FHHHHHIMABG == 20)
			{
				OKIBCJPDNPI.sprite = APCFNMEIDEM.PBDECEBAPDE(HJANMMINPGN);
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB == 53)
			{
				OKIBCJPDNPI.sprite = APCFNMEIDEM.LPKLHGMNCMM(HJANMMINPGN);
			}
			this.PLBJLNMMDCI = PLBJLNMMDCI;
			OMBAGPOHDJN.gameObject.SetActive(value: false);
			if (this.PLBJLNMMDCI <= LKJLCHBAMMH)
			{
				LDHNMOIDCIM.gameObject.SetActive(value: true);
				BFDBOIFOODE.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103135), this.PLBJLNMMDCI);
				DNDDAJEEANN.gameObject.SetActive(value: false);
			}
			else
			{
				DNDDAJEEANN.transform.gameObject.SetActive(value: true);
				DNDDAJEEANN.text = HOMJKCMHFCE.OEFJKLGKDEC(103150);
				LDHNMOIDCIM.gameObject.SetActive(value: false);
				BFDBOIFOODE.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103135), this.PLBJLNMMDCI);
			}
		}
	}

	private Transform KMJIHGABOMM;

	private List<APDIAJLGGBA> PMCADABCKNA;

	private int CECJHNFPEKF;

	private void GNCIBOGEPMA(uint BMCAMKHFFFA)
	{
		uint num = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI;
		long num2 = Singleton<KCNFHMGJJHM>.Instance.GNGLOGNENCG(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ);
		long lKJLCHBAMMH = (long)Mathf.Max(num, num2);
		List<NGKADABBKCO> list = global::CBJBMMNFNCJ<List<NGKADABBKCO>>.BPNNBLKPKGL();
		foreach (NGKADABBKCO item in LKPKEOCIFAI.KFOALMADJNO.GetList())
		{
			if (item.BIHLIIBIOGJ == BMCAMKHFFFA)
			{
				list.Add(item);
			}
		}
		list.Sort((NGKADABBKCO x, NGKADABBKCO y) => x.DNFOLBANAFI.CompareTo(y.DNFOLBANAFI));
		foreach (NGKADABBKCO item2 in list)
		{
			GameObject gameObject = Object.Instantiate(KMJIHGABOMM.GetComponent<ScrollListChild>().childItem.gameObject, KMJIHGABOMM);
			PMCADABCKNA.Add(new APDIAJLGGBA(gameObject.transform, item2.DNFOLBANAFI, item2.HEKAPLDLAML, lKJLCHBAMMH, CECJHNFPEKF));
		}
		global::CBJBMMNFNCJ<List<NGKADABBKCO>>.ReleaseGlobal(list);
	}

	public LLNMHHHFFGB(Transform EEICGDNBCHC, int FHHHHHIMABG)
	{
		CECJHNFPEKF = FHHHHHIMABG;
		KMJIHGABOMM = EEICGDNBCHC;
		PMCADABCKNA = new List<APDIAJLGGBA>();
		if (CECJHNFPEKF == 20)
		{
			OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ);
			if (dataById.JBHBOPPCCAK.Count != 0)
			{
				GNCIBOGEPMA(dataById.JBHBOPPCCAK[1]);
			}
		}
		else if (CECJHNFPEKF == 53 && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is IOPFGAFMMPO iOPFGAFMMPO)
		{
			KANPPIMFNGK dataById2 = LKPKEOCIFAI.KNKKICKJGDI.GetDataById(iOPFGAFMMPO.NNBEKCIJEKK);
			IKLPHMOAKIO(dataById2.NLDIEBOKMDP, iOPFGAFMMPO.NNBEKCIJEKK);
		}
	}

	private void IKLPHMOAKIO(uint IKFDAONOKLM, uint LOILGPKMJKK)
	{
		uint num = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI;
		long num2 = Singleton<KCNFHMGJJHM>.Instance.GNGLOGNENCG(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ);
		long lKJLCHBAMMH = (long)Mathf.Max(num, num2);
		List<LMGGHNEBIOA> list = global::CBJBMMNFNCJ<List<LMGGHNEBIOA>>.BPNNBLKPKGL();
		foreach (LMGGHNEBIOA item in LKPKEOCIFAI.CIMOCEBPKIC.GetList())
		{
			if (item.IJHFJNJANJL == IKFDAONOKLM)
			{
				list.Add(item);
			}
		}
		list.Sort((LMGGHNEBIOA x, LMGGHNEBIOA y) => x.DNFOLBANAFI.CompareTo(y.DNFOLBANAFI));
		foreach (LMGGHNEBIOA item2 in list)
		{
			GameObject gameObject = Object.Instantiate(KMJIHGABOMM.GetComponent<ScrollListChild>().childItem.gameObject, KMJIHGABOMM);
			IBMJMCGFLHG dataById = LKPKEOCIFAI.LJJBKBHPMKF.GetDataById(item2.HBAJGBJBAAD);
			PMCADABCKNA.Add(new APDIAJLGGBA(gameObject.transform, item2.DNFOLBANAFI, dataById.HEKAPLDLAML, lKJLCHBAMMH, CECJHNFPEKF));
		}
		global::CBJBMMNFNCJ<List<LMGGHNEBIOA>>.ReleaseGlobal(list);
	}

	public void KCICKABIJBJ()
	{
		foreach (APDIAJLGGBA item in PMCADABCKNA)
		{
			item.KCICKABIJBJ();
		}
	}

	public void Update()
	{
	}
}
