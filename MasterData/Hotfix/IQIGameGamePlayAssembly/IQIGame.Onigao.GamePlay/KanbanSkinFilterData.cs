using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class KanbanSkinFilterData : IReusableClass
{
	public HashSet<SkinType> skinType = new HashSet<SkinType>();

	public HashSet<int> souls = new HashSet<int>();

	public uint MaxStore => 2u;

	public bool IsEmpty()
	{
		if (skinType.Count == 0)
		{
			return souls.Count == 0;
		}
		return false;
	}

	public void OnReset()
	{
		skinType.Clear();
		souls.Clear();
	}

	public KanbanSkinFilterData CloneFromPool()
	{
		KanbanSkinFilterData kanbanSkinFilterData = ClassPool<KanbanSkinFilterData>.Get();
		kanbanSkinFilterData.skinType.AddRange(skinType);
		kanbanSkinFilterData.souls.AddRange(souls);
		return kanbanSkinFilterData;
	}
}
