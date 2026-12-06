using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

[Serializable]
[DisallowMultipleComponent]
public class HIDInputBindMainPage : HIDInputBindPageBase, PHOGFDNJFID
{
	[CompilerGenerated]
	private sealed class ENBDDIDJKGM : IEnumerable<HIDInputActionBinding>, IEnumerable, IEnumerator<HIDInputActionBinding>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private HIDInputActionBinding _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public HIDInputBindMainPage _003C_003E4__this;

		private NDLPBGGFIIO.HACJFDKDGEB primaryAction;

		public NDLPBGGFIIO.HACJFDKDGEB _003C_003E3__primaryAction;

		private IEnumerator<HIDInputActionBinding> _003C_003E7__wrap1;

		HIDInputActionBinding IEnumerator<HIDInputActionBinding>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAF*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAF*/;
			}
		}

		[DebuggerHidden]
		public ENBDDIDJKGM(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					CFLOAMBEKHM();
				}
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				HIDInputBindMainPage hIDInputBindMainPage = _003C_003E4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -3;
				}
				else
				{
					_003C_003E1__state = -1;
					IEnumerable<HIDInputActionBinding> enumerable = hIDInputBindMainPage.JGCPJNPMMIJ(primaryAction);
					if (enumerable == null)
					{
						goto IL_00af;
					}
					_003C_003E7__wrap1 = enumerable.GetEnumerator();
					_003C_003E1__state = -3;
				}
				while (_003C_003E7__wrap1.MoveNext())
				{
					HIDInputActionBinding current = _003C_003E7__wrap1.Current;
					if (current != null && current.CanInvoke && current.Interaction != null && current.Interaction is CoButtonInteraction)
					{
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
				}
				CFLOAMBEKHM();
				_003C_003E7__wrap1 = null;
				goto IL_00af;
				IL_00af:
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		IEnumerator<HIDInputActionBinding> IEnumerable<HIDInputActionBinding>.GetEnumerator()
		{
			ENBDDIDJKGM eNBDDIDJKGM;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				eNBDDIDJKGM = this;
			}
			else
			{
				eNBDDIDJKGM = new ENBDDIDJKGM(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			eNBDDIDJKGM.primaryAction = _003C_003E3__primaryAction;
			return eNBDDIDJKGM;
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<HIDInputActionBinding>)this).GetEnumerator();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private static List<GFPSHintContainer> hintCollector = new List<GFPSHintContainer>();

	private HashSet<GFPSHintContainer> noneIndicator = new HashSet<GFPSHintContainer>();

	private NDLPBGGFIIO.KGDMOFABKKB UseDevice;

	private bool alreadyCollectHint;

	private bool deviceDirty;

	protected bool isInit;

	private IDBOPKJODJG context;

	private KOOODOBOGBA.OFPKOLFGBEM groupType;

	[NonSerialized]
	private KOOODOBOGBA.OFPKOLFGBEM defaultMask;

	public CPDKDDCDNBK ExternalShowDelegate;

	public bool CommonEscSupport;

	private HashSet<GFGamepadMask> masks = new HashSet<GFGamepadMask>();

	public LELEBEKFIDF.JIKOENPJPOK inputMode = LELEBEKFIDF.JIKOENPJPOK.Menu;

	public KOOODOBOGBA.OFPKOLFGBEM maskLayer;

	private HIDInputBindMainPage mParentPage;

	public NDLPBGGFIIO.KGDMOFABKKB CurrentUseDevice => UseDevice;

	public bool IsInit => isInit;

	public KOOODOBOGBA.OFPKOLFGBEM UIGroup => groupType;

	public KOOODOBOGBA.OFPKOLFGBEM DefaultMaskLayer => defaultMask;

	protected override MIIKKBHBBFB bindingType => MIIKKBHBBFB.RootPage;

	public HIDInputBindMainPage Parent
	{
		get
		{
			if (mParentPage == null && transform.parent != null)
			{
				mParentPage = transform.parent.GetComponentInParent<HIDInputBindMainPage>();
			}
			return mParentPage;
		}
	}

	public IEnumerable<NDLPBGGFIIO.HACJFDKDGEB> Actions
	{
		get
		{
			LPGHBBNLIFA();
			return context.EJOEFJDADAC.Keys;
		}
	}

	public Dictionary<NDLPBGGFIIO.HACJFDKDGEB, CLMNAFMCCFH> BindMap => context.EJOEFJDADAC;

	public bool GetEnableInput => context.HPJINMPKBEM;

	public bool ODEDKFFDCKG(EGJKKLDMNCA GFBMCCNCDAP)
	{
		if (GFBMCCNCDAP == EGJKKLDMNCA.None)
		{
			return false;
		}
		if (context.JDKGFIKMHMF == null)
		{
			return false;
		}
		foreach (NavigableGridBase item in context.JDKGFIKMHMF.DNOBFGNPIDL)
		{
			if (item != null && item.navGridGroup == GFBMCCNCDAP)
			{
				return true;
			}
		}
		return false;
	}

	public KOOODOBOGBA.OFPKOLFGBEM AAMKJNBPDLB()
	{
		KOOODOBOGBA.OFPKOLFGBEM oFPKOLFGBEM = (KOOODOBOGBA.OFPKOLFGBEM)0;
		if (groupType == 0)
		{
			return (KOOODOBOGBA.OFPKOLFGBEM)0;
		}
		for (int num = KOOODOBOGBA.FLKLDEEBJEE.Count - 1; num >= 0; num--)
		{
			if (KOOODOBOGBA.FLKLDEEBJEE.get_Item(num) != groupType)
			{
				oFPKOLFGBEM |= KOOODOBOGBA.FLKLDEEBJEE.get_Item(num);
			}
		}
		return oFPKOLFGBEM;
	}

	public void EAHIGNAEHOC(Action KDCDDHOLFNO)
	{
		ref Action hEOJFLEMDIE = ref context.HEOJFLEMDIE;
		hEOJFLEMDIE = (Action)Delegate.Combine(hEOJFLEMDIE, KDCDDHOLFNO);
	}

	public void HPJINMPKBEM(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF != context.HPJINMPKBEM)
		{
			context.HPJINMPKBEM = NMBFAHLNFFF;
			GBILGPMFNNE();
		}
	}

	private void ICBLDLACCPF()
	{
		foreach (KeyValuePair<PPMBNIEFEDN, GFPSHintContainer> item in context.GLIMNCLMNHP)
		{
			item.Value.FOBNEBDAICI();
		}
		foreach (GFPSHintContainer item2 in noneIndicator)
		{
			if (item2 != null)
			{
				item2.FOBNEBDAICI();
			}
		}
	}

	public void LFHHPLDNJDI(Action NIPMCJIKJEM)
	{
		context.LNFPGDCKBIJ = NIPMCJIKJEM;
	}

	public HashSet<HIDInputBindPage> BDMNJIFIPMJ()
	{
		return context.PCBJIDAOJAD;
	}

	public void GBILGPMFNNE()
	{
		if (noneIndicator != null)
		{
			foreach (GFPSHintContainer item in noneIndicator)
			{
				item.AFDKCFEGPHO();
			}
		}
		if (context.GLIMNCLMNHP == null)
		{
			return;
		}
		foreach (KeyValuePair<PPMBNIEFEDN, GFPSHintContainer> item2 in context.GLIMNCLMNHP)
		{
			if (item2.Value != null)
			{
				item2.Value.AFDKCFEGPHO();
			}
		}
	}

	public HIDInputBindMainPage IGNIHPPEKHK()
	{
		return this;
	}

	public void PEECEFBECNI(PPMBNIEFEDN JPHFHMIKHLI, GFPSHintContainer KGNMBIOBCLO)
	{
		if (context.GLIMNCLMNHP == null)
		{
			return;
		}
		if (JPHFHMIKHLI == PPMBNIEFEDN.None)
		{
			if (noneIndicator != null)
			{
				noneIndicator.Remove(KGNMBIOBCLO);
			}
		}
		else if (context.GLIMNCLMNHP.ContainsKey(JPHFHMIKHLI))
		{
			context.GLIMNCLMNHP.Remove(JPHFHMIKHLI);
		}
	}

	[CompilerGenerated]
	private void NJHKJPHMLML(HIDInputActionBinding JDNMKPCKAOB)
	{
		context.DKFKJLAGMHJ?.Invoke();
	}

	public override bool FKEGJICGHAG(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, HIDInputActionBinding HGAAIBGFCBO)
	{
		if (context.EJOEFJDADAC.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value.FKEGJICGHAG(HGAAIBGFCBO);
		}
		return false;
	}

	public void HCBECGAKNJN(HIDInputBindPage LHKIBIICEFP)
	{
		hintCollector.Clear();
		LHKIBIICEFP.DCIHLNFGMFI(hintCollector);
		for (int i = 0; i < hintCollector.Count; i++)
		{
			MGDLDJGOMJM(hintCollector.get_Item(i).PGJJGGDDLEI, hintCollector.get_Item(i));
		}
		hintCollector.Clear();
	}

	public void BFGEOJCDCFD(GFGamepadMask BCDLGENOHEG)
	{
		masks.Add(BCDLGENOHEG);
	}

	public override bool MPLCALEGIII(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		return context.EJOEFJDADAC.ContainsKey(EKKHGACDHMG);
	}

	public IEnumerable<HIDInputActionBinding> JGCPJNPMMIJ(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (BindMap.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value.GEHDCKDDBKI;
		}
		return null;
	}

	public void HFELOFJNFON(bool ICFNCKGOPOC, HIDInputBindPage LHKIBIICEFP = null, bool NJHOOKGFIDN = false)
	{
	}

	private void FIJFDAHBJFL()
	{
		if (NDLPBGGFIIO.GOMHEDIDMLM())
		{
			NDLPBGGFIIO.KGDMOFABKKB kGDMOFABKKB = (((NDLPBGGFIIO.LNMKBCEGJEN & NDLPBGGFIIO.KGDMOFABKKB.PS_Controller) > (NDLPBGGFIIO.KGDMOFABKKB)0) ? NDLPBGGFIIO.KGDMOFABKKB.DualSense : NDLPBGGFIIO.KGDMOFABKKB.XInput);
			if (kGDMOFABKKB != UseDevice)
			{
				UseDevice = kGDMOFABKKB;
				deviceDirty = true;
			}
		}
	}

	public override void LPGHBBNLIFA()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !isInit)
		{
			context.HPJINMPKBEM = true;
			DCIHLNFGMFI();
			context.EJOEFJDADAC = new Dictionary<NDLPBGGFIIO.HACJFDKDGEB, CLMNAFMCCFH>();
			context.KDIFDCOJOBK = new HashSet<PHOGFDNJFID>();
			context.JDKGFIKMHMF = new global::GMBBIAADMPG<NavigableGridBase>();
			context.AHGGALGDACF = new HashSet<NavigableGridBase>();
			context.PCBJIDAOJAD = new HashSet<HIDInputBindPage>();
			context.NCNDOAOEDKC = new HashSet<ONNDCBOHEOB>();
			context.GLIMNCLMNHP = new Dictionary<PPMBNIEFEDN, GFPSHintContainer>();
			KODEKIHAECJ();
			HIDInputBindPage component = GetComponent<HIDInputBindPage>();
			if (component != null)
			{
				component.LPGHBBNLIFA();
			}
			isInit = true;
		}
	}

	public override void LNAGMGODIAE(HIDInputActionBinding HGAAIBGFCBO, bool NJHOOKGFIDN, bool HFCJENMMGEM = false)
	{
		CLMNAFMCCFH value2;
		if (NJHOOKGFIDN)
		{
			if (context.EJOEFJDADAC.TryGetValue(HGAAIBGFCBO.PrimaryAction, out var value))
			{
				value.GHKHDLBECFP(HGAAIBGFCBO, HFCJENMMGEM);
				return;
			}
			context.EJOEFJDADAC.Add(HGAAIBGFCBO.PrimaryAction, new CLMNAFMCCFH(null, HGAAIBGFCBO.PrimaryAction));
			context.EJOEFJDADAC.get_Item(HGAAIBGFCBO.PrimaryAction).GHKHDLBECFP(HGAAIBGFCBO, HFCJENMMGEM);
		}
		else if (context.EJOEFJDADAC.TryGetValue(HGAAIBGFCBO.PrimaryAction, out value2))
		{
			value2.LBOOGIJFOGP(HGAAIBGFCBO);
		}
	}

	public HashSet<NavigableGridBase> CELKBGMJPAE()
	{
		return context.AHGGALGDACF;
	}

	public void IBNJIPPNIJI(KOOODOBOGBA.OFPKOLFGBEM BLFBLAOBDHC)
	{
		groupType = BLFBLAOBDHC;
		defaultMask = AAMKJNBPDLB();
	}

	public void LCPMNAPPIEL(PHOGFDNJFID PGGDGBMMGLK)
	{
		context.KDIFDCOJOBK.Add(PGGDGBMMGLK);
	}

	public bool ANMAJOAIGMI()
	{
		NavigableGridBase navigableGridBase = OJKIFHFNOOF();
		if (context.JDKGFIKMHMF.PLOJGEPEHHL > 1)
		{
			do
			{
				FICECIGOPOH(navigableGridBase);
				navigableGridBase = OJKIFHFNOOF();
			}
			while (!(navigableGridBase == null) && navigableGridBase.KKGPDBBDFIO());
			return true;
		}
		if (context.JDKGFIKMHMF.PLOJGEPEHHL == 1)
		{
			navigableGridBase = OJKIFHFNOOF();
			if (navigableGridBase != null && navigableGridBase.activeMode == NavigableGridActiveMode.Append)
			{
				FICECIGOPOH(navigableGridBase);
				return true;
			}
		}
		return false;
	}

	public void OAGJOONCDIP()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			context.BIDNBLDLMGM = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
			context.BIDNBLDLMGM.hintBindMode = COJLGEKFFDO.MainLabel;
			if (context.IACLEDACOFH == PPMBNIEFEDN.None)
			{
				context.IACLEDACOFH = PPMBNIEFEDN.Common_Cancel;
			}
			context.BIDNBLDLMGM.LPGHBBNLIFA(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, this, context.IACLEDACOFH, 710014);
			context.BIDNBLDLMGM.DGNCKMMEILA((HIDInputActionBinding JDNMKPCKAOB) =>
			{
				context.DKFKJLAGMHJ?.Invoke();
			});
			context.BIDNBLDLMGM.hintContainer?.LMOMIDJJELJ(context.BIDNBLDLMGM);
			Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(this, context.BIDNBLDLMGM, NJHOOKGFIDN: true, HFCJENMMGEM: true);
		}
	}

	public override LMEDFHMFHBJ KDDJIHFFPHF(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (context.EJOEFJDADAC.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value.DFMMFMLGDAK();
		}
		return LMEDFHMFHBJ.Unbind;
	}

	public void MGDLDJGOMJM(PPMBNIEFEDN JPHFHMIKHLI, GFPSHintContainer KGNMBIOBCLO, bool KPMCDAFHDMH = false)
	{
		if (JPHFHMIKHLI == PPMBNIEFEDN.None)
		{
			noneIndicator.Add(KGNMBIOBCLO);
			return;
		}
		if (context.GLIMNCLMNHP == null)
		{
			LPGHBBNLIFA();
		}
		if (!context.GLIMNCLMNHP.ContainsKey(JPHFHMIKHLI))
		{
			context.GLIMNCLMNHP.Add(JPHFHMIKHLI, KGNMBIOBCLO);
		}
		else if (KPMCDAFHDMH)
		{
			context.GLIMNCLMNHP.set_Item(JPHFHMIKHLI, KGNMBIOBCLO);
		}
	}

	private void CIAFPBCMABN()
	{
		FIJFDAHBJFL();
		if (deviceDirty)
		{
			ICBLDLACCPF();
			deviceDirty = false;
		}
	}

	[CompilerGenerated]
	private void PHNNCLLMGJO(HIDInputActionBinding JDNMKPCKAOB)
	{
		context.DKFKJLAGMHJ?.Invoke();
		context.LNFPGDCKBIJ?.Invoke();
	}

	public void FICECIGOPOH(NavigableGridBase JCMPGFFGENB)
	{
		if (!context.JDKGFIKMHMF.IFJABGMAMOB(JCMPGFFGENB))
		{
			return;
		}
		bool flag = context.JDKGFIKMHMF.ABAGPCLKKKO() == JCMPGFFGENB;
		JCMPGFFGENB.CDMAAANPKCI();
		JCMPGFFGENB.EBIKHOOHOCH();
		context.JDKGFIKMHMF.BPHECINOEEH(JCMPGFFGENB);
		if (!flag)
		{
			return;
		}
		NavigableGridBase navigableGridBase = context.JDKGFIKMHMF.ABAGPCLKKKO();
		if (navigableGridBase != null)
		{
			switch (navigableGridBase.activeMode)
			{
			case NavigableGridActiveMode.Append:
				navigableGridBase.GDFHLHNKIPL(IDJOLHPECMD: true);
				navigableGridBase.LOJAHJOGHKB();
				GamepadInputModule.current.HPLJKFPDDLE(navigableGridBase.SelectedItem);
				break;
			case NavigableGridActiveMode.Replace:
				navigableGridBase.GDFHLHNKIPL(IDJOLHPECMD: true);
				navigableGridBase.LOJAHJOGHKB();
				break;
			}
		}
	}

	public bool KJDJIHDPHHC()
	{
		return masks.Count > 0;
	}

	public bool DKHOEPHHAMP()
	{
		if (ExternalShowDelegate != null && !ExternalShowDelegate())
		{
			return false;
		}
		return context.CHBDGCDDFOB;
	}

	public NavigableGridBase OJKIFHFNOOF()
	{
		do
		{
			NavigableGridBase navigableGridBase = context.JDKGFIKMHMF.ABAGPCLKKKO();
			if (navigableGridBase == null || !navigableGridBase.AFFJPPPMDLD() || !navigableGridBase.BAJNGKONOKI())
			{
				context.JDKGFIKMHMF.OEAKDHDOBMI();
				continue;
			}
			return navigableGridBase;
		}
		while (context.JDKGFIKMHMF.PLOJGEPEHHL > 0);
		if (context.JDKGFIKMHMF.PLOJGEPEHHL == 0)
		{
			foreach (NavigableGridBase item in context.AHGGALGDACF)
			{
				if (item != null && item.FirstSelect && item.BAJNGKONOKI())
				{
					JOBHNFGDKEM(item);
					return context.JDKGFIKMHMF.ABAGPCLKKKO();
				}
			}
		}
		return null;
	}

	public void NPNHEOBJNNI(Action KDCDDHOLFNO)
	{
		ref Action hEOJFLEMDIE = ref context.HEOJFLEMDIE;
		hEOJFLEMDIE = (Action)Delegate.Remove(hEOJFLEMDIE, KDCDDHOLFNO);
	}

	public void JOBHNFGDKEM(NavigableGridBase JCMPGFFGENB)
	{
		switch (JCMPGFFGENB.activeMode)
		{
		case NavigableGridActiveMode.Append:
		{
			if (context.JDKGFIKMHMF.IFJABGMAMOB(JCMPGFFGENB))
			{
				while (context.JDKGFIKMHMF.ABAGPCLKKKO() != JCMPGFFGENB)
				{
					context.JDKGFIKMHMF.OEAKDHDOBMI()?.CDMAAANPKCI();
				}
				break;
			}
			NavigableGridBase navigableGridBase2 = context.JDKGFIKMHMF.ABAGPCLKKKO();
			if ((bool)navigableGridBase2 && navigableGridBase2.AFFJPPPMDLD())
			{
				if (navigableGridBase2.activeMode == NavigableGridActiveMode.Replace)
				{
					navigableGridBase2.CDMAAANPKCI();
				}
				else
				{
					GamepadInputModule.current.EBIKHOOHOCH(navigableGridBase2.SelectedItem);
					navigableGridBase2.CDMAAANPKCI();
				}
			}
			context.JDKGFIKMHMF.DKFGGMGIDHM(JCMPGFFGENB);
			break;
		}
		case NavigableGridActiveMode.Replace:
			if (context.JDKGFIKMHMF.IFJABGMAMOB(JCMPGFFGENB) && context.JDKGFIKMHMF.ABAGPCLKKKO() == JCMPGFFGENB)
			{
				return;
			}
			while (context.JDKGFIKMHMF.PLOJGEPEHHL > 0)
			{
				NavigableGridBase navigableGridBase = context.JDKGFIKMHMF.OEAKDHDOBMI();
				if ((bool)navigableGridBase && navigableGridBase.AFFJPPPMDLD())
				{
					navigableGridBase.CDMAAANPKCI();
					navigableGridBase.EBIKHOOHOCH();
				}
			}
			context.JDKGFIKMHMF.DKFGGMGIDHM(JCMPGFFGENB);
			break;
		}
		JCMPGFFGENB.LOJAHJOGHKB();
	}

	public override void BLFKPGPENDP()
	{
		GamepadInputModule.current.DNPLAIIOGFG(this);
		context.CHBDGCDDFOB = false;
		context.MJBMMGDBGHF = false;
		UseDevice = (NDLPBGGFIIO.KGDMOFABKKB)0;
		FIJFDAHBJFL();
		if (CommonEscSupport)
		{
			OAGJOONCDIP();
		}
		NavigableGridBase navigableGridBase = OJKIFHFNOOF();
		if (navigableGridBase != null)
		{
			if (navigableGridBase.SelectedItem != null)
			{
				if (navigableGridBase.SelectedItem.BAJNGKONOKI())
				{
					navigableGridBase.HPLJKFPDDLE(navigableGridBase.SelectedItem, MJCHDMEICGH: true);
				}
				else
				{
					navigableGridBase.OEMJMBAPGAO();
				}
			}
			else
			{
				navigableGridBase.PJEMKGCDFIG(MJCHDMEICGH: true);
			}
		}
		mStatus = MPHHOBGBBKB.Hooked;
		context.HEOJFLEMDIE?.Invoke();
		GBILGPMFNNE();
	}

	public void HCHBDIFHHLC(PHOGFDNJFID PGGDGBMMGLK)
	{
		if (context.KDIFDCOJOBK.Contains(PGGDGBMMGLK))
		{
			context.KDIFDCOJOBK.Remove(PGGDGBMMGLK);
		}
	}

	public void JBOLMGPJIAN(Action PMIOCBDCKKG)
	{
		ref Action hHNMFGMLAKL = ref context.HHNMFGMLAKL;
		hHNMFGMLAKL = (Action)Delegate.Remove(hHNMFGMLAKL, PMIOCBDCKKG);
	}

	private void KODEKIHAECJ()
	{
	}

	public void GMNOJACAHDO(Action NIPMCJIKJEM, PPMBNIEFEDN LNPAMCBEKCL = PPMBNIEFEDN.Common_Cancel)
	{
		context.DKFKJLAGMHJ = NIPMCJIKJEM;
		context.IACLEDACOFH = LNPAMCBEKCL;
	}

	public void FNKMJFNDJKL(bool OLNJLCGMCGL)
	{
		context.CHBDGCDDFOB = OLNJLCGMCGL;
	}

	public void KBCOFCELADD(ONNDCBOHEOB LAHBNMIHDPN)
	{
		if (context.NCNDOAOEDKC.Contains(LAHBNMIHDPN))
		{
			context.NCNDOAOEDKC.Remove(LAHBNMIHDPN);
		}
	}

	public void PDBJPKHGLPH()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && context.AKJGDEAKMFN != null)
		{
			context.AKJGDEAKMFN.hintContainer?.FMLKAINNBHO(context.AKJGDEAKMFN);
			Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(this, context.AKJGDEAKMFN, NJHOOKGFIDN: false);
			EAHFCLCHNPL.MGBABOEPEIH(context.AKJGDEAKMFN);
			context.AKJGDEAKMFN = null;
		}
	}

	public void BFGEOJCDCFD(KOOODOBOGBA.OFPKOLFGBEM BCDLGENOHEG)
	{
		maskLayer = BCDLGENOHEG;
	}

	public void OKLKJLAPMGP()
	{
		CIAFPBCMABN();
	}

	protected override void ENJOHBDDLGM()
	{
		DCIHLNFGMFI();
	}

	[IteratorStateMachine(typeof(ENBDDIDJKGM))]
	public IEnumerable<HIDInputActionBinding> ACFLECIJEPL(NDLPBGGFIIO.HACJFDKDGEB CIMCFIMFDIM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new ENBDDIDJKGM(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__primaryAction = CIMCFIMFDIM
		};
	}

	public GFPSHintContainer LLFILOPOEAI(PPMBNIEFEDN LNPAMCBEKCL)
	{
		if (LNPAMCBEKCL == PPMBNIEFEDN.None)
		{
			return null;
		}
		if (!alreadyCollectHint)
		{
			DCIHLNFGMFI();
		}
		context.GLIMNCLMNHP.TryGetValue(LNPAMCBEKCL, out var value);
		if (value == null && Parent != null)
		{
			return Parent.LLFILOPOEAI(LNPAMCBEKCL);
		}
		return value;
	}

	public void AKOHPIMBLMF(NavigableGridBase JCMPGFFGENB)
	{
		context.AHGGALGDACF.Add(JCMPGFFGENB);
	}

	public void LNILLCFJMOJ(HIDInputBindPage EJGNAFIODKB)
	{
		context.PCBJIDAOJAD.Add(EJGNAFIODKB);
	}

	public override HIDInputActionBinding AFGJNKBKOBH(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (context.EJOEFJDADAC.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value.AFGJNKBKOBH();
		}
		return null;
	}

	public void EOLMADFJNMD(NDLPBGGFIIO.HACJFDKDGEB FIFJJMEEPLC, GFPSHintContainer MEDBFFEIMGC)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && context.AKJGDEAKMFN == null)
		{
			context.AKJGDEAKMFN = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
			context.AKJGDEAKMFN.hintContainer = MEDBFFEIMGC;
			context.AKJGDEAKMFN.LPGHBBNLIFA(FIFJJMEEPLC, this, PPMBNIEFEDN.None, 710014);
			context.AKJGDEAKMFN.DGNCKMMEILA((HIDInputActionBinding JDNMKPCKAOB) =>
			{
				context.DKFKJLAGMHJ?.Invoke();
				context.LNFPGDCKBIJ?.Invoke();
			});
			MEDBFFEIMGC?.LMOMIDJJELJ(context.AKJGDEAKMFN);
			Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(this, context.AKJGDEAKMFN, NJHOOKGFIDN: true, HFCJENMMGEM: true);
		}
	}

	public override void BFACPAECAPA()
	{
		mStatus = MPHHOBGBBKB.UnHooked;
		foreach (ONNDCBOHEOB item in context.NCNDOAOEDKC)
		{
			item.Reset();
		}
		NavigableGridBase navigableGridBase = OJKIFHFNOOF();
		if (navigableGridBase != null)
		{
			navigableGridBase.EBIKHOOHOCH(EECHJBEKAJE: false);
		}
		context.HHNMFGMLAKL?.Invoke();
		GBILGPMFNNE();
		PIPHOJFIEIB();
	}

	public void PIPHOJFIEIB()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && context.BIDNBLDLMGM != null)
		{
			context.BIDNBLDLMGM.hintContainer?.FMLKAINNBHO(context.BIDNBLDLMGM);
			Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(this, context.BIDNBLDLMGM, NJHOOKGFIDN: false);
			EAHFCLCHNPL.MGBABOEPEIH(context.BIDNBLDLMGM);
			context.BIDNBLDLMGM = null;
		}
	}

	public void MBFOOHDEIMF(ONNDCBOHEOB LAHBNMIHDPN)
	{
		context.NCNDOAOEDKC.Add(LAHBNMIHDPN);
	}

	public void CKIGLKIJGGD(GFGamepadMask BCDLGENOHEG)
	{
		masks.Remove(BCDLGENOHEG);
	}

	private HIDInputActionBinding CLADFNNFJPF(EGJKKLDMNCA GFBMCCNCDAP, out bool NNGBCHEGBBA)
	{
		NNGBCHEGBBA = false;
		if (GFBMCCNCDAP == EGJKKLDMNCA.None)
		{
			return null;
		}
		foreach (NavigableGridBase item in context.AHGGALGDACF)
		{
			if (item.navGridGroup == GFBMCCNCDAP && item.SelectBind != null)
			{
				NNGBCHEGBBA = item.BAJNGKONOKI();
				return item.SelectBind;
			}
		}
		return null;
	}

	public void GFPAMDNHMFG(HIDInputBindPage EJGNAFIODKB)
	{
		if (context.PCBJIDAOJAD.Contains(EJGNAFIODKB))
		{
			context.PCBJIDAOJAD.Remove(EJGNAFIODKB);
		}
	}

	public void MANDOPDKCMK(bool OLNJLCGMCGL)
	{
		context.MJBMMGDBGHF = OLNJLCGMCGL;
	}

	public void JGIGEAGNLFE(EGJKKLDMNCA GFBMCCNCDAP)
	{
		if (GFBMCCNCDAP == EGJKKLDMNCA.None || context.JDKGFIKMHMF == null)
		{
			return;
		}
		HIDInputActionBinding hIDInputActionBinding = CLADFNNFJPF(GFBMCCNCDAP, out var NNGBCHEGBBA);
		if (hIDInputActionBinding == null)
		{
			return;
		}
		LinkedList<NavigableGridBase> linkedList = context.JDKGFIKMHMF.DNOBFGNPIDL;
		bool flag = false;
		foreach (NavigableGridBase item in linkedList)
		{
			if (item != null && item.navGridGroup == GFBMCCNCDAP)
			{
				flag = true;
				break;
			}
		}
		if (hIDInputActionBinding != null)
		{
			if (flag)
			{
				hIDInputActionBinding.BindVisible = false;
				hIDInputActionBinding.hintContainer?.AFDKCFEGPHO();
			}
			else
			{
				hIDInputActionBinding.BindVisible = NNGBCHEGBBA;
				hIDInputActionBinding.hintContainer?.AFDKCFEGPHO();
			}
		}
	}

	public bool DNBMGDNAPFO()
	{
		return context.NCNDOAOEDKC.Count > 0;
	}

	public bool IFKPJJBMAMA(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		foreach (PHOGFDNJFID item in context.KDIFDCOJOBK)
		{
			if (item.IFKPJJBMAMA(EKKHGACDHMG))
			{
				return true;
			}
		}
		return false;
	}

	public bool CNHFFANOGKF()
	{
		if (ExternalShowDelegate != null && !ExternalShowDelegate())
		{
			return false;
		}
		return context.MJBMMGDBGHF;
	}

	private void DCIHLNFGMFI()
	{
		if (!alreadyCollectHint)
		{
			alreadyCollectHint = true;
			hintCollector.Clear();
			GetComponentsInChildren(includeInactive: true, hintCollector);
			for (int i = 0; i < hintCollector.Count; i++)
			{
				MGDLDJGOMJM(hintCollector.get_Item(i).PGJJGGDDLEI, hintCollector.get_Item(i));
			}
			hintCollector.Clear();
		}
	}

	public bool AFFJPPPMDLD()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ != ((byte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool EBPEMFOMHBO()
	{
		foreach (ONNDCBOHEOB item in context.NCNDOAOEDKC)
		{
			NDLPBGGFIIO.AMPBGAJFEGK aMPBGAJFEGK = item.BGJPCMHCFKK();
			if ((uint)(aMPBGAJFEGK - 1) <= 4u)
			{
				item.OnScroll();
			}
		}
		return false;
	}

	public void FOIOAHNMJNP(Action PMIOCBDCKKG)
	{
		ref Action hHNMFGMLAKL = ref context.HHNMFGMLAKL;
		hHNMFGMLAKL = (Action)Delegate.Combine(hHNMFGMLAKL, PMIOCBDCKKG);
	}

	public void FEEFFMACBFJ(NavigableGridBase JCMPGFFGENB)
	{
		if (context.AHGGALGDACF.Contains(JCMPGFFGENB))
		{
			context.AHGGALGDACF.Remove(JCMPGFFGENB);
		}
	}
}
