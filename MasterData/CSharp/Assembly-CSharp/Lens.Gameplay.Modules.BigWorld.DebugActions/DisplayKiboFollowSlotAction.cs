using System.Collections.Generic;
using Azur.Gameplay.WorldAbility.Ecology;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayKiboFollowSlotAction : BattleDebugAction
{
	private const float SlotPointSize = 0.6f;

	private const float SlotCircleRadius = 0.7f;

	private readonly List<Vector3> m_slotPositions = new List<Vector3>(4);

	public DisplayKiboFollowSlotAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayKiboFollowSlotAction";
		DisplayName = "显示/关闭FollowSlot";
		OnActiveUpdate = Update;
	}

	private void Update(float dt)
	{
		AliveEntity aliveEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.controllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			return;
		}
		Vector3 position = aliveEntity.data.transform.position;
		Quaternion rotation = aliveEntity.data.transform.rotation;
		Quaternion labelRotation = GetLabelRotation();
		KiboFollowManager kiboFollowManager = AzurWorld.kiboFollowManager;
		if (kiboFollowManager != null && kiboFollowManager.TryGetSlotWorldPosList(m_slotPositions))
		{
			VisualizeDebugManager.DrawCircle(position, Quaternion.Euler(0f, rotation.eulerAngles.y, 0f), 0.5f, 24, Color.yellow);
			for (int i = 0; i < m_slotPositions.Count; i++)
			{
				Vector3 vector = m_slotPositions.get_Item(i);
				vector.y += 0.1f;
				VisualizeDebugManager.DrawPoint(vector, 0.6f, Color.cyan);
				VisualizeDebugManager.DrawCircle(vector, Quaternion.identity, 0.7f, 24, Color.cyan);
				VisualizeDebugManager.DrawLine(position, vector, Color.cyan);
				VisualizeDebugManager.DrawString3D(vector + Vector3.up * 0.8f, labelRotation, $"FollowSlot {i + 1}", Color.cyan);
			}
		}
	}

	private Quaternion GetLabelRotation()
	{
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			return Quaternion.identity;
		}
		return Quaternion.Euler(0f, mainCamera.transform.eulerAngles.y + 180f, 0f);
	}
}
