public class CPJENLNHGII
{
	public readonly bool LOILLEENKPO;

	public readonly int KIPCHBIPOGM;

	public readonly bool GEGFHADGFIH;

	public readonly NKFIHJOJOEL LGBFANKAEAG;

	public readonly NKFIHJOJOEL FKENCADCKNH;

	public readonly bool JMHOJACEPGA;

	public CPJENLNHGII(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length == 7;
		if (!LOILLEENKPO)
		{
			NKPCJIMOOLG.HCACLDKOOCC("掩体检测 参数长度不对 长度为 :" + NDICKOOIFJM.Length);
			return;
		}
		KIPCHBIPOGM = int.Parse(NDICKOOIFJM[0]);
		GEGFHADGFIH = int.Parse(NDICKOOIFJM[6]) == 1;
		LGBFANKAEAG = new NKFIHJOJOEL(int.Parse(NDICKOOIFJM[1]), int.Parse(NDICKOOIFJM[2]));
		FKENCADCKNH = new NKFIHJOJOEL(int.Parse(NDICKOOIFJM[3]), int.Parse(NDICKOOIFJM[4]));
		JMHOJACEPGA = int.Parse(NDICKOOIFJM[5]) == 1;
	}
}
