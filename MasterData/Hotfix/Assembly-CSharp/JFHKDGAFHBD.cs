using GF.DarKov;

public class JFHKDGAFHBD : JLGNOCKMEBP
{
	public CDCBCGHKMJO BGDKOLGBJDD(NOIBENINIII AGFOOEIJDHF, IKGIAKKDHIC JMPFMEIHELG, JGEFLPEOMLG FLFNHADCIIH)
	{
		FCFNHEEFPGL fCFNHEEFPGL = new FCFNHEEFPGL();
		StateMachineData stateMachineData = PBBDCHLHEGL.EOOJPPCBNLE<StateMachineData>(FFHMEDHDOCG.DADOLJJMDMI("CharacterFSM_MachineConfig"));
		for (int i = 0; i < stateMachineData.parameters.Count; i++)
		{
			ParameterData oHONBAIHFMB = stateMachineData.parameters.get_Item(i);
			JMPFMEIHELG.HEFNMPNECFI(oHONBAIHFMB);
		}
		if (stateMachineData.layers == null || stateMachineData.layers.Count == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("Layer Data Error!");
			return fCFNHEEFPGL;
		}
		fCFNHEEFPGL.NPDMGKJOMDO(stateMachineData, stateMachineData.layers, AGFOOEIJDHF, JMPFMEIHELG, FLFNHADCIIH);
		FOOADEGMAIJ iMBDBDFDNLH = FOOADEGMAIJ.ClickChange;
		JMPFMEIHELG.JLMFMPLFJFL("RunModeKey", (int)iMBDBDFDNLH);
		AEMLLOEFDIE iMBDBDFDNLH2 = (LBKIEKEGODH.KAKGOBDGHCI() ? AEMLLOEFDIE.OnlyForward : AEMLLOEFDIE.Eight);
		JMPFMEIHELG.JLMFMPLFJFL("MoveTypeKey", (int)iMBDBDFDNLH2);
		return fCFNHEEFPGL;
	}

	public JFHKDGAFHBD()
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

	public JGEFLPEOMLG NINAPIENKOP(NOIBENINIII AGFOOEIJDHF, IKGIAKKDHIC JMPFMEIHELG)
	{
		GOFFJCGCKJD gOFFJCGCKJD = new GOFFJCGCKJD();
		gOFFJCGCKJD.NPDMGKJOMDO(AGFOOEIJDHF, JMPFMEIHELG);
		return gOFFJCGCKJD;
	}
}
