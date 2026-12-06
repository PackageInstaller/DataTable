using CommonFrameWork;
using Google.Protobuf.Collections;

public sealed class JFKAIPBMDGC : HNFCJLGPKNG
{
	private enum JHOLDMLMDKF
	{
		CanUse,
		BpNotOpen,
		OneActivated,
		TwoActivated,
		OneNotActivated
	}

	private static string EFGACDPNNKM(JHOLDMLMDKF DCNCKLOKFJM)
	{
		return DCNCKLOKFJM switch
		{
			JHOLDMLMDKF.BpNotOpen => HOMJKCMHFCE.OEFJKLGKDEC(192229), 
			JHOLDMLMDKF.OneActivated => HOMJKCMHFCE.OEFJKLGKDEC(192226), 
			JHOLDMLMDKF.TwoActivated => HOMJKCMHFCE.OEFJKLGKDEC(192227), 
			JHOLDMLMDKF.OneNotActivated => HOMJKCMHFCE.OEFJKLGKDEC(192228), 
			_ => string.Empty, 
		};
	}

	private static uint JODJCGKHKCM(uint IHCHOJFOAAJ)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.CMIANLILGNL;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (repeatedField[i] == IHCHOJFOAAJ)
			{
				return (uint)i;
			}
		}
		return 3u;
	}

	public override void PNOONBJFEGM(uint IHCHOJFOAAJ)
	{
		JHOLDMLMDKF jHOLDMLMDKF = KEFKFMMFJIM(IHCHOJFOAAJ);
		if (jHOLDMLMDKF != JHOLDMLMDKF.CanUse)
		{
			PDOCNHDPILG.DLPJCGHFIBL(EFGACDPNNKM(jHOLDMLMDKF));
			return;
		}
		Singleton<EEDEOLNDCFF>.Instance.LELPHBHGCBL(IHCHOJFOAAJ, 1u, (int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(192225));
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
	}

	public override bool ENGPOFDJBNB(uint IHCHOJFOAAJ)
	{
		return JODJCGKHKCM(IHCHOJFOAAJ) < 3;
	}

	public override bool LKPGKDIIPAL(uint IHCHOJFOAAJ)
	{
		return KEFKFMMFJIM(IHCHOJFOAAJ) == JHOLDMLMDKF.CanUse;
	}

	private static JHOLDMLMDKF KEFKFMMFJIM(uint IHCHOJFOAAJ)
	{
		if (!Singleton<MHJIIPMGNOD>.Instance.LNHKANLMMFL())
		{
			return JHOLDMLMDKF.BpNotOpen;
		}
		INCOCGJCMFI iNCOCGJCMFI = Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN;
		uint num = JODJCGKHKCM(IHCHOJFOAAJ);
		if (iNCOCGJCMFI == INCOCGJCMFI.None)
		{
			return JHOLDMLMDKF.BpNotOpen;
		}
		switch (num)
		{
		case 0u:
		case 1u:
			return iNCOCGJCMFI switch
			{
				INCOCGJCMFI.Base => JHOLDMLMDKF.CanUse, 
				INCOCGJCMFI.AdvanceOne => JHOLDMLMDKF.OneActivated, 
				_ => JHOLDMLMDKF.TwoActivated, 
			};
		case 2u:
			return iNCOCGJCMFI switch
			{
				INCOCGJCMFI.AdvanceOne => JHOLDMLMDKF.CanUse, 
				INCOCGJCMFI.Base => JHOLDMLMDKF.OneNotActivated, 
				_ => JHOLDMLMDKF.TwoActivated, 
			};
		default:
			return JHOLDMLMDKF.BpNotOpen;
		}
	}
}
