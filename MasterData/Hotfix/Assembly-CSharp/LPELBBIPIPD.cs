using System;

public static class LPELBBIPIPD
{
	public static HIDInputActionBinding FJFIIBJLFCG(this HIDInputActionBinding PEGKPGKABMP, float CPNBFNGJGGM, float JIMPAJJCNAE, Action GMMMJEIMEBP, Action OBCBPFPFOEO = null)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return PEGKPGKABMP;
		}
		if (PEGKPGKABMP == null)
		{
			return null;
		}
		if (PEGKPGKABMP.Interaction != null)
		{
			PEGKPGKABMP.HAELOKIHMKH();
		}
		HoldInteraction holdInteraction = new HoldInteraction();
		holdInteraction.GGMBBFPLMHH();
		holdInteraction.longPressCheck = CPNBFNGJGGM;
		holdInteraction.tapDuration = JIMPAJJCNAE;
		holdInteraction.tapCallback = GMMMJEIMEBP;
		holdInteraction.clickCallback = OBCBPFPFOEO;
		if (PEGKPGKABMP.Interaction is GroupInteraction groupInteraction)
		{
			groupInteraction.JNMKIDDENPB(holdInteraction);
		}
		else
		{
			PEGKPGKABMP.Interaction = holdInteraction;
		}
		return PEGKPGKABMP;
	}

	public static HIDInputActionBinding NFKCIINGFGL(this HIDInputActionBinding PEGKPGKABMP, NDLPBGGFIIO.HACJFDKDGEB MGPGIPAOHJP, Action MGECHKNIMJO)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return PEGKPGKABMP;
		}
		if (PEGKPGKABMP == null)
		{
			return null;
		}
		if (PEGKPGKABMP.Interaction != null)
		{
			PEGKPGKABMP.HAELOKIHMKH();
		}
		CoButtonInteraction coButtonInteraction = new CoButtonInteraction();
		coButtonInteraction.GGMBBFPLMHH();
		coButtonInteraction.trigger = MGECHKNIMJO;
		coButtonInteraction.coAction = MGPGIPAOHJP;
		if (PEGKPGKABMP.Interaction is GroupInteraction groupInteraction)
		{
			groupInteraction.JNMKIDDENPB(coButtonInteraction);
		}
		else
		{
			PEGKPGKABMP.Interaction = coButtonInteraction;
		}
		return PEGKPGKABMP;
	}

	public static HIDInputActionBinding IBOHKCGAMCM(this HIDInputActionBinding PEGKPGKABMP, Action CNFNLDPFHCH, Action AEELGDNCDAK)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return PEGKPGKABMP;
		}
		if (PEGKPGKABMP == null)
		{
			return null;
		}
		if (PEGKPGKABMP.Interaction != null)
		{
			PEGKPGKABMP.HAELOKIHMKH();
		}
		OnStartReleaseInteraction onStartReleaseInteraction = new OnStartReleaseInteraction();
		onStartReleaseInteraction.GGMBBFPLMHH();
		onStartReleaseInteraction.onRelease = AEELGDNCDAK;
		onStartReleaseInteraction.onStart = CNFNLDPFHCH;
		if (PEGKPGKABMP.Interaction is GroupInteraction groupInteraction)
		{
			groupInteraction.JNMKIDDENPB(onStartReleaseInteraction);
		}
		else
		{
			PEGKPGKABMP.Interaction = onStartReleaseInteraction;
		}
		return PEGKPGKABMP;
	}

	public static HIDInputActionBinding HAELOKIHMKH(this HIDInputActionBinding PEGKPGKABMP)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return PEGKPGKABMP;
		}
		if (PEGKPGKABMP == null)
		{
			return null;
		}
		if (PEGKPGKABMP.Interaction is GroupInteraction)
		{
			return PEGKPGKABMP;
		}
		NPEMBIDAKGH nPEMBIDAKGH = null;
		if (PEGKPGKABMP.Interaction != null)
		{
			nPEMBIDAKGH = PEGKPGKABMP.Interaction;
			PEGKPGKABMP.Interaction.GGMBBFPLMHH();
			PEGKPGKABMP.Interaction = null;
		}
		GroupInteraction groupInteraction = new GroupInteraction();
		groupInteraction.GGMBBFPLMHH();
		PEGKPGKABMP.Interaction = groupInteraction;
		if (nPEMBIDAKGH != null)
		{
			groupInteraction.JNMKIDDENPB(nPEMBIDAKGH);
		}
		return PEGKPGKABMP;
	}
}
