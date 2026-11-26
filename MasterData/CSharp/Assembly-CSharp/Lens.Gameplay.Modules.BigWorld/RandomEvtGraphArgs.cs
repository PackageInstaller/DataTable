using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class RandomEvtGraphArgs : IGraphEvtArgs, IClass
{
	public int evtId;

	public int blueprintId;

	public int enemyGroupId;

	public List<int> entityIdList = new List<int>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void InitBlueprint(int evtId)
	{
		this.evtId = evtId;
	}

	public void InitBevTree(int evtId, int groupId)
	{
		this.evtId = evtId;
		enemyGroupId = groupId;
	}

	public void SetEntityList(List<int> entityList)
	{
		entityIdList.Clear();
		foreach (int entity in entityList)
		{
			if (entity > 0)
			{
				entityIdList.Add(entity);
			}
		}
	}

	public void OnReset()
	{
		evtId = 0;
		blueprintId = 0;
		enemyGroupId = 0;
		entityIdList.Clear();
	}
}
