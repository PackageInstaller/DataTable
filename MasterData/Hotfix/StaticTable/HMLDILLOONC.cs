public class HMLDILLOONC
{
	public readonly bool LOILLEENKPO;

	public readonly int ECPLMNIMDGH;

	public readonly int KMIPCMAIIBJ;

	public readonly int PCPOFELIHDA;

	public readonly int MMMINHDBNJI;

	public readonly int MMNMDBMPGAN;

	public readonly int NOAFIFBGIOI;

	public readonly int MLOMIAGCOBH;

	public HMLDILLOONC(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length >= 1;
		if (!LOILLEENKPO)
		{
			NKPCJIMOOLG.HCACLDKOOCC("召唤物数量 15 类型的condition参数长度不正确 < 1");
			return;
		}
		ECPLMNIMDGH = ((NDICKOOIFJM.Length != 0 && int.TryParse(NDICKOOIFJM[0], out var result)) ? result : 0);
		KMIPCMAIIBJ = ((NDICKOOIFJM.Length > 1 && int.TryParse(NDICKOOIFJM[1], out var result2)) ? result2 : 0);
		PCPOFELIHDA = ((NDICKOOIFJM.Length > 2 && int.TryParse(NDICKOOIFJM[2], out var result3)) ? result3 : 0);
		MMMINHDBNJI = ((NDICKOOIFJM.Length > 3 && int.TryParse(NDICKOOIFJM[3], out var result4)) ? result4 : 0);
		MMNMDBMPGAN = ((NDICKOOIFJM.Length > 4 && int.TryParse(NDICKOOIFJM[4], out var result5)) ? result5 : 0);
		NOAFIFBGIOI = ((NDICKOOIFJM.Length > 5 && int.TryParse(NDICKOOIFJM[5], out var result6)) ? result6 : 0);
		MLOMIAGCOBH = ((NDICKOOIFJM.Length > 6 && int.TryParse(NDICKOOIFJM[6], out var result7)) ? result7 : 0);
	}
}
