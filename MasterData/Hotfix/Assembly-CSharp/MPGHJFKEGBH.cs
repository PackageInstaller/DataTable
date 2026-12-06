using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class MPGHJFKEGBH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	protected PPFOGGEBJNC IDPFLGLLMFL;

	protected int NFPHHCDBJPK;

	protected bool FCMFGOHAJKK;

	protected int EPGGHOLIBDI;

	protected int HLDJOHHPLKN;

	protected string CPCGADACFKL;

	protected int[] KDGIEEPHKCO = new int[10] { 0, 107013, 107033, 107014, 107034, 107066, 107013, 400144, 400145, 400146 };

	protected GameObject FNAEAIBOKJK;

	protected List<HNPJHINPJMC> HBGEGDEBLMF = new List<HNPJHINPJMC>();

	protected List<FNEPABFHOJE> BPEOMGHENIH = new List<FNEPABFHOJE>();

	protected List<HIEJBMKFGGG> AIMGMHCFIMD = new List<HIEJBMKFGGG>();

	protected Dictionary<int, float> GGBKJOEHFAJ = new Dictionary<int, float>();

	protected Dictionary<int, FNEPABFHOJE.NJINKBHGNFB> NEPHOJIDPHB = new Dictionary<int, FNEPABFHOJE.NJINKBHGNFB>();

	protected Dictionary<int, FNEPABFHOJE.NJINKBHGNFB> JAJAALHDEIK = new Dictionary<int, FNEPABFHOJE.NJINKBHGNFB>();

	protected RectTransform JILKKHMGFIO;

	protected RectTransform GBHDJGNPIOO;

	protected RectTransform HPFEDGLFOJD;

	protected RectTransform HKBGNDPOPOH;

	protected RectTransform EEIEGNONICG;

	protected Text DGNKKMPIOBE;

	protected Text AKECFBCLPAA;

	protected ScrollListChild HMKOAOGMENI;

	protected ScrollListChild GAKGAAMFNCN;

	protected ScrollListChild KPAPADPFDLI;

	protected ScrollListChild AEDDMCAGGKM;

	protected GFButton PECHMGMIOLP;

	protected GFButton HBEHHPBHABP;

	protected ButtonSoundController OMCAKHIDBON;

	protected Button COMBGIBNKBE;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NFPHHCDBJPK = 0;
		OAGHNHGPMEN();
		LJDCMBGLNKG();
		AMKPJKLDLGB();
		IPPDFDNPMGI();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1403u, BBFNNMFOEPH);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void LODLJOGMFBK()
	{
		List<IOPEKEBOEMP> list = Singleton<HAICIEFCEOB>.Instance.LGBNAPMIMOE(EPGGHOLIBDI);
		IPPDFDNPMGI();
		bool flag = true;
		foreach (IOPEKEBOEMP item in list)
		{
			HIEJBMKFGGG hIEJBMKFGGG = new HIEJBMKFGGG(KPAPADPFDLI.GHHMGPGKEBD());
			hIEJBMKFGGG.PKBKGFGNFBL(item);
			hIEJBMKFGGG.EHKMHOLGPMO(flag);
			flag = !flag;
			AIMGMHCFIMD.Add(hIEJBMKFGGG);
		}
		HKBGNDPOPOH.gameObject.KLCJCELOAKB(list.Count > 0);
		EEIEGNONICG.gameObject.KLCJCELOAKB(list.Count == 0);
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

	private void AMKPJKLDLGB()
	{
		foreach (FNEPABFHOJE item in BPEOMGHENIH)
		{
			item.MHEEICBDOEE();
		}
		BPEOMGHENIH.Clear();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		EPDEPFDGKEI ePDEPFDGKEI = MMCIMBBDCPD.CEGOMBCLFEM as EPDEPFDGKEI;
		IDPFLGLLMFL = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(ePDEPFDGKEI.CNDOPKAALBE);
		EAIELJDFLDI();
		PEFEECLIDJG();
		NFPHHCDBJPK = 0;
		FCMFGOHAJKK = true;
		JILKKHMGFIO.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		GBHDJGNPIOO.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		HPFEDGLFOJD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		MPCNKJNKGOL();
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1403u, BBFNNMFOEPH);
	}

	private void MBOHALHFJNN(string FCMKJABEDAA)
	{
		OAGHNHGPMEN();
		Transform transform = GAKGAAMFNCN.GHHMGPGKEBD();
		Text text = transform.Find("TextName")?.GetComponent<Text>();
		if (text != null)
		{
			text.text = FCMKJABEDAA;
		}
		transform.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		FNAEAIBOKJK = transform.gameObject;
	}

	private void OAGHNHGPMEN()
	{
		if (FNAEAIBOKJK != null)
		{
			Object.Destroy(FNAEAIBOKJK);
		}
		FNAEAIBOKJK = null;
	}

	private FNEPABFHOJE.GMHMNBCLCDJ OLBIPENOKFP(string BFMLOLHOLPC)
	{
		FNEPABFHOJE.GMHMNBCLCDJ result = new FNEPABFHOJE.GMHMNBCLCDJ(new Dictionary<int, List<uint>>
		{
			{
				3,
				new List<uint>()
			},
			{
				4,
				new List<uint>()
			},
			{
				5,
				new List<uint>()
			}
		});
		if (!BFMLOLHOLPC.Equals(""))
		{
			string[] array = BFMLOLHOLPC.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				int key = int.Parse(array2[0]);
				if (!result.OLDCFFCHHMK.ContainsKey(key))
				{
					continue;
				}
				for (int j = 1; j < array2.Length; j++)
				{
					if ((IDPFLGLLMFL.PAPJDGEPNMB == 6 || IDPFLGLLMFL.PAPJDGEPNMB == 7) && IDPFLGLLMFL.NFNJLENEACA == uint.Parse(array2[j]))
					{
						IECBCGLGBGM iECBCGLGBGM = Singleton<HAICIEFCEOB>.Instance.EJPMLIBEKFI(IDPFLGLLMFL.IHCHOJFOAAJ);
						if (iECBCGLGBGM != null && iECBCGLGBGM.LCHBPNMACIJ != 0)
						{
							result.OLDCFFCHHMK.get_Item(key).Add(iECBCGLGBGM.LCHBPNMACIJ);
						}
					}
					else
					{
						result.OLDCFFCHHMK.get_Item(key).Add(uint.Parse(array2[j]));
					}
				}
			}
		}
		return result;
	}

	private void PIPFNIIOKGL()
	{
		GGBKJOEHFAJ.Clear();
		if (!IDPFLGLLMFL.CMKKDOFDMFB.Equals(""))
		{
			string[] array = IDPFLGLLMFL.CMKKDOFDMFB.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				GGBKJOEHFAJ.Add(int.Parse(array2[0]), float.Parse(array2[1]));
			}
		}
	}

	private void BAPNMLHGCCO(int IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH == -1)
		{
			EPGGHOLIBDI--;
			KLMBGFMIFFK();
		}
		else if (EPGGHOLIBDI < HLDJOHHPLKN)
		{
			EPGGHOLIBDI++;
			KLMBGFMIFFK();
		}
		else if (FCMFGOHAJKK)
		{
			FCMFGOHAJKK = false;
			Singleton<HAICIEFCEOB>.Instance.EDNHMNNDKKK(EPGGHOLIBDI + 1, IDPFLGLLMFL.PAPJDGEPNMB, CPCGADACFKL);
		}
	}

	private void BBFNNMFOEPH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM == null)
		{
			EPGGHOLIBDI = 1;
			HLDJOHHPLKN = 1;
			CPCGADACFKL = "";
		}
		else
		{
			int num = (int)DKMPBDOFJNA.PGLIFEADPLM;
			EPGGHOLIBDI = Mathf.Max(1, num);
			if (num == 0)
			{
				HLDJOHHPLKN = 0;
			}
			HLDJOHHPLKN = Mathf.Max(0, HLDJOHHPLKN, EPGGHOLIBDI);
			CPCGADACFKL = DKMPBDOFJNA.NGKDJOAJPGD.ToString();
		}
		KLMBGFMIFFK();
		FCMFGOHAJKK = true;
	}

	private void ILMMGEBFOMP(GameObject PJIBLJBPEAO)
	{
		BAPNMLHGCCO(1);
	}

	private void MAAGGOFDAKH()
	{
		NEPHOJIDPHB.Clear();
		JAJAALHDEIK.Clear();
		string[] array;
		if (!IDPFLGLLMFL.IIGHILAKOLD.Equals(""))
		{
			array = IDPFLGLLMFL.IIGHILAKOLD.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				FNEPABFHOJE.NJINKBHGNFB value = new FNEPABFHOJE.NJINKBHGNFB(int.Parse(array2[0]), float.Parse(array2[1]));
				NEPHOJIDPHB.Add(int.Parse(array2[0]), value);
			}
			array = IDPFLGLLMFL.GIEHOGPAKCM.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array3 = array[i].Split(':');
				int num = int.Parse(array3[0]);
				if (!NEPHOJIDPHB.ContainsKey(num))
				{
					continue;
				}
				if (num == 5 && IDPFLGLLMFL.PAPJDGEPNMB == 6)
				{
					IECBCGLGBGM iECBCGLGBGM = Singleton<HAICIEFCEOB>.Instance.EJPMLIBEKFI(IDPFLGLLMFL.IHCHOJFOAAJ);
					if (iECBCGLGBGM.LCHBPNMACIJ != 0)
					{
						NEPHOJIDPHB.get_Item(num).OLDCFFCHHMK.Add(iECBCGLGBGM.LCHBPNMACIJ);
					}
				}
				else
				{
					for (int j = 1; j < array3.Length; j++)
					{
						NEPHOJIDPHB.get_Item(num).OLDCFFCHHMK.Add(uint.Parse(array3[j]));
					}
				}
			}
		}
		if (IDPFLGLLMFL.DKMHLCAKMGD.Equals(""))
		{
			return;
		}
		array = IDPFLGLLMFL.DKMHLCAKMGD.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array4 = array[i].Split(':');
			FNEPABFHOJE.NJINKBHGNFB value2 = new FNEPABFHOJE.NJINKBHGNFB(int.Parse(array4[0]), float.Parse(array4[1]));
			JAJAALHDEIK.Add(int.Parse(array4[0]), value2);
		}
		array = IDPFLGLLMFL.GKHPHAGLAGF.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array5 = array[i].Split(':');
			int num2 = int.Parse(array5[0]);
			if (!JAJAALHDEIK.ContainsKey(num2))
			{
				continue;
			}
			if (num2 == 5 && IDPFLGLLMFL.PAPJDGEPNMB == 7)
			{
				IECBCGLGBGM iECBCGLGBGM2 = Singleton<HAICIEFCEOB>.Instance.EJPMLIBEKFI(IDPFLGLLMFL.IHCHOJFOAAJ);
				if (iECBCGLGBGM2.LCHBPNMACIJ != 0)
				{
					JAJAALHDEIK.get_Item(num2).OLDCFFCHHMK.Add(iECBCGLGBGM2.LCHBPNMACIJ);
				}
			}
			else
			{
				for (int k = 1; k < array5.Length; k++)
				{
					JAJAALHDEIK.get_Item(num2).OLDCFFCHHMK.Add(uint.Parse(array5[k]));
				}
			}
		}
	}

	private void LJDCMBGLNKG()
	{
		foreach (HNPJHINPJMC item in HBGEGDEBLMF)
		{
			item.MHEEICBDOEE();
		}
		HBGEGDEBLMF.Clear();
	}

	private void IPPDFDNPMGI()
	{
		foreach (HIEJBMKFGGG item in AIMGMHCFIMD)
		{
			item.MHEEICBDOEE();
		}
		AIMGMHCFIMD.Clear();
	}

	private void MPCNKJNKGOL()
	{
		PIPFNIIOKGL();
		MAAGGOFDAKH();
		LJDCMBGLNKG();
		string[] array = LKPKEOCIFAI.MPEDPNJFBMG.GetDataById(IDPFLGLLMFL.PAPJDGEPNMB).BDIEBJOKKBI.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i]);
			if (num != 2)
			{
				HNPJHINPJMC hNPJHINPJMC = new HNPJHINPJMC(HMKOAOGMENI.GHHMGPGKEBD());
				hNPJHINPJMC.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(KDGIEEPHKCO[num]), num, JANJCJEIHJC);
				HBGEGDEBLMF.Add(hNPJHINPJMC);
				if (NFPHHCDBJPK == 0)
				{
					JANJCJEIHJC(hNPJHINPJMC);
				}
			}
		}
		HKBGNDPOPOH.KJKHOEOBEPE(JLDANEKNAAH: false);
		EEIEGNONICG.KJKHOEOBEPE(JLDANEKNAAH: true);
		Singleton<HAICIEFCEOB>.Instance.EDNHMNNDKKK(0, IDPFLGLLMFL.PAPJDGEPNMB);
	}

	public MPGHJFKEGBH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void JANJCJEIHJC(HNPJHINPJMC OIAPNLFMIFI)
	{
		if (NFPHHCDBJPK == OIAPNLFMIFI.BJHIGAPDGBP)
		{
			return;
		}
		NFPHHCDBJPK = OIAPNLFMIFI.BJHIGAPDGBP;
		DGNKKMPIOBE.text = HOMJKCMHFCE.OEFJKLGKDEC(KDGIEEPHKCO[NFPHHCDBJPK]);
		JILKKHMGFIO.gameObject.KLCJCELOAKB(NFPHHCDBJPK == 1 || NFPHHCDBJPK == 5 || NFPHHCDBJPK == 6 || NFPHHCDBJPK == 8);
		GBHDJGNPIOO.gameObject.KLCJCELOAKB(NFPHHCDBJPK == 2 || NFPHHCDBJPK == 3 || NFPHHCDBJPK == 7);
		HPFEDGLFOJD.gameObject.KLCJCELOAKB(NFPHHCDBJPK == 4 || NFPHHCDBJPK == 9);
		switch (NFPHHCDBJPK)
		{
		case 3:
		{
			AMKPJKLDLGB();
			for (int num = 5; num > 2; num--)
			{
				if (NEPHOJIDPHB.ContainsKey(num))
				{
					FNEPABFHOJE fNEPABFHOJE2 = new FNEPABFHOJE(AEDDMCAGGKM.GHHMGPGKEBD());
					fNEPABFHOJE2.PKBKGFGNFBL(FNEPABFHOJE.EHEAFCDBKIP.UpRate);
					fNEPABFHOJE2.FICKOMEJPHO(IDPFLGLLMFL.IHCHOJFOAAJ, NEPHOJIDPHB.get_Item(num), IJBGCNHPFGD: true);
					BPEOMGHENIH.Add(fNEPABFHOJE2);
				}
				if (JAJAALHDEIK.ContainsKey(num))
				{
					FNEPABFHOJE fNEPABFHOJE3 = new FNEPABFHOJE(AEDDMCAGGKM.GHHMGPGKEBD());
					fNEPABFHOJE3.PKBKGFGNFBL(FNEPABFHOJE.EHEAFCDBKIP.UpRate);
					fNEPABFHOJE3.FICKOMEJPHO(IDPFLGLLMFL.IHCHOJFOAAJ, JAJAALHDEIK.get_Item(num), IJBGCNHPFGD: false);
					BPEOMGHENIH.Add(fNEPABFHOJE3);
				}
			}
			FNEPABFHOJE fNEPABFHOJE4 = new FNEPABFHOJE(AEDDMCAGGKM.GHHMGPGKEBD());
			fNEPABFHOJE4.PKBKGFGNFBL(FNEPABFHOJE.EHEAFCDBKIP.Title);
			fNEPABFHOJE4.OGGCIBGBFGL(HOMJKCMHFCE.OEFJKLGKDEC(107078));
			BPEOMGHENIH.Add(fNEPABFHOJE4);
			foreach (KeyValuePair<int, float> item in GGBKJOEHFAJ)
			{
				FNEPABFHOJE fNEPABFHOJE5 = new FNEPABFHOJE(AEDDMCAGGKM.GHHMGPGKEBD());
				fNEPABFHOJE5.PKBKGFGNFBL(FNEPABFHOJE.EHEAFCDBKIP.Rate);
				FNEPABFHOJE.GMHMNBCLCDJ oOFGNEJAKGA = OLBIPENOKFP(IDPFLGLLMFL.AKJGHMPKIJF);
				FNEPABFHOJE.GMHMNBCLCDJ kCILFCHCJLE = OLBIPENOKFP(IDPFLGLLMFL.AOMLPCFEPNB);
				fNEPABFHOJE5.HEPPAJDMKKD(IDPFLGLLMFL.IHCHOJFOAAJ, item.Key, item.Value, oOFGNEJAKGA, kCILFCHCJLE);
				BPEOMGHENIH.Add(fNEPABFHOJE5);
			}
			break;
		}
		case 5:
			MBOHALHFJNN(HOMJKCMHFCE.OEFJKLGKDEC(107069));
			break;
		case 6:
			MBOHALHFJNN(Singleton<HAICIEFCEOB>.Instance.FHBJNFBJIHP((int)IDPFLGLLMFL.IHCHOJFOAAJ));
			break;
		case 7:
			AMKPJKLDLGB();
			foreach (KeyValuePair<int, float> item2 in GGBKJOEHFAJ)
			{
				FNEPABFHOJE fNEPABFHOJE = new FNEPABFHOJE(AEDDMCAGGKM.GHHMGPGKEBD());
				fNEPABFHOJE.PKBKGFGNFBL(FNEPABFHOJE.EHEAFCDBKIP.ComItem);
				FNEPABFHOJE.GMHMNBCLCDJ dNNGAAJKBJI = OLBIPENOKFP(IDPFLGLLMFL.AKJGHMPKIJF);
				fNEPABFHOJE.HKPHCEPBCGL(IDPFLGLLMFL.IHCHOJFOAAJ, item2.Key, dNNGAAJKBJI);
				BPEOMGHENIH.Add(fNEPABFHOJE);
			}
			break;
		case 8:
			MBOHALHFJNN(Singleton<HAICIEFCEOB>.Instance.FHBJNFBJIHP((int)IDPFLGLLMFL.IHCHOJFOAAJ));
			break;
		}
		foreach (HNPJHINPJMC item3 in HBGEGDEBLMF)
		{
			item3.NKKEJDKGIKJ(item3.BJHIGAPDGBP == NFPHHCDBJPK);
		}
	}

	private void KLMBGFMIFFK()
	{
		AKECFBCLPAA.text = EPGGHOLIBDI.ToString();
		PECHMGMIOLP.interactable = EPGGHOLIBDI > 1;
		HBEHHPBHABP.interactable = EPGGHOLIBDI < HLDJOHHPLKN || !CPCGADACFKL.Equals("");
		LODLJOGMFBK();
	}

	private void EPOPCFGMODG(GameObject PJIBLJBPEAO)
	{
		BAPNMLHGCCO(-1);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(COMBGIBNKBE).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(OMCAKHIDBON).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(PECHMGMIOLP).onClick = EPOPCFGMODG;
		MHCKECCEIAH.DCCGIKDBLPO(HBEHHPBHABP).onClick = ILMMGEBFOMP;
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
