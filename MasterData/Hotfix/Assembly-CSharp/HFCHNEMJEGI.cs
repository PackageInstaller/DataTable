public class HFCHNEMJEGI : ANKGNOJFCMD
{
	private int IAKBKOCGKEE;

	private int EOHHCINCANL;

	private int FEANDGJECFK;

	public override void DBLNKDNPLBF(LKBAIMDPCLA LJMABNJLPNL)
	{
		IAKBKOCGKEE = LJMABNJLPNL.JMLFEOIBMOF.BGEHJPHGIKO();
		if (IAKBKOCGKEE > 0)
		{
			EOHHCINCANL = LJMABNJLPNL.BDBBDGIFGAD.BGEHJPHGIKO();
			FEANDGJECFK = LJMABNJLPNL.ECLNIKFIALJ.BGEHJPHGIKO();
		}
	}

	public override bool JPGGJIDOMLD(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN CADAAEOBODM)
	{
		if (IAKBKOCGKEE <= 0)
		{
			return true;
		}
		int num = CADAAEOBODM.KLLDPAFPGPD(IAKBKOCGKEE);
		bool result = false;
		switch (FEANDGJECFK)
		{
		case 0:
			result = num == EOHHCINCANL;
			break;
		case 1:
			result = num > EOHHCINCANL;
			break;
		case 2:
			result = num >= EOHHCINCANL;
			break;
		case 3:
			result = num < EOHHCINCANL;
			break;
		case 4:
			result = num <= EOHHCINCANL;
			break;
		}
		return result;
	}
}
