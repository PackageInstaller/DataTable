using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayPlayerColliderInfoAction : BattleDebugAction
{
	private AliveEntity hero;

	private NewCameraTacticsBase cameraTacitcsBase;

	private float horizontal;

	private float vertical;

	private Vector3 cameraRotation = Vector3.zero;

	public DisplayPlayerColliderInfoAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayPlayerColliderInfoAction";
		DisplayName = "显示玩家碰撞信息";
		ShortCut = KeyCode.F3;
		SubShortCut = KeyCode.LeftAlt;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.GetTextProvider();
		extraPanelProvider.SetTitle("玩家碰撞信息");
	}

	private void SetActive(bool active)
	{
		CharacterMovementRecord.OpenCharacterMovementDebug = active;
	}

	private void Update(float dt)
	{
		BuildText();
	}

	private void BuildText()
	{
		if (EntityManager.MainPlayer == null || !EntityManager.MainPlayer.IsValid())
		{
			extraPanelProvider.SetText("无控制单位");
			return;
		}
		if (hero == null || !hero.IsValid() || !EntityManager.IsControlEntity(hero.data.entityId))
		{
			hero = EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.controllingEntity?.GetEntity<AliveEntity>();
		}
		if (hero == null || !hero.IsValid())
		{
			extraPanelProvider.SetText("无控制单位");
			return;
		}
		if (cameraTacitcsBase == null)
		{
			cameraTacitcsBase = CameraManager.GetTactics(ECameraType.NewWorld);
		}
		horizontal = cameraTacitcsBase.GetPOV().m_HorizontalAxis.Value;
		vertical = cameraTacitcsBase.GetPOV().m_VerticalAxis.Value;
		cameraRotation.x = horizontal;
		cameraRotation.y = vertical;
		string text = "<color=#" + ColorUtility.ToHtmlStringRGB(Color.blue) + "> true </color>";
		string text2 = "<color=#" + ColorUtility.ToHtmlStringRGB(Color.red) + "> false </color>";
		ColliderProbe component = hero.transform.gameObject.GetComponent<ColliderProbe>();
		bool flag = (bool)component && component.enabled;
		string text3 = $"<color=#{ColorUtility.ToHtmlStringRGB(Color.cyan)}>{hero.data.GetPosition()} </color>";
		string text4 = $"<color=#{ColorUtility.ToHtmlStringRGB(Color.cyan)}>{cameraRotation} </color>";
		string text5 = $"<color=#{ColorUtility.ToHtmlStringRGB(Color.cyan)}>{hero.state.GetCurrentStateType()} </color>";
		string text6 = "false";
		string text7 = $"当前帧: {Time.frameCount}" + "\n玩家名:" + hero?.ToString() + "\n坐标: " + text3 + "\n相机方向坐标: " + text4 + "\n该坐标是否有碰撞: " + (WorldSceneManager.IsInCollisionArea(hero.data.transform.GetRawTransform()) ? text : text2) + " \nEntity Active: " + (hero.data.active ? text : text2) + " \n碰撞Enable: " + (hero.characterMovement.collider.enabled ? text : text2) + " \nFSM状态: " + text5 + " \n自动化FSM是否执行: " + text6 + " \nisGrounded: " + (hero.data.characterControlProperty.IsGrounded() ? text : text2) + " \nwasGrounded: " + (hero.characterMovement.wasGrounded ? text : text2) + " \n" + $"collisionLayers: <color=#{ColorUtility.ToHtmlStringRGB(Color.blue)}>{hero.characterMovement.collisionLayers.value} </color> " + "\nColliderProbe: " + (flag ? text : text2) + " \nisKinematic: " + (hero.characterMovement.rigidbody.isKinematic ? text : text2);
		extraPanelProvider.SetText(BeautifyText(Color.yellow, text7));
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<color=#" + text2 + ">" + text + "</color>";
	}
}
