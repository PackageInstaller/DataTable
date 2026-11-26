using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayEntityDirectionAction : BattleDebugAction
{
	private Color forwardColor = Color.yellow;

	private Color moveDirectionColor = Color.yellow;

	private Color velocityDirectionColor = Color.yellow;

	private float curveHeight = 3f;

	public DisplayEntityDirectionAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayEntityDirectionAction";
		DisplayName = "显示单位方向和速度";
		ShortCut = KeyCode.F6;
		OnActiveUpdate = Update;
		extraPanelProvider = VisualizeDebugManager.GetTextProvider();
		extraPanelProvider.SetTitle("单位方向");
		extraPanelProvider.SetText(BeautifyText(forwardColor, "面朝方向") + " + " + BeautifyText(Color.red, "——>") + "\n" + BeautifyText(moveDirectionColor, "移动方向") + " + " + BeautifyText(Color.green, "——>") + "\n" + BeautifyText(velocityDirectionColor, "速度方向") + " + " + BeautifyText(Color.yellow, "——>"));
	}

	private void Update(float dt)
	{
		Camera mainCamera = CameraManager.mainCamera;
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			AliveEntity entity = allEntity.GetEntity<AliveEntity>();
			if (entity == null || entity is PlayerEntity || !entity.data.transform.IsTransformValid())
			{
				continue;
			}
			Vector3 position = entity.data.transform.position;
			position.y += 0.1f;
			Vector3 forward = entity.data.transform.forward;
			Vector3 moveDirection = entity.data.moveProperty.moveDirection;
			Vector3 vector = ((entity.characterMovement == null || entity.characterMovement.velocity.IsNaN()) ? entity.data.transform.forward : entity.characterMovement.velocity);
			Vector3 arrowEnd = position + forward;
			Vector3 arrowEnd2 = position + moveDirection;
			Vector3 arrowEnd3 = position + vector;
			VisualizeDebugManager.DrawDirectionalArrow(position, arrowEnd, 0.2f, Color.red);
			VisualizeDebugManager.DrawDirectionalArrow(position, arrowEnd2, 0.2f, Color.green);
			VisualizeDebugManager.DrawDirectionalArrow(position, arrowEnd3, 0.2f, Color.yellow);
			if (entity.model != null)
			{
				TDUnit unitConfig = entity.data.unitConfig;
				if (unitConfig != null)
				{
					Transform transform = entity.model.GetTransform(unitConfig.bloodBarNode);
					Vector3 pos = ((transform != null) ? transform.transform.position : entity.transform.position);
					pos += new Vector3(unitConfig.GetBloodBarPos().get_Item(0), unitConfig.GetBloodBarPos().get_Item(1), unitConfig.GetBloodBarPos().get_Item(2));
					pos += Vector3.up * 0.25f;
					Quaternion rot = Quaternion.Euler(0f, mainCamera.transform.eulerAngles.y + 180f, 0f);
					DrawText(allEntity, pos, rot);
				}
			}
		}
	}

	private void DrawText(EntityHandle entity, Vector3 pos, Quaternion rot)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 != null && !(entity2.characterMovement == null))
		{
			Vector3 velocity = entity2.characterMovement.velocity;
			float y = velocity.y;
			velocity.y = 0f;
			string text = string.Format("移度：{0}|{1}", BeautifyText(Color.magenta, velocity.magnitude.ToString("f2")), y);
			VisualizeDebugManager.DrawString3D(pos, rot, text, Color.white);
		}
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<color=#" + text2 + ">" + text + "</color>";
	}
}
