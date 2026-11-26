using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree.STP;

[Name("检查WorldUnit特殊Idle动画", 0)]
[Description("检查WorldUnit特殊Idle动画")]
public class UnitCheckSTPSpecialIdle : CommonUpdateBaseAction
{
	[Name("ActionData列表", 0)]
	public BBParameter<List<CommonActionDataBase>> actionDataList;

	[Name("进入特殊Idle后等待时间", 0)]
	public BBParameter<float> waitTime;

	[Name("是否是进入特殊Idle", 0)]
	public BBParameter<bool> isEnter;

	private bool m_IsPlaying;

	private float m_OverTimeTimer;

	private float m_Timer;

	private Action<bool> m_OnSpecialIdleInOver;

	protected override EStartStatus OnStart()
	{
		if (!CheckNeedSpecialIdle())
		{
			EndAction(success: true);
			return EStartStatus.Success;
		}
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		float dt = deltaTime;
		Tick(dt);
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
	}

	protected override void OnReset()
	{
		m_Timer = 0f;
		m_IsPlaying = false;
	}

	private bool CheckNeedSpecialIdle()
	{
		if (actionDataList == null || actionDataList.value == null || actionDataList.value.Count == 0)
		{
			return false;
		}
		if (!(actionDataList.value.get_Item(0) is EntityPlayAnimationActionData entityPlayAnimationActionData))
		{
			return false;
		}
		if (null == null)
		{
			return false;
		}
		string idleAnimName = string.Empty;
		if (isEnter.value)
		{
			if (!AzurWorld.STPMgr.TryGetSpecialIdleInAnimName(entityPlayAnimationActionData.animName, out idleAnimName))
			{
				return false;
			}
		}
		else if (!AzurWorld.STPMgr.TryGetSpecialIdleOutAnimName(entityPlayAnimationActionData.animName, out idleAnimName))
		{
			return false;
		}
		m_IsPlaying = true;
		m_Timer = waitTime.value;
		if (m_OnSpecialIdleInOver == null)
		{
			m_OnSpecialIdleInOver = OnSpecialIdleInOver;
		}
		m_OverTimeTimer = 10f;
		return true;
	}

	private void OnSpecialIdleInOver(bool success)
	{
		if (!success)
		{
			EndAction(success: true);
		}
		else
		{
			m_IsPlaying = false;
		}
	}

	private void Tick(float dt)
	{
		if (m_IsPlaying)
		{
			if (m_OverTimeTimer <= 0f)
			{
				EndAction(success: true);
			}
			else
			{
				m_OverTimeTimer -= dt;
			}
		}
		else if (m_Timer <= 0f)
		{
			EndAction(success: true);
		}
		else
		{
			m_Timer -= dt;
		}
	}
}
