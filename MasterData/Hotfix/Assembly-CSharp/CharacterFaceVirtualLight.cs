using DG.Tweening;
using UnityEngine;

[ExecuteAlways]
public class CharacterFaceVirtualLight : MonoBehaviour
{
	private static int IHMBFPECBCM = Shader.PropertyToID("_ShadowThresholdLightDirection");

	[Range(0f, 1f)]
	[Header("控制面部SDF阴影方向:  0:跟随场景主光, 1:跟随当前物体")]
	public float weight;

	private Vector3 JCNCMENDGDF = Vector3.zero;

	private static int FJANOCLFGKK = 0;

	private Tween NDBPEEFBILA;

	private void Update()
	{
		if (weight > 0f)
		{
			JCNCMENDGDF = -transform.forward;
			Shader.SetGlobalVector(IHMBFPECBCM, new Vector4(JCNCMENDGDF.x, JCNCMENDGDF.y, JCNCMENDGDF.z, weight));
		}
	}

	private static void HPEIPMIPLME()
	{
		if (FJANOCLFGKK <= 0)
		{
			Shader.SetGlobalVector(IHMBFPECBCM, Vector4.zero);
		}
	}

	private void OnDisable()
	{
		FJANOCLFGKK--;
		NDBPEEFBILA?.Kill();
		NDBPEEFBILA = DOVirtual.DelayedCall(Time.deltaTime, HPEIPMIPLME);
	}

	private void OnEnable()
	{
		FJANOCLFGKK++;
	}
}
