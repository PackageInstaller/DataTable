using System.Collections.Generic;

public class EFLNMGLDPLL
{
	public uint FFAPEBMJIDM;

	public Dictionary<uint, GCKIFJJBDKO> BCCOMKBMHIJ = new Dictionary<uint, GCKIFJJBDKO>();

	public EFLNMGLDPLL(DEGPPBAFLOE MJBOFIICOBE)
	{
		FFAPEBMJIDM = MJBOFIICOBE.MIABIJBFLBE;
		foreach (KJGONKDLOBH item in MJBOFIICOBE.CONMKNPOAPA)
		{
			GCKIFJJBDKO value = new GCKIFJJBDKO(item);
			BCCOMKBMHIJ.Add(item.OMLLHNECHED, value);
		}
	}
}
