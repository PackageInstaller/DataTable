using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public sealed class DisplayCounterAction : BattleDebugAction
{
	public DisplayCounterAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayCounterAttackAction";
		DisplayName = "显示反击值";
		ShortCut = KeyCode.F2;
		OnActiveUpdate = Update;
	}

	private void Update(float dt)
	{
		foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
		{
			MonsterEntity entity = allMonster.GetEntity<MonsterEntity>();
			if (entity != null)
			{
				TDUnit unitConfig = entity.data.unitConfig;
				if (unitConfig != null)
				{
					Transform transform = entity.model.GetTransform(unitConfig.bloodBarNode);
					Vector3 pos = ((transform != null) ? transform.transform.position : entity.transform.position);
					pos += new Vector3(unitConfig.GetBloodBarPos().get_Item(0), unitConfig.GetBloodBarPos().get_Item(1), unitConfig.GetBloodBarPos().get_Item(2));
					pos += Vector3.up * 0.45f;
					Camera mainCamera = CameraManager.mainCamera;
					Quaternion rot = Quaternion.Euler(0f, mainCamera.transform.eulerAngles.y + 180f, 0f);
					DrawText(allMonster, pos, rot);
				}
			}
		}
	}

	private void DrawText(EntityHandle entity, Vector3 pos, Quaternion rot)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 != null)
		{
			AliveCounterActionSystem system = entity2.GetSystem<AliveCounterActionSystem>();
			if (system != null)
			{
				float stateDuration = system.m_stateDuration;
				AliveCounterActionSystem.EState state = system.State;
				float num = Mathf.Max(entity2.data.aiProperty.counterActionValue, 0f);
				float counterActionThreshold = entity2.data.aiProperty.counterActionThreshold;
				string text = $"{num:0.00}/{counterActionThreshold:0.00}\n" + $"{state}:{stateDuration:0.00}";
				Color textColor = ((num > counterActionThreshold) ? Color.red : Color.white);
				VisualizeDebugManager.DrawString3D(pos, rot, text, textColor);
			}
		}
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<color=#" + text2 + ">" + text + "</color>";
	}
}
