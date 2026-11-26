using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Gameplay.Modules.Activity;

public class ActivityManager : BasePlay<EActivityManagerEvents>
{
	private Vector3 m_cameraPastPos1;

	private Vector3 m_cameraPastPos2;

	private Vector3 m_cameraNowPos;

	private int m_isWaitingMainCameraLocalPositionStableTimerId;

	private int m_isWaitingCloseTooLongUILoadingTimerId;

	private bool m_isCloseAutomaticPushWindow;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		TimerMgr.instance.Stop(m_isWaitingMainCameraLocalPositionStableTimerId);
		TimerMgr.instance.Stop(m_isWaitingCloseTooLongUILoadingTimerId);
		m_isWaitingMainCameraLocalPositionStableTimerId = 0;
		m_isWaitingCloseTooLongUILoadingTimerId = 0;
	}

	public void OnPageActivityNDaySignClose()
	{
		WorldAdapter.ShowUILoading();
		TimerMgr.instance.Stop(m_isWaitingCloseTooLongUILoadingTimerId);
		m_isWaitingCloseTooLongUILoadingTimerId = TimerMgr.instance.Once(WaiteClosingTooLongUILoading, 5f);
		m_cameraPastPos1 = Vector3.zero * -1f;
		m_cameraPastPos2 = Vector3.zero * -1f;
		m_cameraNowPos = Vector3.zero * -1f;
		TimerMgr.instance.Stop(m_isWaitingMainCameraLocalPositionStableTimerId);
		m_isWaitingMainCameraLocalPositionStableTimerId = TimerMgr.instance.Repeat(WaiteMainCameraLocalPositionStable, 0.1f);
	}

	public void WaiteMainCameraLocalPositionStable(float d)
	{
		Vector3 localPosition = CameraManager.mainCamera.transform.localPosition;
		if (m_cameraPastPos1.Equals(Vector3.zero * -1f) && !m_cameraPastPos1.Equals(localPosition))
		{
			m_cameraPastPos1 = localPosition;
			return;
		}
		if (m_cameraPastPos2.Equals(Vector3.zero * -1f) && !m_cameraPastPos1.Equals(localPosition))
		{
			m_cameraPastPos2 = localPosition;
			return;
		}
		if (m_cameraNowPos.Equals(Vector3.zero * -1f) && !m_cameraPastPos1.Equals(localPosition))
		{
			m_cameraNowPos = localPosition;
			return;
		}
		m_cameraPastPos1 = m_cameraPastPos2;
		m_cameraPastPos2 = m_cameraNowPos;
		m_cameraNowPos = localPosition;
		if (IsTwoLocalPositionNearlyEqual(m_cameraPastPos1, m_cameraPastPos2) && IsTwoLocalPositionNearlyEqual(m_cameraPastPos2, m_cameraNowPos))
		{
			TimerMgr.instance.Stop(m_isWaitingMainCameraLocalPositionStableTimerId);
			m_isWaitingMainCameraLocalPositionStableTimerId = 0;
			UIManager.Close("loading");
			TimerMgr.instance.Stop(m_isWaitingCloseTooLongUILoadingTimerId);
			m_isWaitingCloseTooLongUILoadingTimerId = 0;
		}
	}

	private bool IsTwoLocalPositionNearlyEqual(Vector3 left, Vector3 right)
	{
		float x = left.x;
		float x2 = right.x;
		if ((double)Math.Abs(x - x2) >= 0.01)
		{
			return false;
		}
		float y = left.y;
		float y2 = right.y;
		if ((double)Math.Abs(y - y2) >= 0.01)
		{
			return false;
		}
		float z = left.z;
		float z2 = right.z;
		if ((double)Math.Abs(z - z2) >= 0.01)
		{
			return false;
		}
		return true;
	}

	public void WaiteClosingTooLongUILoading(float deltaTime)
	{
		UIManager.Close("loading");
		TimerMgr.instance.Stop(m_isWaitingCloseTooLongUILoadingTimerId);
		m_isWaitingCloseTooLongUILoadingTimerId = 0;
		TimerMgr.instance.Stop(m_isWaitingMainCameraLocalPositionStableTimerId);
		m_isWaitingMainCameraLocalPositionStableTimerId = 0;
	}

	public void OnSetIsCloseAutomaticPushWindowState(bool isClose)
	{
		m_isCloseAutomaticPushWindow = isClose;
		GameUtil.SetLocalBoolValue("IsCloseAutomaticPushWindowState", m_isCloseAutomaticPushWindow);
	}

	public bool OnGetIsCloseAutomaticPushWindowState()
	{
		m_isCloseAutomaticPushWindow = GameUtil.GetLocalBoolValue("IsCloseAutomaticPushWindowState");
		return m_isCloseAutomaticPushWindow;
	}
}
