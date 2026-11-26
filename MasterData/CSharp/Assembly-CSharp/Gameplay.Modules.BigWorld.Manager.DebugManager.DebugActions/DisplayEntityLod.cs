using Lens.Framework.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Manager.DebugManager.DebugActions;

public class DisplayEntityLod : BattleDebugAction
{
	public DisplayEntityLod()
	{
		Group = "Preview";
		SaveKey = "Debug_Entity_LOD";
		DisplayName = "显示Entity-Lod";
		OnActiveUpdate = Update;
	}

	private void Update(float dt)
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (!(allEntity.entity is AliveEntity aliveEntity))
			{
				continue;
			}
			Color red = Color.red;
			BiologyAvatar biologyAvatar = aliveEntity.biologyAvatar;
			if ((bool)biologyAvatar && aliveEntity.avatarBehaviour.renderBev.GetEnable())
			{
				Transform headRoot = biologyAvatar.bone.headRoot;
				Vector3 position = (headRoot ? headRoot.transform.position : aliveEntity.transform.position) + Vector3.up;
				Camera mainCamera = CameraManager.mainCamera;
				Quaternion rotation = Quaternion.Euler(0f, mainCamera.transform.eulerAngles.y + 180f, 0f);
				PartAsset.LodLv theoryLodLv = biologyAvatar.lod.theoryLodLv;
				PartAsset.LodLv lodLv = PartAsset.LodLv.None;
				if (biologyAvatar.part.avatarPartMap.TryGetValueByIndex(0, out var value))
				{
					lodLv = value.practicalLodLv;
				}
				string text = $"逻辑:{theoryLodLv.ToString()}  首资源:{lodLv}";
				VisualizeDebugManager.DrawString3D(position, rotation, text, red);
			}
		}
	}
}
