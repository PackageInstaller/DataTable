public class OHHNGLFIOPE
{
	public readonly bool LOILLEENKPO;

	public uint CMIJCFHPPEM;

	public int KCJOLMDEKAF;

	public int BBOLAOBGGAH;

	public OHHNGLFIOPE(string[] EIOIDGBHBOK)
	{
		LOILLEENKPO = EIOIDGBHBOK.Length == 3;
		if (LOILLEENKPO)
		{
			LOILLEENKPO |= uint.TryParse(EIOIDGBHBOK[0], out CMIJCFHPPEM);
			LOILLEENKPO |= int.TryParse(EIOIDGBHBOK[1], out KCJOLMDEKAF);
			LOILLEENKPO |= int.TryParse(EIOIDGBHBOK[2], out BBOLAOBGGAH);
		}
	}
}
