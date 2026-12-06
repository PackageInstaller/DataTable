public class BPPPKMEKDAK
{
	public uint JHFANBOIACB;

	public string HPLIODFOHEG;

	public bool FMINDLDNIMF;

	public BPPPKMEKDAK(string OIAPNLFMIFI)
	{
		string[] array = OIAPNLFMIFI.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		if (array.Length == 2)
		{
			if (!uint.TryParse(array[0], out JHFANBOIACB))
			{
				JHFANBOIACB = 0u;
			}
			string[] array2 = array[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
			HPLIODFOHEG = array2[0];
			FMINDLDNIMF = int.Parse(array2[1]) == 1;
		}
		else
		{
			JHFANBOIACB = 0u;
			HPLIODFOHEG = string.Empty;
			FMINDLDNIMF = false;
		}
	}
}
