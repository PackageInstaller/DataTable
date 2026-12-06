public class JKBFHAPANPH : BOKNLBMHDEO, JCMIIHNGEBA
{
	private VisionDynamicOccluderProxy KCIOOAOHACO;

	private bool GNNCFPJNNIH;

	private bool IDGCMEPCAGO;

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		GIALMLNJPAB();
		if (IMKMEEMFBJP.MPLBMOBPADA(out var BPNAMLNEDMJ) && !(BPNAMLNEDMJ == null))
		{
			KCIOOAOHACO = BPNAMLNEDMJ.GetComponent<VisionDynamicOccluderProxy>();
			if (KCIOOAOHACO != null)
			{
				IDGCMEPCAGO = KCIOOAOHACO.enableDynamicOcclusion;
				EKAFGBMMABM(GNNCFPJNNIH);
			}
		}
	}

	public void EKAFGBMMABM(bool ECACABAAFDJ)
	{
		GNNCFPJNNIH = ECACABAAFDJ;
		if (KCIOOAOHACO != null && KCIOOAOHACO.enableDynamicOcclusion != ECACABAAFDJ)
		{
			KCIOOAOHACO.enableDynamicOcclusion = ECACABAAFDJ;
			KCIOOAOHACO.EOGOLICEBPL();
		}
	}

	private void GIALMLNJPAB()
	{
		if (KCIOOAOHACO != null && KCIOOAOHACO.enableDynamicOcclusion != IDGCMEPCAGO)
		{
			KCIOOAOHACO.enableDynamicOcclusion = IDGCMEPCAGO;
			KCIOOAOHACO.EOGOLICEBPL();
		}
		KCIOOAOHACO = null;
	}

	public override void GCOIBHGFMOC()
	{
		GIALMLNJPAB();
		base.GCOIBHGFMOC();
	}

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		GIALMLNJPAB();
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}
}
