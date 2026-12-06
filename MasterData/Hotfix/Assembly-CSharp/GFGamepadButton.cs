using System;
using CommonFrameWork;
using UnityEngine.UI;

public class GFGamepadButton : HIDInputMono, NEPDHHCDMOM
{
	[NonSerialized]
	[JDIMOFDFJIA]
	private Button CMABLGIBKDK;

	[NonSerialized]
	[JDIMOFDFJIA]
	private UIContainer LFHPLMCBMKN;

	[NonSerialized]
	[JDIMOFDFJIA]
	private HIDInputBindPage HOBJGDKPKLN;

	[NonSerialized]
	[JDIMOFDFJIA]
	private HIDInputActionBinding GDGBNOAGNNB;

	public NDLPBGGFIIO.HACJFDKDGEB btnAction;

	public int hintId;

	[NonSerialized]
	[JDIMOFDFJIA]
	public bool isHooked;

	public NLODGMOHAKE buttonBindMode = NLODGMOHAKE.CoExist;

	public COJLGEKFFDO bindMode = COJLGEKFFDO.MainLabel;

	public GFPSHintContainer buttonHint;

	public PPMBNIEFEDN buttonPsHint;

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

	public void MNJJCCIDLDM()
	{
		enabled = false;
	}

	protected override void AADOHGMEKHM()
	{
		base.AADOHGMEKHM();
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
				if (btnAction != NDLPBGGFIIO.HACJFDKDGEB.None && buttonHint != null)
				{
					GDGBNOAGNNB = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
					GDGBNOAGNNB.bindingAction = KOMKEFDIANP.Click;
					if (CMABLGIBKDK == null)
					{
						GDGBNOAGNNB.uiComp = LFHPLMCBMKN;
					}
					else
					{
						GDGBNOAGNNB.uiComp = CMABLGIBKDK;
					}
					GDGBNOAGNNB.LDEPLOLALMC(btnAction);
					GDGBNOAGNNB.hintBindMode = COJLGEKFFDO.Direct;
					GDGBNOAGNNB.hintContainer = buttonHint;
					GDGBNOAGNNB.hintId = hintId;
					MNNNOJPJELD.LNAGMGODIAE(GDGBNOAGNNB, NJHOOKGFIDN: true);
					if (MNNNOJPJELD.MMEBGEMEKAN() && MNNNOJPJELD.Status == MPHHOBGBBKB.Hooked)
					{
						Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(MNNNOJPJELD.RootPage, GDGBNOAGNNB, NJHOOKGFIDN: true);
					}
				}
				break;
			case COJLGEKFFDO.MainLabel:
				if (btnAction != NDLPBGGFIIO.HACJFDKDGEB.None && buttonPsHint != PPMBNIEFEDN.None)
				{
					GDGBNOAGNNB = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
					GDGBNOAGNNB.bindingAction = KOMKEFDIANP.Click;
					if (CMABLGIBKDK == null)
					{
						GDGBNOAGNNB.uiComp = LFHPLMCBMKN;
					}
					else
					{
						GDGBNOAGNNB.uiComp = CMABLGIBKDK;
					}
					GDGBNOAGNNB.LDEPLOLALMC(btnAction);
					GDGBNOAGNNB.hintBindMode = COJLGEKFFDO.MainLabel;
					GDGBNOAGNNB.indicator = buttonPsHint;
					GDGBNOAGNNB.hintId = hintId;
					MNNNOJPJELD.LNAGMGODIAE(GDGBNOAGNNB, NJHOOKGFIDN: true);
					if (MNNNOJPJELD.MMEBGEMEKAN() && MNNNOJPJELD.Status == MPHHOBGBBKB.Hooked)
					{
						Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(MNNNOJPJELD.RootPage, GDGBNOAGNNB, NJHOOKGFIDN: true);
					}
				}
				break;
			}
		}
		else if (isHooked)
		{
			PMMCMFCDMEI();
		}
	}

	protected override void ENJOHBDDLGM()
	{
		base.ENJOHBDDLGM();
		CMABLGIBKDK = GetComponent<Button>();
		if (CMABLGIBKDK == null)
		{
			LFHPLMCBMKN = GetComponent<UIContainer>();
		}
	}

	protected override void PMMCMFCDMEI()
	{
		base.PMMCMFCDMEI();
		if (GDGBNOAGNNB != null)
		{
			if (GDGBNOAGNNB.BindRoot is HIDInputBindPage hIDInputBindPage)
			{
				hIDInputBindPage.LNAGMGODIAE(GDGBNOAGNNB, NJHOOKGFIDN: false);
				Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(hIDInputBindPage.RootPage, GDGBNOAGNNB, NJHOOKGFIDN: false);
				EAHFCLCHNPL.MGBABOEPEIH(GDGBNOAGNNB);
			}
			GDGBNOAGNNB = null;
		}
	}

	protected override void EOMAENECEMN()
	{
		base.EOMAENECEMN();
		if (gameObject.activeInHierarchy && !isHooked && enabled)
		{
			AADOHGMEKHM();
		}
	}

	public void FPDCOEECBLH()
	{
		enabled = true;
	}
}
