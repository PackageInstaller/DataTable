public sealed class PDPOANLINBL
{
	private int EFKIBNNFDDC = 1;

	private int AOLAGJDAGLA;

	public void NAJPKLLCJNM(int KHKDIAMAGGA)
	{
		EFKIBNNFDDC = ((KHKDIAMAGGA < 1) ? 1 : KHKDIAMAGGA);
	}

	public bool DNGKFEIIPPF()
	{
		if (EFKIBNNFDDC <= 1)
		{
			return true;
		}
		if (++AOLAGJDAGLA < EFKIBNNFDDC)
		{
			return false;
		}
		AOLAGJDAGLA = 0;
		return true;
	}
}
