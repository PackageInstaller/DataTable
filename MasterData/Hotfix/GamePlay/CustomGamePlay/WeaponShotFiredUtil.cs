namespace CustomGamePlay;

internal class WeaponShotFiredUtil
{
	public static int GetNextRealIndexByCurrentRealIndex(int listCount, int recycleIndexFrom1, int realIndexFrom0)
	{
		if (realIndexFrom0 >= listCount - 1)
		{
			if (recycleIndexFrom1 > 0)
			{
				if (recycleIndexFrom1 > listCount)
				{
					return listCount - 1;
				}
				realIndexFrom0 = recycleIndexFrom1 - 1;
			}
			else
			{
				realIndexFrom0 = listCount - 1;
			}
		}
		else
		{
			realIndexFrom0++;
		}
		return realIndexFrom0;
	}
}
