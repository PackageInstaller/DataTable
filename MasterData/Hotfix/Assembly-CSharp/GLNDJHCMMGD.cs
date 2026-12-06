using GF.DarKov;

public class GLNDJHCMMGD : JLGNOCKMEBP
{
	public GLNDJHCMMGD()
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

	public CDCBCGHKMJO BGDKOLGBJDD(NOIBENINIII AGFOOEIJDHF, IKGIAKKDHIC JMPFMEIHELG, JGEFLPEOMLG FLFNHADCIIH)
	{
		CKGHPJPMOIM cKGHPJPMOIM = new CKGHPJPMOIM();
		StateMachineData stateMachineData = PBBDCHLHEGL.EOOJPPCBNLE<StateMachineData>(FFHMEDHDOCG.DADOLJJMDMI("NpcFSM_MachineConfig"));
		for (int i = 0; i < stateMachineData.parameters.Count; i++)
		{
			ParameterData oHONBAIHFMB = stateMachineData.parameters.get_Item(i);
			JMPFMEIHELG.HEFNMPNECFI(oHONBAIHFMB);
		}
		JMPFMEIHELG.HOFNHGOGACB("Alive", IMBDBDFDNLH: true);
		if (stateMachineData.layers == null || stateMachineData.layers.Count == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("Layer Data Error!");
			return cKGHPJPMOIM;
		}
		cKGHPJPMOIM.NPDMGKJOMDO(stateMachineData, stateMachineData.layers, AGFOOEIJDHF, JMPFMEIHELG, FLFNHADCIIH);
		return cKGHPJPMOIM;
	}

	public JGEFLPEOMLG NINAPIENKOP(NOIBENINIII AGFOOEIJDHF, IKGIAKKDHIC JMPFMEIHELG)
	{
		CJNDLMKMNFH cJNDLMKMNFH = new CJNDLMKMNFH();
		cJNDLMKMNFH.NPDMGKJOMDO(AGFOOEIJDHF, JMPFMEIHELG);
		return cJNDLMKMNFH;
	}
}
