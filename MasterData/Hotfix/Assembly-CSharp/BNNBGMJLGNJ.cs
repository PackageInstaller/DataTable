using System.Runtime.InteropServices;
using System.Text;

public static class BNNBGMJLGNJ
{
	public static float AFBDFJBBIBA(float NJLELAOLJLP)
	{
		return OGAGMCHPPGE(NJLELAOLJLP);
	}

	public static int OIOBMIFKOHP(int IFNKOGPEFBM)
	{
		return PDIIGMJLCGD(IFNKOGPEFBM);
	}

	[DllImport("gfcommonlib", CallingConvention = CallingConvention.Cdecl, EntryPoint = "_SyncData")]
	private static extern void MJLDAILIIIL(int CLPIBAHMDDP);

	public static int GOFBECAMFPH(int IFNKOGPEFBM)
	{
		return BAAHBLPCBGM(IFNKOGPEFBM);
	}

	[DllImport("gfcommonlib", CallingConvention = CallingConvention.Cdecl, EntryPoint = "_CalcBlurPass")]
	private static extern int BAAHBLPCBGM(int IFNKOGPEFBM);

	[DllImport("gfcommonlib", EntryPoint = "_GetShaderString")]
	private static extern void ECEOPKINDBF(StringBuilder ILNNHDBMNMF, int HGBFLAPDKOG, int ONIFPOFFDEJ);

	[DllImport("gfcommonlib", CallingConvention = CallingConvention.Cdecl, EntryPoint = "_CalcBloomPass")]
	private static extern int PDIIGMJLCGD(int IFNKOGPEFBM);

	public static void ENPGIFHMKNG(StringBuilder ILNNHDBMNMF, int ONIFPOFFDEJ)
	{
		ECEOPKINDBF(ILNNHDBMNMF, ILNNHDBMNMF.Capacity, ONIFPOFFDEJ);
	}

	[DllImport("gfcommonlib", CallingConvention = CallingConvention.Cdecl, EntryPoint = "_CalcCharScale")]
	private static extern float OGAGMCHPPGE(float NJLELAOLJLP);

	public static void IMDABLJDGNK(int CLPIBAHMDDP)
	{
		MJLDAILIIIL(CLPIBAHMDDP);
	}
}
