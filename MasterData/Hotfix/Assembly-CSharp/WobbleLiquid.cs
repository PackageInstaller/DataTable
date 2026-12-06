using System;
using UnityEngine;

[ExecuteInEditMode]
public class WobbleLiquid : MonoBehaviour
{
	private Renderer OBLPNEONKKJ;

	private Vector3 GHLFMHJMFIE;

	private Vector3 JGHEBEKKDKP;

	private Vector3 GCAPDMGMCHO;

	private Vector3 DABCMFNLIAN;

	public float maxWobble = 0.17f;

	public float wobbleSpeed = 2f;

	public float recovery = 2f;

	private float PDOCJDLJBDP;

	private float JLLNFJJLEOP;

	private float FHGOCLBLEDJ;

	private float MLKKILCHFEJ;

	private float FJJOPOKODLK;

	private float EAHMBPNMNMH;

	private float EPKNIEABOCA;

	private float JHAPPEPODDK;

	private static readonly int KMLMNLIHOGO = Shader.PropertyToID("_WobbleStrength");

	private void OnEnable()
	{
		OBLPNEONKKJ = GetComponent<Renderer>();
		JHAPPEPODDK = 0f;
		PDOCJDLJBDP = 0f;
		JLLNFJJLEOP = 0f;
		FHGOCLBLEDJ = 0f;
		MLKKILCHFEJ = 0f;
		EAHMBPNMNMH = 0f;
		FJJOPOKODLK = 0f;
	}

	private void Update()
	{
		JHAPPEPODDK += Time.deltaTime;
		MLKKILCHFEJ = Mathf.Lerp(MLKKILCHFEJ, 0f, Time.deltaTime * recovery);
		FJJOPOKODLK = Mathf.Lerp(FJJOPOKODLK, 0f, Time.deltaTime * recovery);
		EAHMBPNMNMH = Mathf.Lerp(EAHMBPNMNMH, 0f, Time.deltaTime * recovery);
		EPKNIEABOCA = (float)Math.PI * 2f * wobbleSpeed;
		PDOCJDLJBDP = MLKKILCHFEJ * Mathf.Sin(EPKNIEABOCA * JHAPPEPODDK);
		JLLNFJJLEOP = FJJOPOKODLK * Mathf.Sin(EPKNIEABOCA * JHAPPEPODDK) * 0.1f;
		FHGOCLBLEDJ = EAHMBPNMNMH * Mathf.Sin(EPKNIEABOCA * JHAPPEPODDK);
		PDOCJDLJBDP = (float.IsNaN(PDOCJDLJBDP) ? 0f : PDOCJDLJBDP);
		JLLNFJJLEOP = (float.IsNaN(JLLNFJJLEOP) ? 0f : JLLNFJJLEOP);
		FHGOCLBLEDJ = (float.IsNaN(FHGOCLBLEDJ) ? 0f : FHGOCLBLEDJ);
		PDOCJDLJBDP = Mathf.Clamp(PDOCJDLJBDP, -100f, 100f);
		JLLNFJJLEOP = Mathf.Clamp(JLLNFJJLEOP, -100f, 100f);
		FHGOCLBLEDJ = Mathf.Clamp(FHGOCLBLEDJ, -100f, 100f);
		Material[] sharedMaterials = OBLPNEONKKJ.sharedMaterials;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			sharedMaterials[i].SetVector(value: new Vector4(PDOCJDLJBDP, JLLNFJJLEOP, FHGOCLBLEDJ), nameID: KMLMNLIHOGO);
		}
		Vector3 position = transform.position;
		JGHEBEKKDKP = (GHLFMHJMFIE - position) / Mathf.Max(Time.deltaTime, 1E-05f);
		Quaternion rotation = transform.rotation;
		DABCMFNLIAN = rotation.eulerAngles - GCAPDMGMCHO;
		MLKKILCHFEJ += Mathf.Clamp((JGHEBEKKDKP.x + DABCMFNLIAN.z * 0.2f) * maxWobble, 0f - maxWobble, maxWobble);
		FJJOPOKODLK += Mathf.Clamp((JGHEBEKKDKP.y + DABCMFNLIAN.y * 0.2f) * maxWobble, 0f - maxWobble, maxWobble);
		EAHMBPNMNMH += Mathf.Clamp((JGHEBEKKDKP.z + DABCMFNLIAN.x * 0.2f) * maxWobble, 0f - maxWobble, maxWobble);
		GHLFMHJMFIE = position;
		GCAPDMGMCHO = rotation.eulerAngles;
	}
}
