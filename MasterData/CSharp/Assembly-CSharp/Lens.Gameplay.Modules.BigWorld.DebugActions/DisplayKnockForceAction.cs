using System;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public sealed class DisplayKnockForceAction : BattleDebugAction
{
	public DisplayKnockForceAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayKnockForceAction";
		DisplayName = "显示打断抗击";
		ShortCut = KeyCode.F7;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
	}

	private void SetActive(bool active)
	{
		if (active)
		{
			VisualizeDebugManager.m_knockBackHandler = (Action<Vector3, int, int>)Delegate.Combine(VisualizeDebugManager.m_knockBackHandler, new Action<Vector3, int, int>(OnKnock));
		}
		else
		{
			VisualizeDebugManager.m_knockBackHandler = (Action<Vector3, int, int>)Delegate.Remove(VisualizeDebugManager.m_knockBackHandler, new Action<Vector3, int, int>(OnKnock));
		}
	}

	private void OnKnock(Vector3 pos, int force, int resist)
	{
		string text = ((force > resist) ? "受击" : "抗击");
		string text2 = text + ": " + BeautifyText(Color.red, force.ToString()) + " - " + BeautifyText(Color.blue, resist.ToString());
		Camera mainCamera = CameraManager.mainCamera;
		Quaternion rotation = Quaternion.Euler(0f, mainCamera.transform.eulerAngles.y + 180f, 0f);
		VisualizeDebugManager.DrawString3D(pos, rotation, text2, Color.white, 1f, 1f);
	}

	private void Update(float dt)
	{
		Camera mainCamera = CameraManager.mainCamera;
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			try
			{
				AliveEntity entity = allEntity.GetEntity<AliveEntity>();
				if (entity != null && entity.model != null && entity.data.entityType != EEntityType.WorldItem)
				{
					TDUnit unitConfig = entity.data.unitConfig;
					Transform transform = entity.model.GetTransform(unitConfig.bloodBarNode);
					Vector3 pos = ((transform != null) ? transform.transform.position : entity.transform.position);
					pos += new Vector3(unitConfig.GetBloodBarPos().get_Item(0), unitConfig.GetBloodBarPos().get_Item(1), unitConfig.GetBloodBarPos().get_Item(2));
					pos += Vector3.up * 0.5f;
					Quaternion rot = Quaternion.Euler(0f, mainCamera.transform.eulerAngles.y + 180f, 0f);
					DrawText(allEntity, pos, rot);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void DrawText(EntityHandle entity, Vector3 pos, Quaternion rot)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 != null)
		{
			float battlePropertyCurrentValue = entity2.data.aliveProperty.GetBattlePropertyCurrentValue(113);
			string text = "抗击力：" + BeautifyText(Color.blue, Mathf.FloorToInt(battlePropertyCurrentValue).ToString());
			VisualizeDebugManager.DrawString3D(pos, rot, text, Color.white);
		}
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<color=#" + text2 + ">" + text + "</color>";
	}
}
