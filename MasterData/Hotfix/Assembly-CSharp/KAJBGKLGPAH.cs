using GF.DarKov;

public class KAJBGKLGPAH : JLGNOCKMEBP
{
	internal string DDEILCLCJFF;

	public bool MMPGFILOHFC(NOIBENINIII AGFOOEIJDHF)
	{
		EDHFCOHKPGO eDHFCOHKPGO = AGFOOEIJDHF.ENJLGCDCFFB<EDHFCOHKPGO>();
		if (eDHFCOHKPGO.GIBDKHGPEMH == 6113 || eDHFCOHKPGO.GIBDKHGPEMH == 10171 || eDHFCOHKPGO.GIBDKHGPEMH == 10172 || eDHFCOHKPGO.GIBDKHGPEMH == 10173 || eDHFCOHKPGO.GIBDKHGPEMH == 10174)
		{
			return false;
		}
		return true;
	}

	public CDCBCGHKMJO BGDKOLGBJDD(NOIBENINIII AGFOOEIJDHF, IKGIAKKDHIC JMPFMEIHELG, JGEFLPEOMLG FLFNHADCIIH)
	{
		if (MMPGFILOHFC(AGFOOEIJDHF))
		{
			MJFLLNHJKED mJFLLNHJKED = new MJFLLNHJKED();
			StateMachineData stateMachineData = PBBDCHLHEGL.EOOJPPCBNLE<StateMachineData>(FFHMEDHDOCG.DADOLJJMDMI("CharacterFSM_MachineConfig"));
			for (int i = 0; i < stateMachineData.parameters.Count; i++)
			{
				ParameterData oHONBAIHFMB = stateMachineData.parameters.get_Item(i);
				JMPFMEIHELG.HEFNMPNECFI(oHONBAIHFMB);
			}
			if (stateMachineData.layers == null || stateMachineData.layers.Count == 0)
			{
				ICGIBJMKKJL.HCACLDKOOCC("Layer Data Error!");
				return mJFLLNHJKED;
			}
			mJFLLNHJKED.NPDMGKJOMDO(stateMachineData, stateMachineData.layers, AGFOOEIJDHF, JMPFMEIHELG, FLFNHADCIIH, DDEILCLCJFF);
			JMPFMEIHELG.JLMFMPLFJFL("RunModeKey", 0);
			JMPFMEIHELG.JLMFMPLFJFL("MoveTypeKey", 0);
			return mJFLLNHJKED;
		}
		MJFLLNHJKED mJFLLNHJKED2 = new MJFLLNHJKED();
		StateMachineData stateMachineData2 = PBBDCHLHEGL.EOOJPPCBNLE<StateMachineData>(FFHMEDHDOCG.DADOLJJMDMI("SVEJKFSM_MachineConfig"));
		for (int j = 0; j < stateMachineData2.parameters.Count; j++)
		{
			ParameterData oHONBAIHFMB2 = stateMachineData2.parameters.get_Item(j);
			JMPFMEIHELG.HEFNMPNECFI(oHONBAIHFMB2);
		}
		if (stateMachineData2.layers == null || stateMachineData2.layers.Count == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("Layer Data Error!");
			return mJFLLNHJKED2;
		}
		mJFLLNHJKED2.NPDMGKJOMDO(stateMachineData2, stateMachineData2.layers, AGFOOEIJDHF, JMPFMEIHELG, FLFNHADCIIH, DDEILCLCJFF);
		JMPFMEIHELG.JLMFMPLFJFL("RunModeKey", 0);
		JMPFMEIHELG.JLMFMPLFJFL("MoveTypeKey", 1);
		return mJFLLNHJKED2;
	}

	public KAJBGKLGPAH()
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
		if (MMPGFILOHFC(AGFOOEIJDHF))
		{
			FGOPJLPJNBF fGOPJLPJNBF = new FGOPJLPJNBF();
			fGOPJLPJNBF.NPDMGKJOMDO(AGFOOEIJDHF, JMPFMEIHELG);
			return fGOPJLPJNBF;
		}
		CDJNKPLBNGE cDJNKPLBNGE = new CDJNKPLBNGE();
		cDJNKPLBNGE.NPDMGKJOMDO(AGFOOEIJDHF, JMPFMEIHELG);
		return cDJNKPLBNGE;
	}
}
