public class FPGLIKOEJNO
{
	public uint PMOOCKOEDPL;

	public uint KMNKMNIONNC;

	public int JBAADMBMJJE;

	public uint FJBHLDKGPEO;

	public uint GCJAGDMKALE;

	public bool NLNIOFKGBOH;

	public bool JDBJOPKOKKK;

	public uint MIKMHKPNJLJ;

	public uint PAJBFKCDKCF;

	public FPGLIKOEJNO(string BPLFOBPCFBO)
	{
		string[] array = BPLFOBPCFBO.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		if (array.Length >= 6)
		{
			PMOOCKOEDPL = uint.Parse(array[0]);
			FJBHLDKGPEO = uint.Parse(array[1]);
			JBAADMBMJJE = int.Parse(array[2]);
			KMNKMNIONNC = uint.Parse(array[3]);
			GCJAGDMKALE = uint.Parse(array[4]);
			NLNIOFKGBOH = bool.Parse(array[5]);
			if (array.Length >= 7)
			{
				JDBJOPKOKKK = bool.Parse(array[6]);
			}
			if (array.Length >= 8)
			{
				MIKMHKPNJLJ = uint.Parse(array[7]);
			}
			if (array.Length >= 9)
			{
				PAJBFKCDKCF = uint.Parse(array[8]);
			}
		}
	}
}
