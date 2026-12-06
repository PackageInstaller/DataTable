public class ABGNFAJIEOA
{
	public readonly bool LOILLEENKPO;

	public readonly int PAPJDGEPNMB;

	public ABGNFAJIEOA(string[] NDICKOOIFJM)
	{
		if (NDICKOOIFJM.Length != 1)
		{
			NKPCJIMOOLG.NHADPLDNKPF("死亡条件填写了错误的参数！");
			LOILLEENKPO = false;
		}
		LOILLEENKPO = true;
		int.TryParse(NDICKOOIFJM[0], out PAPJDGEPNMB);
	}
}
