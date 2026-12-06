using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class CameraStateBlenderSettings : ScriptableObject
{
	[Serializable]
	public struct CameraStateBlend
	{
		[Tooltip("When blending from this camera state")]
		public NEEEBMNANPD m_From;

		[Tooltip("When blending to this camera state")]
		public NEEEBMNANPD m_To;

		[Tooltip("Blend curve definition")]
		public CinemachineBlendDefinition m_Blend;

		public bool m_AnyToMe;

		public bool m_MeToAny;
	}

	[Tooltip("The blend that is used in cases where you haven't explicitly defined a blend between two Virtual Cameras")]
	public CinemachineBlendDefinition m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseInOut, 2f);

	[Tooltip("相机系统全局视角下切换注视点时的相机位移曲线")]
	public AnimationCurve m_GodTransitionCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Tooltip("The array containing explicitly defined blends between two Cameras state")]
	public CameraStateBlend[] m_CustomBlends;

	public static List<CameraMark> cameras => new List<CameraMark>();
}
