public sealed class MJFJBPIEGOF
{
	public float FBJLCNAPONH = 25f;

	public float EDNNONALEPI = 55f;

	public float CPHHKHNIKEB = 100f;

	public float DFNGLKLCKGE = 150f;

	public LEECKNPICKI NNANHFAGKBI(float MEEPBPJJGMN, PFOODOBIPBM BOPKJLOJELG, EFDNAHJHONK OFEAMDIDEMG)
	{
		if (BOPKJLOJELG == PFOODOBIPBM.MainPlayer)
		{
			return LEECKNPICKI.FullActive;
		}
		if (OFEAMDIDEMG == EFDNAHJHONK.Critical)
		{
			return LEECKNPICKI.FullActive;
		}
		if (MEEPBPJJGMN <= FBJLCNAPONH)
		{
			return LEECKNPICKI.FullActive;
		}
		if (MEEPBPJJGMN <= EDNNONALEPI)
		{
			return LEECKNPICKI.LogicActiveViewLite;
		}
		if (MEEPBPJJGMN <= CPHHKHNIKEB)
		{
			return LEECKNPICKI.LogicDormantViewOff;
		}
		return LEECKNPICKI.Unloaded;
	}
}
