using System;
using System.Collections.Generic;
using UnityEngine;

public static class OAIEPLDEFNH
{
	public static IFFKOMPCMJO CPHAJOBJLKL(IReadOnlyList<ELAPDEDAMPL> HALJJBCLPNK)
	{
		if (HALJJBCLPNK == null || HALJJBCLPNK.Count == 0)
		{
			throw new ArgumentException("独立技能齐射至少需要一个完整技能命令。", "commands");
		}
		HashSet<long> hashSet = new HashSet<long>();
		int? num = null;
		foreach (ELAPDEDAMPL item in HALJJBCLPNK)
		{
			if (item?.CHOJAILHNIJ == null || item.ICPENDHLJIM?.LLECENAFMBE == null || item.LDFLGEGOBLD != null)
			{
				throw new ArgumentException("命令为空、缺少技能数据或已经属于其他技能组。", "commands");
			}
			if (!hashSet.Add(item.CHOJAILHNIJ.GPNEDNDNELJ))
			{
				throw new ArgumentException("同一行动角色的命令队列是串行的，不能在本组内互相等待。", "commands");
			}
			int num2 = item.ICPENDHLJIM.LLECENAFMBE.BNFMIPDHKBK;
			if (num.HasValue && num.Value != num2)
			{
				throw new ArgumentException("跨战场技能暂不能组成同一表现组。", "commands");
			}
			num = num2;
			if (item.ICPENDHLJIM.LLECENAFMBE.HNOBDDMAMNP.IJIKJPIEEGG == BNHJPKNHGOC.VolleyFire)
			{
				throw new ArgumentException("暂不支持独立技能组内嵌套召唤物齐射，不能静默丢弃分身表现。", "commands");
			}
		}
		IFFKOMPCMJO iFFKOMPCMJO = new IFFKOMPCMJO(Debug.LogException);
		try
		{
			foreach (ELAPDEDAMPL item2 in HALJJBCLPNK)
			{
				FBEBMCGNPJG lOHKCPEOOIB = iFFKOMPCMJO.HBADCEFODGB(item2.CHOJAILHNIJ.GPNEDNDNELJ, item2.ICPENDHLJIM.LLECENAFMBE.HCJPPENCLFB);
				item2.NLJBGJNIKEG(lOHKCPEOOIB);
			}
			iFFKOMPCMJO.Start();
			return iFFKOMPCMJO;
		}
		catch
		{
			iFFKOMPCMJO.CMDIPCEEPHO("独立技能齐射组绑定失败");
			iFFKOMPCMJO.Dispose();
			throw;
		}
	}
}
