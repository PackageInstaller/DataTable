using LogEngine;

internal class ACGBBHMAMEE : FEFMLDCIBJL
{
	public readonly uint GJPOHEKJFPN;

	public ACGBBHMAMEE(uint BKKFAHBKMGN, uint AKIMLLKDLMJ, uint JDCCNFNLBIP)
		: base(BKKFAHBKMGN, JDCCNFNLBIP)
	{
		GJPOHEKJFPN = AKIMLLKDLMJ;
	}

	public override bool BKOOEELFODE(object LDEKBANOCEF)
	{
		if (!(LDEKBANOCEF is CPOIJOJMMMB cPOIJOJMMMB))
		{
			LoggerHelper.Error("[Tutorial] GlobalVigilantChangeToTimingCondition 传参错误!");
			return false;
		}
		if (cPOIJOJMMMB.IMBDBDFDNLH >= GJPOHEKJFPN)
		{
			return base.BKOOEELFODE(LDEKBANOCEF);
		}
		return false;
	}
}
