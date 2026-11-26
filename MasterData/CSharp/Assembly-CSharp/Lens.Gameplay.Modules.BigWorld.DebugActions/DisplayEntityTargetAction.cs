using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayEntityTargetAction : BattleDebugAction
{
	private Color targetColor = Color.red;

	private Color positionColor = Color.blue;

	private float curveHeight = 3f;

	public DisplayEntityTargetAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayEntityTargetAction";
		DisplayName = "显示怪物攻击目标";
		ShortCut = KeyCode.F4;
		OnActiveUpdate = Update;
	}

	private void Update(float dt)
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			AliveEntity entity = allEntity.GetEntity<AliveEntity>();
			if (entity.data.campType != ECampType.Monster || entity.data.skillSyncInfo.curSkillId < 0)
			{
				continue;
			}
			Vector3 position = entity.data.transform.position;
			if (entity.data.lockTarget != null)
			{
				AliveEntity entity2 = entity.data.lockTarget.GetEntity<AliveEntity>();
				if (entity2 != null)
				{
					Vector3 position2 = entity2.transform.position;
					Vector3 controlPoint = (position + position2) / 2f + new Vector3(0f, curveHeight, 0f);
					VisualizeDebugManager.DrawBezier(position, controlPoint, position2, targetColor);
				}
			}
			if (entity.data.lockPosition != Vector3.zero)
			{
				Vector3 lockPosition = entity.data.lockPosition;
				Vector3 controlPoint2 = (position + lockPosition) / 2f + new Vector3(0f, curveHeight, 0f);
				VisualizeDebugManager.DrawBezier(position, controlPoint2, lockPosition, positionColor);
			}
		}
	}
}
