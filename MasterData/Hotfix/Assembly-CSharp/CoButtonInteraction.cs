using System;
using System.Collections.Generic;

[Serializable]
public class CoButtonInteraction : NPEMBIDAKGH
{
	public NDLPBGGFIIO.HACJFDKDGEB coAction;

	public Action trigger;

	private bool isPerformed;

	private HIDInputBindMainPage mainPage;

	private NDLPBGGFIIO.HACJFDKDGEB primaryAction;

	public void NGCHFBGGKKN(HIDInputActionBinding NFOHEPHCHGM, EACNPMBLDPG DCNCKLOKFJM)
	{
		if (NFOHEPHCHGM.BindRoot == null)
		{
			return;
		}
		if (!isPerformed && DCNCKLOKFJM != EACNPMBLDPG.Canceled && NDLPBGGFIIO.CAFLFBKFPLM(coAction))
		{
			isPerformed = true;
			if (trigger == null)
			{
				NDLPBGGFIIO.NODDLJGGCOI(NFOHEPHCHGM, KJELEACLFJJ: true);
			}
			else
			{
				trigger?.Invoke();
			}
		}
		if (isPerformed && DCNCKLOKFJM != EACNPMBLDPG.Canceled && !NDLPBGGFIIO.CAFLFBKFPLM(coAction))
		{
			isPerformed = false;
		}
	}

	public CoButtonInteraction()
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

	public void DJDHCBOKDCK(HIDInputActionBinding NFOHEPHCHGM, EACNPMBLDPG DCNCKLOKFJM)
	{
		if (NFOHEPHCHGM.BindRoot == null)
		{
			return;
		}
		if (NFOHEPHCHGM.BindRoot is HIDInputBindPage hIDInputBindPage && hIDInputBindPage.RootPage != null)
		{
			mainPage = hIDInputBindPage.RootPage;
			primaryAction = NFOHEPHCHGM.PrimaryAction;
			foreach (HIDInputActionBinding item in hIDInputBindPage.RootPage.ACFLECIJEPL(NFOHEPHCHGM.PrimaryAction))
			{
				if (item != null && item.Interaction != null && item.Interaction is CoButtonInteraction coButtonInteraction)
				{
					coButtonInteraction.NGCHFBGGKKN(item, DCNCKLOKFJM);
				}
			}
		}
		if (!(NFOHEPHCHGM.BindRoot is HIDInputBindMainPage hIDInputBindMainPage))
		{
			return;
		}
		mainPage = hIDInputBindMainPage;
		primaryAction = NFOHEPHCHGM.PrimaryAction;
		foreach (HIDInputActionBinding item2 in hIDInputBindMainPage.ACFLECIJEPL(NFOHEPHCHGM.PrimaryAction))
		{
			if (item2 != null && item2.Interaction != null && item2.Interaction is CoButtonInteraction coButtonInteraction2)
			{
				coButtonInteraction2.NGCHFBGGKKN(item2, DCNCKLOKFJM);
			}
		}
	}

	public void GGMBBFPLMHH()
	{
		if (!(mainPage != null))
		{
			return;
		}
		IEnumerable<HIDInputActionBinding> enumerable = mainPage.ACFLECIJEPL(primaryAction);
		if (enumerable != null)
		{
			foreach (HIDInputActionBinding item in enumerable)
			{
				if (item != null && item.Interaction != null && item.Interaction is CoButtonInteraction coButtonInteraction)
				{
					coButtonInteraction.BHDNIPGJEIJ();
				}
			}
		}
		mainPage = null;
		primaryAction = NDLPBGGFIIO.HACJFDKDGEB.None;
	}

	public void BHDNIPGJEIJ()
	{
		isPerformed = false;
		trigger = null;
	}
}
