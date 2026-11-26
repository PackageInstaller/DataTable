using System.Collections.Generic;
using UnityEngine;

namespace VirtualTexture;

public class VTPageDebugger
{
	public static void CreatePageObjs(VTObject obj, int minMip)
	{
		VTIndirectionTable indirectionTable = obj.IndirectionTable;
		VTConfigs configs = obj.Configs;
		VTPhysicalTable physicalTable = obj.PhysicalTable;
		GameObject gameObject = new GameObject("[VT] " + obj.SelfIndex);
		Transform transform = gameObject.transform;
		PageGobjData pageGobjData = new PageGobjData
		{
			Gobj = gameObject,
			Node = transform,
			Counter = 0,
			Prefix = "[VT] " + obj.SelfIndex + ", " + Time.frameCount
		};
		Mipmap[] mips = indirectionTable.Mips;
		int num = mips.Length;
		Dictionary<int, PageGobjData>[] array = new Dictionary<int, PageGobjData>[num];
		int num2 = num - 1;
		while (num2 >= 0 && num2 > minMip)
		{
			Mipmap mipmap = mips[num2];
			int pageCount = mipmap.pageCount;
			array[num2] = new Dictionary<int, PageGobjData>();
			Dictionary<int, PageGobjData> dictionary = array[num2];
			for (int i = 0; i < pageCount; i++)
			{
				int pageIndex = mipmap.GetPageIndex(i);
				VTPageData pageData = configs.Data.GetPageData(pageIndex);
				if (pageData.IsLoaded && pageData.texObjIndex >= 0)
				{
					int num3 = indirectionTable.FindValidParent(pageIndex, configs);
					PageGobjData pageGobjData2;
					if (num3 < 0)
					{
						pageGobjData2 = pageGobjData;
					}
					else
					{
						VTPageData pageData2 = configs.Data.GetPageData(num3);
						pageGobjData2 = array[pageData2.mip].get_Item(pageData2.mortonID);
					}
					PageGobjData value = pageGobjData2.AddChild(pageIndex, configs, physicalTable);
					dictionary.set_Item(pageData.mortonID, value);
				}
			}
			num2--;
		}
	}
}
