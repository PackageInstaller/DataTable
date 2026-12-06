public class ANLIMGDPNGO
{
	public readonly bool LOILLEENKPO;

	public readonly int BOLPNLACDIP;

	public readonly int CJIGIAAFIEF;

	public readonly byte HIHELNHFKCP;

	public readonly bool JOGKKGLAMAB;

	public ANLIMGDPNGO(string[] EBMJIECJNJH)
	{
		LOILLEENKPO = true;
		if (EBMJIECJNJH.Length < 3 || EBMJIECJNJH.Length > 4)
		{
			NKPCJIMOOLG.NHADPLDNKPF("配置错误的距离！");
			LOILLEENKPO = false;
			return;
		}
		if (!int.TryParse(EBMJIECJNJH[0], out BOLPNLACDIP) || !int.TryParse(EBMJIECJNJH[1], out CJIGIAAFIEF))
		{
			LOILLEENKPO = false;
		}
		if (!byte.TryParse(EBMJIECJNJH[2], out HIHELNHFKCP))
		{
			LOILLEENKPO = false;
		}
		int result = 0;
		if (EBMJIECJNJH.Length >= 4 && !int.TryParse(EBMJIECJNJH[3], out result))
		{
			LOILLEENKPO = false;
		}
		else
		{
			JOGKKGLAMAB = result != 0;
		}
	}
}
