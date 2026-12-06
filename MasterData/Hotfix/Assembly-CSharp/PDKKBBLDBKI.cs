using System;
using System.Runtime.CompilerServices;

public sealed class PDKKBBLDBKI : HAJGEHLNKAL
{
	private enum FFKKOPMCJNK
	{
		FadeIn,
		Mask,
		FadeOut
	}

	private const float BOCJELACBBO = 0.5f;

	private const float COGKGIIMMAC = 0.2f;

	private const float MKMPDFKLLKP = 1f;

	private const float ABJOGHMAAGF = 0.5f;

	private Action MGIIEIJGBEK;

	private FFKKOPMCJNK OJPIEHLKANI;

	private float DAJCDMAMFBD;

	[CompilerGenerated]
	private bool IIAKBHBILDA__BackingField;

	public bool ALCINBIPNLH
	{
		[CompilerGenerated]
		get
		{
			return IIAKBHBILDA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IIAKBHBILDA__BackingField = value;
		}
	}

	protected override float LMGNDLDFLLK => 15f;

	public PDKKBBLDBKI(Action OEMFOKDCICL)
	{
		MGIIEIJGBEK = OEMFOKDCICL;
	}

	protected override void DFPGILOPPML()
	{
		MGIIEIJGBEK = null;
	}

	protected override void MPGFDBCMBLJ()
	{
		ICGIBJMKKJL.HCACLDKOOCC("[Reborn] Timed out waiting for player presentation");
		CMDIPCEEPHO();
	}

	protected override void ODEJAAHFHKE()
	{
		OJPIEHLKANI = FFKKOPMCJNK.FadeIn;
		DAJCDMAMFBD = 0.7f;
		FBGJNCPPHDF(0.5f);
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		DAJCDMAMFBD -= PHLIBECGKMO;
		switch (OJPIEHLKANI)
		{
		case FFKKOPMCJNK.FadeIn:
			if (!(DAJCDMAMFBD > 0f))
			{
				FBGJNCPPHDF(0f);
				OJPIEHLKANI = FFKKOPMCJNK.Mask;
				DAJCDMAMFBD = 1f;
				Action mGIIEIJGBEK = MGIIEIJGBEK;
				MGIIEIJGBEK = null;
				ALCINBIPNLH = true;
				mGIIEIJGBEK?.Invoke();
			}
			break;
		case FFKKOPMCJNK.Mask:
			if (!(DAJCDMAMFBD > 0f) && GIHKAGKCKEL.IICLBAHAHAP && !GIHKAGKCKEL.HPMHAMDGPII.EOCNMDCIAOH)
			{
				DMAIBPDOCDD.GOCAFCKIFMO?.EGLEBKIEJDO();
				OJPIEHLKANI = FFKKOPMCJNK.FadeOut;
				DAJCDMAMFBD = 0.5f;
				HPKDOJHDLHP(0.5f);
			}
			break;
		case FFKKOPMCJNK.FadeOut:
			if (DAJCDMAMFBD <= 0f)
			{
				DMAIBPDOCDD.GOCAFCKIFMO?.EGLEBKIEJDO();
				HJHNNCMCBGH();
			}
			break;
		}
	}
}
