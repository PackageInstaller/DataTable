using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class MonsterControllerLogicSocket : MonsterBaseLogicSocket, IController
{
	private Quaternion m_ControlRotation;

	private float3 m_FocalPoint;

	private Quaternion m_LastRepControlRotation;

	public float ControlRotationSInterpSpeed = 5f;

	private bool m_FirstRepFocalPoint = true;

	private MonsterRotationDataComponent_FocalPoint_OnRepNotify.ComponentFiled_FocalPoint_WillModify _OnRepFocalPointCall;

	public bool HasFocus => false;

	private MonsterControllerLogicSocket()
	{
		_OnRepFocalPointCall = OnRepFocalPointCall;
	}

	protected override void OnInit()
	{
		Entity.GetComponent<MonsterRotationDataComponent, Game>().OnRep_FocalPoint.AddOnRepListener(_OnRepFocalPointCall);
		m_ControlRotation = (EntityActor as ITransformView).GetRotation().ToQuaternion();
		m_LastRepControlRotation = m_ControlRotation;
		m_FirstRepFocalPoint = true;
	}

	private void OnRepFocalPointCall(float3 oldvalue, float3 newvalue)
	{
		m_FocalPoint = newvalue;
		if (m_FirstRepFocalPoint || !AIUtility.IsValidLocation(oldvalue))
		{
			m_ControlRotation = (EntityActor as ITransformView).GetRotation().ToQuaternion();
			m_FirstRepFocalPoint = false;
		}
	}

	protected override void OnMonoUpdate(float dt)
	{
		float3 float5 = monsterEntityActor.GetPosition() + new float3(0f, monsterEntityActor.GetHeight() * 0.75f, 0f);
		m_LastRepControlRotation = Quaternion.LookRotation((m_FocalPoint - float5).ToVector3(), Vector3.up);
		m_ControlRotation = Quaternion.Slerp(m_ControlRotation, m_LastRepControlRotation, dt * ControlRotationSInterpSpeed);
	}

	protected override void OnShutDown()
	{
		Entity.GetComponent<MonsterRotationDataComponent, Game>().OnRep_FocalPoint.RemoveOnRepListener(_OnRepFocalPointCall);
	}

	public quaternion GetControlRotation()
	{
		return m_ControlRotation.ToQuaternion();
	}

	public float3 GetFocalPoint()
	{
		return m_FocalPoint;
	}

	public AIRotationMode GetRotationMode()
	{
		return AIRotationMode.Velocity;
	}

	public bool SetRotationMode(AIRotationMode newRotationMode)
	{
		return false;
	}

	public void RestoreFocus()
	{
	}

	public void SetFocus(GameObject newFocusGO)
	{
	}

	public void SetFocalPoint(float3 newFocus)
	{
	}

	public GameObject GetFocalGameObject()
	{
		return null;
	}

	public void ClearFocus()
	{
	}

	public void ResetController()
	{
	}
}
