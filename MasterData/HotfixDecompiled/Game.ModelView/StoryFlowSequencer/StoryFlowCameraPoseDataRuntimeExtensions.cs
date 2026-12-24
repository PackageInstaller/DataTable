namespace StoryFlowSequencer
{
	internal static class StoryFlowCameraPoseDataRuntimeExtensions
	{
		public unsafe static void ApplyTo(this StoryFlowCameraPoseData pose, CinemachineVirtualCamera virtualCamera)
		{
			Vector3 position = default;
			Quaternion quaternion = default;
						goto __obf_state_139_default;
			__obf_state_139_0:
				StoryFlowSceneManager.TryTransformByCurrentSceneAnchor((position), (quaternion), out *(Vector3*)((UIntPtr)(&position)), out *(Quaternion*)((UIntPtr)(&quaternion)));
				goto IL_004a;
			__obf_state_139_default:
				if ((UnityEngine.Object)(virtualCamera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_139_3;
			__obf_state_139_3:
				position = pose.position;
				quaternion = Quaternion.Euler((pose.eulerAngles));
				if (pose.space == (StoryFlowCameraPoseSpace)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_139_0;
				}
				goto IL_004a;
			__obf_state_139_1:
				{
					((Transform)(((UnityEngine.Component)(virtualCamera)).transform)).position = (position);
					((Transform)(((UnityEngine.Component)(virtualCamera)).transform)).rotation = (quaternion);
					LensSettings lens = virtualCamera.m_Lens;
					((LensSettings*)((nint)(&lens)))->Orthographic = ((pose.orthographic ? ((byte)1) : ((byte)0))) != 0;
					lens.FieldOfView = pose.fieldOfView;
					lens.OrthographicSize = pose.orthographicSize;
					lens.Dutch = pose.dutch;
					virtualCamera.m_Lens = lens;
					return;
				}
			IL_004a:
				goto __obf_state_139_1;


		}
	}
}
