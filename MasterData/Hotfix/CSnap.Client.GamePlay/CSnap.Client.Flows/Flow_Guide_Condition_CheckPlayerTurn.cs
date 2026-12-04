using CSnap.Core;
using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Client.Flows;

[Name("引导监听玩家转向", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_CheckPlayerTurn : Flow_Guide_Condition_Base
{
	[ParadoxNotion.Design.Header("检测类型")]
	public eCheckTurnType checkTurnType;

	[ParadoxNotion.Design.Header("目标角度")]
	public float rotateTargetY;

	[ParadoxNotion.Design.Header("偏移角度")]
	public float rotateOffsetY;

	public override string name
	{
		get
		{
			string text = "";
			text = ((checkTurnType != eCheckTurnType.Target) ? $"\n一定得转[{rotateOffsetY}]度" : $"\n转向目标点[{rotateTargetY}]即可");
			return "引导监听玩家转向" + text + GetJumpPoint();
		}
	}

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		if (checkTurnType == eCheckTurnType.Target)
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null)
			{
				Entity? entity = PawnUtil.LocalRoleEntity(world);
				if (entity == null)
				{
					Log("[引导监听玩家转向] 找不到本地玩家！");
				}
				PlayerAimViewComponent playerAimViewComponent = entity?.GetComponent<PlayerAimViewComponent, Game>();
				if (playerAimViewComponent != null && Mathf.Abs(NormalizeAngle(playerAimViewComponent.LogicAimRotation.y) - rotateTargetY) < 30f)
				{
					Log("[引导监听玩家转向] 直接成功！不需要监听，直接下一步");
					OnSuccess();
					return;
				}
			}
			else
			{
				Log("[引导监听玩家转向] 不在局内！");
			}
		}
		else
		{
			LogError("[引导监听玩家转向] offset转向！该转向对应的panel没有正确判断，一般情况下是不会使用这种逻辑的，如有需要需要给出对应的转向表现逻辑，提迭代");
		}
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("GuideTutorialPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("GuideTutorialPanelController");
		}
		Signals.Get<FlowFingerSlideStartListenSignal>().Dispatch(rotateTargetY);
		Signals.Get<Guide_FingerSlideDoneSignal>().AddListener(CallBack);
		Signals.Get<Guide_SetFingerSlideValueSignal>().Dispatch(checkTurnType, (checkTurnType == eCheckTurnType.Target) ? rotateTargetY : rotateOffsetY);
	}

	private float NormalizeAngle(float angle)
	{
		while (angle > 180f)
		{
			angle -= 360f;
		}
		while (angle < -180f)
		{
			angle += 360f;
		}
		return angle;
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<Guide_FingerSlideDoneSignal>().RemoveListener(CallBack);
	}

	private void CallBack(float targetRotationY)
	{
		Signals.Get<FlowFingerSlideEndListenSignal>().Dispatch();
		OnSuccess();
		Log($"[引导监听玩家转向] 已达到所需的目标点{targetRotationY}");
	}
}
