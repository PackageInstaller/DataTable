public class OPLHLBLLJHB
{
	public readonly bool LOILLEENKPO;

	public readonly int IGANCIMPHNK;

	public OPLHLBLLJHB(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length >= 1;
		if (LOILLEENKPO)
		{
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[0], out IGANCIMPHNK);
		}
	}
}
