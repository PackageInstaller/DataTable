using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EKEONNFCJEC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private class HCOPGCJAPEL : ADOPPBJELOC
	{
		private EKEONNFCJEC BBMNEBPFMPL;

		private uint JBNLGMDCFFI;

		private AAINJJBBNDM OHOBGIGFMNL;

		private List<KeyValuePair<int, int>[]> MJBEIBBKNIN;

		public void NLIGJGBOBJO(int JFDBEBMJNEE, FPMEMJGMAJF JJKNCOLEFOO)
		{
			Singleton<ANLAMDLLMCM>.Instance.AHDGEKMHOHO(JBNLGMDCFFI, new uint[1] { (uint)(JFDBEBMJNEE + 1) }, JJKNCOLEFOO);
		}

		public void GCOIBHGFMOC()
		{
			ODKDAICHNBH();
		}

		private void ODKDAICHNBH()
		{
			MHCKECCEIAH.DCCGIKDBLPO(BBMNEBPFMPL.HFDKJADICGP).onClick = null;
		}

		public void MOLKNMPJEEP(EKEONNFCJEC BPLLFLAGILB)
		{
			BBMNEBPFMPL = BPLLFLAGILB;
			MJBEIBBKNIN = BBMNEBPFMPL.MNCKCIHKAIO(OHOBGIGFMNL.IOPGMMMFOBC);
			BBMNEBPFMPL.KFILOGLMBMI.text = HOMJKCMHFCE.OEFJKLGKDEC(103101);
			int num = Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(JBNLGMDCFFI);
			BBMNEBPFMPL.AMFPGGLMNAH.text = num.ToString();
			if (OHOBGIGFMNL.HJIPGJONPLG != 0 && OHOBGIGFMNL.INJMNEOMHJB.Count > 0)
			{
				BBMNEBPFMPL.DEEBFJMBOIH.KJKHOEOBEPE(JLDANEKNAAH: true);
				BBMNEBPFMPL.HFDKJADICGP.KJKHOEOBEPE(JLDANEKNAAH: true);
				BBMNEBPFMPL.NOIGHBIGPOB.text = $"{num:00}/{OHOBGIGFMNL.INJMNEOMHJB[OHOBGIGFMNL.INJMNEOMHJB.Count - 1]:00}";
				BBMNEBPFMPL.CKOGEOPDAJK.text = $"{Singleton<ANLAMDLLMCM>.Instance.BLNLCPMHLIN(JBNLGMDCFFI):00}/{OHOBGIGFMNL.INJMNEOMHJB[OHOBGIGFMNL.INJMNEOMHJB.Count - 1]:00}";
			}
			else
			{
				BBMNEBPFMPL.DEEBFJMBOIH.KJKHOEOBEPE(JLDANEKNAAH: false);
				BBMNEBPFMPL.HFDKJADICGP.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			KDDMNEHKJBE();
		}

		public void LPGHBBNLIFA(AOJIEKDCFFN LCHDHKPOFMB)
		{
			JBNLGMDCFFI = LCHDHKPOFMB.HLGOBEKGCCA;
			OHOBGIGFMNL = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		}

		private void KDDMNEHKJBE()
		{
			MHCKECCEIAH.DCCGIKDBLPO(BBMNEBPFMPL.HFDKJADICGP).onClick = NBOEEFNNIPB;
		}

		public void LHHHPBKIBJF(int JFDBEBMJNEE, NDBKOALLNPJ GLDNHPMNLLD)
		{
			KeyValuePair<int, int>[] mJBEIBBKNIN = MJBEIBBKNIN.get_Item(JFDBEBMJNEE);
			int cJMOHNKPPKA = Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(JBNLGMDCFFI);
			GLDNHPMNLLD.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(901002), HOMJKCMHFCE.OEFJKLGKDEC(901001));
			GLDNHPMNLLD.PKBKGFGNFBL(JFDBEBMJNEE, cJMOHNKPPKA, (int)OHOBGIGFMNL.INJMNEOMHJB[JFDBEBMJNEE], mJBEIBBKNIN);
			HLKODPCMKNO.NFGFNIEFFNF dCNCKLOKFJM = (HLKODPCMKNO.NFGFNIEFFNF)Singleton<ANLAMDLLMCM>.Instance.DAJMEAJJEFH(JBNLGMDCFFI, (uint)(JFDBEBMJNEE + 1));
			GLDNHPMNLLD.LPPAJJGAGKC(dCNCKLOKFJM);
		}

		public int HOEIOHKFKAG()
		{
			for (int i = 0; i < LMHFIMKPCFA(); i++)
			{
				if (Singleton<ANLAMDLLMCM>.Instance.DAJMEAJJEFH(JBNLGMDCFFI, (uint)(i + 1)) == 1)
				{
					return i;
				}
			}
			return 0;
		}

		private void NBOEEFNNIPB(GameObject PJIBLJBPEAO)
		{
			MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(654017), HOMJKCMHFCE.OEFJKLGKDEC(654018));
		}

		public int LMHFIMKPCFA()
		{
			return OHOBGIGFMNL.INJMNEOMHJB.Count;
		}

		public HCOPGCJAPEL()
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

	private class OGHFHBECKDJ : ADOPPBJELOC
	{
		private EKEONNFCJEC BBMNEBPFMPL;

		private uint JBNLGMDCFFI;

		private AMHABFANAKA OHOBGIGFMNL;

		private List<KeyValuePair<int, int>[]> MJBEIBBKNIN;

		public void NLIGJGBOBJO(int JFDBEBMJNEE, FPMEMJGMAJF JJKNCOLEFOO)
		{
			Singleton<ANLAMDLLMCM>.Instance.EEMIMGILPAB(JBNLGMDCFFI, new uint[1] { (uint)(JFDBEBMJNEE + 1) }, JJKNCOLEFOO);
		}

		public void GCOIBHGFMOC()
		{
		}

		public int LMHFIMKPCFA()
		{
			return OHOBGIGFMNL.INJMNEOMHJB.Count;
		}

		public void MOLKNMPJEEP(EKEONNFCJEC BPLLFLAGILB)
		{
			BBMNEBPFMPL = BPLLFLAGILB;
			MJBEIBBKNIN = BBMNEBPFMPL.MNCKCIHKAIO(OHOBGIGFMNL.IOPGMMMFOBC);
			BBMNEBPFMPL.KFILOGLMBMI.text = HOMJKCMHFCE.OEFJKLGKDEC(193022);
			int num = Singleton<ANLAMDLLMCM>.Instance.MIAFKDBIJHB(JBNLGMDCFFI);
			BBMNEBPFMPL.AMFPGGLMNAH.text = num.ToString();
		}

		public void LPGHBBNLIFA(AOJIEKDCFFN LCHDHKPOFMB)
		{
			JBNLGMDCFFI = LCHDHKPOFMB.HLGOBEKGCCA;
			OHOBGIGFMNL = LKPKEOCIFAI.OLDIKGIMAAI.GetDataById(JBNLGMDCFFI);
		}

		public void LHHHPBKIBJF(int JFDBEBMJNEE, NDBKOALLNPJ GLDNHPMNLLD)
		{
			KeyValuePair<int, int>[] mJBEIBBKNIN = MJBEIBBKNIN.get_Item(JFDBEBMJNEE);
			int cJMOHNKPPKA = Singleton<ANLAMDLLMCM>.Instance.MIAFKDBIJHB(JBNLGMDCFFI);
			GLDNHPMNLLD.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(193021), HOMJKCMHFCE.OEFJKLGKDEC(193020));
			GLDNHPMNLLD.PKBKGFGNFBL(JFDBEBMJNEE, cJMOHNKPPKA, (int)OHOBGIGFMNL.INJMNEOMHJB[JFDBEBMJNEE], mJBEIBBKNIN);
			HLKODPCMKNO.NFGFNIEFFNF dCNCKLOKFJM = (HLKODPCMKNO.NFGFNIEFFNF)Singleton<ANLAMDLLMCM>.Instance.KIBPJBMHJPO(JBNLGMDCFFI, (uint)(JFDBEBMJNEE + 1));
			GLDNHPMNLLD.LPPAJJGAGKC(dCNCKLOKFJM);
		}

		public int HOEIOHKFKAG()
		{
			for (int i = 0; i < LMHFIMKPCFA(); i++)
			{
				if (Singleton<ANLAMDLLMCM>.Instance.KIBPJBMHJPO(JBNLGMDCFFI, (uint)(i + 1)) == 1)
				{
					return i;
				}
			}
			return 0;
		}

		public OGHFHBECKDJ()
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

	private interface ADOPPBJELOC
	{
		void NLIGJGBOBJO(int JFDBEBMJNEE, FPMEMJGMAJF JJKNCOLEFOO);

		void GCOIBHGFMOC();

		int LMHFIMKPCFA();

		void LHHHPBKIBJF(int JFDBEBMJNEE, NDBKOALLNPJ GLDNHPMNLLD);

		void LPGHBBNLIFA(AOJIEKDCFFN LCHDHKPOFMB);

		int HOEIOHKFKAG();

		void MOLKNMPJEEP(EKEONNFCJEC BPLLFLAGILB);
	}

	private List<NDBKOALLNPJ> MKEOLDGOINF;

	private AOJIEKDCFFN MNDPEMJCKHA;

	private ELFHGMIKNKC IGGJIGCDGHA;

	private ADOPPBJELOC LPBELFMCEEJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DCIBENLFOJL;

	private RectTransform HFGHFMJGDEH;

	private Text AMFPGGLMNAH;

	private ScrollRect AHJCLFANHBC;

	private Text KFILOGLMBMI;

	private ScrollListChild BPBNPJJHEKA;

	private RectTransform DEEBFJMBOIH;

	private Text NOIGHBIGPOB;

	private Text CKOGEOPDAJK;

	private Button HFDKJADICGP;

	protected override void FALCDMCOLAO()
	{
		for (int i = 0; i < MKEOLDGOINF.Count; i++)
		{
			MKEOLDGOINF.get_Item(i).MHEEICBDOEE();
		}
		MKEOLDGOINF.Clear();
		LPBELFMCEEJ?.GCOIBHGFMOC();
		GIJKHKOKNJF();
	}

	private void IDDGBGNGAOB(int JFDBEBMJNEE)
	{
		LPBELFMCEEJ.NLIGJGBOBJO(JFDBEBMJNEE, AGANNOIBGGJ);
	}

	protected override void HEIOIBOCHLK()
	{
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPNAMLNEDMJ) =>
		{
			int num = LPBELFMCEEJ.HOEIOHKFKAG();
			if (num > 0)
			{
				RectTransform component = MKEOLDGOINF.get_Item(num).IIOABMACGMK.GetComponent<RectTransform>();
				float height = component.rect.height;
				float y = component.anchoredPosition.y;
				float height2 = AHJCLFANHBC.viewport.rect.height;
				float height3 = AHJCLFANHBC.content.rect.height;
				float num2 = Mathf.Abs(y) + height / 2f;
				if (num2 > height2)
				{
					float num3 = num2 - height2;
					float num4 = height3 - height2;
					float verticalNormalizedPosition = 1f - num3 / num4;
					AHJCLFANHBC.verticalNormalizedPosition = verticalNormalizedPosition;
				}
			}
		});
	}

	private void OEKIDPEIJDO()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIStoryChapterRewardlDialogV2);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NMGGHMIEONN();
	}

	[CompilerGenerated]
	private void OCCBOOBBCGD(object BPNAMLNEDMJ)
	{
		int num = LPBELFMCEEJ.HOEIOHKFKAG();
		if (num > 0)
		{
			RectTransform component = MKEOLDGOINF.get_Item(num).IIOABMACGMK.GetComponent<RectTransform>();
			float height = component.rect.height;
			float y = component.anchoredPosition.y;
			float height2 = AHJCLFANHBC.viewport.rect.height;
			float height3 = AHJCLFANHBC.content.rect.height;
			float num2 = Mathf.Abs(y) + height / 2f;
			if (num2 > height2)
			{
				float num3 = num2 - height2;
				float num4 = height3 - height2;
				float verticalNormalizedPosition = 1f - num3 / num4;
				AHJCLFANHBC.verticalNormalizedPosition = verticalNormalizedPosition;
			}
		}
	}

	private void AGANNOIBGGJ(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object obj) =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1104u, null);
			});
		}
	}

	private void NMGGHMIEONN()
	{
		MKEOLDGOINF = new List<NDBKOALLNPJ>();
		BAPLPIKFMKH();
		LBCCEJJHPBL();
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = null;
	}

	public EKEONNFCJEC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		MNDPEMJCKHA = BLBAOLKJKLI.CEGOMBCLFEM as AOJIEKDCFFN;
		if (MNDPEMJCKHA.BJPGIAFPLDC)
		{
			LPBELFMCEEJ = new OGHFHBECKDJ();
		}
		else
		{
			LPBELFMCEEJ = new HCOPGCJAPEL();
		}
		LPBELFMCEEJ.LPGHBBNLIFA(MNDPEMJCKHA);
	}

	private void LBCCEJJHPBL()
	{
		DEEBFJMBOIH.KJKHOEOBEPE(JLDANEKNAAH: false);
		HFDKJADICGP.KJKHOEOBEPE(JLDANEKNAAH: false);
		LPBELFMCEEJ.MOLKNMPJEEP(this);
		AHJCLFANHBC.verticalNormalizedPosition = 1f;
		int num = LPBELFMCEEJ.LMHFIMKPCFA();
		for (int i = 0; i < num; i++)
		{
			NDBKOALLNPJ nDBKOALLNPJ;
			if (MKEOLDGOINF.Count <= i)
			{
				nDBKOALLNPJ = new NDBKOALLNPJ(HFGHFMJGDEH);
				nDBKOALLNPJ.FKMOPLFDHKC(IDDGBGNGAOB);
				MKEOLDGOINF.Add(nDBKOALLNPJ);
			}
			else
			{
				nDBKOALLNPJ = MKEOLDGOINF.get_Item(i);
			}
			LPBELFMCEEJ.LHHHPBKIBJF(i, nDBKOALLNPJ);
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = JDCDBANLCCB;
	}

	private void JDCDBANLCCB(GameObject PJIBLJBPEAO)
	{
		OEKIDPEIJDO();
	}

	private List<KeyValuePair<int, int>[]> MNCKCIHKAIO(string FGJOBHDMHFF)
	{
		string[] array = FGJOBHDMHFF.Split('|');
		List<KeyValuePair<int, int>[]> list = new List<KeyValuePair<int, int>[]>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(',');
			KeyValuePair<int, int>[] array3 = new KeyValuePair<int, int>[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				string[] array4 = array2[j].Split(':');
				KeyValuePair<int, int> keyValuePair = new KeyValuePair<int, int>(int.Parse(array4[0]), int.Parse(array4[1]));
				array3[j] = keyValuePair;
			}
			list.Add(array3);
		}
		return list;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		LBCCEJJHPBL();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		AHJCLFANHBC = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_TargetList");
		KFILOGLMBMI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ProgressTitle");
		BPBNPJJHEKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild");
		DEEBFJMBOIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_HeroStarRoot");
		NOIGHBIGPOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalStar");
		CKOGEOPDAJK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HeroStar");
		HFDKJADICGP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_HeroTip");
	}
}
