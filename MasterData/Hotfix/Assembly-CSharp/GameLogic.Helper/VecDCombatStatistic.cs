namespace GameLogic.Helper;

public class VecDCombatStatistic
{
	public int v1;

	public long v2;

	public int v3;

	public int v4;

	public int v5;

	public static VecDCombatStatistic zero => new VecDCombatStatistic(0, 0L, 0, 0, 0);

	public VecDCombatStatistic(int in_v1, long in_v2, int in_v3, int in_v4, int in_v5)
	{
		v1 = in_v1;
		v2 = in_v2;
		v3 = in_v3;
		v4 = in_v4;
		v5 = in_v5;
	}
}
