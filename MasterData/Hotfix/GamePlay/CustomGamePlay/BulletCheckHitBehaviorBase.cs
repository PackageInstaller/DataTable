using System.Collections.Generic;

namespace CustomGamePlay;

public abstract class BulletCheckHitBehaviorBase : BulletBehaviorBase
{
	public abstract bool DoCheck();

	protected void MergeImpactListInPlace(ref List<ImpactInfo> a, List<ImpactInfo> b)
	{
		int count = a.Count;
		int count2 = b.Count;
		for (int i = 0; i < count2; i++)
		{
			a.Add(b[i]);
		}
		int num = count + count2 - 1;
		int num2 = count - 1;
		int num3 = count2 - 1;
		while (num2 >= 0 && num3 >= 0)
		{
			if (a[num2].Distance > b[num3].Distance)
			{
				a[num] = a[num2];
				num2--;
			}
			else
			{
				a[num] = b[num3];
				num3--;
			}
			num--;
		}
		while (num3 >= 0)
		{
			a[num] = b[num3];
			num3--;
			num--;
		}
	}
}
