using Cinemachine;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Playables;

public class BKIGLFCDGAG : PlayableBehaviour
{
	public bool ENOMFDAKMEP = true;

	public Vector3 HNLAGKMMKHI;

	public Color LFPLAOOIIHC = Color.white;

	public LightType CDAEABNNGCP = LightType.Directional;

	public float FNGDOILAODK = 1f;

	public LayerMask HCKPGECEOFK;

	private Light AKGFJPOGHIF;

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		AKGFJPOGHIF = AKGFJPOGHIF ?? new GameObject("Light_Cutscene_EnableLightClip").AddComponent<Light>();
		if (ENOMFDAKMEP)
		{
			ICinemachineCamera cinemachineCamera = Singleton<HAMNFKMOPPG>.Instance.CAHFFNMEBAL;
			if (cinemachineCamera != null)
			{
				AKGFJPOGHIF.transform.SetParent(cinemachineCamera.VirtualCameraGameObject.transform);
			}
		}
		AKGFJPOGHIF.transform.rotation = Quaternion.Euler(HNLAGKMMKHI);
		AKGFJPOGHIF.color = LFPLAOOIIHC;
		AKGFJPOGHIF.type = CDAEABNNGCP;
		AKGFJPOGHIF.cullingMask = HCKPGECEOFK.value;
		AKGFJPOGHIF.intensity = FNGDOILAODK;
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if ((bool)AKGFJPOGHIF)
		{
			float num = (float)GJIMKFDJNAL.GetTime();
			float num2 = (float)GJIMKFDJNAL.GetDuration();
			if (num >= num2)
			{
				Object.Destroy(AKGFJPOGHIF.gameObject);
				AKGFJPOGHIF = null;
			}
		}
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		base.OnPlayableDestroy(GJIMKFDJNAL);
		if (AKGFJPOGHIF != null)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(AKGFJPOGHIF.gameObject);
			}
			else
			{
				Object.DestroyImmediate(AKGFJPOGHIF.gameObject);
			}
			AKGFJPOGHIF = null;
		}
	}
}
