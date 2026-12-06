using System.Collections.Generic;

internal class AMLLKMAMJBP : FEFMLDCIBJL
{
	public readonly HashSet<uint> FJELFKOKNGK;

	public override bool BKOOEELFODE(object LDEKBANOCEF)
	{
		IList<uint> list = FONNPDOGBPC.BHJCPPNDKAI();
		if (list == null)
		{
			return false;
		}
		HashSet<uint> hashSet = new HashSet<uint>(list);
		hashSet.IntersectWith(FJELFKOKNGK);
		if (hashSet.Count > 0)
		{
			return base.BKOOEELFODE(LDEKBANOCEF);
		}
		return false;
	}

	public AMLLKMAMJBP(uint BKKFAHBKMGN, HashSet<uint> ELNBJLGBEMB, uint JDCCNFNLBIP)
		: base(BKKFAHBKMGN, JDCCNFNLBIP)
	{
		FJELFKOKNGK = ELNBJLGBEMB;
	}
}
