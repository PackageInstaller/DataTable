using System.Collections.Generic;

namespace Koenigz.PerfectCulling;

public class PerfectCullingBakeGroupComparer : IEqualityComparer<PerfectCullingBakeGroup>
{
	public bool Equals(PerfectCullingBakeGroup x, PerfectCullingBakeGroup y)
	{
		if (x == null || y == null)
		{
			return false;
		}
		if (x.renderers.Length != y.renderers.Length)
		{
			return false;
		}
		if (x.groupType != y.groupType)
		{
			return false;
		}
		for (int i = 0; i < x.renderers.Length; i++)
		{
			if (x.renderers[i] != y.renderers[i])
			{
				return false;
			}
		}
		return true;
	}

	public int GetHashCode(PerfectCullingBakeGroup obj)
	{
		if (obj == null)
		{
			return 0;
		}
		int num = 17;
		num = (int)(num * 13 + obj.groupType);
		for (int i = 0; i < obj.renderers.Length; i++)
		{
			num = num * 13 + obj.renderers[i].GetInstanceID();
		}
		for (int j = 0; j < obj.unityBehaviours.Length; j++)
		{
			num = num * 13 + obj.unityBehaviours[j].GetInstanceID();
		}
		return num;
	}
}
