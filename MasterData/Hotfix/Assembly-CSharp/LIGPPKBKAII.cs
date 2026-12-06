using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

public class LIGPPKBKAII : FGICJGNGFLB
{
	[CompilerGenerated]
	private sealed class AJELABNMHJN
	{
		public Action trigger;

		internal void JCNAPLHCGHP()
		{
			trigger?.Invoke();
		}

		public AJELABNMHJN()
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

	private Transform OCJJGAOBAFC;

	private HIDInputBindPage LHKIBIICEFP;

	private HIDInputBindMainPage MAHPHEKDJFC;

	private List<HIDInputActionBinding> MFCOAINNEHP = new List<HIDInputActionBinding>();

	protected HIDInputBindMainPage CKAHPEJDCBC
	{
		get
		{
			if (OCJJGAOBAFC == null)
			{
				return null;
			}
			if (MAHPHEKDJFC == null)
			{
				MAHPHEKDJFC = OCJJGAOBAFC.gameObject.GetComponent<HIDInputBindMainPage>();
				if (MAHPHEKDJFC == null)
				{
					MAHPHEKDJFC = OCJJGAOBAFC.gameObject.GetComponentInParent<HIDInputBindMainPage>();
				}
			}
			return MAHPHEKDJFC;
		}
	}

	protected HIDInputBindPage DGENKCAOENC
	{
		get
		{
			if (LHKIBIICEFP == null)
			{
				LHKIBIICEFP = OCJJGAOBAFC.gameObject.GetComponent<HIDInputBindPage>();
			}
			return LHKIBIICEFP;
		}
	}

	public void IJHDOHIDJAF(RectTransform NDNOIOMJCGA)
	{
		IJHDOHIDJAF(NDNOIOMJCGA.transform);
	}

	public void LPGHBBNLIFA(Transform IIOABMACGMK)
	{
		OCJJGAOBAFC = IIOABMACGMK;
	}

	public HIDInputActionBinding PCADGMCDCHB(HIDInputBindPage EJGNAFIODKB, NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, Button ILBHDFODPJI, RectTransform MEDBFFEIMGC = null, PPMBNIEFEDN JPPAJHDGPPI = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return null;
		}
		if (CKAHPEJDCBC == null || EJGNAFIODKB == null)
		{
			return null;
		}
		if (ILBHDFODPJI == null || EKKHGACDHMG == NDLPBGGFIIO.HACJFDKDGEB.None)
		{
			return null;
		}
		if (!EJGNAFIODKB.IsInit)
		{
			EJGNAFIODKB.LPGHBBNLIFA();
		}
		HIDInputActionBinding hIDInputActionBinding = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
		hIDInputActionBinding.bindingAction = KOMKEFDIANP.Click;
		hIDInputActionBinding.uiComp = ILBHDFODPJI;
		hIDInputActionBinding.hintId = KFHKDLHKMLC;
		hIDInputActionBinding.LDEPLOLALMC(EKKHGACDHMG);
		GFPSHintContainer gFPSHintContainer = null;
		if (MEDBFFEIMGC != null)
		{
			gFPSHintContainer = MEDBFFEIMGC.GetComponent<GFPSHintContainer>();
		}
		else if (JPPAJHDGPPI != PPMBNIEFEDN.None)
		{
			hIDInputActionBinding.hintBindMode = COJLGEKFFDO.MainLabel;
			hIDInputActionBinding.indicator = JPPAJHDGPPI;
		}
		if (gFPSHintContainer != null)
		{
			hIDInputActionBinding.hintContainer = gFPSHintContainer;
		}
		EJGNAFIODKB.LNAGMGODIAE(hIDInputActionBinding, NJHOOKGFIDN: true);
		if (EJGNAFIODKB.MMEBGEMEKAN() && EJGNAFIODKB.Status == MPHHOBGBBKB.Hooked)
		{
			Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(CKAHPEJDCBC, hIDInputActionBinding, NJHOOKGFIDN: true);
		}
		MFCOAINNEHP.Add(hIDInputActionBinding);
		return hIDInputActionBinding;
	}

	public void MANDOPDKCMK(bool OLNJLCGMCGL)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && MAHPHEKDJFC != null)
		{
			MAHPHEKDJFC.MANDOPDKCMK(OLNJLCGMCGL);
		}
	}

	public HIDInputActionBinding HEGNACLEPMC(HIDInputBindPage EJGNAFIODKB, NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, Transform MEDBFFEIMGC, Action MGECHKNIMJO = null, int KFHKDLHKMLC = 0)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return null;
		}
		return GBMNNMACEMI(EJGNAFIODKB, EKKHGACDHMG, MEDBFFEIMGC, MGECHKNIMJO, KFHKDLHKMLC);
	}

	public void DHNDPMHPEJB(RectTransform NJKEGFIFOPH)
	{
		DHNDPMHPEJB(NJKEGFIFOPH.transform);
	}

	public void HAPEFBNPIIL()
	{
	}

	public void HONLKJDKKON(RectTransform NJKEGFIFOPH)
	{
		HONLKJDKKON(NJKEGFIFOPH.transform);
	}

	public HIDInputActionBinding HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, RectTransform MEDBFFEIMGC, Action MGECHKNIMJO = null, int KFHKDLHKMLC = 0)
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xE2*/;
	}

	public void EKGIFIOJFDL()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null) && !(DGENKCAOENC == null))
		{
			DGENKCAOENC.EKGIFIOJFDL();
		}
	}

	public void PDAHHMNDOGJ(Transform GEEAGJKNEPL)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM() || CKAHPEJDCBC == null)
		{
			return;
		}
		HIDInputActionBinding hIDInputActionBinding = null;
		if (DGENKCAOENC != null)
		{
			hIDInputActionBinding = DGENKCAOENC.NECICKGIIHB(GEEAGJKNEPL);
		}
		if (hIDInputActionBinding == null)
		{
			foreach (HIDInputBindPage item in CKAHPEJDCBC.BDMNJIFIPMJ())
			{
				hIDInputActionBinding = item.NECICKGIIHB(GEEAGJKNEPL);
				if (hIDInputActionBinding != null)
				{
					break;
				}
			}
		}
		if (hIDInputActionBinding != null)
		{
			if (hIDInputActionBinding.uiComp is GFPSHintContainer gFPSHintContainer)
			{
				gFPSHintContainer.EJCDAKPPOKM(NLANONOBGJO.UserHide);
			}
			else if (hIDInputActionBinding.hintContainer != null)
			{
				hIDInputActionBinding.hintContainer.EJCDAKPPOKM(NLANONOBGJO.UserHide);
			}
		}
	}

	public void BBHACHIMJDN(Transform ODDLGPEOPGF, Action JJKNCOLEFOO)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(ODDLGPEOPGF == null) && JJKNCOLEFOO != null)
		{
			GFPSNavigableGrid component = ODDLGPEOPGF.GetComponent<GFPSNavigableGrid>();
			if (!(component == null))
			{
				component.OnActiveAction = JJKNCOLEFOO;
			}
		}
	}

	public void LDLENEOGGLC(KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null))
		{
			CKAHPEJDCBC.IBNJIPPNIJI(NCIOMIIICEK);
		}
	}

	public void DGMIHEGPOFM(bool OLNJLCGMCGL)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && MAHPHEKDJFC != null)
		{
			MAHPHEKDJFC.FNKMJFNDJKL(OLNJLCGMCGL);
		}
	}

	public void MCLAGDIJIDN(RectTransform MEDBFFEIMGC, int JKHLGKJOAEA)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null) && !(MEDBFFEIMGC == null) && JKHLGKJOAEA != 0)
		{
			GFPSHintContainer component = MEDBFFEIMGC.GetComponent<GFPSHintContainer>();
			if (!(component == null))
			{
				component.DMHCGNACDFI(JKHLGKJOAEA);
			}
		}
	}

	public void KNLHDKELCAF(Transform OFMMBJAKPIN)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM() || !NCLIFGJMABN.HMPIAHGAOHN() || CKAHPEJDCBC == null || OFMMBJAKPIN == null)
		{
			return;
		}
		GFPSNavigableGrid component = OFMMBJAKPIN.GetComponent<GFPSNavigableGrid>();
		if (!(component == null))
		{
			if (component.navigableType == NavigableGridType.SuperGrid)
			{
				component.data.mSuperGrid?.CHMBEHKCGJE(0);
			}
			else
			{
				component.OEMJMBAPGAO();
			}
		}
	}

	public void LOBPLAJMABN(RectTransform NDNOIOMJCGA)
	{
		LOBPLAJMABN(NDNOIOMJCGA.transform);
	}

	public void KNLHDKELCAF(RectTransform OFMMBJAKPIN)
	{
		KNLHDKELCAF(OFMMBJAKPIN.transform);
	}

	public void LPFGCBMGACF(Transform ODDLGPEOPGF, Action JJKNCOLEFOO)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(ODDLGPEOPGF == null) && JJKNCOLEFOO != null)
		{
			GFPSNavigableGrid component = ODDLGPEOPGF.GetComponent<GFPSNavigableGrid>();
			if (!(component == null))
			{
				component.OnDeActiveAction = JJKNCOLEFOO;
			}
		}
	}

	public EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void PDAHHMNDOGJ(RectTransform GEEAGJKNEPL)
	{
		if (!(GEEAGJKNEPL == null))
		{
			PDAHHMNDOGJ(GEEAGJKNEPL.transform);
		}
	}

	public HIDInputActionBinding ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, LPNDCCNIKME JJKNCOLEFOO, PPMBNIEFEDN IIMDMPBLNOK = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return null;
		}
		return CKPODLFANOO(DGENKCAOENC, EKKHGACDHMG, JJKNCOLEFOO, IIMDMPBLNOK, KFHKDLHKMLC);
	}

	public void AKONIIKDHEC()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null))
		{
			GamepadInputModule.current.BBEDDCDELON(null);
		}
	}

	public static LIGPPKBKAII GMBACJEEACH(Transform OKAPKDNIIJH)
	{
		if (OKAPKDNIIJH == null)
		{
			Debug.LogError("BindRoot Not Valid");
			return null;
		}
		LIGPPKBKAII lIGPPKBKAII = EAHFCLCHNPL.CPHAJOBJLKL<LIGPPKBKAII>(EAHFCLCHNPL.PDGBGJBODJB.UIGamepadExtension);
		lIGPPKBKAII.LPGHBBNLIFA(OKAPKDNIIJH);
		return lIGPPKBKAII;
	}

	public void BKHIIOLAPEG(RectTransform NJKEGFIFOPH)
	{
		BKHIIOLAPEG(NJKEGFIFOPH.transform);
	}

	public void GGMBBFPLMHH()
	{
		OCJJGAOBAFC = null;
		LHKIBIICEFP = null;
		MAHPHEKDJFC = null;
		BOMPAAMLPKN();
	}

	public void MBCEAGGPGOL(Transform GEEAGJKNEPL)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null) && !(DGENKCAOENC == null) && !(GEEAGJKNEPL == null))
		{
			HIDInputActionBinding pEGKPGKABMP = DGENKCAOENC.NECICKGIIHB(GEEAGJKNEPL);
			JPHOEGPCOOL(pEGKPGKABMP);
		}
	}

	public LoopGridViewItem ADMFKOPMDKD(RectTransform ODDLGPEOPGF)
	{
		return ADMFKOPMDKD(ODDLGPEOPGF.transform);
	}

	public LoopGridViewItem ADMFKOPMDKD(Transform ODDLGPEOPGF)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM() || !NCLIFGJMABN.HMPIAHGAOHN())
		{
			return null;
		}
		if (ODDLGPEOPGF == null)
		{
			return null;
		}
		GFPSNavigableGrid component = ODDLGPEOPGF.GetComponent<GFPSNavigableGrid>();
		if (component == null || component.navigableType != NavigableGridType.SuperGrid)
		{
			return null;
		}
		return component.OGDIFOLALLN();
	}

	public void JDDIIOKDCEM(RectTransform ODDLGPEOPGF, Transform CKFNLEDBAAG, bool MJCHDMEICGH = false)
	{
		if (!(ODDLGPEOPGF == null))
		{
			JDDIIOKDCEM(ODDLGPEOPGF.transform, CKFNLEDBAAG, MJCHDMEICGH);
		}
	}

	public void EDHIDLHBKEF(GFPSHintContainer KGNMBIOBCLO)
	{
		if (!(KGNMBIOBCLO == null))
		{
			KGNMBIOBCLO.FODDKIJLOPH(NLANONOBGJO.UserHide);
		}
	}

	private HIDInputActionBinding CKPODLFANOO(HIDInputBindPage EJGNAFIODKB, NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, LPNDCCNIKME JJKNCOLEFOO, PPMBNIEFEDN IIMDMPBLNOK = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return null;
		}
		if (CKAHPEJDCBC == null || EJGNAFIODKB == null)
		{
			return null;
		}
		if (JJKNCOLEFOO == null || EKKHGACDHMG == NDLPBGGFIIO.HACJFDKDGEB.None)
		{
			return null;
		}
		if (!EJGNAFIODKB.IsInit)
		{
			EJGNAFIODKB.LPGHBBNLIFA();
		}
		HIDInputActionBinding hIDInputActionBinding = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
		hIDInputActionBinding.LDEPLOLALMC(EKKHGACDHMG);
		hIDInputActionBinding.bindingAction = KOMKEFDIANP.Callback;
		hIDInputActionBinding.ActionTrigger = JJKNCOLEFOO;
		hIDInputActionBinding.hintBindMode = COJLGEKFFDO.MainLabel;
		hIDInputActionBinding.indicator = IIMDMPBLNOK;
		hIDInputActionBinding.hintId = KFHKDLHKMLC;
		EJGNAFIODKB.LNAGMGODIAE(hIDInputActionBinding, NJHOOKGFIDN: true);
		if (EJGNAFIODKB.MMEBGEMEKAN() && EJGNAFIODKB.Status == MPHHOBGBBKB.Hooked)
		{
			Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(CKAHPEJDCBC, hIDInputActionBinding, NJHOOKGFIDN: true);
		}
		MFCOAINNEHP.Add(hIDInputActionBinding);
		return hIDInputActionBinding;
	}

	public void MDJGLLHBPHO(bool NMBFAHLNFFF)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null))
		{
			CKAHPEJDCBC.HPJINMPKBEM(NMBFAHLNFFF);
		}
	}

	public void BKHIIOLAPEG(Transform NJKEGFIFOPH)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null) && !(NJKEGFIFOPH == null))
		{
			NavigableGridBase component = NJKEGFIFOPH.GetComponent<NavigableGridBase>();
			if (!(component == null))
			{
				component.enabled = false;
			}
		}
	}

	public void JPHOEGPCOOL(HIDInputActionBinding PEGKPGKABMP)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null) && PEGKPGKABMP != null)
		{
			if (PEGKPGKABMP.BindRoot is HIDInputBindPage hIDInputBindPage)
			{
				hIDInputBindPage.LNAGMGODIAE(PEGKPGKABMP, NJHOOKGFIDN: false);
			}
			Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(CKAHPEJDCBC, PEGKPGKABMP, NJHOOKGFIDN: false);
			EAHFCLCHNPL.MGBABOEPEIH(PEGKPGKABMP);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public HIDInputActionBinding PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, RectTransform GEEAGJKNEPL, RectTransform MEDBFFEIMGC = null, PPMBNIEFEDN JPPAJHDGPPI = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		return PCADGMCDCHB(EKKHGACDHMG, GEEAGJKNEPL.transform, MEDBFFEIMGC, JPPAJHDGPPI, KFHKDLHKMLC);
	}

	public void GPOJEDNBGIM(Transform NJKEGFIFOPH)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null) && !(NJKEGFIFOPH == null))
		{
			NavigableGridBase component = NJKEGFIFOPH.GetComponent<NavigableGridBase>();
			if (!(component == null))
			{
				component.enabled = true;
			}
		}
	}

	public void IJHDOHIDJAF(Transform NDNOIOMJCGA)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null) && !(NDNOIOMJCGA == null))
		{
			NDNOIOMJCGA.GetComponent<HIDInputBindPage>()?.ILLIIPANEOH();
		}
	}

	public void GPOJEDNBGIM(RectTransform NJKEGFIFOPH)
	{
		GPOJEDNBGIM(NJKEGFIFOPH.transform);
	}

	public void NPKPGKBHBGG(RectTransform GEEAGJKNEPL)
	{
		if (!(GEEAGJKNEPL == null))
		{
			NPKPGKBHBGG(GEEAGJKNEPL.transform);
		}
	}

	public void DHNDPMHPEJB(Transform NJKEGFIFOPH)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null) && !(NJKEGFIFOPH == null))
		{
			NavigableGridBase component = NJKEGFIFOPH.GetComponent<NavigableGridBase>();
			if (!(component == null))
			{
				GamepadInputModule.current.BBEDDCDELON(component);
			}
		}
	}

	public void NNOLIKPFIEE()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null))
		{
			CKAHPEJDCBC.LOBPLAJMABN();
		}
	}

	public void HONLKJDKKON(Transform NJKEGFIFOPH)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null) && !(NJKEGFIFOPH == null))
		{
			NavigableGridBase component = NJKEGFIFOPH.GetComponent<NavigableGridBase>();
			if (!(component == null))
			{
				GamepadInputModule.current.GPIGJBAODPG(component);
			}
		}
	}

	public void BOMPAAMLPKN()
	{
		if (MFCOAINNEHP == null || MFCOAINNEHP.Count <= 0)
		{
			return;
		}
		foreach (HIDInputActionBinding item in MFCOAINNEHP)
		{
			JPHOEGPCOOL(item);
		}
		MFCOAINNEHP.Clear();
	}

	public NavigableGridBase BEFLEJOKBMF()
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return null;
		}
		if (CKAHPEJDCBC == null)
		{
			return null;
		}
		return GamepadInputModule.current.BEFLEJOKBMF(CKAHPEJDCBC) as NavigableGridBase;
	}

	public HIDInputActionBinding PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, Button ILBHDFODPJI, RectTransform MEDBFFEIMGC = null, PPMBNIEFEDN JPPAJHDGPPI = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return null;
		}
		if (CKAHPEJDCBC == null || DGENKCAOENC == null)
		{
			return null;
		}
		if (ILBHDFODPJI == null || EKKHGACDHMG == NDLPBGGFIIO.HACJFDKDGEB.None)
		{
			return null;
		}
		return PCADGMCDCHB(DGENKCAOENC, EKKHGACDHMG, ILBHDFODPJI, MEDBFFEIMGC, JPPAJHDGPPI, KFHKDLHKMLC);
	}

	private HIDInputActionBinding GBMNNMACEMI(HIDInputBindPage EJGNAFIODKB, NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, Transform MEDBFFEIMGC, Action MGECHKNIMJO = null, int KFHKDLHKMLC = 0)
	{
		AJELABNMHJN CS_0024_003C_003E8__locals3 = new AJELABNMHJN();
		CS_0024_003C_003E8__locals3.trigger = MGECHKNIMJO;
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return null;
		}
		if (CKAHPEJDCBC == null || EJGNAFIODKB == null)
		{
			return null;
		}
		if (MEDBFFEIMGC == null || EKKHGACDHMG == NDLPBGGFIIO.HACJFDKDGEB.None)
		{
			return null;
		}
		GFPSHintContainer component = MEDBFFEIMGC.GetComponent<GFPSHintContainer>();
		if (component == null)
		{
			return null;
		}
		if (!EJGNAFIODKB.IsInit)
		{
			EJGNAFIODKB.LPGHBBNLIFA();
		}
		HIDInputActionBinding hIDInputActionBinding = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
		hIDInputActionBinding.bindingAction = KOMKEFDIANP.Click;
		hIDInputActionBinding.uiComp = component;
		hIDInputActionBinding.LDEPLOLALMC(EKKHGACDHMG);
		hIDInputActionBinding.hintId = KFHKDLHKMLC;
		if (CS_0024_003C_003E8__locals3.trigger != null)
		{
			component.BOJHPNFPCHH(() =>
			{
				CS_0024_003C_003E8__locals3.trigger?.Invoke();
			});
		}
		EJGNAFIODKB.LNAGMGODIAE(hIDInputActionBinding, NJHOOKGFIDN: true);
		if (EJGNAFIODKB.MMEBGEMEKAN() && EJGNAFIODKB.Status == MPHHOBGBBKB.Hooked)
		{
			Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(CKAHPEJDCBC, hIDInputActionBinding, NJHOOKGFIDN: true);
		}
		MFCOAINNEHP.Add(hIDInputActionBinding);
		return hIDInputActionBinding;
	}

	public void PFEFGEDNDDL(GFPSHintContainer KGNMBIOBCLO)
	{
		if (!(KGNMBIOBCLO == null))
		{
			KGNMBIOBCLO.EJCDAKPPOKM(NLANONOBGJO.UserHide);
		}
	}

	public HIDInputActionBinding HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, Transform MEDBFFEIMGC, Action MGECHKNIMJO = null, int KFHKDLHKMLC = 0)
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xE2*/;
	}

	public void JDDIIOKDCEM(Transform ODDLGPEOPGF, Transform CKFNLEDBAAG, bool MJCHDMEICGH = false)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && NCLIFGJMABN.HMPIAHGAOHN() && !(ODDLGPEOPGF == null) && !(CKFNLEDBAAG == null) && CKFNLEDBAAG.IsChildOf(ODDLGPEOPGF))
		{
			GFPSNavigableGrid component = ODDLGPEOPGF.GetComponent<GFPSNavigableGrid>();
			if (!(component == null))
			{
				component.BPJPIHBMKKP(CKFNLEDBAAG, MJCHDMEICGH);
			}
		}
	}

	public HIDInputActionBinding ELDBBLFAKNG(HIDInputBindPage EJGNAFIODKB, NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, LPNDCCNIKME JJKNCOLEFOO, PPMBNIEFEDN IIMDMPBLNOK = PPMBNIEFEDN.None)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return null;
		}
		return CKPODLFANOO(EJGNAFIODKB, EKKHGACDHMG, JJKNCOLEFOO, IIMDMPBLNOK);
	}

	public HIDInputActionBinding PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, Transform GEEAGJKNEPL, RectTransform MEDBFFEIMGC = null, PPMBNIEFEDN JPPAJHDGPPI = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return null;
		}
		if (CKAHPEJDCBC == null || DGENKCAOENC == null)
		{
			return null;
		}
		if (GEEAGJKNEPL == null || EKKHGACDHMG == NDLPBGGFIIO.HACJFDKDGEB.None)
		{
			return null;
		}
		GFPSHintContainer component = GEEAGJKNEPL.GetComponent<GFPSHintContainer>();
		if (component != null)
		{
			return HEGNACLEPMC(EKKHGACDHMG, component.transform, null, KFHKDLHKMLC);
		}
		Button componentInChildren = GEEAGJKNEPL.GetComponentInChildren<Button>();
		if (componentInChildren == null)
		{
			return null;
		}
		return PCADGMCDCHB(DGENKCAOENC, EKKHGACDHMG, componentInChildren, MEDBFFEIMGC, JPPAJHDGPPI, KFHKDLHKMLC);
	}

	public void IFFEBLMKDKP(Transform NJKEGFIFOPH, bool ECACABAAFDJ)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null) && !(NJKEGFIFOPH == null))
		{
			NavigableGridBase component = NJKEGFIFOPH.GetComponent<NavigableGridBase>();
			if (!(component == null))
			{
				component.enabled = ECACABAAFDJ;
			}
		}
	}

	public KOOODOBOGBA.OFPKOLFGBEM GKDLMBNDBIE()
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return (KOOODOBOGBA.OFPKOLFGBEM)0;
		}
		if (CKAHPEJDCBC == null)
		{
			return (KOOODOBOGBA.OFPKOLFGBEM)0;
		}
		return CKAHPEJDCBC.UIGroup;
	}

	public void LOBPLAJMABN(Transform NDNOIOMJCGA)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(CKAHPEJDCBC == null) && !(NDNOIOMJCGA == null))
		{
			NDNOIOMJCGA.GetComponent<HIDInputBindPage>()?.JHPBPHNNDNB();
		}
	}

	public RectTransform JOGCAHGFLCN(RectTransform LFJLHONAEBF)
	{
		if (LFJLHONAEBF == null)
		{
			return null;
		}
		GFPSHintContainer component = LFJLHONAEBF.GetComponent<GFPSHintContainer>();
		if (component == null)
		{
			return null;
		}
		component.CBIPLGMGOHJ();
		if (component.JMMBMPEOOIA() == null)
		{
			return null;
		}
		return component.LCJPNLCNHMO;
	}

	public bool FEDNPAPIMFJ()
	{
		return true;
	}

	public void NPKPGKBHBGG(Transform GEEAGJKNEPL)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM() || CKAHPEJDCBC == null)
		{
			return;
		}
		HIDInputActionBinding hIDInputActionBinding = null;
		if (DGENKCAOENC != null)
		{
			hIDInputActionBinding = DGENKCAOENC.NECICKGIIHB(GEEAGJKNEPL);
		}
		if (hIDInputActionBinding == null)
		{
			foreach (HIDInputBindPage item in CKAHPEJDCBC.BDMNJIFIPMJ())
			{
				hIDInputActionBinding = item.NECICKGIIHB(GEEAGJKNEPL);
				if (hIDInputActionBinding != null)
				{
					break;
				}
			}
		}
		if (hIDInputActionBinding != null)
		{
			if (hIDInputActionBinding.uiComp is GFPSHintContainer gFPSHintContainer)
			{
				gFPSHintContainer.FODDKIJLOPH(NLANONOBGJO.UserHide);
			}
			else if (hIDInputActionBinding.hintContainer != null)
			{
				hIDInputActionBinding.hintContainer.FODDKIJLOPH(NLANONOBGJO.UserHide);
			}
		}
	}

	public void FEMHHBGDKPF(Transform GEEAGJKNEPL, bool DCNCKLOKFJM)
	{
		if (!(GEEAGJKNEPL == null))
		{
			if (DCNCKLOKFJM)
			{
				NPKPGKBHBGG(GEEAGJKNEPL);
			}
			else
			{
				PDAHHMNDOGJ(GEEAGJKNEPL);
			}
		}
	}

	public GFPSHintContainer LLFILOPOEAI(PPMBNIEFEDN LNPAMCBEKCL)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return null;
		}
		if (CKAHPEJDCBC == null)
		{
			return null;
		}
		return CKAHPEJDCBC.LLFILOPOEAI(LNPAMCBEKCL);
	}

	public void PKIGGPEMOPA(Transform GEEAGJKNEPL, int MLIFPOFBLAD)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM() || CKAHPEJDCBC == null)
		{
			return;
		}
		HIDInputActionBinding hIDInputActionBinding = null;
		if (DGENKCAOENC != null)
		{
			hIDInputActionBinding = DGENKCAOENC.NECICKGIIHB(GEEAGJKNEPL);
		}
		if (hIDInputActionBinding == null)
		{
			foreach (HIDInputBindPage item in CKAHPEJDCBC.BDMNJIFIPMJ())
			{
				hIDInputActionBinding = item.NECICKGIIHB(GEEAGJKNEPL);
				if (hIDInputActionBinding != null)
				{
					break;
				}
			}
		}
		if (hIDInputActionBinding == null)
		{
			return;
		}
		hIDInputActionBinding.hintId = MLIFPOFBLAD;
		if (hIDInputActionBinding.IsBind)
		{
			GFPSHintContainer hintContainer;
			if (hIDInputActionBinding.uiComp is GFPSHintContainer gFPSHintContainer)
			{
				gFPSHintContainer.DMHCGNACDFI(MLIFPOFBLAD);
			}
			else if ((object)(hintContainer = hIDInputActionBinding.hintContainer) != null)
			{
				hintContainer.DMHCGNACDFI(MLIFPOFBLAD);
			}
		}
	}
}
