public class MKMDOMDPODL
{
	public readonly bool LOILLEENKPO;

	public int LKEFNJGIDOM;

	public int NOCFCDPFKMN;

	public MKMDOMDPODL(string[] EIOIDGBHBOK)
	{
		LOILLEENKPO = EIOIDGBHBOK.Length >= 2;
		if (LOILLEENKPO)
		{
			LOILLEENKPO |= int.TryParse(EIOIDGBHBOK[0], out LKEFNJGIDOM);
			LOILLEENKPO |= int.TryParse(EIOIDGBHBOK[1], out NOCFCDPFKMN);
		}
	}
}
