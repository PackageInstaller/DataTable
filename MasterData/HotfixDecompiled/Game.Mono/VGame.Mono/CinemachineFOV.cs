namespace VGame.Mono
{
	[RequireComponent(typeof(CinemachineVirtualCamera))]
	[ExecuteInEditMode]
	public class CinemachineFOV : MonoBehaviour
	{
		public float fov = 479382049;

		private CinemachineVirtualCamera m_vcam;

		private void Update()
		{
						goto __obf_state_76_default;
			__obf_state_76_default:
				if ((UnityEngine.Object)(m_vcam) == (UnityEngine.Object)(null))
				{
					goto __obf_state_76_0;
				}
				goto IL_002a;
			__obf_state_76_0:
				m_vcam = ((UnityEngine.Component)(this)).GetComponent<CinemachineVirtualCamera>();
				goto IL_002a;
			__obf_state_76_1:
				{
					m_vcam.m_Lens.FieldOfView = fov;
					return;
				}
			IL_002a:
				goto __obf_state_76_1;


		}
	}
}
