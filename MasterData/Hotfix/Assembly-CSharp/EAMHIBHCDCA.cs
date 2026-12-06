using Playstation.SDKBridge;
using UnityEngine;

public class EAMHIBHCDCA : COHNDGLKMON
{
	private string MPJNMLJHLLP;

	private bool OAONPMIMEJA;

	public EAMHIBHCDCA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override HONHLOHHEBI DGFCIHCNDKP()
	{
		if (FGGGJKONIEL == HONHLOHHEBI.Success)
		{
			Debug.LogError("Update AuthCode");
			PlaystationSDKBridge.IMEHFOJFKKB.LBBPHMBHMPF(MPJNMLJHLLP, OAONPMIMEJA);
		}
		return FGGGJKONIEL;
	}

	private void OADJAJLBEMM(bool PKLHLHFFCLD, string EJBJBIGCNKB, string GPFGOBALKKM, string NIMADAFKPDC, int OJOPHMMLNAI)
	{
		if (PKLHLHFFCLD)
		{
			MPJNMLJHLLP = NIMADAFKPDC;
			OAONPMIMEJA = true;
			FGGGJKONIEL = HONHLOHHEBI.Success;
			Debug.LogError("OAuth Acquire Success");
		}
		else
		{
			FGGGJKONIEL = HONHLOHHEBI.Failed;
			Debug.LogError($"OAuth Acquire Failed: {OJOPHMMLNAI}");
		}
	}

	public override void CDDIIKKOFHM()
	{
		if (!MFOJJCADFLK.FNGCCMMKDEK(PlaystationSDKBridge.IMEHFOJFKKB.GHNLJHIPANG))
		{
			MPJNMLJHLLP = PlaystationSDKBridge.IMEHFOJFKKB.GHNLJHIPANG;
			FGGGJKONIEL = HONHLOHHEBI.Success;
		}
		else
		{
			FGGGJKONIEL = HONHLOHHEBI.Working;
			PlaystationSDKBridge.IMEHFOJFKKB.BGBKPCHGHON(OADJAJLBEMM);
		}
	}

	public static EAMHIBHCDCA PIFPLKNKNLG()
	{
		return new EAMHIBHCDCA();
	}
}
