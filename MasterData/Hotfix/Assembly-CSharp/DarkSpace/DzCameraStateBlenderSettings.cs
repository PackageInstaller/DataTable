using System;
using Cinemachine;
using UnityEngine;

namespace DarkSpace;

public class DzCameraStateBlenderSettings : ScriptableObject
{
	[Serializable]
	public struct CameraStateBlend
	{
		public AMKFHCNBOGD cameraLockType;

		public JFMFIBLOPCJ m_From;

		public JFMFIBLOPCJ m_To;

		public CinemachineBlendDefinition m_Blend;
	}

	[Tooltip("The blend that is used in cases where you haven't explicitly defined a blend between two Virtual Cameras")]
	public CinemachineBlendDefinition m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseInOut, 2f);

	[Tooltip("The array containing explicitly defined blends between two Cameras state")]
	public CameraStateBlend[] m_CustomBlends;
}
