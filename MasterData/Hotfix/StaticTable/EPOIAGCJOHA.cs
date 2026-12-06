public class EPOIAGCJOHA
{
	public readonly bool LOILLEENKPO;

	public readonly int MAFGBGEHLBJ;

	public EPOIAGCJOHA(string[] EBMJIECJNJH)
	{
		LOILLEENKPO = true;
		if (EBMJIECJNJH.Length != 1)
		{
			NKPCJIMOOLG.NHADPLDNKPF("配置错误的距离！");
			LOILLEENKPO = false;
		}
		else if (!int.TryParse(EBMJIECJNJH[0], out MAFGBGEHLBJ))
		{
			LOILLEENKPO = false;
		}
	}
}
