using System;
using CommonFrameWork;
using GF2.SDK;

public class AFODGKEDPCE : DzDebugLabelBar.OOGBGMADLFJ
{
	protected PKGOIHEOFKL EACGMGFEFCI;

	public AFODGKEDPCE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Unknown opcode: 0xCF*/;
	}

	public override string MMPOONHEJOP()
	{
		if (!BADMHDJFNBB.NJDAHKKCOKB.IPHNMIEDLEA.HOAOCHJOAKC(out var KJOPGNCHDOD))
		{
			return string.Empty;
		}
		EACGMGFEFCI.NIJCKENBIHJ();
		ServerInfoData serverInfoData = PlatformLoginManager.PlatConfig?.CurServerInfo;
		if (serverInfoData != null)
		{
			EACGMGFEFCI.JJHMFADOJDJ(serverInfoData.branch);
		}
		if (DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE != null)
		{
			IMPKDDEAOIJ iMPKDDEAOIJ = DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.BDFOCHGIHLA;
			if (iMPKDDEAOIJ != null)
			{
				EACGMGFEFCI.JJHMFADOJDJ("Map", iMPKDDEAOIJ.IPJBPONNCHK());
			}
		}
		EACGMGFEFCI.JJHMFADOJDJ("UID", Singleton<AccountNetCmdHandler>.Instance.GetUID());
		EACGMGFEFCI.JJHMFADOJDJ("Pos", $"{KJOPGNCHDOD.COAJIAIFHLN.FHLDLJFHCML.HMAFMFPMMAA}-{KJOPGNCHDOD.COAJIAIFHLN.FHLDLJFHCML.PDJKLHDPGMC}");
		EACGMGFEFCI.JJHMFADOJDJ(string.Empty, DateTime.Now.ToString("g"));
		return EACGMGFEFCI.CKJJKFLLPIE();
	}
}
