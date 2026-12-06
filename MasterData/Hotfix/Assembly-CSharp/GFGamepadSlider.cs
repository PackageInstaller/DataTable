using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class GFGamepadSlider : HIDInputMono, NEPDHHCDMOM
{
	[NonSerialized]
	[JDIMOFDFJIA]
	private Slider CLABLAFDPMP;

	[NonSerialized]
	[JDIMOFDFJIA]
	private HIDInputBindPage HOBJGDKPKLN;

	[NonSerialized]
	[JDIMOFDFJIA]
	private HIDInputActionBinding ANMGFDJFPDL;

	[NonSerialized]
	[JDIMOFDFJIA]
	private HIDInputActionBinding IELEJLJPLCM;

	public BPIAFBGKCND sliderActionGroup = BPIAFBGKCND.L1_R1;

	[NonSerialized]
	[JDIMOFDFJIA]
	public bool isHooked;

	public COJLGEKFFDO bindMode = COJLGEKFFDO.MainLabel;

	public GFPSHintContainer leftHint;

	public GFPSHintContainer rightHint;

	public PPMBNIEFEDN bindLeftHint = PPMBNIEFEDN.Slider_Left;

	public PPMBNIEFEDN bindRightHint = PPMBNIEFEDN.Slider_Right;

	public float clickValueChange = 0.01f;

	public float longPressDuration = 1f;

	public float longPressInterval = 0.25f;

	public HIDInputBindPage MNNNOJPJELD
	{
		get
		{
			if (HOBJGDKPKLN == null)
			{
				HOBJGDKPKLN = GetComponentInParent<HIDInputBindPage>();
			}
			return HOBJGDKPKLN;
		}
	}

	private NDLPBGGFIIO.HACJFDKDGEB PHCIODEEKIH => sliderActionGroup switch
	{
		BPIAFBGKCND.L1_R1 => NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LB, 
		BPIAFBGKCND.L2_R2 => NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT, 
		_ => NDLPBGGFIIO.HACJFDKDGEB.None, 
	};

	private NDLPBGGFIIO.HACJFDKDGEB KGMDMBNBBDC => sliderActionGroup switch
	{
		BPIAFBGKCND.L1_R1 => NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RB, 
		BPIAFBGKCND.L2_R2 => NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, 
		_ => NDLPBGGFIIO.HACJFDKDGEB.None, 
	};

	public void MNJJCCIDLDM()
	{
		enabled = false;
	}

	protected override void PMMCMFCDMEI()
	{
		base.PMMCMFCDMEI();
		if (ANMGFDJFPDL != null)
		{
			if (ANMGFDJFPDL.BindRoot is HIDInputBindPage hIDInputBindPage)
			{
				if (ANMGFDJFPDL != null && ANMGFDJFPDL.uiComp != null && ANMGFDJFPDL.uiComp is GFPSHintContainer gFPSHintContainer)
				{
					gFPSHintContainer.FMLKAINNBHO(ANMGFDJFPDL);
				}
				hIDInputBindPage.LNAGMGODIAE(ANMGFDJFPDL, NJHOOKGFIDN: false);
				Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(hIDInputBindPage.RootPage, ANMGFDJFPDL, NJHOOKGFIDN: false);
				EAHFCLCHNPL.MGBABOEPEIH(ANMGFDJFPDL);
			}
			ANMGFDJFPDL = null;
		}
		if (IELEJLJPLCM != null)
		{
			if (IELEJLJPLCM.BindRoot is HIDInputBindPage hIDInputBindPage2)
			{
				if (IELEJLJPLCM != null && IELEJLJPLCM.uiComp != null && IELEJLJPLCM.uiComp is GFPSHintContainer gFPSHintContainer2)
				{
					gFPSHintContainer2.FMLKAINNBHO(IELEJLJPLCM);
				}
				hIDInputBindPage2.LNAGMGODIAE(IELEJLJPLCM, NJHOOKGFIDN: false);
				Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(hIDInputBindPage2.RootPage, IELEJLJPLCM, NJHOOKGFIDN: false);
				EAHFCLCHNPL.MGBABOEPEIH(IELEJLJPLCM);
			}
			IELEJLJPLCM = null;
		}
		isHooked = false;
	}

	private void DFIPIEGHAHG()
	{
		if (CLABLAFDPMP != null)
		{
			float num = clickValueChange;
			if (CLABLAFDPMP.wholeNumbers)
			{
				num = Mathf.Max(1f, num);
			}
			CLABLAFDPMP.value -= num;
			LLOGLKCBGOF();
		}
	}

	protected override void AADOHGMEKHM()
	{
		base.AADOHGMEKHM();
		if (!gameObject.activeInHierarchy || isHooked)
		{
			return;
		}
		if (MNNNOJPJELD != null && MNNNOJPJELD.RootPage != null)
		{
			if (!MNNNOJPJELD.IsInit)
			{
				MNNNOJPJELD.LPGHBBNLIFA();
			}
			isHooked = true;
			switch (bindMode)
			{
			case COJLGEKFFDO.Direct:
				if (PHCIODEEKIH != NDLPBGGFIIO.HACJFDKDGEB.None && leftHint != null)
				{
					ANMGFDJFPDL = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
					ANMGFDJFPDL.bindingAction = KOMKEFDIANP.Click;
					ANMGFDJFPDL.uiComp = leftHint;
					ANMGFDJFPDL.LDEPLOLALMC(PHCIODEEKIH);
					ANMGFDJFPDL.FJFIIBJLFCG(longPressDuration, longPressInterval, DFIPIEGHAHG, DFIPIEGHAHG);
					leftHint.LMOMIDJJELJ(ANMGFDJFPDL);
					MNNNOJPJELD.LNAGMGODIAE(ANMGFDJFPDL, NJHOOKGFIDN: true);
					if (MNNNOJPJELD.MMEBGEMEKAN() && MNNNOJPJELD.Status == MPHHOBGBBKB.Hooked)
					{
						Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(MNNNOJPJELD.RootPage, ANMGFDJFPDL, NJHOOKGFIDN: true);
					}
				}
				if (KGMDMBNBBDC != NDLPBGGFIIO.HACJFDKDGEB.None && rightHint != null)
				{
					IELEJLJPLCM = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
					IELEJLJPLCM.bindingAction = KOMKEFDIANP.Click;
					IELEJLJPLCM.uiComp = rightHint;
					IELEJLJPLCM.LDEPLOLALMC(KGMDMBNBBDC);
					IELEJLJPLCM.FJFIIBJLFCG(longPressDuration, longPressInterval, BPBGFDGFLBM, BPBGFDGFLBM);
					rightHint.LMOMIDJJELJ(IELEJLJPLCM);
					MNNNOJPJELD.LNAGMGODIAE(IELEJLJPLCM, NJHOOKGFIDN: true);
					if (MNNNOJPJELD.MMEBGEMEKAN() && MNNNOJPJELD.Status == MPHHOBGBBKB.Hooked)
					{
						Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(MNNNOJPJELD.RootPage, IELEJLJPLCM, NJHOOKGFIDN: true);
					}
				}
				break;
			case COJLGEKFFDO.MainLabel:
			{
				if (PHCIODEEKIH != NDLPBGGFIIO.HACJFDKDGEB.None && bindLeftHint != PPMBNIEFEDN.None)
				{
					GFPSHintContainer gFPSHintContainer = MNNNOJPJELD.RootPage.LLFILOPOEAI(bindLeftHint);
					if (gFPSHintContainer != null)
					{
						ANMGFDJFPDL = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
						ANMGFDJFPDL.bindingAction = KOMKEFDIANP.Click;
						ANMGFDJFPDL.uiComp = gFPSHintContainer;
						ANMGFDJFPDL.LDEPLOLALMC(PHCIODEEKIH);
						ANMGFDJFPDL.FJFIIBJLFCG(longPressDuration, longPressInterval, DFIPIEGHAHG, DFIPIEGHAHG);
						gFPSHintContainer.LMOMIDJJELJ(ANMGFDJFPDL);
						MNNNOJPJELD.LNAGMGODIAE(ANMGFDJFPDL, NJHOOKGFIDN: true);
						if (MNNNOJPJELD.MMEBGEMEKAN() && MNNNOJPJELD.Status == MPHHOBGBBKB.Hooked)
						{
							Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(MNNNOJPJELD.RootPage, ANMGFDJFPDL, NJHOOKGFIDN: true);
						}
					}
				}
				if (KGMDMBNBBDC == NDLPBGGFIIO.HACJFDKDGEB.None || bindRightHint == PPMBNIEFEDN.None)
				{
					break;
				}
				GFPSHintContainer gFPSHintContainer2 = MNNNOJPJELD.RootPage.LLFILOPOEAI(bindRightHint);
				if (gFPSHintContainer2 != null)
				{
					IELEJLJPLCM = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
					IELEJLJPLCM.bindingAction = KOMKEFDIANP.Click;
					IELEJLJPLCM.uiComp = gFPSHintContainer2;
					IELEJLJPLCM.LDEPLOLALMC(KGMDMBNBBDC);
					IELEJLJPLCM.FJFIIBJLFCG(longPressDuration, longPressInterval, BPBGFDGFLBM, BPBGFDGFLBM);
					gFPSHintContainer2.LMOMIDJJELJ(IELEJLJPLCM);
					MNNNOJPJELD.LNAGMGODIAE(IELEJLJPLCM, NJHOOKGFIDN: true);
					if (MNNNOJPJELD.MMEBGEMEKAN() && MNNNOJPJELD.Status == MPHHOBGBBKB.Hooked)
					{
						Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(MNNNOJPJELD.RootPage, IELEJLJPLCM, NJHOOKGFIDN: true);
					}
				}
				break;
			}
			}
			LLOGLKCBGOF();
		}
		else if (isHooked)
		{
			PMMCMFCDMEI();
		}
	}

	protected override void EOMAENECEMN()
	{
		base.EOMAENECEMN();
		if (gameObject.activeInHierarchy && !isHooked && enabled)
		{
			OnEnable();
		}
	}

	private void LLOGLKCBGOF()
	{
		if (ANMGFDJFPDL != null && ANMGFDJFPDL.uiComp != null && ANMGFDJFPDL.uiComp is GFPSHintContainer gFPSHintContainer)
		{
			if (CLABLAFDPMP.value <= CLABLAFDPMP.minValue)
			{
				gFPSHintContainer.EJCDAKPPOKM(NLANONOBGJO.UserHide);
			}
			else
			{
				gFPSHintContainer.FODDKIJLOPH(NLANONOBGJO.UserHide);
			}
		}
		if (IELEJLJPLCM != null && IELEJLJPLCM.uiComp != null && IELEJLJPLCM.uiComp is GFPSHintContainer gFPSHintContainer2)
		{
			if (CLABLAFDPMP.value >= CLABLAFDPMP.maxValue)
			{
				gFPSHintContainer2.EJCDAKPPOKM(NLANONOBGJO.UserHide);
			}
			else
			{
				gFPSHintContainer2.FODDKIJLOPH(NLANONOBGJO.UserHide);
			}
		}
	}

	protected override void ENJOHBDDLGM()
	{
		base.ENJOHBDDLGM();
		CLABLAFDPMP = GetComponent<Slider>();
	}

	private void BPBGFDGFLBM()
	{
		if (CLABLAFDPMP != null)
		{
			float num = clickValueChange;
			if (CLABLAFDPMP.wholeNumbers)
			{
				num = Mathf.Max(1f, num);
			}
			CLABLAFDPMP.value += num;
			LLOGLKCBGOF();
		}
	}

	public void FPDCOEECBLH()
	{
		enabled = true;
	}
}
