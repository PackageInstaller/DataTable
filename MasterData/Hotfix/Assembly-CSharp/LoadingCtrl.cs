using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LoadingCtrl : MonoBehaviour
{
	private LuaBindingNew CHGDHFKLIFB;

	private CanvasGroup APDBICJNAJB;

	private Text ALECGJNLLNK;

	private Text JNIFLDMOINM;

	private SmoothMask EIPILLCBKJD;

	private static List<DFBAMJNIJOK> LDDJDPKLBCD;

	private Image NDIPIKGKJJM;

	private Button AJPNOGDCMHP;

	private uint AFHBNMPIILI;

	private Sprite ONKKKGPLGDM;

	private void Start()
	{
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	public void PHAPPIBPKED(int CJKIMHCCNEJ)
	{
		ALECGJNLLNK.text = $"{Math.Min(CJKIMHCCNEJ, 99)}%";
		EIPILLCBKJD.FillAmount = (float)CJKIMHCCNEJ / 100f;
	}

	private void AHAAANFKJGJ()
	{
		if (LDDJDPKLBCD == null)
		{
			return;
		}
		int num = UnityEngine.Random.Range(0, LDDJDPKLBCD.Count);
		if (LDDJDPKLBCD.Count <= num || JNIFLDMOINM.IsDestroyed() || NDIPIKGKJJM.IsDestroyed())
		{
			return;
		}
		JNIFLDMOINM.text = JPKBLHJDOAI.MEKONCAOKFG(LDDJDPKLBCD.get_Item(num).CBKAMNBKFLA);
		List<uint> list = Singleton<AccountNetCmdHandler>.Instance.CJLFOJFEGOL();
		if (list == null || list.Count <= 0)
		{
			JGMPLMHDOJA(APCFNMEIDEM.CANNDLEJBCN(LDDJDPKLBCD.get_Item(num).IOHOKFDEBHD));
			return;
		}
		uint num2 = list.get_Item(UnityEngine.Random.Range(0, list.Count));
		NBJLFPDCGEO dataById = LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(num2);
		string fMEGPAFPPMG = dataById.AJCPDFKMMIH;
		if (dataById.CLPGOAKMEDD != 0)
		{
			fMEGPAFPPMG = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD != 1) ? (dataById.PAAGKCEAOCH + "_Male") : (dataById.PAAGKCEAOCH + "_Female"));
		}
		Sprite iFECOKPIPNB = Singleton<JIHMNDGPNMF>.Instance.FGLAHPHKOAM(fMEGPAFPPMG);
		JGMPLMHDOJA(iFECOKPIPNB);
	}

	private void POFJKDLECLI(GameObject PJIBLJBPEAO)
	{
		AHAAANFKJGJ();
	}

	public LoadingCtrl()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private List<uint> ABCLABGDEJP(uint PAPNJOHELJJ = 0u)
	{
		List<uint> list = new List<uint>();
		LKPKEOCIFAI.PKDKDHDHGDB.ForcePreLoadAll();
		if (PAPNJOHELJJ != 0)
		{
			List<DFBAMJNIJOK> list2 = new List<DFBAMJNIJOK>();
			for (int i = 0; i < LKPKEOCIFAI.PKDKDHDHGDB.Count; i++)
			{
				if (LKPKEOCIFAI.PKDKDHDHGDB[i].GIIPCKPLDCL.IndexOf(string.Concat(PAPNJOHELJJ)) > -1)
				{
					list2.Add(LKPKEOCIFAI.PKDKDHDHGDB[i]);
				}
			}
			List<uint> list3 = new List<uint>();
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2.get_Item(j).NLNIODAMACF != 0)
				{
					list3.Add(list2.get_Item(j).NLNIODAMACF);
				}
			}
			if (list3.Count > 0)
			{
				for (int k = 0; k < LKPKEOCIFAI.PKDKDHDHGDB.Count; k++)
				{
					for (int l = 0; l < list3.Count; l++)
					{
						if (list3.get_Item(l) == LKPKEOCIFAI.PKDKDHDHGDB[k].NLNIODAMACF)
						{
							list2.Add(LKPKEOCIFAI.PKDKDHDHGDB[k]);
						}
					}
				}
			}
			for (int m = 0; m < list2.Count; m++)
			{
				if (list.IndexOf(list2.get_Item(m).IHCHOJFOAAJ) < 0)
				{
					list.Add(list2.get_Item(m).IHCHOJFOAAJ);
				}
			}
			if (list.Count <= 0)
			{
				return ABCLABGDEJP();
			}
		}
		else
		{
			for (int n = 0; n < LKPKEOCIFAI.PKDKDHDHGDB.Count; n++)
			{
				if (LKPKEOCIFAI.PKDKDHDHGDB[n].GEKFOBICEEM == "")
				{
					list.Add(LKPKEOCIFAI.PKDKDHDHGDB[n].IHCHOJFOAAJ);
				}
			}
		}
		return list;
	}

	public void IPNFKGMIGKJ(uint IHCHOJFOAAJ = 0u)
	{
		AFHBNMPIILI = IHCHOJFOAAJ;
		ALECGJNLLNK.text = "0%";
		LDDJDPKLBCD = (from i in ABCLABGDEJP(IHCHOJFOAAJ)
			select LKPKEOCIFAI.PKDKDHDHGDB.GetDataById(i)).ToList();
		AHAAANFKJGJ();
	}

	public void GCOIBHGFMOC()
	{
		if (ONKKKGPLGDM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ONKKKGPLGDM);
			ONKKKGPLGDM = null;
		}
	}

	private void Awake()
	{
		if (CHGDHFKLIFB == null)
		{
			CHGDHFKLIFB = GetComponent<LuaBindingNew>();
			APDBICJNAJB = CHGDHFKLIFB.GMBACJEEACH<CanvasGroup>("mGrp_Mask");
			ALECGJNLLNK = CHGDHFKLIFB.GMBACJEEACH<Text>("mText_Num");
			JNIFLDMOINM = CHGDHFKLIFB.GMBACJEEACH<Text>("mText_Description");
			EIPILLCBKJD = CHGDHFKLIFB.GMBACJEEACH<SmoothMask>("mScript_Slider");
			NDIPIKGKJJM = CHGDHFKLIFB.GMBACJEEACH<Image>("mImage_BG");
			AJPNOGDCMHP = CHGDHFKLIFB.GMBACJEEACH<Button>("mChangeDes");
		}
	}

	private void JGMPLMHDOJA(Sprite IFECOKPIPNB)
	{
		if (!(IFECOKPIPNB == null))
		{
			if (ONKKKGPLGDM != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ONKKKGPLGDM);
			}
			ONKKKGPLGDM = IFECOKPIPNB;
			Singleton<AHLDGDCHIPA>.Instance.LHFIFPPHKNI(ONKKKGPLGDM);
			NDIPIKGKJJM.sprite = ONKKKGPLGDM;
		}
	}
}
