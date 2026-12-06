using System.Collections.Generic;

public class GBPHHCNPHFF : PENCEDNKCJF, NCHPLJBFKFF
{
	private const int BDCOIGPIAEP = 30;

	private ulong LADPJBBEFJE = 3221225472uL;

	private Dictionary<uint, ulong> BGBGFDGOLHP;

	public override AAMLGCPGCCG DEEJLMOGKGK => AAMLGCPGCCG.DzBoxMoveLayer;

	public void FOBINIKAPCH(uint JFDBEBMJNEE, MECEKLKGAAF MPPLOEEBFJH, uint NNCCABNHDEN)
	{
	}

	public void KFCPCMAHFOL()
	{
		if (BGBGFDGOLHP == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, ulong> item in BGBGFDGOLHP)
		{
			DGCGBBDNELF(item.Key);
			_ = 3;
		}
	}

	public void ACLHBKFBMLL(uint JFDBEBMJNEE, MECEKLKGAAF MPPLOEEBFJH, uint NNCCABNHDEN)
	{
		if ((LADPJBBEFJE & MPPLOEEBFJH.MDOEPDEILIN) != 0L)
		{
			if (BGBGFDGOLHP == null)
			{
				BGBGFDGOLHP = new Dictionary<uint, ulong>((int)NNCCABNHDEN);
			}
			BGBGFDGOLHP.Add(JFDBEBMJNEE, MPPLOEEBFJH.MDOEPDEILIN);
		}
	}

	public void PKPKCKKCPIE(uint JFDBEBMJNEE)
	{
		if (BGBGFDGOLHP != null && BGBGFDGOLHP.TryGetValue(JFDBEBMJNEE, out var value) && value >> 30 == 3)
		{
			BGBGFDGOLHP.set_Item(JFDBEBMJNEE, 1073741824uL);
		}
	}

	public override void NNMFJHDJDNC()
	{
		BGBGFDGOLHP?.Clear();
	}

	public IKOFNGCNDLH DGCGBBDNELF(uint JFDBEBMJNEE)
	{
		if (BGBGFDGOLHP != null && BGBGFDGOLHP.TryGetValue(JFDBEBMJNEE, out var value))
		{
			return (IKOFNGCNDLH)((value & LADPJBBEFJE) >> 30);
		}
		return IKOFNGCNDLH.NotBoxMove;
	}
}
