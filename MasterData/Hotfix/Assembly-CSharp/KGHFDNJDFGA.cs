using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KGHFDNJDFGA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NGNIEJMMAJH
	{
		public EHHOIKPPCHM HMMAMFGIOOA;

		public Action<JKJKJPEBPNI> EKNGGLBKLLF;

		public uint NCAECGHGNMO;

		public bool GCBGFNMMGJC;

		public NGNIEJMMAJH()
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

	private BNAIHFKJIPK KIJBNCELOOG;

	private EHHOIKPPCHM OJCCFPONFAC;

	private Action<JKJKJPEBPNI> JJKNCOLEFOO;

	private JKJKJPEBPNI NOCNDONHKDD;

	private List<JNJGMKLLICE> ODGMDIOGGKJ;

	private FFOKLPLMDBJ IKKHONMBLKG;

	private List<FFOKLPLMDBJ> ODBOIIFOPKA = new List<FFOKLPLMDBJ>();

	private List<GPDKGJNAOKO> JNDHBEEKGBN;

	private List<HGOCGFLJGEH> DDELJEPHLDE;

	private List<JKJKJPEBPNI> MJNLJPIGGKN = new List<JKJKJPEBPNI>();

	private uint KGEAHBGHDKO;

	private bool GOJCHPNIBKM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private ScrollListChild KOAOKFEEHHA;

	private Text PNDCIAEAIHM;

	private ScrollListChild FAALMOIFKAC;

	private Button GDAFPBPJKPG;

	[CompilerGenerated]
	private bool BLLKDLCAOGH(JNJGMKLLICE OHGNCLJIIIE)
	{
		return OHGNCLJIIIE.IDCDOBMGOKG != KGEAHBGHDKO;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		BBAHFHJFANH();
	}

	private void MMGLENHKBDA()
	{
		IKKHONMBLKG = null;
		ODBOIIFOPKA = Singleton<ELCLECKEIGP>.Instance.BGGHANDHMPL(OJCCFPONFAC.GCOIMLPPGIH);
	}

	private void DHLPBPECLAC(JKJKJPEBPNI OIAPNLFMIFI)
	{
		if (NOCNDONHKDD != null)
		{
			NOCNDONHKDD.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		NOCNDONHKDD = OIAPNLFMIFI;
		NOCNDONHKDD.NKKEJDKGIKJ(GFDABLKFBKG: true);
	}

	private void BBAHFHJFANH()
	{
		ODGMDIOGGKJ = Singleton<ELCLECKEIGP>.Instance.OKNMPCLFLJC(OJCCFPONFAC.GCOIMLPPGIH);
		IKKHONMBLKG = Singleton<ELCLECKEIGP>.Instance.JFHGOCOJJEB(OJCCFPONFAC.OEEJMMKLOLE);
		JNDHBEEKGBN = Singleton<OCOKBDONLOK>.Instance.PMDJJNPAIPB(OJCCFPONFAC.GCOIMLPPGIH);
		DDELJEPHLDE = Singleton<ELCLECKEIGP>.Instance.LPDNFJKONPM(OJCCFPONFAC.GCOIMLPPGIH, OJCCFPONFAC.OEEJMMKLOLE);
		if (KGEAHBGHDKO != 0)
		{
			HJAKJFGEFCI();
		}
		if (GOJCHPNIBKM)
		{
			MMGLENHKBDA();
		}
		foreach (JKJKJPEBPNI item in MJNLJPIGGKN)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < ODGMDIOGGKJ.Count; i++)
		{
			JKJKJPEBPNI jKJKJPEBPNI;
			if (i < MJNLJPIGGKN.Count)
			{
				jKJKJPEBPNI = MJNLJPIGGKN.get_Item(i);
			}
			else
			{
				jKJKJPEBPNI = new JKJKJPEBPNI(FAALMOIFKAC.GHHMGPGKEBD());
				MJNLJPIGGKN.Add(jKJKJPEBPNI);
			}
			jKJKJPEBPNI.PKBKGFGNFBL(ODGMDIOGGKJ.get_Item(i), DHLPBPECLAC);
			jKJKJPEBPNI.AGHHMENBCAK(IDJOLHPECMD: true);
			if (i == 0)
			{
				DHLPBPECLAC(jKJKJPEBPNI);
			}
		}
		CHHIJHEHMNA(IKKHONMBLKG);
		foreach (FFOKLPLMDBJ item2 in ODBOIIFOPKA)
		{
			CHHIJHEHMNA(item2);
		}
		JNDHBEEKGBN.Sort((GPDKGJNAOKO a, GPDKGJNAOKO b) => a.IPEKHAONMNO.CompareTo(b.IPEKHAONMNO));
		for (int num = 0; num < JNDHBEEKGBN.Count; num++)
		{
			int num2 = num + ODGMDIOGGKJ.Count + ((IKKHONMBLKG != null) ? 1 : 0);
			JKJKJPEBPNI jKJKJPEBPNI2;
			if (num2 < MJNLJPIGGKN.Count)
			{
				jKJKJPEBPNI2 = MJNLJPIGGKN.get_Item(num2);
			}
			else
			{
				jKJKJPEBPNI2 = new JKJKJPEBPNI(FAALMOIFKAC.GHHMGPGKEBD());
				MJNLJPIGGKN.Add(jKJKJPEBPNI2);
			}
			jKJKJPEBPNI2.BLOCKPBJLBO(JNDHBEEKGBN.get_Item(num), num, DHLPBPECLAC);
			jKJKJPEBPNI2.AGHHMENBCAK(IDJOLHPECMD: true);
			if (num2 == 0)
			{
				DHLPBPECLAC(jKJKJPEBPNI2);
			}
		}
		for (int num3 = 0; num3 < DDELJEPHLDE.Count; num3++)
		{
			int num4 = num3 + ODGMDIOGGKJ.Count + JNDHBEEKGBN.Count + ((IKKHONMBLKG != null) ? 1 : 0);
			JKJKJPEBPNI jKJKJPEBPNI3;
			if (num4 < MJNLJPIGGKN.Count)
			{
				jKJKJPEBPNI3 = MJNLJPIGGKN.get_Item(num4);
			}
			else
			{
				jKJKJPEBPNI3 = new JKJKJPEBPNI(FAALMOIFKAC.GHHMGPGKEBD());
				MJNLJPIGGKN.Add(jKJKJPEBPNI3);
			}
			jKJKJPEBPNI3.PKBKGFGNFBL(DDELJEPHLDE.get_Item(num3), DHLPBPECLAC);
			jKJKJPEBPNI3.AGHHMENBCAK(IDJOLHPECMD: true);
			if (num4 == 0)
			{
				DHLPBPECLAC(jKJKJPEBPNI3);
			}
		}
		PNDCIAEAIHM.text = HOMJKCMHFCE.OEFJKLGKDEC(810069);
		if (KIJBNCELOOG == null)
		{
			KIJBNCELOOG = new BNAIHFKJIPK(KOAOKFEEHHA.GHHMGPGKEBD());
		}
		KIJBNCELOOG.HIFJHEGMBHF(OJCCFPONFAC);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (JKJKJPEBPNI item in MJNLJPIGGKN)
		{
			item.MHEEICBDOEE();
		}
		MJNLJPIGGKN.Clear();
		if (KIJBNCELOOG != null)
		{
			KIJBNCELOOG.MHEEICBDOEE();
			KIJBNCELOOG = null;
		}
	}

	[CompilerGenerated]
	private bool MNGAAEDEBPE(HGOCGFLJGEH OHGNCLJIIIE)
	{
		return OHGNCLJIIIE.FGGOFDJBDKM != KGEAHBGHDKO;
	}

	public KGHFDNJDFGA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is NGNIEJMMAJH nGNIEJMMAJH)
		{
			OJCCFPONFAC = nGNIEJMMAJH.HMMAMFGIOOA;
			JJKNCOLEFOO = nGNIEJMMAJH.EKNGGLBKLLF;
			KGEAHBGHDKO = nGNIEJMMAJH.NCAECGHGNMO;
			GOJCHPNIBKM = nGNIEJMMAJH.GCBGFNMMGJC;
		}
	}

	private void EAIELJDFLDI()
	{
		AHPKDCHMMLK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (NOCNDONHKDD != null)
			{
				JJKNCOLEFOO?.Invoke(NOCNDONHKDD);
				OBBAHOMKLNP();
			}
		});
		EFNGIBDCLCK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
		MDOKDHOMPNJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
	}

	[CompilerGenerated]
	private void AAJEGICECEK(GameObject PJIBLJBPEAO)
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

	[CompilerGenerated]
	private void ELAJPONDFPF(GameObject PJIBLJBPEAO)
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

	[CompilerGenerated]
	private void KOLCALOKPDE(GameObject PJIBLJBPEAO)
	{
		if (NOCNDONHKDD != null)
		{
			JJKNCOLEFOO?.Invoke(NOCNDONHKDD);
			OBBAHOMKLNP();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
	}

	private void HJAKJFGEFCI()
	{
		ODGMDIOGGKJ = ODGMDIOGGKJ.Where((JNJGMKLLICE OHGNCLJIIIE) => OHGNCLJIIIE.IDCDOBMGOKG != KGEAHBGHDKO).ToList();
		if (IKKHONMBLKG != null && IKKHONMBLKG.IDCDOBMGOKG == KGEAHBGHDKO)
		{
			IKKHONMBLKG = null;
		}
		if (KGEAHBGHDKO == 102)
		{
			JNDHBEEKGBN = new List<GPDKGJNAOKO>();
		}
		DDELJEPHLDE = DDELJEPHLDE.Where((HGOCGFLJGEH OHGNCLJIIIE) => OHGNCLJIIIE.FGGOFDJBDKM != KGEAHBGHDKO).ToList();
	}

	[CompilerGenerated]
	private void ADPMAFELKDD(GameObject PJIBLJBPEAO)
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

	[CompilerGenerated]
	private void CHHIJHEHMNA(FFOKLPLMDBJ FJDIHJEKDDL)
	{
		if (FJDIHJEKDDL != null)
		{
			int count = ODGMDIOGGKJ.Count;
			JKJKJPEBPNI jKJKJPEBPNI;
			if (MJNLJPIGGKN.Count > 0)
			{
				jKJKJPEBPNI = MJNLJPIGGKN.get_Item(0);
			}
			else
			{
				jKJKJPEBPNI = new JKJKJPEBPNI(FAALMOIFKAC.GHHMGPGKEBD());
				MJNLJPIGGKN.Add(jKJKJPEBPNI);
			}
			jKJKJPEBPNI.PKBKGFGNFBL(FJDIHJEKDDL, DHLPBPECLAC);
			jKJKJPEBPNI.AGHHMENBCAK(IDJOLHPECMD: true);
			if (count == 0)
			{
				DHLPBPECLAC(jKJKJPEBPNI);
			}
		}
	}
}
