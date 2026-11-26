using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DisplayEnemyGroupAction : BattleDebugAction
{
	private HashSet<EnemyGroupUnit> m_TempEnemyGroups;

	public DisplayEnemyGroupAction()
	{
		Group = "Preview";
		SaveKey = "Debug_EnemyGroup_BattleState";
		DisplayName = "显示怪物组脱战范围时间";
		ShortCut = KeyCode.LeftAlt;
		SubShortCut = KeyCode.F11;
		OnActiveUpdate = Update;
	}

	private void Update(float dt)
	{
		if (m_TempEnemyGroups == null)
		{
			m_TempEnemyGroups = new HashSet<EnemyGroupUnit>();
		}
		m_TempEnemyGroups.Clear();
		foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
		{
			MonsterEntity entity = allMonster.GetEntity<MonsterEntity>();
			if (entity == null || entity.GetMonsterScene() != EEntityScene.Battle || entity.data.BelongGroup == null)
			{
				continue;
			}
			TDUnit unitConfig = entity.data.unitConfig;
			if (unitConfig != null)
			{
				Transform transform = entity.model.GetTransform(unitConfig.bloodBarNode);
				Vector3 position = ((transform != null) ? transform.transform.position : entity.transform.position) + new Vector3(unitConfig.GetBloodBarPos().get_Item(0), unitConfig.GetBloodBarPos().get_Item(1), unitConfig.GetBloodBarPos().get_Item(2)) + Vector3.up * 1f;
				Camera mainCamera = CameraManager.mainCamera;
				Quaternion rotation = Quaternion.Euler(0f, mainCamera.transform.eulerAngles.y + 180f, 0f);
				string empty = string.Empty;
				VisualizeDebugManager.DrawString3D(position, rotation, empty, Color.red);
				if (!m_TempEnemyGroups.Contains(entity.data.BelongGroup))
				{
					m_TempEnemyGroups.Add(entity.data.BelongGroup);
					VisualizeDebugManager.DrawSphere(entity.data.BelongGroup.BattleContext.BattleCenterPos, entity.data.BelongGroup.BattleContext.CheckLeaveRadius, 24, Color.cyan);
					VisualizeDebugManager.DrawSphere(entity.data.BelongGroup.BattleContext.BattleCenterPos, entity.data.BelongGroup.BattleContext.CheckLeaveRadius + BattleConfigManager.Data.forceLeaveBattleRadius, 24, Color.red);
				}
			}
		}
		m_TempEnemyGroups.Clear();
	}
}
