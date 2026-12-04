using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class SummonedControllerLogicSocket : SummonedBaseLogicSocket, IController
{
	private Quaternion mControlRotation;

	private float3 mFocalPoint;

	public bool HasFocus => false;

	protected override void OnInit()
	{
		SummonedRotationDataComponent component = Entity.GetComponent<SummonedRotationDataComponent>();
		component.OnRep_ControlRotation.AddOnRepListener(OnRepControlRotationCall);
		component.OnRep_FocalPoint.AddOnRepListener(OnRepFocalPointCall);
	}

	protected override void OnShutDown()
	{
		SummonedRotationDataComponent component = Entity.GetComponent<SummonedRotationDataComponent>();
		component.OnRep_ControlRotation.RemoveOnRepListener(OnRepControlRotationCall);
		component.OnRep_FocalPoint.RemoveOnRepListener(OnRepFocalPointCall);
	}

	private void OnRepFocalPointCall(float3 oldvalue, float3 newvalue)
	{
		mFocalPoint = newvalue;
	}

	private void OnRepControlRotationCall(quaternion oldvalue, quaternion newvalue)
	{
		mControlRotation = newvalue.ToQuaternion();
	}

	public quaternion GetControlRotation()
	{
		return mControlRotation.ToQuaternion();
	}

	public float3 GetFocalPoint()
	{
		return mFocalPoint;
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
