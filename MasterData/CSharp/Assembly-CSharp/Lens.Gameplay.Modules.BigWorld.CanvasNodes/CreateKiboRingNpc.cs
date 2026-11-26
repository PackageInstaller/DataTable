using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("生成奇波擂台npc")]
[Name("生成奇波擂台npc", 0)]
public class CreateKiboRingNpc : ActionTask
{
	[Name("实体id", 0)]
	public BBParameter<int> entityId;

	[Name("npcEntity", 0)]
	public BBParameter<object> npcEntityValue;

	[Name("敌方Npc AI配置", 0)]
	public BBParameter<string> aiPath;

	protected override string info => "生成奇波擂台npc";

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
		if (string.IsNullOrEmpty(aiPath.value))
		{
			if (Macro.IsKiboRingSimulator)
			{
				aiPath.value = "Config/Battle/BehaviorTree/ast_battleKiboRing_npc.asset";
			}
			else
			{
				MJLog.LogError("奇波擂台npc AI路径配置为空");
			}
		}
		Vector3 endPos = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Blue);
		Vector3 endPos2 = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Red);
		Quaternion rot = Quaternion.LookRotation(endPos - endPos2);
		Vector3 pos = KiboDuelAPI.GetMapData().tdKiboDuelMap.GetNpcPos();
		TDKiboDuelMap mapTd = KiboDuelSimulatorManager.instance.kiboDuelTeam.GetMapTd();
		TDWorldPosPath data = TDWorldPosPathTable.GetData(mapTd.prefabID, mapTd.nestBorthPos2.get_Item(1), mapTd.nestBorthPos2.get_Item(2));
		if (data != null)
		{
			pos = data.posPoint.ToVec3();
		}
		EntityManager.CreateKiBoRingNpcData npcData = new EntityManager.CreateKiBoRingNpcData
		{
			uuid = 0uL,
			campType = ECampType.Red,
			unitPropertyId = 500836,
			customAIPath = aiPath.value,
			spawnId = worldSpawnerId,
			rot = rot,
			pos = pos
		};
		entityId.value = EntityManager.CreateKiBoRingNpcEntity(npcData, (EntityHandle npcEntity) =>
		{
			npcEntityValue.value = npcEntity;
			entityId.value = npcEntity.entity.data.entityId;
			npcEntity.entity.Transmit(ETransmitType.HideAllHud, null);
			npcEntity.GetEntity<AliveEntity>().ai.StopGraph();
			EndAction();
		});
		entity.GetEntity<KiBoFieldEntity>()?.data?.SetKiBoNpcEntityId(entityId.value);
	}
}
