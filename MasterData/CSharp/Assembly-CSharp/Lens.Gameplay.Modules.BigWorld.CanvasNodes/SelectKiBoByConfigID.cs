using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("选择奇波")]
[Name("选择奇波", 0)]
public class SelectKiBoByConfigID : ActionTask
{
	[Name("阵营", 0)]
	public ECampTypeFilter campType;

	[Name("ConfigID", 0)]
	public int configID;

	[Name("目标实体", 0)]
	public BBParameter<EntityHandle> targetEntity;

	private static List<EntityHandle> kibos = new List<EntityHandle>();

	protected override void OnExecute()
	{
		targetEntity.value = null;
		EntityManager.GetKiBoList(campType, kibos);
		foreach (EntityHandle kibo in kibos)
		{
			if (kibo.entity.data.configId == configID)
			{
				targetEntity.value = kibo;
				break;
			}
		}
		EndAction(success: true);
	}
}
