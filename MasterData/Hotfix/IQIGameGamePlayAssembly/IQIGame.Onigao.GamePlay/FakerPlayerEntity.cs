using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class FakerPlayerEntity : THomeLandEntity
{
	public override int id { get; }

	public override int mcid { get; }

	public override HomeLandTransformAgent transform { get; }

	public override string name { get; }

	public override Vector3 unityPosOfData => transform.position;

	public override HomeLandEntityDirection Direction { get; }

	public FakerPlayerEntity(GameObject gameObject)
	{
		HomeLandTransformAgent homeLandTransformAgent = ClassPool<HomeLandTransformAgent>.Get();
		homeLandTransformAgent.entity = this;
		homeLandTransformAgent.Value = gameObject.transform;
		transform = homeLandTransformAgent;
	}

	public void MoveStep(float angle, float power)
	{
		Vector3 forward = Vector3.forward;
		HomeLandMainCtrl homeLandController = Singleton<HomeLandModule>.Instance.homeLandController;
		bool flag = homeLandController != null && homeLandController.cameraCtrl?.IsPillarEditMode == true;
		if (!flag && ManagerCenter.UI.MainCamera != null)
		{
			forward = ManagerCenter.UI.MainCamera.transform.forward;
		}
		else if (!flag)
		{
			LogGame.LogWarning("MainCamera is null，可能正在切换场景。");
		}
		forward = Vector3.ProjectOnPlane(forward, Vector3.up);
		Quaternion quaternion = ((forward == Vector3.zero) ? Quaternion.identity : Quaternion.LookRotation(forward)) * Quaternion.Euler(0f, 0f - angle + 90f, 0f);
		Vector3 vector = quaternion * Vector3.forward * 5f * power * Time.deltaTime;
		transform.rotation = quaternion;
		Vector3 vector2 = transform.position + vector;
		if (!(vector2 == transform.position))
		{
			SetTransPosCloseToGround(vector2);
		}
	}

	public void SetTransPosCloseToGround(Vector3 position)
	{
		float width = HomelandConstant.Width;
		float length = HomelandConstant.Length;
		position.x = Mathf.Clamp(position.x, 0f, width);
		position.z = Mathf.Clamp(position.z, 0f, length);
		Vector3 position2 = position;
		if (GameScenePlayUtil.TryGroundRaycast(position, out var hitInfo))
		{
			position2.y = hitInfo.point.y;
		}
		transform.position = position2;
	}

	protected override void OnDispose()
	{
	}
}
