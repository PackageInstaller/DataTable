using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查我方奇波有多少是否在场上(KiBo)", 0)]
[Category("Battle/KiBoPVE/Condition")]
public class CheckPlayerKiboInField : ConditionTask
{
	public int limitNum;

	private List<EntityHandle> kibos = new List<EntityHandle>();

	protected override string info => $"检查我方奇波是否有{limitNum}只以上在场上";

	protected override bool OnCheck()
	{
		int num = 0;
		if (entity != null && entity.IsValid())
		{
			if (kibos == null)
			{
				kibos = new List<EntityHandle>();
			}
			else
			{
				kibos.Clear();
			}
			EntityManager.GetKiBoList(kibos, EEntityType.KiBo);
			foreach (EntityHandle kibo in kibos)
			{
				if (kibo.GetEntity<KiBoEntity>().data.master == EntityManager.MainPlayer)
				{
					num++;
				}
			}
		}
		if (num >= limitNum)
		{
			return true;
		}
		return false;
	}
}
