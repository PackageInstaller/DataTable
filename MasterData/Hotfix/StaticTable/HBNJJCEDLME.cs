public class HBNJJCEDLME
{
	public readonly bool LOILLEENKPO;

	public readonly int AHODKMPDNEP;

	public readonly int HIDMHKCBMGC;

	public readonly int PAPJDGEPNMB;

	public HBNJJCEDLME(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length == 3;
		if (!LOILLEENKPO)
		{
			NKPCJIMOOLG.HCACLDKOOCC("粒子浓度 19 类型的condition参数长度不正确 < | > 2");
			return;
		}
		AHODKMPDNEP = (int.TryParse(NDICKOOIFJM[0], out var result) ? result : 0);
		HIDMHKCBMGC = (int.TryParse(NDICKOOIFJM[1], out var result2) ? result2 : 0);
		int.TryParse(NDICKOOIFJM[2], out PAPJDGEPNMB);
	}
}
