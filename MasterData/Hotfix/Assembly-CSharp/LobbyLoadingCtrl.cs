using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LobbyLoadingCtrl : MonoBehaviour
{
	private LuaBindingNew CHGDHFKLIFB;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private TextFit JNIFLDMOINM;

	private SmoothMask EIPILLCBKJD;

	private Image GBPKIOJKBPO;

	private RectTransform FBADNNDODPG;

	private static List<DFBAMJNIJOK> LDDJDPKLBCD;

	private AJKNCHEJGEA LEGOHDBAPGA;

	private uint CPODAAABELI;

	private Sprite BDOGEPMBEEP;

	private void Awake()
	{
		if (CHGDHFKLIFB == null)
		{
			CHGDHFKLIFB = GetComponent<LuaBindingNew>();
			DCLHIBHKHKB = CHGDHFKLIFB.GMBACJEEACH<Text>("mText_Name");
			ALECGJNLLNK = CHGDHFKLIFB.GMBACJEEACH<Text>("mText_Num");
			JNIFLDMOINM = CHGDHFKLIFB.GMBACJEEACH<TextFit>("mText_Description");
			EIPILLCBKJD = CHGDHFKLIFB.GMBACJEEACH<SmoothMask>("mScript_Slider");
			GBPKIOJKBPO = CHGDHFKLIFB.GMBACJEEACH<Image>("mImg_Bg");
			FBADNNDODPG = CHGDHFKLIFB.GMBACJEEACH<RectTransform>("mTrans_ImgDeco");
		}
	}

	public LobbyLoadingCtrl()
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

	private void OnDestroy()
	{
		if (BDOGEPMBEEP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BDOGEPMBEEP);
		}
	}

	public void IPNFKGMIGKJ(uint CPODAAABELI = 0u)
	{
		this.CPODAAABELI = CPODAAABELI;
		ALECGJNLLNK.text = "0%";
		if (CPODAAABELI != 0)
		{
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(this.CPODAAABELI);
			if (dataById != null)
			{
				DCLHIBHKHKB.KJKHOEOBEPE(JLDANEKNAAH: true);
				FBADNNDODPG.KJKHOEOBEPE(JLDANEKNAAH: true);
				DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.NAIMIILIFKG);
				JNIFLDMOINM.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BBILIMOGFHN);
				BDOGEPMBEEP = Singleton<JIHMNDGPNMF>.Instance.PGBKBEJEHBC(dataById.PHEBPOJAIEO);
				GBPKIOJKBPO.sprite = BDOGEPMBEEP;
			}
		}
		else
		{
			DCLHIBHKHKB.KJKHOEOBEPE(JLDANEKNAAH: false);
			FBADNNDODPG.KJKHOEOBEPE(JLDANEKNAAH: false);
			JNIFLDMOINM.text = HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.IHMIGPPBMCB.NCNPAKIJBGJ);
			BDOGEPMBEEP = Singleton<JIHMNDGPNMF>.Instance.PGBKBEJEHBC(LKPKEOCIFAI.IHMIGPPBMCB.NKAGEFMENDC);
			GBPKIOJKBPO.sprite = BDOGEPMBEEP;
		}
	}

	public void PHAPPIBPKED(int CJKIMHCCNEJ)
	{
		ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(801106, Math.Min(CJKIMHCCNEJ, 99));
		EIPILLCBKJD.FillAmount = (float)CJKIMHCCNEJ / 100f;
	}
}
