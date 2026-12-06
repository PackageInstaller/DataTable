using System;
using System.Text;

public sealed class DGJMCPJEAGH : PFOHOGPEOAD
{
	public const string NDIOJCFPGNI = "clear_combat_threat_action";

	public const long CCCGBMENLBA = 15000L;

	private readonly bool HLIIEDBCDPD;

	private readonly long JDPIHPHKPHL;

	protected override void DBACIKCGNHB(StringBuilder NLPHAFMBOPM, ENDHLKKDEPG JDNMKPCKAOB)
	{
		NLPHAFMBOPM.Append(" | squad=").Append(HLIIEDBCDPD).Append(" returnTimeoutMs=")
			.Append(JDPIHPHKPHL);
	}

	protected override KJDPLLNIBGE KAFJNIDDLCP(ENDHLKKDEPG JDNMKPCKAOB)
	{
		if (OJMGDPAPKNL == null)
		{
			return KJDPLLNIBGE.FAIL;
		}
		OJMGDPAPKNL.BHKMFBKCPPK(HLIIEDBCDPD, JDPIHPHKPHL);
		return KJDPLLNIBGE.SUCC;
	}

	public DGJMCPJEAGH(EECGILIAIAN FBDAJJHBKAD, bool CDMOPNHABEN, long FIHPLOLFMNI)
		: base(FBDAJJHBKAD)
	{
		HLIIEDBCDPD = CDMOPNHABEN;
		JDPIHPHKPHL = Math.Max(0L, FIHPLOLFMNI);
	}
}
