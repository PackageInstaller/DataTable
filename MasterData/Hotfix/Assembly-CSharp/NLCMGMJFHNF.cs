using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NLCMGMJFHNF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class EKBMKAOIGFH
	{
		public uint BBADBPKMNDA;

		public string NDOGKDJCBGJ;

		public string EOLFAEMALIK;

		public string JOGPJFNHPIO;

		public string KEPFOCNKMLC;

		public Action FALCDMCOLAO;

		public EKBMKAOIGFH()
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

	private EKBMKAOIGFH LOCOPFKAMLB;

	private int KPIKBIDPKIA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private RaidSpineAnimation KIOIAPDPBOF;

	private RaidSpineAnimation LLPDHJIFDKE;

	private Text LMGKEGAJDJE;

	private Text GHKFPDKJFFK;

	private UIReplaceSkin PHCECPODPJA;

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
		LOCOPFKAMLB.FALCDMCOLAO?.Invoke();
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
	}

	[CompilerGenerated]
	private void HIALCIBDIEE(string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object CHLOOJCBMLD)
	{
		if (!(BPHHALPPCME is GameObject gameObject))
		{
			return;
		}
		GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
		if (component != null)
		{
			component.DJIOLGHPPHJ = false;
			component.spine.enabled = true;
			component.DFGBMGNIAOB(NMBFAHLNFFF: true);
			try
			{
				component.PBEDHJLFBHF(LOCOPFKAMLB.NDOGKDJCBGJ);
			}
			catch (Exception)
			{
				component.PBEDHJLFBHF("default");
			}
			KIOIAPDPBOF.PKBOPPHBMCE(component);
			KIOIAPDPBOF.PADJHECFOCO(DGPJMFAGAMP);
		}
		else
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KIOIAPDPBOF = EBPOFLJGDIC.GMBACJEEACH<RaidSpineAnimation>("mAni_EnmeyRoot");
		LLPDHJIFDKE = EBPOFLJGDIC.GMBACJEEACH<RaidSpineAnimation>("mAni_GunRoot");
		LMGKEGAJDJE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EnemyName");
		GHKFPDKJFFK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunName");
		PHCECPODPJA = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mSkin_Theme");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (LOCOPFKAMLB != null)
		{
			HFKAEGCLGKO.HODENJDBHLB(LOCOPFKAMLB.BBADBPKMNDA, PHCECPODPJA);
			GHKFPDKJFFK.text = LOCOPFKAMLB.KEPFOCNKMLC;
			LMGKEGAJDJE.text = LOCOPFKAMLB.JOGPJFNHPIO;
			LPFMCAJHENM();
		}
	}

	[CompilerGenerated]
	private void BCNICEMOHBJ(string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object CHLOOJCBMLD)
	{
		if (!(BPHHALPPCME is GameObject gameObject))
		{
			return;
		}
		GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
		if (component != null)
		{
			component.DJIOLGHPPHJ = false;
			component.spine.enabled = true;
			component.DFGBMGNIAOB(NMBFAHLNFFF: true);
			try
			{
				component.PBEDHJLFBHF(LOCOPFKAMLB.EOLFAEMALIK);
			}
			catch (Exception)
			{
				component.PBEDHJLFBHF("default");
			}
			LLPDHJIFDKE.PKBOPPHBMCE(component);
			LLPDHJIFDKE.PADJHECFOCO(DGPJMFAGAMP);
		}
		else
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
	}

	private void LPFMCAJHENM()
	{
		Singleton<JIHMNDGPNMF>.Instance.CDEMICMKGBD(LOCOPFKAMLB.NDOGKDJCBGJ, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object CHLOOJCBMLD) =>
		{
			if (BPHHALPPCME is GameObject gameObject)
			{
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if (component != null)
				{
					component.DJIOLGHPPHJ = false;
					component.spine.enabled = true;
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
					try
					{
						component.PBEDHJLFBHF(LOCOPFKAMLB.NDOGKDJCBGJ);
					}
					catch (Exception)
					{
						component.PBEDHJLFBHF("default");
					}
					KIOIAPDPBOF.PKBOPPHBMCE(component);
					KIOIAPDPBOF.PADJHECFOCO(DGPJMFAGAMP);
				}
				else
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
			}
		});
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(LOCOPFKAMLB.EOLFAEMALIK, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object CHLOOJCBMLD) =>
		{
			if (BPHHALPPCME is GameObject gameObject)
			{
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if (component != null)
				{
					component.DJIOLGHPPHJ = false;
					component.spine.enabled = true;
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
					try
					{
						component.PBEDHJLFBHF(LOCOPFKAMLB.EOLFAEMALIK);
					}
					catch (Exception)
					{
						component.PBEDHJLFBHF("default");
					}
					LLPDHJIFDKE.PKBOPPHBMCE(component);
					LLPDHJIFDKE.PADJHECFOCO(DGPJMFAGAMP);
				}
				else
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
			}
		});
	}

	public NLCMGMJFHNF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		LOCOPFKAMLB = BLBAOLKJKLI.CEGOMBCLFEM as EKBMKAOIGFH;
	}

	private void DGPJMFAGAMP()
	{
		KPIKBIDPKIA--;
		if (KPIKBIDPKIA <= 0)
		{
			OBBAHOMKLNP();
		}
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
