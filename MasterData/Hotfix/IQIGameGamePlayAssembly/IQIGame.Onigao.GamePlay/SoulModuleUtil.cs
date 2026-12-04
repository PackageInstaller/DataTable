namespace IQIGame.Onigao.GamePlay;

public static class SoulModuleUtil
{
	public static int SortSoulList(SoulData soul1, SoulData soul2)
	{
		if (soul1 == null || soul2 == null)
		{
			return 0;
		}
		if (soul1.favorLv != soul2.favorLv)
		{
			return -soul1.favorLv.CompareTo(soul2.favorLv);
		}
		if (soul1.favor != soul2.favor)
		{
			return -soul1.favor.CompareTo(soul2.favor);
		}
		return soul1.cid.CompareTo(soul2.cid);
	}
}
