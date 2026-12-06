using GF2.Data;

public class IKPDKAHDBDC
{
	public readonly bool LOILLEENKPO;

	public readonly DevelopProperty DFALLDMLKKG;

	public readonly int HKLJAPIEPHH;

	public readonly int MCDPEDPICHB;

	public IKPDKAHDBDC(string[] ODFJMDIFLHB)
	{
		LOILLEENKPO = ODFJMDIFLHB.Length == 3;
		if (!LOILLEENKPO)
		{
			NKPCJIMOOLG.NHADPLDNKPF("配指错误的属性条件！");
			return;
		}
		DFALLDMLKKG = ODFJMDIFLHB[0].FGGNFGFHFCG();
		if (!int.TryParse(ODFJMDIFLHB[1], out HKLJAPIEPHH) || !int.TryParse(ODFJMDIFLHB[2], out MCDPEDPICHB))
		{
			LOILLEENKPO = false;
		}
	}
}
