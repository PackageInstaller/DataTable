using Cinemachine;
using Framework.Helper;
using UnityEngine;

namespace GameLogic.WorldModule;

public class VirtualCameraHolderDollyTrack : VirtualCameraHolder
{
	public float maxDistance;

	public EnumAxis axis;

	public bool isMinus = true;

	public bool useMainRotation;

	protected override void Start()
	{
		base.Start();
		if (useMainRotation && MonoSingleton<WorldCameraCradle>.Valid())
		{
			CinemachineBrain cmBrain = MonoSingleton<WorldCameraCradle>.Get().CmBrain;
			if (cmBrain != null)
			{
				Vector3 eulerAngles = cmBrain.transform.eulerAngles;
				eulerAngles.x = (eulerAngles.z = 0f);
				transform.parent.eulerAngles = eulerAngles;
			}
		}
	}

	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		SetFollow();
		SetLookAt();
		if (!(maxDistance > 0f) || !(_vcam.Follow != null))
		{
			return;
		}
		Vector3 position = _vcam.transform.position;
		Vector3 position2 = _vcam.Follow.position;
		position2.y = position.y;
		float num = Vector3.Distance(position, position2);
		if (num > maxDistance)
		{
			num -= maxDistance;
			if (isMinus)
			{
				num = 0f - num;
			}
			CinemachineTrackedDolly cinemachineComponent = _vcam.GetCinemachineComponent<CinemachineTrackedDolly>();
			cinemachineComponent.m_PathOffset = axis switch
			{
				EnumAxis.X => new Vector3(num, 0f, 0f), 
				EnumAxis.Y => new Vector3(0f, num, 0f), 
				EnumAxis.Z => new Vector3(0f, 0f, num), 
				_ => Vector3.zero, 
			};
		}
	}
}
