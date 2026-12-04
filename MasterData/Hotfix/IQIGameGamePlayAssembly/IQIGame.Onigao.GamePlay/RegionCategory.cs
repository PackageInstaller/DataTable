using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class RegionCategory : IReusableClass
{
	public int categoryCid;

	public List<CfgRegionInstance> regions = new List<CfgRegionInstance>();

	public uint MaxStore => 20u;

	public void OnReset()
	{
		categoryCid = 0;
		regions.Clear();
	}
}
