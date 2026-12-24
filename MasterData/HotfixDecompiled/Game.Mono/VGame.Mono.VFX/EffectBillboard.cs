namespace VGame.Mono.VFX
{
	[ExecuteInEditMode]
	public class EffectBillboard : MonoBehaviour
	{
		public Camera cameraToLookAt;

		private void Start()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					cameraToLookAt = Camera.main;
					return;
				}
				if ((UnityEngine.Object)(cameraToLookAt) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void Update()
		{
						goto __obf_state_181_default;
			__obf_state_181_2:
				cameraToLookAt = Camera.current;
				goto IL_0051;
			__obf_state_181_default:
				if ((UnityEngine.Object)(cameraToLookAt) == (UnityEngine.Object)(null))
				{
					goto __obf_state_181_2;
				}
				goto IL_0051;
			__obf_state_181_1:
				{
					((Transform)(((UnityEngine.Component)(this)).transform)).LookAt(((((Transform)(((UnityEngine.Component)(this)).transform)).position) + ((((Transform)(((UnityEngine.Component)(cameraToLookAt)).transform)).rotation) * (Vector3.forward))), ((((Transform)(((UnityEngine.Component)(cameraToLookAt)).transform)).rotation) * (Vector3.up)));
					return;
				}
			IL_0051:
				goto __obf_state_181_1;


		}
	}
}
