using System;
using System.Collections.Generic;
using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DMKDKFAIFAA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint OJOMLALPNHM;

	private PPFOGGEBJNC PBFNDMDPOBJ;

	private DGGCNFNKLAG JCILNBEDEEP;

	private KKHJAKNHOIC DPAKBCFFCBJ;

	private List<int> PBCEAOCOHAE = new List<int> { 107014, 107013, 107034 };

	private int AKIAOKHAPHL = -1;

	private List<HNPJHINPJMC> NGBGMOECBMD = new List<HNPJHINPJMC>();

	private List<int> IKIKHPCILLB = new List<int>();

	private GEOMDPNIJKA LGNPACBMAOE;

	private int JHGDAPEHALE;

	private int PACIIHBONBB;

	private int OJOHHHDFJPG;

	private int GPDAGBFLPCM;

	private Dictionary<int, float> DDHNCMGLMIN = new Dictionary<int, float>();

	private Dictionary<int, float> CDCFKJEKHND = new Dictionary<int, float>();

	private Dictionary<int, List<uint>> LBFKDCPACNA = new Dictionary<int, List<uint>>();

	private Dictionary<int, List<uint>> DMCJHBCLPGH = new Dictionary<int, List<uint>>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DNMBKINLEGE;

	private ScrollListChild BMGONBHNLLG;

	private RectTransform JJGICLFADDA;

	private RectTransform GNFLDJCOPLC;

	private RectTransform PJNMMCKPLIO;

	private ScrollListChild GOCJBHLDEPK;

	private ScrollListChild ICGGJEFFKEC;

	private Text MDPHBEDHNFI;

	private void JANJCJEIHJC(HNPJHINPJMC OIAPNLFMIFI)
	{
		if (AKIAOKHAPHL == OIAPNLFMIFI.BJHIGAPDGBP)
		{
			return;
		}
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(PBCEAOCOHAE.get_Item(OIAPNLFMIFI.BJHIGAPDGBP));
		if (AKIAOKHAPHL >= 0 && AKIAOKHAPHL < NGBGMOECBMD.Count)
		{
			NGBGMOECBMD.get_Item(AKIAOKHAPHL).NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		OIAPNLFMIFI.NKKEJDKGIKJ(GFDABLKFBKG: true);
		AKIAOKHAPHL = OIAPNLFMIFI.BJHIGAPDGBP;
		JJGICLFADDA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		GNFLDJCOPLC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		PJNMMCKPLIO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (IKIKHPCILLB.IndexOf(AKIAOKHAPHL) > -1)
		{
			switch (AKIAOKHAPHL)
			{
			case 0:
				JJGICLFADDA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				break;
			case 1:
				GNFLDJCOPLC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				break;
			case 2:
				PJNMMCKPLIO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				LGNPACBMAOE?.IPPHGLHMOEI();
				break;
			}
			return;
		}
		switch (AKIAOKHAPHL)
		{
		case 0:
		{
			JJGICLFADDA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			FNEPABFHOJE fNEPABFHOJE = new FNEPABFHOJE(GOCJBHLDEPK.GHHMGPGKEBD());
			fNEPABFHOJE.OGGCIBGBFGL(HOMJKCMHFCE.OEFJKLGKDEC(500024));
			fNEPABFHOJE.PKBKGFGNFBL(FNEPABFHOJE.EHEAFCDBKIP.Title);
			for (int num = JHGDAPEHALE; num >= PACIIHBONBB; num--)
			{
				FNEPABFHOJE fNEPABFHOJE2 = new FNEPABFHOJE(GOCJBHLDEPK.GHHMGPGKEBD());
				fNEPABFHOJE2.PKBKGFGNFBL(FNEPABFHOJE.EHEAFCDBKIP.UpRate);
				FNEPABFHOJE.GMHMNBCLCDJ iBDIPCFLPFO = new FNEPABFHOJE.GMHMNBCLCDJ(LBFKDCPACNA);
				DDHNCMGLMIN.TryGetValue(num, out var value);
				fNEPABFHOJE2.CFMBJHOJJGH(OJOMLALPNHM, num, value, iBDIPCFLPFO);
			}
			FNEPABFHOJE fNEPABFHOJE3 = new FNEPABFHOJE(GOCJBHLDEPK.GHHMGPGKEBD());
			fNEPABFHOJE3.OGGCIBGBFGL(HOMJKCMHFCE.OEFJKLGKDEC(500022));
			fNEPABFHOJE3.PKBKGFGNFBL(FNEPABFHOJE.EHEAFCDBKIP.Title);
			for (int num2 = OJOHHHDFJPG; num2 >= GPDAGBFLPCM; num2--)
			{
				FNEPABFHOJE fNEPABFHOJE4 = new FNEPABFHOJE(GOCJBHLDEPK.GHHMGPGKEBD());
				fNEPABFHOJE4.PKBKGFGNFBL(FNEPABFHOJE.EHEAFCDBKIP.Rate);
				FNEPABFHOJE.GMHMNBCLCDJ dDBFKOHOOGN = new FNEPABFHOJE.GMHMNBCLCDJ(DMCJHBCLPGH);
				CDCFKJEKHND.TryGetValue(num2, out var value2);
				fNEPABFHOJE4.GMLHPDCGHEJ(OJOMLALPNHM, num2, value2, dDBFKOHOOGN);
			}
			break;
		}
		case 1:
		{
			GNFLDJCOPLC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			string text = Singleton<HAICIEFCEOB>.Instance.FHBJNFBJIHP((int)OJOMLALPNHM);
			Transform transform = ICGGJEFFKEC.GHHMGPGKEBD();
			UIRichText uIRichText = transform.Find("TextName")?.GetComponent<UIRichText>();
			if (uIRichText != null)
			{
				uIRichText.text = text;
			}
			transform.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			break;
		}
		case 2:
			PJNMMCKPLIO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			LGNPACBMAOE = new GEOMDPNIJKA(PJNMMCKPLIO);
			LGNPACBMAOE.HPFDINAHPNO(PBFNDMDPOBJ.PAPJDGEPNMB);
			LGNPACBMAOE.IPPHGLHMOEI();
			Singleton<HAICIEFCEOB>.Instance.EDNHMNNDKKK(0, PBFNDMDPOBJ.PAPJDGEPNMB);
			break;
		}
		IKIKHPCILLB.Add(AKIAOKHAPHL);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DNMBKINLEGE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close_All");
		BMGONBHNLLG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Left");
		JJGICLFADDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfo");
		GNFLDJCOPLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDetails");
		PJNMMCKPLIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRecord");
		GOCJBHLDEPK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Rate");
		ICGGJEFFKEC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Details");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PBFNDMDPOBJ = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(OJOMLALPNHM);
		JCILNBEDEEP = LKPKEOCIFAI.ABPCDJBAHNH.GetDataById(OJOMLALPNHM);
		DPAKBCFFCBJ = LKPKEOCIFAI.MPEDPNJFBMG.GetDataById(PBFNDMDPOBJ.NLCEOGLCJCH);
		DLECMFEKKFD();
		BECGLGNGOJH();
		DNBBEIKFFEO();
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

	private void ECABKNDIGAN(string AIJFCOCOIDE, Dictionary<int, float> NAGLKAKFHKI, bool ECFJKHOKOKP)
	{
		string[] array = AIJFCOCOIDE.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			NAGLKAKFHKI.Add(array2[0].BGEHJPHGIKO(), array2[1].PEJFEFKAJNC());
			if (i == 0)
			{
				if (ECFJKHOKOKP)
				{
					JHGDAPEHALE = array2[0].BGEHJPHGIKO();
					PACIIHBONBB = array2[0].BGEHJPHGIKO();
				}
				else
				{
					OJOHHHDFJPG = array2[0].BGEHJPHGIKO();
					GPDAGBFLPCM = array2[0].BGEHJPHGIKO();
				}
			}
			else if (ECFJKHOKOKP)
			{
				JHGDAPEHALE = ((JHGDAPEHALE >= array2[0].BGEHJPHGIKO()) ? JHGDAPEHALE : array2[0].BGEHJPHGIKO());
				PACIIHBONBB = ((PACIIHBONBB <= array2[0].BGEHJPHGIKO()) ? PACIIHBONBB : array2[0].BGEHJPHGIKO());
			}
			else
			{
				OJOHHHDFJPG = ((OJOHHHDFJPG >= array2[0].BGEHJPHGIKO()) ? OJOHHHDFJPG : array2[0].BGEHJPHGIKO());
				GPDAGBFLPCM = ((GPDAGBFLPCM <= array2[0].BGEHJPHGIKO()) ? GPDAGBFLPCM : array2[0].BGEHJPHGIKO());
			}
		}
	}

	private void DLECMFEKKFD()
	{
		ECABKNDIGAN(JCILNBEDEEP.CPDCHGFMOKD, DDHNCMGLMIN, ECFJKHOKOKP: true);
		ECABKNDIGAN(JCILNBEDEEP.HPHPANDIMOM, CDCFKJEKHND, ECFJKHOKOKP: false);
		MFPPBGFNCOI(JCILNBEDEEP.INENIGNJGGM, LBFKDCPACNA);
		MFPPBGFNCOI(JCILNBEDEEP.CLBLAEGGNFJ, DMCJHBCLPGH);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void DNBBEIKFFEO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
		MHCKECCEIAH.DCCGIKDBLPO(DNMBKINLEGE).onClick = NODMPBIEKNK;
	}

	private void BECGLGNGOJH()
	{
		for (int i = 0; i < PBCEAOCOHAE.Count; i++)
		{
			HNPJHINPJMC hNPJHINPJMC = new HNPJHINPJMC(BMGONBHNLLG.GHHMGPGKEBD());
			hNPJHINPJMC.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(PBCEAOCOHAE.get_Item(i)), i, JANJCJEIHJC);
			NGBGMOECBMD.Add(hNPJHINPJMC);
			if (i == 0)
			{
				JANJCJEIHJC(hNPJHINPJMC);
			}
		}
	}

	public DMKDKFAIFAA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		OJOMLALPNHM = Convert.ToUInt32(BLBAOLKJKLI.CEGOMBCLFEM);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LGNPACBMAOE?.MHEEICBDOEE();
	}

	private void NODMPBIEKNK(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MFPPBGFNCOI(string AGIAEBKPEIM, Dictionary<int, List<uint>> NAGLKAKFHKI)
	{
		string[] array = AGIAEBKPEIM.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			List<uint> list = new List<uint>();
			for (int j = 1; j < array2.Length; j++)
			{
				list.Add(array2[j].KBPCOLMMOPB());
			}
			NAGLKAKFHKI.Add(array2[0].BGEHJPHGIKO(), list);
		}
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
}
