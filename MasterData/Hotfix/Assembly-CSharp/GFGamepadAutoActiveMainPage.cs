public class GFGamepadAutoActiveMainPage : HIDInputMono
{
	public KOOODOBOGBA.OFPKOLFGBEM targetGroup = KOOODOBOGBA.OFPKOLFGBEM.Default;

	private HIDInputBindMainPage NAGDBKIBFDC;

	private HIDInputBindMainPage EDJIAACAHJB;

	public void IBNJIPPNIJI(KOOODOBOGBA.OFPKOLFGBEM BLFBLAOBDHC = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		targetGroup = BLFBLAOBDHC;
	}

	protected override void AADOHGMEKHM()
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return;
		}
		NAGDBKIBFDC = GetComponent<HIDInputBindMainPage>();
		if (NAGDBKIBFDC != null)
		{
			NAGDBKIBFDC.IBNJIPPNIJI(targetGroup);
			EDJIAACAHJB = NAGDBKIBFDC.transform.parent?.GetComponentInParent<HIDInputBindMainPage>();
			if (EDJIAACAHJB == null)
			{
				EDJIAACAHJB = HOKJLPADDBM.OAHODFNJPPH(NAGDBKIBFDC.UIGroup);
			}
			NAGDBKIBFDC.LOBPLAJMABN();
		}
	}

	protected override void PMMCMFCDMEI()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && EDJIAACAHJB != null)
		{
			EDJIAACAHJB.LOBPLAJMABN();
		}
	}
}
