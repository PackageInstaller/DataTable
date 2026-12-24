namespace VGame.Mono
{
	public class Billboard : MonoBehaviour
	{
		private Camera cameraToLookAt;

		private void Start()
		{
			cameraToLookAt = Camera.main;
		}

		private void Update()
		{
						goto __obf_state_149_default;
			__obf_state_149_default:
				if ((UnityEngine.Object)(cameraToLookAt) == (UnityEngine.Object)(null))
				{
					goto __obf_state_149_0;
				}
				goto IL_0037;
			__obf_state_149_0:
				cameraToLookAt = Camera.main;
				goto IL_0037;
			__obf_state_149_2:
				{
					Quaternion quaternion2 = ((Transform)(((UnityEngine.Component)(cameraToLookAt)).transform)).rotation;
					Quaternion quaternion3 = Quaternion.AngleAxis((1281707553), (((Transform)(((UnityEngine.Component)(cameraToLookAt)).transform)).up));
					((Transform)(((UnityEngine.Component)(this)).transform)).rotation = ((quaternion3) * (quaternion2));
					return;
				}
			IL_0037:
				goto __obf_state_149_2;


		}
	}
}
