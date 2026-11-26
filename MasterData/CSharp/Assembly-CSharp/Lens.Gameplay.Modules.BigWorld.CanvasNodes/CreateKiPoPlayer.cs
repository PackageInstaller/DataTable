using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("生成奇波对手的模型")]
[Name("生成奇波对手的模型", 0)]
public class CreateKiPoPlayer : ActionTask
{
	[Name("实体id", 0)]
	public BBParameter<int> entityId;

	protected override string info => "生成奇波对手的模型";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
		int worldSpawnerId = KiboDuelAPI.GetMapData().GetWorldSpawnerId();
		if (Macro.IsKiboDuelSimulator)
		{
			worldSpawnerId = KiboDuelSimulatorManager.instance.kiboDuelTeam.enemyData.GetEntityId();
		}
		Vector3 endPos = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Blue);
		Vector3 endPos2 = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Red);
		Quaternion rot = Quaternion.LookRotation(endPos - endPos2);
		Vector3 npcPos = KiboDuelAPI.GetMapData().tdKiboDuelMap.GetNpcPos();
		EntityManager.CreateKiBoNpcData npcData = new EntityManager.CreateKiBoNpcData
		{
			spawnId = worldSpawnerId,
			rot = rot,
			pos = npcPos
		};
		entityId.value = EntityManager.CreateKiBoNpcEntity(npcData, (EntityHandle npcEntity) =>
		{
			entityId.value = npcEntity.entity.data.entityId;
			npcEntity.entity.Transmit(ETransmitType.HideAllHud, null);
			EndAction();
		});
		entity.GetEntity<KiBoFieldEntity>()?.data?.SetKiBoNpcEntityId(entityId.value);
	}
}
