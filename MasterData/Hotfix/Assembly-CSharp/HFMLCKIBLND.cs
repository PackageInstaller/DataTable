public struct HFMLCKIBLND
{
	public long OOEDINBLIKF;

	public long IMOAPLKEEPN;

	public uint CKGCAOMHEGM;

	public uint JFDBEBMJNEE;

	public bool DMJLOACCBPO(HFMLCKIBLND CIKJEHLNBCI)
	{
		if (CKGCAOMHEGM == CIKJEHLNBCI.CKGCAOMHEGM)
		{
			return JFDBEBMJNEE == CIKJEHLNBCI.JFDBEBMJNEE;
		}
		return false;
	}

	public override string ToString()
	{
		return $"seq = {CKGCAOMHEGM} idx = {JFDBEBMJNEE} cTime = {(double)OOEDINBLIKF * 0.001} ";
	}
}
