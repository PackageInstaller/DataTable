using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("创建销毁debugNPC")]
[Name("创建销毁debugNPC", 0)]
public class CreateDebugNPC : ActionTask, IWorldInstanceCreatedCallback
{
	public List<int> spawnId = new List<int>();

	public BBParameter<List<int>> npcEntityIds;

	public bool isDestory;

	protected override string info
	{
		get
		{
			if (!isDestory)
			{
				return "创建debugNPC";
			}
			return "销毁debugNPC";
		}
	}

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
		if (isDestory)
		{
			for (int i = 0; i < npcEntityIds.value.Count; i++)
			{
				EntityManager.RemoveEntityWithEntityId(npcEntityIds.value.get_Item(i));
			}
			npcEntityIds.value.Clear();
			EndAction();
			return;
		}
		npcEntityIds.value = new List<int>();
		Vector3 position = EntityManager.ControllingHeroEntity.entity.data.GetPosition();
		for (int j = 0; j < spawnId.Count; j++)
		{
			WorldInstanceCreationData creationData = default;
			Vector3 vector = Random.insideUnitSphere * (Random.value * 7f + 3f);
			vector.y = 0f;
			Vector3 vector2 = position + vector;
			Quaternion rot = Quaternion.LookRotation((position - vector2).normalized, Vector3.up);
			creationData.spawnerId = spawnId.get_Item(j);
			creationData.pos = vector2;
			creationData.rot = rot;
			creationData.scale = Vector3.one;
			creationData.callback = this;
			EntityManager.CreateWorldEntity(creationData, LoadPriority.High);
		}
		EndAction();
	}

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		OnComplete(worldInstance);
	}

	private void OnComplete(IWorldInstance worldInstance)
	{
		WorldEntity worldEntity = worldInstance as WorldEntity;
		npcEntityIds.value.Add(worldEntity.data.entityId);
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
