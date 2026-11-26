using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DisplayEnemyDistanceAction : BattleDebugAction
{
	public DisplayEnemyDistanceAction()
	{
		Group = "Preview";
		SaveKey = "Debug_Enemy_Distance";
		DisplayName = "显示怪物和玩家距离";
		OnActiveUpdate = Update;
	}

	private void Update(float dt)
	{
		Vector3 playerBirthPos = AzurWorld.playerMgr.myPlayerData.playerBirthPos;
		foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
		{
			MonsterEntity entity = allMonster.GetEntity<MonsterEntity>();
			if (entity != null)
			{
				TDUnit unitConfig = entity.data.unitConfig;
				if (unitConfig != null)
				{
					Transform transform = entity.model.GetTransform(unitConfig.bloodBarNode);
					Vector3 position = ((transform != null) ? transform.transform.position : entity.transform.position) + new Vector3(unitConfig.GetBloodBarPos().get_Item(0), unitConfig.GetBloodBarPos().get_Item(1), unitConfig.GetBloodBarPos().get_Item(2)) + Vector3.up * 1f;
					Camera mainCamera = CameraManager.mainCamera;
					Quaternion rotation = Quaternion.Euler(0f, mainCamera.transform.eulerAngles.y + 180f, 0f);
					Vector3 vec = playerBirthPos - entity.transform.position;
					string text = $"{vec.ToVector2XZ().magnitude}-{Mathf.Abs(vec.y)}";
					VisualizeDebugManager.DrawString3D(position, rotation, text, Color.cyan, 1.5f);
				}
			}
		}
	}
}
