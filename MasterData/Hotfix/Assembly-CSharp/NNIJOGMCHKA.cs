using System.Collections.Generic;
using CommonFrameWork;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.EventSystems;

public class NNIJOGMCHKA : global::MMAJNENNFBA<NNIJOGMCHKA>
{
	private Dictionary<NDLPBGGFIIO.FGBGIFJMMGI, PlatformInputModuleBase> KIPNMCGDACI;

	private NDLPBGGFIIO.FGBGIFJMMGI FIJEPOHKKFN;

	private bool GNHCLHLFCOB;

	private ProfilerMarker OGODBOAOLCG = new ProfilerMarker("HIDInputSystemTick");

	private HOKJLPADDBM LBAGFFMFJLC;

	public bool KDAAJFHBEBE;

	private float LPGENKHKAMF;

	public EAHFCLCHNPL NFAPJNHNLKI = new EAHFCLCHNPL();

	public bool IPAOLJKABNI => GNHCLHLFCOB;

	public static HIDDebugGamepadMouse NGMKFHLINNN
	{
		get
		{
			if (Singleton<NNIJOGMCHKA>.Instance != null && Singleton<NNIJOGMCHKA>.Instance.LBAGFFMFJLC != null)
			{
				return Singleton<NNIJOGMCHKA>.Instance.LBAGFFMFJLC.FKPDDJGLDFN;
			}
			return null;
		}
	}

	public PlatformInputModuleBase BCJJHEABMHO => LBAGFFMFJLC.PAJDABDHGFB;

	private void OMPGLMHDPLM()
	{
	}

	public bool HCBNINCPCDO()
	{
		if (LBAGFFMFJLC == null)
		{
			return false;
		}
		if (IFPDJCEMGGB())
		{
			return true;
		}
		if (IIFOFHCJNLO())
		{
			return true;
		}
		return LBAGFFMFJLC.ECKGFICPNKE;
	}

	protected CNEOEMPICIF IHEAODEOFPP(KOOODOBOGBA.OFPKOLFGBEM NLNIODAMACF, NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		foreach (KeyValuePair<CNEOEMPICIF, KeyValuePair<NDLPBGGFIIO.HACJFDKDGEB, KOOODOBOGBA.OFPKOLFGBEM>> item in LBAGFFMFJLC.FDCLHHODDIM)
		{
			if ((item.Value.Value & NLNIODAMACF) > (KOOODOBOGBA.OFPKOLFGBEM)0 && item.Value.Key == EKKHGACDHMG)
			{
				return item.Key;
			}
		}
		return null;
	}

	private void LPGHBBNLIFA()
	{
		MEDEIOEALMB();
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			OMPGLMHDPLM();
			IIFONFHECGP();
			DAFFDGODHMP();
			KJMFFJJGBNA();
			CCHDHNLKGMF();
			NDLPBGGFIIO.HNPOHKHPINL();
			if (NCLIFGJMABN.LLJLMJPDLDB() == FCOLKDDJFNI.ColdPlug)
			{
				NDLPBGGFIIO.IHMEJCGAIDA();
			}
		}
		else
		{
			PCKAPKFGGCD();
			if (NCLIFGJMABN.OEJDGJCOJKK())
			{
				GFInput.EnsureVirtualCursor();
			}
		}
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			HOKJLPADDBM.CANGCCCPKMH.GGIKAPJFCNL<VietnameseIMEHotfixManager>().IAFLLIPECAA();
		}
		else
		{
			HOKJLPADDBM.CANGCCCPKMH.GetComponent<VietnameseIMEHotfixManager>()?.IPEIBOEGCBE();
		}
	}

	public HOKJLPADDBM EMLACPILNKI()
	{
		return LBAGFFMFJLC;
	}

	private void IIFONFHECGP()
	{
		HOKJLPADDBM.LJONJKIOOFP = HOKJLPADDBM.CANGCCCPKMH.gameObject.GGIKAPJFCNL<GFSelectableProxy>();
	}

	public bool IFPDJCEMGGB()
	{
		return GFGamepadUltraSkillMaskTimeline.masks.Count > 0;
	}

	public void EHPANKPBPDC()
	{
		Debug.Log("ValidResLoad - HIDInputSystem");
		NDLPBGGFIIO.LMOMABHBDPI();
		if (LBAGFFMFJLC != null && LBAGFFMFJLC.CCHPBMLEGCN != null && LBAGFFMFJLC.CCHPBMLEGCN.PGBMEDGPFCN() && NCLIFGJMABN.KMAGMOFBKMM())
		{
			OFFDDFPDBGN();
			OMLODACAFAM(NDLPBGGFIIO.FGBGIFJMMGI.Gamepad);
		}
	}

	private void BDFGKPLCNHG(NDLPBGGFIIO.FGBGIFJMMGI FOMFAONJJPG)
	{
		if (FOMFAONJJPG != LBAGFFMFJLC.FLKDMMHGDBG)
		{
			if (LBAGFFMFJLC.PAJDABDHGFB != null)
			{
				LBAGFFMFJLC.PAJDABDHGFB.HMEKFIKMPND();
			}
			LBAGFFMFJLC.PAJDABDHGFB = KIPNMCGDACI.get_Item(FOMFAONJJPG);
			LBAGFFMFJLC.FLKDMMHGDBG = FOMFAONJJPG;
			LBAGFFMFJLC.PAJDABDHGFB.CLMHKIKNFKA();
			LBAGFFMFJLC.HBMHOPPOHKC?.OnSwitchPlatform(FOMFAONJJPG);
		}
	}

	private void JGOIDEECLAG()
	{
		APLBGNPGGEE();
		if (!NDLPBGGFIIO.HJNBMOAKBCH())
		{
			JABFHONMAPL();
			LBAGFFMFJLC.PAJDABDHGFB?.DJDHCBOKDCK();
		}
	}

	private void EDPDJFGDPCA(HIDInputActionBinding JDKDJLCFCCE)
	{
		if (JDKDJLCFCCE != null && JDKDJLCFCCE.Interaction != null && JDKDJLCFCCE.Interaction is CoButtonInteraction { coAction: not NDLPBGGFIIO.HACJFDKDGEB.None } && !LBAGFFMFJLC.MKFLFCFBFGH.Contains(JDKDJLCFCCE))
		{
			LBAGFFMFJLC.MKFLFCFBFGH.Add(JDKDJLCFCCE);
		}
	}

	private void MEDEIOEALMB()
	{
		LBAGFFMFJLC = new HOKJLPADDBM();
		HOKJLPADDBM.CANGCCCPKMH = EventSystem.current;
		LBAGFFMFJLC.GNGFBFEFDFF = new Dictionary<NDLPBGGFIIO.HACJFDKDGEB, PDKPKBLKGHG>();
		LBAGFFMFJLC.CCHPBMLEGCN = HOKJLPADDBM.CANGCCCPKMH.gameObject.GGIKAPJFCNL<HIDGlobalBindPage>();
		LBAGFFMFJLC.CCHPBMLEGCN.LPGHBBNLIFA();
	}

	public override void PIAIIPACHOK()
	{
		base.PIAIIPACHOK();
	}

	private void GFIOACLHNHI()
	{
		if (!NDLPBGGFIIO.HJNBMOAKBCH() && NCLIFGJMABN.KMAGMOFBKMM() && LBAGFFMFJLC.HBMHOPPOHKC != null && IAENEECOCJB() != LELEBEKFIDF.JIKOENPJPOK.Menu && !LBAGFFMFJLC.HBMHOPPOHKC.GFFMONCPDHF() && !HCBNINCPCDO())
		{
			LBAGFFMFJLC.HBMHOPPOHKC.OKLKJLAPMGP();
		}
	}

	private void NDIDKJHHEKI()
	{
		if (NDLPBGGFIIO.GOMHEDIDMLM())
		{
			if ((FIJEPOHKKFN & NDLPBGGFIIO.FGBGIFJMMGI.Gamepad) > NDLPBGGFIIO.FGBGIFJMMGI.None)
			{
				NDLPBGGFIIO.ABPCGKIAPNG = NDLPBGGFIIO.FGBGIFJMMGI.Gamepad;
			}
			else if (NDLPBGGFIIO.PDGCIJBJAEI() && NDLPBGGFIIO.PPPJBOFAAEK())
			{
				if ((FIJEPOHKKFN & NDLPBGGFIIO.FGBGIFJMMGI.Keyboard) > NDLPBGGFIIO.FGBGIFJMMGI.None)
				{
					NDLPBGGFIIO.ABPCGKIAPNG = NDLPBGGFIIO.FGBGIFJMMGI.Keyboard;
				}
				else if (NDLPBGGFIIO.PNKGDOOEMNI())
				{
					NDLPBGGFIIO.ABPCGKIAPNG = NDLPBGGFIIO.FGBGIFJMMGI.Keyboard;
				}
			}
		}
		else
		{
			NDLPBGGFIIO.ABPCGKIAPNG = NDLPBGGFIIO.FGBGIFJMMGI.Keyboard;
		}
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		LPGHBBNLIFA();
	}

	public void CGFADIAEFMG(bool OLNJLCGMCGL)
	{
		if (LBAGFFMFJLC != null)
		{
			LBAGFFMFJLC.ECKGFICPNKE = OLNJLCGMCGL;
		}
	}

	public void IGLANPBGNKJ(HIDInputActionBinding PEGKPGKABMP)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && PEGKPGKABMP != null && PEGKPGKABMP.PrimaryAction != NDLPBGGFIIO.HACJFDKDGEB.None && LBAGFFMFJLC.GNGFBFEFDFF.TryGetValue(PEGKPGKABMP.PrimaryAction, out var value))
		{
			if (value.FMFBJCPFACN())
			{
				value.LBOOGIJFOGP(PEGKPGKABMP);
				PEGKPGKABMP.IGHPMDHJOGH();
			}
			value.FMFBJCPFACN();
		}
	}

	public bool NFOIOJNKICN(PlatformInputModuleBase CDELEFFMPDL)
	{
		return LBAGFFMFJLC.PAJDABDHGFB == CDELEFFMPDL;
	}

	private void APLBGNPGGEE()
	{
		LBAGFFMFJLC.EFAGJGAFFPB = FLBBBLLPDLC();
	}

	public void KODNMAGGFAP(KOOODOBOGBA.OFPKOLFGBEM NLNIODAMACF, bool OLNJLCGMCGL)
	{
		if (LBAGFFMFJLC != null)
		{
			if (OLNJLCGMCGL)
			{
				LBAGFFMFJLC.FFGNOENFMLM |= NLNIODAMACF;
			}
			else
			{
				LBAGFFMFJLC.FFGNOENFMLM &= ~NLNIODAMACF;
			}
		}
	}

	public void KJKKLBOHBPB(CNEOEMPICIF JJKNCOLEFOO)
	{
		if (LBAGFFMFJLC != null && JJKNCOLEFOO != null && LBAGFFMFJLC.FDCLHHODDIM.TryGetValue(JJKNCOLEFOO, out var _))
		{
			LBAGFFMFJLC.FDCLHHODDIM.Remove(JJKNCOLEFOO);
		}
	}

	public void LFICBOGJBKO(HIDInputActionBinding PEGKPGKABMP, bool NJHOOKGFIDN)
	{
		if (PEGKPGKABMP == null || PEGKPGKABMP.PrimaryAction == NDLPBGGFIIO.HACJFDKDGEB.None || LBAGFFMFJLC.CCHPBMLEGCN == null)
		{
			return;
		}
		if (NJHOOKGFIDN)
		{
			if (!LBAGFFMFJLC.CCHPBMLEGCN.LMEEHGNEBOG(PEGKPGKABMP))
			{
				KNLDKFCMJKJ(PEGKPGKABMP);
			}
		}
		else if (LBAGFFMFJLC.CCHPBMLEGCN.LMEEHGNEBOG(PEGKPGKABMP))
		{
			IGLANPBGNKJ(PEGKPGKABMP);
		}
		LBAGFFMFJLC.CCHPBMLEGCN.LNAGMGODIAE(PEGKPGKABMP, NJHOOKGFIDN);
	}

	protected void OFFDDFPDBGN()
	{
		LBAGFFMFJLC.GNGFBFEFDFF.Clear();
	}

	public void IGMBLNFGJFE(HIDInputBindPageBase CCNAOKECGKA)
	{
		if (CCNAOKECGKA == null)
		{
			return;
		}
		if (CCNAOKECGKA.IsRootPage)
		{
			HIDInputBindMainPage hIDInputBindMainPage = CCNAOKECGKA as HIDInputBindMainPage;
			HIDInputBindMainPage hIDInputBindMainPage2 = HOKJLPADDBM.OAHODFNJPPH(hIDInputBindMainPage.UIGroup);
			if (hIDInputBindMainPage2 == hIDInputBindMainPage)
			{
				return;
			}
			if (hIDInputBindMainPage2 != null)
			{
				foreach (NDLPBGGFIIO.HACJFDKDGEB action in hIDInputBindMainPage2.Actions)
				{
					IEnumerable<HIDInputActionBinding> enumerable = hIDInputBindMainPage2.JGCPJNPMMIJ(action);
					if (enumerable == null)
					{
						continue;
					}
					foreach (HIDInputActionBinding item in enumerable)
					{
						IGLANPBGNKJ(item);
					}
				}
				hIDInputBindMainPage2.BFACPAECAPA();
				HOKJLPADDBM.NHFGIOCJKHO(hIDInputBindMainPage2.UIGroup);
			}
			if (!(hIDInputBindMainPage != null))
			{
				return;
			}
			foreach (NDLPBGGFIIO.HACJFDKDGEB action2 in hIDInputBindMainPage.Actions)
			{
				IEnumerable<HIDInputActionBinding> enumerable2 = hIDInputBindMainPage.JGCPJNPMMIJ(action2);
				if (enumerable2 == null)
				{
					continue;
				}
				foreach (HIDInputActionBinding item2 in enumerable2)
				{
					KNLDKFCMJKJ(item2);
				}
			}
			HOKJLPADDBM.HNCMNMGHGKA(hIDInputBindMainPage);
			hIDInputBindMainPage.BLFKPGPENDP();
		}
		else if (CCNAOKECGKA.IsSubPage)
		{
			HIDInputBindPage hIDInputBindPage = CCNAOKECGKA as HIDInputBindPage;
			if (hIDInputBindPage != null && hIDInputBindPage.Status == MPHHOBGBBKB.UnHooked)
			{
				for (int i = 0; i < hIDInputBindPage.inputBinding.Count; i++)
				{
					KFFCDGEIFJJ(hIDInputBindPage.RootPage, hIDInputBindPage.inputBinding.get_Item(i), NJHOOKGFIDN: true);
				}
				hIDInputBindPage.RootPage.HFELOFJNFON(ICFNCKGOPOC: false, hIDInputBindPage, NJHOOKGFIDN: true);
				hIDInputBindPage.BLFKPGPENDP();
			}
		}
		else if (CCNAOKECGKA.IsGlobalPage)
		{
			HIDGlobalBindPage hIDGlobalBindPage = CCNAOKECGKA as HIDGlobalBindPage;
			if (hIDGlobalBindPage != null)
			{
				LBAGFFMFJLC.CCHPBMLEGCN = hIDGlobalBindPage;
				LBAGFFMFJLC.CCHPBMLEGCN.BLFKPGPENDP();
			}
		}
	}

	private void JDMFJINHADL()
	{
	}

	public override void BLKFLKMDMDO()
	{
		base.BLKFLKMDMDO();
	}

	public KOOODOBOGBA.OFPKOLFGBEM FLBBBLLPDLC()
	{
		KOOODOBOGBA.OFPKOLFGBEM oFPKOLFGBEM = (KOOODOBOGBA.OFPKOLFGBEM)0;
		for (int i = 0; i < KOOODOBOGBA.FLKLDEEBJEE.Count; i++)
		{
			HIDInputBindMainPage hIDInputBindMainPage = HOKJLPADDBM.OAHODFNJPPH(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i));
			if (hIDInputBindMainPage != null && hIDInputBindMainPage.AFFJPPPMDLD())
			{
				oFPKOLFGBEM |= hIDInputBindMainPage.maskLayer;
				if (hIDInputBindMainPage.KJDJIHDPHHC())
				{
					oFPKOLFGBEM |= hIDInputBindMainPage.DefaultMaskLayer;
				}
			}
		}
		return oFPKOLFGBEM | LBAGFFMFJLC.FFGNOENFMLM;
	}

	public void KJMFFJJGBNA()
	{
		LBAGFFMFJLC.CCHPBMLEGCN.LOBPLAJMABN();
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			OMLODACAFAM(NDLPBGGFIIO.FGBGIFJMMGI.Keyboard);
		}
	}

	public void KFFCDGEIFJJ(HIDInputBindMainPage EJGNAFIODKB, HIDInputActionBinding PEGKPGKABMP, bool NJHOOKGFIDN, bool HFCJENMMGEM = false)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM() || EJGNAFIODKB == null || PEGKPGKABMP == null || PEGKPGKABMP.PrimaryAction == NDLPBGGFIIO.HACJFDKDGEB.None || !EJGNAFIODKB.IsRootPage)
		{
			return;
		}
		if (EJGNAFIODKB == null)
		{
			return;
		}
		HIDInputBindMainPage hIDInputBindMainPage = HOKJLPADDBM.OAHODFNJPPH(EJGNAFIODKB.UIGroup);
		if (EJGNAFIODKB == hIDInputBindMainPage)
		{
			if (NJHOOKGFIDN)
			{
				KNLDKFCMJKJ(PEGKPGKABMP);
			}
			else
			{
				IGLANPBGNKJ(PEGKPGKABMP);
			}
		}
		EJGNAFIODKB.LNAGMGODIAE(PEGKPGKABMP, NJHOOKGFIDN, HFCJENMMGEM);
	}

	private void JABFHONMAPL()
	{
		LLMBGPJBMMK();
		MKFELCGOGBD();
		BDFGKPLCNHG(NDLPBGGFIIO.ABPCGKIAPNG);
	}

	private void PCKAPKFGGCD()
	{
		HOKJLPADDBM.CINDLEJOHKD = HOKJLPADDBM.CANGCCCPKMH.GetComponent<StandaloneInputModule>();
		HOKJLPADDBM.CINDLEJOHKD.enabled = true;
	}

	public void OMLODACAFAM(NDLPBGGFIIO.FGBGIFJMMGI FOMFAONJJPG)
	{
		foreach (KeyValuePair<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding> item in LBAGFFMFJLC.CCHPBMLEGCN.NDNJELBLIAG())
		{
			IGLANPBGNKJ(item.Value);
		}
		LBAGFFMFJLC.CCHPBMLEGCN.NLLIAIEHDGD();
		LBAGFFMFJLC.CCHPBMLEGCN.OHMLDNAMKAL(FOMFAONJJPG);
		foreach (KeyValuePair<NDLPBGGFIIO.HACJFDKDGEB, HIDInputActionBinding> item2 in LBAGFFMFJLC.CCHPBMLEGCN.NDNJELBLIAG())
		{
			KNLDKFCMJKJ(item2.Value);
		}
	}

	public override void ClearSysData()
	{
		base.ClearSysData();
	}

	public override void HDEEKGGDAHK()
	{
		base.HDEEKGGDAHK();
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return;
		}
		APLBGNPGGEE();
		JFPALBLKKOM();
		GFIOACLHNHI();
		for (int i = 0; i < KOOODOBOGBA.FLKLDEEBJEE.Count; i++)
		{
			HIDInputBindMainPage hIDInputBindMainPage = HOKJLPADDBM.OAHODFNJPPH(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i));
			if (!LHLMIEMGDEG(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i)) && hIDInputBindMainPage != null)
			{
				hIDInputBindMainPage.OKLKJLAPMGP();
			}
		}
		if (!NDLPBGGFIIO.HJNBMOAKBCH())
		{
			KOAALIDNOKN();
		}
	}

	public void LAPPOLELEMB(HIDInputBindPage CCNAOKECGKA, NavigableGridBase JCMPGFFGENB)
	{
		CCNAOKECGKA?.APIIAPJJEOM(JCMPGFFGENB);
	}

	private void IBMKPIBCOAK()
	{
	}

	private void JFPALBLKKOM()
	{
	}

	public void HDIAOBHOEJP(HIDInputBindPageBase CCNAOKECGKA)
	{
		if (CCNAOKECGKA == null)
		{
			return;
		}
		if (CCNAOKECGKA.IsSubPage)
		{
			HIDInputBindPage hIDInputBindPage = CCNAOKECGKA as HIDInputBindPage;
			if (!(hIDInputBindPage != null))
			{
				return;
			}
			if (hIDInputBindPage.RootPage == null)
			{
				Debug.LogError("RootPage是空的: " + hIDInputBindPage.gameObject.name);
				return;
			}
			for (int i = 0; i < hIDInputBindPage.inputBinding.Count; i++)
			{
				HIDInputActionBinding pEGKPGKABMP = hIDInputBindPage.inputBinding.get_Item(i);
				KFFCDGEIFJJ(hIDInputBindPage.RootPage, pEGKPGKABMP, NJHOOKGFIDN: false);
			}
			hIDInputBindPage.RootPage.HFELOFJNFON(ICFNCKGOPOC: false, hIDInputBindPage);
			hIDInputBindPage.BFACPAECAPA();
		}
		else if (CCNAOKECGKA.IsRootPage)
		{
			HIDInputBindMainPage obj = CCNAOKECGKA as HIDInputBindMainPage;
			HIDInputBindMainPage hIDInputBindMainPage = HOKJLPADDBM.OAHODFNJPPH(obj.UIGroup);
			if (!(obj == hIDInputBindMainPage))
			{
				return;
			}
			foreach (NDLPBGGFIIO.HACJFDKDGEB action in hIDInputBindMainPage.Actions)
			{
				IEnumerable<HIDInputActionBinding> enumerable = hIDInputBindMainPage.JGCPJNPMMIJ(action);
				if (enumerable == null)
				{
					continue;
				}
				foreach (HIDInputActionBinding item in enumerable)
				{
					IGLANPBGNKJ(item);
				}
			}
			hIDInputBindMainPage.BFACPAECAPA();
			HOKJLPADDBM.NHFGIOCJKHO(hIDInputBindMainPage.UIGroup);
		}
		else
		{
			_ = CCNAOKECGKA.IsGlobalPage;
		}
	}

	private void IFKOLAJGDNC(HIDInputActionBinding JDKDJLCFCCE)
	{
		if (JDKDJLCFCCE != null && JDKDJLCFCCE.Interaction != null && JDKDJLCFCCE.Interaction is CoButtonInteraction { coAction: not NDLPBGGFIIO.HACJFDKDGEB.None })
		{
			LBAGFFMFJLC.MKFLFCFBFGH.Remove(JDKDJLCFCCE);
		}
	}

	private void KOAALIDNOKN()
	{
		foreach (int item in LBAGFFMFJLC.IMLIPGLAMAM)
		{
			if (!LBAGFFMFJLC.NLIFOLMEPFL.TryGetValue(item, out var value) || value == null)
			{
				continue;
			}
			if (value.Interaction == null)
			{
				LBAGFFMFJLC.NLIFOLMEPFL.set_Item(item, (HIDInputActionBinding)null);
				continue;
			}
			if (!value.IsBind)
			{
				value.Interaction.DJDHCBOKDCK(value, EACNPMBLDPG.Canceled);
				IFKOLAJGDNC(value);
				value.Interaction.GGMBBFPLMHH();
				LBAGFFMFJLC.NLIFOLMEPFL.set_Item(item, (HIDInputActionBinding)null);
				continue;
			}
			if (NDLPBGGFIIO.CAFLFBKFPLM(value))
			{
				value.Interaction.DJDHCBOKDCK(value, EACNPMBLDPG.Performed);
				continue;
			}
			if (value.Interaction != null)
			{
				value.Interaction.DJDHCBOKDCK(value, EACNPMBLDPG.Canceled);
				value.Interaction.GGMBBFPLMHH();
				IFKOLAJGDNC(value);
			}
			LBAGFFMFJLC.NLIFOLMEPFL.set_Item(item, (HIDInputActionBinding)null);
		}
	}

	public override void OPHOBEECLBC()
	{
		base.OPHOBEECLBC();
	}

	private void CCHDHNLKGMF()
	{
		KIPNMCGDACI = new Dictionary<NDLPBGGFIIO.FGBGIFJMMGI, PlatformInputModuleBase>();
		KIPNMCGDACI.Add(NDLPBGGFIIO.FGBGIFJMMGI.Gamepad, HOKJLPADDBM.CANGCCCPKMH.gameObject.GGIKAPJFCNL<GamepadInputModule>());
		KIPNMCGDACI.Add(NDLPBGGFIIO.FGBGIFJMMGI.Keyboard, HOKJLPADDBM.CANGCCCPKMH.gameObject.GGIKAPJFCNL<KeyboardInputModule>());
		KIPNMCGDACI.Add(NDLPBGGFIIO.FGBGIFJMMGI.Mobile, HOKJLPADDBM.CANGCCCPKMH.gameObject.GGIKAPJFCNL<MobileInputModule>());
		foreach (KeyValuePair<NDLPBGGFIIO.FGBGIFJMMGI, PlatformInputModuleBase> item in KIPNMCGDACI)
		{
			item.Value.LPGHBBNLIFA();
		}
	}

	private void MKFELCGOGBD()
	{
		FIJEPOHKKFN = NDLPBGGFIIO.FGBGIFJMMGI.None;
	}

	private void LLMBGPJBMMK()
	{
		GNHCLHLFCOB = false;
		if (NDLPBGGFIIO.GOMHEDIDMLM() && (FIJEPOHKKFN & NDLPBGGFIIO.FGBGIFJMMGI.Gamepad) > NDLPBGGFIIO.FGBGIFJMMGI.None)
		{
			GNHCLHLFCOB = true;
		}
		if (NCLIFGJMABN.LLJLMJPDLDB() == FCOLKDDJFNI.HotPlug)
		{
			NDIDKJHHEKI();
		}
		else if (NCLIFGJMABN.LLJLMJPDLDB() == FCOLKDDJFNI.ColdPlug)
		{
			KGIPOBAMLCM();
		}
	}

	public override void CNPBKPOBKKB()
	{
		base.CNPBKPOBKKB();
	}

	private bool MIAPNFGLGKB(HIDInputActionBinding PEGKPGKABMP)
	{
		bool flag = false;
		int primaryAction = (int)PEGKPGKABMP.PrimaryAction;
		if (LBAGFFMFJLC.NLIFOLMEPFL.TryGetValue(primaryAction, out var value))
		{
			if (value == null)
			{
				LBAGFFMFJLC.NLIFOLMEPFL.set_Item(primaryAction, PEGKPGKABMP);
				EDPDJFGDPCA(PEGKPGKABMP);
				flag = true;
			}
			else if (value != PEGKPGKABMP)
			{
				value.Interaction.DJDHCBOKDCK(value, EACNPMBLDPG.Canceled);
				IFKOLAJGDNC(value);
				value.Interaction.GGMBBFPLMHH();
				LBAGFFMFJLC.NLIFOLMEPFL.set_Item(primaryAction, PEGKPGKABMP);
				EDPDJFGDPCA(PEGKPGKABMP);
				flag = true;
			}
		}
		else
		{
			flag = true;
			LBAGFFMFJLC.NLIFOLMEPFL.Add(primaryAction, PEGKPGKABMP);
			LBAGFFMFJLC.IMLIPGLAMAM.Add(primaryAction);
			EDPDJFGDPCA(PEGKPGKABMP);
		}
		PEGKPGKABMP.Interaction.DJDHCBOKDCK(PEGKPGKABMP, flag ? EACNPMBLDPG.Started : EACNPMBLDPG.Performed);
		return true;
	}

	public void GPIFNFMCDMG(NDJHGLCBJBB LFDKCOIPMIE)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && LBAGFFMFJLC.HBMHOPPOHKC == LFDKCOIPMIE)
		{
			LBAGFFMFJLC.HBMHOPPOHKC = null;
		}
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
	}

	private void ICDMLENNAAI(HIDInputActionBinding PEGKPGKABMP)
	{
		int primaryAction = (int)PEGKPGKABMP.PrimaryAction;
		if (LBAGFFMFJLC.NLIFOLMEPFL.TryGetValue(primaryAction, out var value) && value != null && value.Interaction != null)
		{
			value.Interaction.DJDHCBOKDCK(value, EACNPMBLDPG.Canceled);
			value.Interaction.GGMBBFPLMHH();
			IFKOLAJGDNC(value);
			LBAGFFMFJLC.NLIFOLMEPFL.set_Item(primaryAction, (HIDInputActionBinding)null);
		}
	}

	public bool IIFOFHCJNLO(bool EALCGDJGKOA = false)
	{
		if (EALCGDJGKOA)
		{
			int num = 0;
			foreach (GFGamepadGuideMask mask in GFGamepadGuideMask.masks)
			{
				if (!mask.CustomGamepadMask)
				{
					num++;
				}
			}
			return num > 0;
		}
		return GFGamepadGuideMask.masks.Count > 0;
	}

	public LELEBEKFIDF.JIKOENPJPOK IAENEECOCJB()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		for (int i = 0; i < KOOODOBOGBA.FLKLDEEBJEE.Count; i++)
		{
			HIDInputBindMainPage hIDInputBindMainPage = HOKJLPADDBM.OAHODFNJPPH(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i));
			if (hIDInputBindMainPage != null && hIDInputBindMainPage.AFFJPPPMDLD())
			{
				flag = flag || hIDInputBindMainPage.inputMode == LELEBEKFIDF.JIKOENPJPOK.Menu;
				flag2 = flag2 || hIDInputBindMainPage.inputMode == LELEBEKFIDF.JIKOENPJPOK.Game;
				flag3 = flag3 || hIDInputBindMainPage.inputMode == LELEBEKFIDF.JIKOENPJPOK.All;
			}
		}
		if (!flag)
		{
			if (!flag3)
			{
				return LELEBEKFIDF.JIKOENPJPOK.Game;
			}
			return LELEBEKFIDF.JIKOENPJPOK.All;
		}
		return LELEBEKFIDF.JIKOENPJPOK.Menu;
	}

	public bool PELHPLLNJNG(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		foreach (HIDInputActionBinding item in LBAGFFMFJLC.MKFLFCFBFGH)
		{
			if (!(item.BindRoot is HIDInputBindPage hIDInputBindPage) || !(hIDInputBindPage.RootPage != null))
			{
				continue;
			}
			foreach (HIDInputActionBinding item2 in hIDInputBindPage.RootPage.ACFLECIJEPL(item.PrimaryAction))
			{
				if (item2 != null && item2.Interaction != null && item2.Interaction is CoButtonInteraction coButtonInteraction && coButtonInteraction.coAction == EKKHGACDHMG)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool LHLMIEMGDEG(KOOODOBOGBA.OFPKOLFGBEM NLNIODAMACF)
	{
		if (NLNIODAMACF == KOOODOBOGBA.OFPKOLFGBEM.Default || NLNIODAMACF == KOOODOBOGBA.OFPKOLFGBEM.BattleUI)
		{
			if (IFPDJCEMGGB())
			{
				return true;
			}
			if (IIFOFHCJNLO(EALCGDJGKOA: true))
			{
				return true;
			}
		}
		if (APAEGPLCAII(NLNIODAMACF))
		{
			return true;
		}
		return (LBAGFFMFJLC.EFAGJGAFFPB & NLNIODAMACF) > (KOOODOBOGBA.OFPKOLFGBEM)0;
	}

	private void KGIPOBAMLCM()
	{
		switch (HOKJLPADDBM.JBJPNEGHECE)
		{
		case NKFPKMBFENG.Gamepad:
			NDLPBGGFIIO.ABPCGKIAPNG = NDLPBGGFIIO.FGBGIFJMMGI.Gamepad;
			break;
		case NKFPKMBFENG.Keyboard:
			NDLPBGGFIIO.ABPCGKIAPNG = NDLPBGGFIIO.FGBGIFJMMGI.Keyboard;
			break;
		}
	}

	public void KNLDKFCMJKJ(HIDInputActionBinding PEGKPGKABMP)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && PEGKPGKABMP != null && PEGKPGKABMP.PrimaryAction != NDLPBGGFIIO.HACJFDKDGEB.None)
		{
			if (LBAGFFMFJLC.GNGFBFEFDFF.TryGetValue(PEGKPGKABMP.PrimaryAction, out var value))
			{
				value.FMFBJCPFACN();
				value.GHKHDLBECFP(PEGKPGKABMP);
				PEGKPGKABMP.DNPIGGOHBAF();
			}
			else
			{
				PDKPKBLKGHG pDKPKBLKGHG = new PDKPKBLKGHG(PEGKPGKABMP.PrimaryAction);
				LBAGFFMFJLC.GNGFBFEFDFF.Add(PEGKPGKABMP.PrimaryAction, pDKPKBLKGHG);
				pDKPKBLKGHG.GHKHDLBECFP(PEGKPGKABMP);
				PEGKPGKABMP.DNPIGGOHBAF();
			}
		}
	}

	public bool APAEGPLCAII(KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA)
	{
		foreach (GFGamepadGuideMask mask in GFGamepadGuideMask.masks)
		{
			if (mask.CustomGamepadMask && (mask.GroupMask & EPCAPMFKLCA) == EPCAPMFKLCA)
			{
				return true;
			}
		}
		return false;
	}

	public void DAFFDGODHMP()
	{
		if (NCLIFGJMABN.HEBKJIDLIKO())
		{
			if (LBAGFFMFJLC.DKADGPCFCKI == null)
			{
				LBAGFFMFJLC.DKADGPCFCKI = new GameObject("DebugCursor").AddComponent<HIDDebugCursor>();
				Object.DontDestroyOnLoad(LBAGFFMFJLC.DKADGPCFCKI);
			}
			LBAGFFMFJLC.DKADGPCFCKI.enableDebugCursor = true;
		}
	}

	public void DLPNNLPJHHF(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA, CNEOEMPICIF JJKNCOLEFOO)
	{
		if (LBAGFFMFJLC != null && JJKNCOLEFOO != null && !LBAGFFMFJLC.FDCLHHODDIM.TryGetValue(JJKNCOLEFOO, out var _))
		{
			LBAGFFMFJLC.FDCLHHODDIM.Add(JJKNCOLEFOO, new KeyValuePair<NDLPBGGFIIO.HACJFDKDGEB, KOOODOBOGBA.OFPKOLFGBEM>(EKKHGACDHMG, EPCAPMFKLCA));
		}
	}

	public void FCGCDPGKBBI(NDJHGLCBJBB LFDKCOIPMIE)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			if (LBAGFFMFJLC.HBMHOPPOHKC != null)
			{
				LBAGFFMFJLC.HBMHOPPOHKC.ILLIIPANEOH();
			}
			LBAGFFMFJLC.HBMHOPPOHKC = LFDKCOIPMIE;
		}
	}

	public void OPABDMGEBBP(HIDInputBindPage CCNAOKECGKA, NavigableGridBase JCMPGFFGENB)
	{
		CCNAOKECGKA?.AFPPHGHHNEO(JCMPGFFGENB);
	}
}
