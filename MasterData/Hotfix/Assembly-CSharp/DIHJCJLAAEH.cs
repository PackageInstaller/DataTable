using System.Text;

public sealed class DIHJCJLAAEH : PFOHOGPEOAD
{
	public const string NDIOJCFPGNI = "suppress_vision_action";

	private readonly bool HLIIEDBCDPD;

	private readonly long GGLDJLMFHMN;

	protected override KJDPLLNIBGE KAFJNIDDLCP(ENDHLKKDEPG JDNMKPCKAOB)
	{
		if (OJMGDPAPKNL == null)
		{
			return KJDPLLNIBGE.FAIL;
		}
		OJMGDPAPKNL.KDFPCBCLMHO(HLIIEDBCDPD, GGLDJLMFHMN);
		return KJDPLLNIBGE.SUCC;
	}

	public DIHJCJLAAEH(EECGILIAIAN FBDAJJHBKAD, bool CDMOPNHABEN, long JMFBHFILGKD)
		: base(FBDAJJHBKAD)
	{
		HLIIEDBCDPD = CDMOPNHABEN;
		GGLDJLMFHMN = JMFBHFILGKD;
	}

	protected override void DBACIKCGNHB(StringBuilder NLPHAFMBOPM, ENDHLKKDEPG JDNMKPCKAOB)
	{
		NLPHAFMBOPM.Append(" | squad=").Append(HLIIEDBCDPD).Append(" durationMs=")
			.Append((GGLDJLMFHMN <= 0) ? "until home" : GGLDJLMFHMN.ToString());
	}
}
