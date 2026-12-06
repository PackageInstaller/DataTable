using GF2.Data;

public class PJLHLMNIDDH
{
	public readonly bool LOILLEENKPO;

	public readonly DevelopProperty DFALLDMLKKG;

	public readonly DevelopProperty KCGOOOOLPGF;

	public readonly int DNMCKNMFJIL;

	public readonly int LOKGDMCEHNE;

	public readonly bool PMKJGANJPPJ;

	public readonly bool HAPDOEOIPFC;

	public PJLHLMNIDDH(string[] ODFJMDIFLHB)
	{
		if (ODFJMDIFLHB.Length < 4)
		{
			NKPCJIMOOLG.NHADPLDNKPF("配指错误的属性条件！");
			LOILLEENKPO = false;
			return;
		}
		LOILLEENKPO = true;
		DFALLDMLKKG = ODFJMDIFLHB[0].FGGNFGFHFCG();
		KCGOOOOLPGF = ODFJMDIFLHB[1].FGGNFGFHFCG();
		DNMCKNMFJIL = (int.TryParse(ODFJMDIFLHB[2], out var result) ? result : 0);
		LOKGDMCEHNE = (int.TryParse(ODFJMDIFLHB[3], out result) ? result : 0);
		if (ODFJMDIFLHB.Length > 5)
		{
			PMKJGANJPPJ = int.TryParse(ODFJMDIFLHB[4], out var result2) && result2 != 0;
			HAPDOEOIPFC = int.TryParse(ODFJMDIFLHB[5], out var result3) && result3 != 0;
		}
	}
}
