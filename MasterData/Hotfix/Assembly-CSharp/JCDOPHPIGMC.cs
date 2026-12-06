using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public abstract class JCDOPHPIGMC
{
	public struct FMMKMOHCHAA
	{
		public string LOFOELMBDBM;

		public List<string> GDCDOFLOFHB;

		public uint EOGDJKJPEKN;

		public int DBHOOKNCEJO;
	}

	protected class JHHGGCLCJFB
	{
		private JCDOPHPIGMC FJBGPEMEMHM;

		private LFCOCHEGOEO OOELLLOFDHN;

		private DHOPFLNKHNK MIOAPELLMAI;

		private bool BEEIHJPGCAF;

		private List<FMMKMOHCHAA> HHGJGKPMJKE;

		private List<int> POGDEFGHJPJ;

		public List<RectTransform> AGHBOLGMLBE;

		private Action<List<int>> FOIDDNIMHLK;

		private void HADPDPFEABJ()
		{
			bool flag = false;
			for (int i = 0; i < HHGJGKPMJKE.Count; i++)
			{
				FMMKMOHCHAA value = HHGJGKPMJKE.get_Item(i);
				int dBHOOKNCEJO = value.DBHOOKNCEJO;
				int num = MIOAPELLMAI.NEIGHNDNDKE(i) >> 1;
				if (dBHOOKNCEJO != num)
				{
					value.DBHOOKNCEJO = num;
					HHGJGKPMJKE.set_Item(i, value);
					flag = true;
				}
			}
			if (flag)
			{
				POGDEFGHJPJ.Clear();
				for (int j = 0; j < HHGJGKPMJKE.Count; j++)
				{
					POGDEFGHJPJ.Add(HHGJGKPMJKE.get_Item(j).DBHOOKNCEJO);
				}
				GFCCAJMPICO();
				FOIDDNIMHLK?.Invoke(POGDEFGHJPJ);
			}
		}

		private void OKLNPPMKNGH()
		{
			KHEFLMBFPEE();
			for (int i = 0; i < HHGJGKPMJKE.Count; i++)
			{
				FMMKMOHCHAA fMMKMOHCHAA = HHGJGKPMJKE.get_Item(i);
				MIOAPELLMAI.AFEFMOJEIME(i, fMMKMOHCHAA.DBHOOKNCEJO << 1);
			}
			MIOAPELLMAI.PGGIPMNNIKI();
		}

		public void GFCCAJMPICO()
		{
			int num = 0;
			for (int i = 0; i < HHGJGKPMJKE.Count; i++)
			{
				FMMKMOHCHAA fMMKMOHCHAA = HHGJGKPMJKE.get_Item(i);
				if (fMMKMOHCHAA.DBHOOKNCEJO <= 0)
				{
					continue;
				}
				for (int j = 0; j < fMMKMOHCHAA.GDCDOFLOFHB.Count; j++)
				{
					int num2 = 1 << j;
					if ((fMMKMOHCHAA.EOGDJKJPEKN & (1 << j)) == 0L && (fMMKMOHCHAA.DBHOOKNCEJO & num2) > 0)
					{
						RectTransform rectTransform;
						if (num < AGHBOLGMLBE.Count)
						{
							rectTransform = AGHBOLGMLBE.get_Item(num);
						}
						else
						{
							rectTransform = UnityEngine.Object.Instantiate(FJBGPEMEMHM.ILJJCDPNFBL, FJBGPEMEMHM.ILJJCDPNFBL.parent);
							AGHBOLGMLBE.Add(rectTransform);
						}
						rectTransform.KJKHOEOBEPE(JLDANEKNAAH: true);
						rectTransform.Find("Text_Name").GetComponent<Text>().text = fMMKMOHCHAA.GDCDOFLOFHB.get_Item(j);
						num++;
					}
				}
			}
			for (int k = num; k < AGHBOLGMLBE.Count; k++)
			{
				AGHBOLGMLBE.get_Item(k).KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			FJBGPEMEMHM.HDPPNBLHHMN.gameObject.KJKHOEOBEPE(num > 0);
		}

		public void DFIHCAPCMBD(Action<List<int>> JJKNCOLEFOO)
		{
			FOIDDNIMHLK = JJKNCOLEFOO;
		}

		private void BAPLPIKFMKH()
		{
			MHCKECCEIAH.DCCGIKDBLPO(FJBGPEMEMHM.OJAAPIFPFOH).onClick = IONLLJCPKGK;
			MHCKECCEIAH.DCCGIKDBLPO(FJBGPEMEMHM.GDAFPBPJKPG).onClick = FCMJAOAKENO;
		}

		public void AJEIMIGNHDP(bool PFACFDPNEPG)
		{
			BEEIHJPGCAF = PFACFDPNEPG;
		}

		public void KEBILAJFAKG()
		{
			POGDEFGHJPJ.Clear();
			for (int i = 0; i < HHGJGKPMJKE.Count; i++)
			{
				FMMKMOHCHAA value = HHGJGKPMJKE.get_Item(i);
				value.DBHOOKNCEJO = 0;
				HHGJGKPMJKE.set_Item(i, value);
				POGDEFGHJPJ.Add(0);
			}
			GFCCAJMPICO();
			FOIDDNIMHLK?.Invoke(POGDEFGHJPJ);
		}

		private void NPAFDAHHEFG()
		{
			if (OOELLLOFDHN == null)
			{
				OOELLLOFDHN = new LFCOCHEGOEO(FJBGPEMEMHM.CJKFCLJNFFN, FJBGPEMEMHM.PAMKBDNPNBC);
			}
		}

		private void IONLLJCPKGK(GameObject ILBHDFODPJI)
		{
			if (BEEIHJPGCAF)
			{
				OKLNPPMKNGH();
			}
			else
			{
				KFMCJDNMOBA();
			}
		}

		private void KFMCJDNMOBA()
		{
			if (HHGJGKPMJKE != null && HHGJGKPMJKE.Count > 0)
			{
				NPAFDAHHEFG();
				OOELLLOFDHN.LBLDLGMGLDM();
				for (int i = 0; i < HHGJGKPMJKE.get_Item(0).GDCDOFLOFHB.Count; i++)
				{
					string eBNEHGNBDAF = HHGJGKPMJKE.get_Item(0).GDCDOFLOFHB.get_Item(i);
					OOELLLOFDHN.JHMMIDOEIAM(i, eBNEHGNBDAF);
				}
				OOELLLOFDHN.OACFIDFCHHH(Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().MJNHLHOIFMD);
				OOELLLOFDHN.ONGJLKNNCJL(FJBGPEMEMHM.IIOABMACGMK as RectTransform);
				int num = 0;
				int dBHOOKNCEJO = HHGJGKPMJKE.get_Item(0).DBHOOKNCEJO;
				for (dBHOOKNCEJO >>= 1; dBHOOKNCEJO > 0; dBHOOKNCEJO >>= 1)
				{
					num++;
				}
				OOELLLOFDHN.EJMLENENKKI(num);
				OOELLLOFDHN.IFAJMPHCJPN(KILBFFKJCNA);
			}
		}

		private void KILBFFKJCNA(int IHCHOJFOAAJ)
		{
			FMMKMOHCHAA value = HHGJGKPMJKE.get_Item(0);
			int dBHOOKNCEJO = value.DBHOOKNCEJO;
			int num = 1 << IHCHOJFOAAJ;
			if (dBHOOKNCEJO != num)
			{
				value.DBHOOKNCEJO = num;
				HHGJGKPMJKE.set_Item(0, value);
				POGDEFGHJPJ.Clear();
				POGDEFGHJPJ.Add(value.DBHOOKNCEJO);
				GFCCAJMPICO();
				FOIDDNIMHLK?.Invoke(POGDEFGHJPJ);
			}
			OOELLLOFDHN.AKKFHGCDFIO();
		}

		public JHHGGCLCJFB(JCDOPHPIGMC BPLLFLAGILB)
		{
			FJBGPEMEMHM = BPLLFLAGILB;
			BAPLPIKFMKH();
			HHGJGKPMJKE = new List<FMMKMOHCHAA>();
			POGDEFGHJPJ = new List<int>();
			FJBGPEMEMHM.ILJJCDPNFBL.KJKHOEOBEPE(JLDANEKNAAH: false);
			AGHBOLGMLBE = new List<RectTransform>();
		}

		private void JBKALFFIBLB()
		{
			for (int i = 0; i < HHGJGKPMJKE.Count; i++)
			{
				FMMKMOHCHAA fMMKMOHCHAA = HHGJGKPMJKE.get_Item(i);
				List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
				string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
				list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0));
				for (int j = 0; j < fMMKMOHCHAA.GDCDOFLOFHB.Count; j++)
				{
					list.Add(new DMCIOPEEOME(j + 1, fMMKMOHCHAA.GDCDOFLOFHB.get_Item(j), j + 1));
				}
				MIOAPELLMAI.KJMNDLGGJFB(i, list, fMMKMOHCHAA.LOFOELMBDBM);
				MIOAPELLMAI.AFEFMOJEIME(i, fMMKMOHCHAA.DBHOOKNCEJO << 1);
			}
		}

		public void OKOAGANPNFL()
		{
			HHGJGKPMJKE.Clear();
		}

		private void FCMJAOAKENO(GameObject ILBHDFODPJI)
		{
			KEBILAJFAKG();
		}

		private void GIJKHKOKNJF()
		{
			MHCKECCEIAH.DCCGIKDBLPO(FJBGPEMEMHM.OJAAPIFPFOH).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(FJBGPEMEMHM.GDAFPBPJKPG).onClick = null;
		}

		public void HMPMAJCDNJF(FMMKMOHCHAA KDPGOCPPOPO)
		{
			HHGJGKPMJKE.Add(KDPGOCPPOPO);
			POGDEFGHJPJ.Add(KDPGOCPPOPO.DBHOOKNCEJO);
		}

		private void KHEFLMBFPEE()
		{
			if (MIOAPELLMAI == null)
			{
				MIOAPELLMAI = new DHOPFLNKHNK();
				MIOAPELLMAI.FAGHHFMMNLH();
				MIOAPELLMAI.JAGEDHNFONG(HADPDPFEABJ);
				JBKALFFIBLB();
			}
		}

		public void GCOIBHGFMOC()
		{
			GIJKHKOKNJF();
			if (MIOAPELLMAI != null)
			{
				MIOAPELLMAI.MHEEICBDOEE();
			}
			if (OOELLLOFDHN != null)
			{
				OOELLLOFDHN.MHEEICBDOEE();
			}
			for (int i = 0; i < AGHBOLGMLBE.Count; i++)
			{
				UnityEngine.Object.Destroy(AGHBOLGMLBE.get_Item(i).gameObject);
			}
			AGHBOLGMLBE.Clear();
			FJBGPEMEMHM.HDPPNBLHHMN.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public struct IGAMCNMELOC
	{
		public int IHCHOJFOAAJ;

		public string LOFOELMBDBM;
	}

	protected class DLALEGLGMPB
	{
		private JCDOPHPIGMC FJBGPEMEMHM;

		private LFCOCHEGOEO OOELLLOFDHN;

		private int OHKOAMKHEON;

		private bool BHBMMJGGABC;

		private List<IGAMCNMELOC> NNKEMKBDDEI;

		private Action<int, bool> JNHFHOHFGCI;

		private void FNEGBIKLBFC(int IHCHOJFOAAJ)
		{
			OOELLLOFDHN.IFAJMPHCJPN(null);
			OOELLLOFDHN.AKKFHGCDFIO();
			if (OHKOAMKHEON != IHCHOJFOAAJ)
			{
				OHKOAMKHEON = IHCHOJFOAAJ;
				ALOAKJKKAJP();
				JNHFHOHFGCI?.Invoke(OHKOAMKHEON, BHBMMJGGABC);
			}
		}

		private void AEENBFOKCKB(GameObject ILBHDFODPJI)
		{
			BHBMMJGGABC = !BHBMMJGGABC;
			JNHFHOHFGCI?.Invoke(OHKOAMKHEON, BHBMMJGGABC);
		}

		public void PIMGOLIGHOJ(int IHCHOJFOAAJ, bool JOOGCPECIOF)
		{
			OHKOAMKHEON = IHCHOJFOAAJ;
			BHBMMJGGABC = JOOGCPECIOF;
			ALOAKJKKAJP();
		}

		private void FBNBJLMPDNL()
		{
			OOELLLOFDHN.LBLDLGMGLDM();
			for (int i = 0; i < NNKEMKBDDEI.Count; i++)
			{
				IGAMCNMELOC iGAMCNMELOC = NNKEMKBDDEI.get_Item(i);
				OOELLLOFDHN.JHMMIDOEIAM(iGAMCNMELOC.IHCHOJFOAAJ, iGAMCNMELOC.LOFOELMBDBM);
			}
			OOELLLOFDHN.OACFIDFCHHH(Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().MJNHLHOIFMD);
			OOELLLOFDHN.ONGJLKNNCJL(FJBGPEMEMHM.IIOABMACGMK as RectTransform);
			OOELLLOFDHN.EJMLENENKKI(OHKOAMKHEON);
			OOELLLOFDHN.IFAJMPHCJPN(FNEGBIKLBFC);
		}

		private void CELIOCCJJDJ(GameObject ILBHDFODPJI)
		{
			FBNBJLMPDNL();
		}

		private void GIJKHKOKNJF()
		{
			MHCKECCEIAH.DCCGIKDBLPO(FJBGPEMEMHM.HNKCBFJHELO).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(FJBGPEMEMHM.OCILDFPDHKJ).onClick = null;
		}

		public void KOEAGHIFMNA()
		{
			NNKEMKBDDEI.Clear();
		}

		public void MDBIFAGJJNO(Action<int, bool> JJKNCOLEFOO)
		{
			JNHFHOHFGCI = JJKNCOLEFOO;
		}

		public void NIAFNJMOLPM(int IHCHOJFOAAJ, string LOFOELMBDBM)
		{
			NNKEMKBDDEI.Add(new IGAMCNMELOC
			{
				IHCHOJFOAAJ = IHCHOJFOAAJ,
				LOFOELMBDBM = LOFOELMBDBM
			});
		}

		public void GCOIBHGFMOC()
		{
			GIJKHKOKNJF();
			OOELLLOFDHN.MHEEICBDOEE();
		}

		public DLALEGLGMPB(JCDOPHPIGMC BPLLFLAGILB)
		{
			FJBGPEMEMHM = BPLLFLAGILB;
			OOELLLOFDHN = new LFCOCHEGOEO(BPLLFLAGILB.CJKFCLJNFFN, BPLLFLAGILB.PAMKBDNPNBC);
			NNKEMKBDDEI = new List<IGAMCNMELOC>();
			BAPLPIKFMKH();
		}

		public void DIMPJHODOBM(List<IGAMCNMELOC> EGDBNFCGDDA)
		{
			KOEAGHIFMNA();
			if (EGDBNFCGDDA != null)
			{
				NNKEMKBDDEI.AddRange(EGDBNFCGDDA);
			}
		}

		private void BAPLPIKFMKH()
		{
			MHCKECCEIAH.DCCGIKDBLPO(FJBGPEMEMHM.HNKCBFJHELO).onClick = CELIOCCJJDJ;
			MHCKECCEIAH.DCCGIKDBLPO(FJBGPEMEMHM.OCILDFPDHKJ).onClick = AEENBFOKCKB;
		}

		private void ALOAKJKKAJP()
		{
			for (int i = 0; i < NNKEMKBDDEI.Count; i++)
			{
				if (NNKEMKBDDEI.get_Item(i).IHCHOJFOAAJ == OHKOAMKHEON)
				{
					FJBGPEMEMHM.BFLIIHBNPMM.text = NNKEMKBDDEI.get_Item(i).LOFOELMBDBM;
					break;
				}
			}
		}
	}

	protected DLALEGLGMPB DDBFFCJNNIK;

	protected JHHGGCLCJFB HMKGMIEDMII;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HNKCBFJHELO;

	private GFButton OCILDFPDHKJ;

	private Text BFLIIHBNPMM;

	private GFButton OJAAPIFPFOH;

	private RectTransform ILJJCDPNFBL;

	private RectTransform HDPPNBLHHMN;

	private ScrollListChild CJKFCLJNFFN;

	private UIBlockHepler PAMKBDNPNBC;

	private GFButton GDAFPBPJKPG;

	private Image GCLAMIDCKEG;

	private SelectRectTransFormPresetGroup LOKBJMEGMMG;

	private void BAPLPIKFMKH()
	{
		DDBFFCJNNIK.MDBIFAGJJNO(FNPNJLKCAKF);
		HMKGMIEDMII.DFIHCAPCMBD(HFLBHNNOGCC);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HNKCBFJHELO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sort");
		OCILDFPDHKJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Ascend");
		BFLIIHBNPMM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SortName");
		OJAAPIFPFOH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TypeScreen");
		ILJJCDPNFBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Text1");
		HDPPNBLHHMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TypeInfo");
		CJKFCLJNFFN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ScreenList");
		PAMKBDNPNBC = EBPOFLJGDIC.GMBACJEEACH<UIBlockHepler>("mUIBlockHepler_ScreenList");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		LOKBJMEGMMG = EBPOFLJGDIC.GMBACJEEACH<SelectRectTransFormPresetGroup>("mSelectRectTransFormPreset_TypeInfo");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	protected abstract void HFLBHNNOGCC(List<int> GLKDMCJBHII);

	public void NPHECELDONK(bool JMIBAFKJDJF)
	{
		OJAAPIFPFOH.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void KEBILAJFAKG()
	{
		HMKGMIEDMII.KEBILAJFAKG();
	}

	protected JCDOPHPIGMC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DDBFFCJNNIK = new DLALEGLGMPB(this);
		HMKGMIEDMII = new JHHGGCLCJFB(this);
		BAPLPIKFMKH();
	}

	public void HFICKGOEBOK(bool JMIBAFKJDJF)
	{
		OCILDFPDHKJ.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	protected abstract void FNPNJLKCAKF(int GHODHJDJGFC, bool JOOGCPECIOF);

	private void GIJKHKOKNJF()
	{
		DDBFFCJNNIK.MDBIFAGJJNO(null);
		HMKGMIEDMII.DFIHCAPCMBD(null);
	}

	public void MHEEICBDOEE()
	{
		GIJKHKOKNJF();
		DDBFFCJNNIK.GCOIBHGFMOC();
		HMKGMIEDMII.GCOIBHGFMOC();
	}
}
