using System;
using System.Collections.Generic;
using CommonFrameWork;
using UI.MultiPlatform;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
[DisallowMultipleComponent]
public class HIDInputBindPage : HIDInputBindPageBase
{
	protected bool isInit;

	private Transform mTransform;

	public Selectable selectable;

	public Action<HIDInputBindPage> OnSelectAction;

	public Action<HIDInputBindPage> OnDeSelectAction;

	private HashSet<HIDInputActionBinding> addedBinding = new HashSet<HIDInputActionBinding>();

	[NonSerialized]
	private CHEGJBILHEL activeGridRef;

	[SerializeField]
	private CHPMMABNCFI activeMode = CHPMMABNCFI.Auto;

	[SerializeField]
	public List<HIDInputActionBinding> inputBinding;

	[SerializeField]
	public List<NavigableGridBase> autoActGrid;

	[SerializeField]
	public List<GFPSScrollInput> autoScroll;

	[SerializeField]
	public List<MonoBehaviour> autoComponent;

	protected FNAHFNMDIJN context;

	private object userData;

	public bool IsInit => isInit;

	protected override MIIKKBHBBFB bindingType
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public CHPMMABNCFI ActiveMode
	{
		get
		{
			return activeMode;
		}
		set
		{
			CHPMMABNCFI cHPMMABNCFI = activeMode;
			activeMode = value;
			if (cHPMMABNCFI == CHPMMABNCFI.Auto && value != CHPMMABNCFI.Auto && Status == MPHHOBGBBKB.Hooked)
			{
				IJHDOHIDJAF();
			}
		}
	}

	public Transform Trans
	{
		get
		{
			if (mTransform == null)
			{
				mTransform = transform;
			}
			return mTransform;
		}
	}

	public FNAHFNMDIJN Context => context;

	public object UserData => userData;

	public HIDInputBindMainPage RootPage
	{
		get
		{
			if (context.FNKOCGFFAKL == null)
			{
				context.FNKOCGFFAKL = GetComponentInParent<HIDInputBindMainPage>();
				if (context.FNKOCGFFAKL == null)
				{
					return null;
				}
				if (!context.FNKOCGFFAKL.IsInit)
				{
					context.FNKOCGFFAKL.LPGHBBNLIFA();
				}
				LPGHBBNLIFA();
			}
			return context.FNKOCGFFAKL;
		}
	}

	public override void LNAGMGODIAE(HIDInputActionBinding HGAAIBGFCBO, bool NJHOOKGFIDN, bool HFCJENMMGEM = false)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			FBGAPNEDMIH();
			if (NJHOOKGFIDN)
			{
				addedBinding.Add(HGAAIBGFCBO);
			}
			else
			{
				addedBinding.Remove(HGAAIBGFCBO);
			}
			MEHHDNEEPLJ(HGAAIBGFCBO, NJHOOKGFIDN, OAONPMIMEJA: true);
		}
	}

	private void JOFNDKNOOCF()
	{
		if (autoActGrid == null)
		{
			return;
		}
		foreach (NavigableGridBase item in autoActGrid)
		{
			item.isManualActive = true;
		}
	}

	public void DCIHLNFGMFI(List<GFPSHintContainer> KGNMBIOBCLO)
	{
		GetComponentsInChildren(includeInactive: true, KGNMBIOBCLO);
	}

	public override bool MPLCALEGIII(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		return context.EJOEFJDADAC.ContainsKey(EKKHGACDHMG);
	}

	public void ILLIIPANEOH()
	{
		enabled = false;
	}

	public override void BLFKPGPENDP()
	{
		mStatus = MPHHOBGBBKB.Hooked;
		foreach (HIDInputActionBinding item in inputBinding)
		{
			if (item.uiComp is GFPSHintContainer gFPSHintContainer)
			{
				if (item.bindingAction == KOMKEFDIANP.Click)
				{
					if (!HNPDKPBBNJF.INEEMCOPPKJ(item.uiComp))
					{
						item.BindVisible = true;
					}
					else
					{
						item.IsMutual = true;
					}
				}
				gFPSHintContainer.LMOMIDJJELJ(item);
				if (item.hintId != 0)
				{
					gFPSHintContainer.DMHCGNACDFI(item.hintId);
				}
			}
			if (item.hintContainer != null)
			{
				if (item.bindingAction == KOMKEFDIANP.Callback)
				{
					item.BindVisible = true;
				}
				else if (item.bindingAction == KOMKEFDIANP.Click && !HNPDKPBBNJF.INEEMCOPPKJ(item.hintContainer) && item.uiComp != null)
				{
					item.FDFOKCPMOBK();
				}
				item.hintContainer.LMOMIDJJELJ(item);
				if (item.hintId != 0)
				{
					item.hintContainer.DMHCGNACDFI(item.hintId);
				}
			}
		}
		if (autoActGrid != null)
		{
			foreach (NavigableGridBase item2 in autoActGrid)
			{
				item2?.KOLCIKCIKPF(JLDANEKNAAH: true);
			}
		}
		if (autoScroll != null)
		{
			foreach (GFPSScrollInput item3 in autoScroll)
			{
				item3?.JHPBPHNNDNB();
			}
		}
		if (autoComponent == null)
		{
			return;
		}
		foreach (MonoBehaviour item4 in autoComponent)
		{
			if (item4 != null && item4 is NEPDHHCDMOM nEPDHHCDMOM)
			{
				nEPDHHCDMOM?.FPDCOEECBLH();
			}
		}
	}

	protected override void EOMAENECEMN()
	{
		if (context.FNKOCGFFAKL == null && RootPage != null)
		{
			if (enabled)
			{
				context.FNKOCGFFAKL.LNILLCFJMOJ(this);
			}
			JANNDBGINLI();
		}
	}

	private void FBGAPNEDMIH()
	{
		if ((bool)RootPage)
		{
			LPGHBBNLIFA();
		}
	}

	protected override void ENJOHBDDLGM()
	{
		HIDInputBindMainPage componentInParent = GetComponentInParent<HIDInputBindMainPage>();
		context.FNKOCGFFAKL = componentInParent;
		JANNDBGINLI();
		if (selectable == null)
		{
			selectable = GetComponent<Selectable>();
		}
	}

	public override void BFACPAECAPA()
	{
		foreach (HIDInputActionBinding item in inputBinding)
		{
			if (item.uiComp is GFPSHintContainer gFPSHintContainer)
			{
				gFPSHintContainer.FMLKAINNBHO(item);
			}
			if (item.hintContainer != null)
			{
				item.hintContainer.FMLKAINNBHO(item);
			}
		}
		if (autoActGrid != null)
		{
			foreach (NavigableGridBase item2 in autoActGrid)
			{
				item2?.KOLCIKCIKPF(JLDANEKNAAH: false);
			}
		}
		if (autoScroll != null)
		{
			foreach (GFPSScrollInput item3 in autoScroll)
			{
				item3?.ILLIIPANEOH();
			}
		}
		if (autoComponent != null)
		{
			foreach (MonoBehaviour item4 in autoComponent)
			{
				if (item4 != null && item4 is NEPDHHCDMOM nEPDHHCDMOM)
				{
					nEPDHHCDMOM?.MNJJCCIDLDM();
				}
			}
		}
		mStatus = MPHHOBGBBKB.UnHooked;
	}

	public override bool FKEGJICGHAG(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, HIDInputActionBinding HGAAIBGFCBO)
	{
		if (context.EJOEFJDADAC.TryGetValue(EKKHGACDHMG, out var _))
		{
			return true;
		}
		return false;
	}

	protected override void PMMCMFCDMEI()
	{
		if (activeMode == CHPMMABNCFI.Auto && RootPage != null)
		{
			IJHDOHIDJAF();
		}
		if (RootPage != null)
		{
			RootPage.GFPAMDNHMFG(this);
		}
	}

	public void AFPPHGHHNEO(NavigableGridBase JCMPGFFGENB)
	{
		if (!(JCMPGFFGENB == null) && activeGridRef != null)
		{
			activeGridRef.BPHECINOEEH(JCMPGFFGENB);
			if (activeGridRef.PLOJGEPEHHL == 0 && mStatus == MPHHOBGBBKB.Hooked && ActiveMode == CHPMMABNCFI.ControlByNavigableGrid)
			{
				Singleton<NNIJOGMCHKA>.Instance.HDIAOBHOEJP(this);
				EAHFCLCHNPL.MGBABOEPEIH(activeGridRef);
				activeGridRef = null;
			}
		}
	}

	private void MEHHDNEEPLJ(HIDInputActionBinding HGAAIBGFCBO, bool NJHOOKGFIDN, bool OAONPMIMEJA)
	{
		if (NJHOOKGFIDN)
		{
			HGAAIBGFCBO.LPGHBBNLIFA(HGAAIBGFCBO.PrimaryAction, this);
			if (OAONPMIMEJA)
			{
				inputBinding.Add(HGAAIBGFCBO);
			}
			if (!context.EJOEFJDADAC.ContainsKey(HGAAIBGFCBO.PrimaryAction))
			{
				context.EJOEFJDADAC.Add(HGAAIBGFCBO.PrimaryAction, new global::GMBBIAADMPG<HIDInputActionBinding>());
			}
			context.EJOEFJDADAC.get_Item(HGAAIBGFCBO.PrimaryAction).DKFGGMGIDHM(HGAAIBGFCBO);
			if (HGAAIBGFCBO.uiComp != null && HGAAIBGFCBO.uiComp is GFPSHintContainer gFPSHintContainer)
			{
				if (HGAAIBGFCBO.uiComp.transform.IsChildOf(transform) || NKMBDCAKKBE())
				{
					gFPSHintContainer.COMIPBEGHNH();
					if (HGAAIBGFCBO.bindingAction == KOMKEFDIANP.Click && !HNPDKPBBNJF.INEEMCOPPKJ(gFPSHintContainer))
					{
						HGAAIBGFCBO.BindVisible = Status == MPHHOBGBBKB.Hooked;
					}
					gFPSHintContainer.LMOMIDJJELJ(HGAAIBGFCBO);
				}
				else if (!NKMBDCAKKBE() && Status == MPHHOBGBBKB.Hooked)
				{
					gFPSHintContainer.COMIPBEGHNH();
					if (HGAAIBGFCBO.bindingAction == KOMKEFDIANP.Click && !HNPDKPBBNJF.INEEMCOPPKJ(gFPSHintContainer))
					{
						HGAAIBGFCBO.BindVisible = Status == MPHHOBGBBKB.Hooked;
					}
					gFPSHintContainer.LMOMIDJJELJ(HGAAIBGFCBO);
				}
			}
			if (HGAAIBGFCBO.hintContainer != null)
			{
				if (HGAAIBGFCBO.hintContainer.transform.IsChildOf(transform) || NKMBDCAKKBE())
				{
					if (HGAAIBGFCBO.bindingAction == KOMKEFDIANP.Callback)
					{
						HGAAIBGFCBO.BindVisible = Status == MPHHOBGBBKB.Hooked;
					}
					HGAAIBGFCBO.hintContainer.LMOMIDJJELJ(HGAAIBGFCBO);
				}
				else if (!NKMBDCAKKBE() && Status == MPHHOBGBBKB.Hooked)
				{
					if (HGAAIBGFCBO.bindingAction == KOMKEFDIANP.Callback)
					{
						HGAAIBGFCBO.BindVisible = Status == MPHHOBGBBKB.Hooked;
					}
					HGAAIBGFCBO.hintContainer.LMOMIDJJELJ(HGAAIBGFCBO);
				}
			}
			else
			{
				if (HGAAIBGFCBO.indicator == PPMBNIEFEDN.None)
				{
					return;
				}
				GFPSHintContainer gFPSHintContainer2 = RootPage.LLFILOPOEAI(HGAAIBGFCBO.indicator);
				if (!(gFPSHintContainer2 != null))
				{
					return;
				}
				HGAAIBGFCBO.hintContainer = gFPSHintContainer2;
				if (HGAAIBGFCBO.hintContainer.transform.IsChildOf(transform) || NKMBDCAKKBE())
				{
					if (HGAAIBGFCBO.bindingAction == KOMKEFDIANP.Callback)
					{
						HGAAIBGFCBO.BindVisible = Status == MPHHOBGBBKB.Hooked;
					}
					HGAAIBGFCBO.hintContainer.LMOMIDJJELJ(HGAAIBGFCBO);
				}
				else if (!NKMBDCAKKBE() && Status == MPHHOBGBBKB.Hooked)
				{
					if (HGAAIBGFCBO.bindingAction == KOMKEFDIANP.Callback)
					{
						HGAAIBGFCBO.BindVisible = Status == MPHHOBGBBKB.Hooked;
					}
					HGAAIBGFCBO.hintContainer.LMOMIDJJELJ(HGAAIBGFCBO);
				}
			}
			return;
		}
		if (OAONPMIMEJA)
		{
			inputBinding.Remove(HGAAIBGFCBO);
		}
		if (context.EJOEFJDADAC.TryGetValue(HGAAIBGFCBO.PrimaryAction, out var value))
		{
			value.BPHECINOEEH(HGAAIBGFCBO);
		}
		if (!HGAAIBGFCBO.hintContainer.EJPJFEAICKE())
		{
			if (HGAAIBGFCBO.hintContainer.transform.IsChildOf(transform) || NKMBDCAKKBE())
			{
				HGAAIBGFCBO.hintContainer?.FMLKAINNBHO(HGAAIBGFCBO);
			}
			else if (!NKMBDCAKKBE() && Status == MPHHOBGBBKB.Hooked)
			{
				HGAAIBGFCBO.hintContainer?.FMLKAINNBHO(HGAAIBGFCBO);
			}
		}
		if (!HGAAIBGFCBO.uiComp.EJPJFEAICKE() && HGAAIBGFCBO.uiComp is GFPSHintContainer gFPSHintContainer3)
		{
			if (gFPSHintContainer3.transform.IsChildOf(transform) || NKMBDCAKKBE())
			{
				gFPSHintContainer3.FMLKAINNBHO(HGAAIBGFCBO);
			}
			else if (!NKMBDCAKKBE() && Status == MPHHOBGBBKB.Hooked)
			{
				gFPSHintContainer3.FMLKAINNBHO(HGAAIBGFCBO);
			}
		}
	}

	public void JHPBPHNNDNB()
	{
		enabled = true;
	}

	public void APIIAPJJEOM(NavigableGridBase JCMPGFFGENB)
	{
		if (!(JCMPGFFGENB == null))
		{
			if (activeGridRef == null)
			{
				activeGridRef = EAHFCLCHNPL.CPHAJOBJLKL<CHEGJBILHEL>(EAHFCLCHNPL.PDGBGJBODJB.HashSet_NavigableGridBase);
			}
			activeGridRef.LDLOOKIHCMO(JCMPGFFGENB);
			if (activeGridRef.PLOJGEPEHHL > 0 && mStatus == MPHHOBGBBKB.UnHooked && ActiveMode == CHPMMABNCFI.ControlByNavigableGrid)
			{
				Singleton<NNIJOGMCHKA>.Instance.IGMBLNFGJFE(this);
			}
		}
	}

	public override void LPGHBBNLIFA()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !isInit)
		{
			context.EJOEFJDADAC = new Dictionary<NDLPBGGFIIO.HACJFDKDGEB, global::GMBBIAADMPG<HIDInputActionBinding>>();
			if (inputBinding == null)
			{
				inputBinding = new List<HIDInputActionBinding>();
			}
			for (int i = 0; i < inputBinding.Count; i++)
			{
				MEHHDNEEPLJ(inputBinding.get_Item(i), NJHOOKGFIDN: true, OAONPMIMEJA: false);
			}
			isInit = true;
		}
	}

	public override HIDInputActionBinding AFGJNKBKOBH(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (context.EJOEFJDADAC.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value.KPIMCCLFJDD(context.EJOEFJDADAC);
		}
		return null;
	}

	public void NGPDCANJLJA()
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return;
		}
		foreach (HIDInputActionBinding item in addedBinding)
		{
			MEHHDNEEPLJ(item, NJHOOKGFIDN: false, OAONPMIMEJA: true);
			Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(RootPage, item, NJHOOKGFIDN: false);
			EAHFCLCHNPL.MGBABOEPEIH(item);
		}
		addedBinding.Clear();
	}

	public void GMOOCAIAIBL()
	{
		IJHDOHIDJAF();
		PAHCEPANCHG.MEAAOJPGFPI(selectable);
		OnDeSelectAction?.Invoke(this);
	}

	protected override void AADOHGMEKHM()
	{
		if (activeMode == CHPMMABNCFI.Auto && RootPage != null)
		{
			LOBPLAJMABN();
		}
		if (RootPage != null)
		{
			context.FNKOCGFFAKL.LNILLCFJMOJ(this);
		}
	}

	public void AMKMDIKFMGE(object IJIDMJJCANC)
	{
		userData = IJIDMJJCANC;
	}

	protected override void HLKJAGCFBGG()
	{
		if (activeGridRef != null)
		{
			EAHFCLCHNPL.MGBABOEPEIH(activeGridRef);
			activeGridRef = null;
		}
	}

	public void EKGIFIOJFDL()
	{
		IJHDOHIDJAF();
		LOBPLAJMABN();
	}

	public void KCONEJFINMI(bool IDJOLHPECMD)
	{
		if (selectable == null)
		{
			return;
		}
		if (selectable is GFButton gFButton)
		{
			if (gFButton.GamepadForeground != null)
			{
				gFButton.GamepadForeground.KJKHOEOBEPE(JLDANEKNAAH: false);
				gFButton.GamepadForeground.KJKHOEOBEPE(IDJOLHPECMD);
			}
		}
		else if (selectable is GFPSHighlight gFPSHighlight && gFPSHighlight.GamepadForeground != null)
		{
			gFPSHighlight.GamepadForeground.KJKHOEOBEPE(JLDANEKNAAH: false);
			gFPSHighlight.GamepadForeground.KJKHOEOBEPE(IDJOLHPECMD);
		}
	}

	public override LMEDFHMFHBJ KDDJIHFFPHF(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		return LMEDFHMFHBJ.Unbind;
	}

	public HIDInputActionBinding NECICKGIIHB(Transform IIHMKDNGOAA)
	{
		HIDInputActionBinding result = null;
		GameObject gameObject = UIElementSwitch.MEBOKKPGOLO(IIHMKDNGOAA, JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation);
		foreach (HIDInputActionBinding item in inputBinding)
		{
			if (!(gameObject != null))
			{
				continue;
			}
			bool flag = item.uiComp != null && item.uiComp.transform != gameObject.transform && item.uiComp.transform.IsChildOf(gameObject.transform);
			if (item.uiComp != null && ((item.uiComp.transform == gameObject.transform) | flag))
			{
				if (!flag)
				{
					return item;
				}
				result = item;
			}
			if (item.hintContainer != null && item.hintContainer.transform == gameObject.transform)
			{
				return item;
			}
		}
		return result;
	}

	private void JANNDBGINLI()
	{
		if (context.FNKOCGFFAKL != null)
		{
			if (!context.FNKOCGFFAKL.IsInit)
			{
				context.FNKOCGFFAKL.LPGHBBNLIFA();
			}
			LPGHBBNLIFA();
			context.FNKOCGFFAKL.HCBECGAKNJN(this);
		}
		if (autoScroll != null)
		{
			foreach (GFPSScrollInput item in autoScroll)
			{
				if (mStatus == MPHHOBGBBKB.Hooked)
				{
					item?.JHPBPHNNDNB();
				}
				else
				{
					item?.ILLIIPANEOH();
				}
			}
		}
		if (autoComponent == null)
		{
			return;
		}
		foreach (MonoBehaviour item2 in autoComponent)
		{
			if (item2 != null && item2 is NEPDHHCDMOM nEPDHHCDMOM)
			{
				if (mStatus == MPHHOBGBBKB.Hooked)
				{
					nEPDHHCDMOM.FPDCOEECBLH();
				}
				else
				{
					nEPDHHCDMOM?.MNJJCCIDLDM();
				}
			}
		}
	}

	public void GHKHDLBECFP(HIDInputActionBinding NFOHEPHCHGM)
	{
		inputBinding.Add(NFOHEPHCHGM);
		if (isInit)
		{
			MEHHDNEEPLJ(NFOHEPHCHGM, NJHOOKGFIDN: true, OAONPMIMEJA: false);
		}
	}

	private bool NKMBDCAKKBE()
	{
		return ActiveMode != CHPMMABNCFI.NavigableGrid;
	}

	public void OnSelect()
	{
		LOBPLAJMABN();
		PAHCEPANCHG.LLLNKOEOENH(selectable);
		OnSelectAction?.Invoke(this);
	}
}
