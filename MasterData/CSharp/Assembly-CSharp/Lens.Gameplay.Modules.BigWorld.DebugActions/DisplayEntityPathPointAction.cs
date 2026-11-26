using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayEntityPathPointAction : BattleDebugAction
{
	public static bool DisplayEntityPathPoint;

	public DisplayEntityPathPointAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayEntityPathPointAction";
		DisplayName = "显示单位移动路径";
		ShortCut = KeyCode.F5;
		OnActiveChanged = _OnActiveChanged;
		OnActiveUpdate = Update;
	}

	private void _OnActiveChanged(bool active)
	{
		DisplayEntityPathPoint = active;
	}

	private void Update(float dt)
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			Entity entity = allEntity.entity;
			if (!(entity is AliveEntity aliveEntity))
			{
				continue;
			}
			Color red = Color.red;
			float size = 0.5f;
			if (entity is MonsterEntity)
			{
				red = Color.green;
			}
			else if (entity is PetEntity)
			{
				red = Color.cyan;
			}
			else
			{
				if (!(entity is NpcEntity))
				{
					continue;
				}
				red = Color.yellow;
			}
			List<Vector3> navPoint = aliveEntity.data.moveProperty.m_navPoint;
			if (navPoint == null || navPoint.Count == 0 || aliveEntity.data.moveProperty.m_currentNavIndex < 0)
			{
				continue;
			}
			for (int i = aliveEntity.data.moveProperty.m_currentNavIndex; i < navPoint.Count; i++)
			{
				Vector3 lineStart;
				if (i == aliveEntity.data.moveProperty.m_currentNavIndex)
				{
					lineStart = aliveEntity.data.transform.position;
					lineStart.y += 0.1f;
				}
				else
				{
					lineStart = navPoint.get_Item(i - 1);
				}
				Vector3 vector = navPoint.get_Item(i);
				VisualizeDebugManager.DrawPoint(vector, size, Color.magenta);
				VisualizeDebugManager.DrawLine(lineStart, vector, red);
			}
		}
	}
}
