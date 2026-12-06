public class ACGGLJAOIKE
{
	public uint JHFANBOIACB;

	public string HPLIODFOHEG;

	public ACGGLJAOIKE(string OIAPNLFMIFI)
	{
		string[] array = OIAPNLFMIFI.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		if (array.Length == 2)
		{
			if (!uint.TryParse(array[0], out JHFANBOIACB))
			{
				JHFANBOIACB = 0u;
			}
			HPLIODFOHEG = array[1];
		}
		else
		{
			JHFANBOIACB = 0u;
			HPLIODFOHEG = string.Empty;
		}
	}
}
