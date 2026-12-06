public class JDLPEDDFGJM
{
	public uint JHFANBOIACB;

	public int JDFHLANLIOJ;

	public ulong CFIPIDHJMFG;

	public JDLPEDDFGJM(string OIAPNLFMIFI)
	{
		string[] array = OIAPNLFMIFI.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		if (array.Length == 3)
		{
			if (!uint.TryParse(array[0], out JHFANBOIACB))
			{
				JHFANBOIACB = 0u;
			}
			if (!int.TryParse(array[1], out JDFHLANLIOJ))
			{
				JDFHLANLIOJ = 0;
			}
			if (!ulong.TryParse(array[2], out CFIPIDHJMFG))
			{
				CFIPIDHJMFG = 0uL;
			}
		}
		else
		{
			JHFANBOIACB = 0u;
			CFIPIDHJMFG = (ulong)(JDFHLANLIOJ = 0);
		}
	}
}
