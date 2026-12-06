using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(MeshRenderer))]
public class GFSkySphereController : MonoBehaviour
{
	public Gradient HorizonCurve;

	public Gradient ZenithCurve;

	public Gradient CloudCurve;

	[Range(0f, 1f)]
	public float rotationSpd;

	[Range(0.1f, 1f)]
	public float SkySphereScale = 0.3f;

	public Light sunLight;

	private Transform ALGBPKPJJMJ;

	private Camera NKAPEHMHMDB;

	private Material GBHHJDCNCLH;

	private static float GGKGGDJEKEK = 4096f;

	private CameraClearFlags EFDDOICMLBO = CameraClearFlags.Nothing;

	private void OnEnable()
	{
		NKAPEHMHMDB = Camera.main;
		GBHHJDCNCLH = GetComponent<MeshRenderer>().sharedMaterial;
		NHIBEBNAJEG(ABGIDPCIHHI: true);
	}

	private void OnDisable()
	{
		NKAPEHMHMDB = null;
		GBHHJDCNCLH = null;
	}

	private void IKPGOGHDLEI()
	{
		if (!(NKAPEHMHMDB != null))
		{
			NKAPEHMHMDB = Camera.main;
		}
	}

	public float KODBICPPLJG(float IMBDBDFDNLH, float DJFPGHJPIFI, float CLJOEGFOCNC, float CJCNGAPOCLM, float KMNBGOLIOCI)
	{
		//IL_0003: Invalid comparison between Unknown and F4
		//IL_000d: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0005: Stack underflow*/ > (float)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)(double)(long)(ulong)/*Error near IL_0006: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ < (int)(short)/*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (short)/*Error near IL_0010: Stack underflow*/;
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void NHIBEBNAJEG(bool ABGIDPCIHHI)
	{
		if ((bool)NKAPEHMHMDB && (ABGIDPCIHHI || EFDDOICMLBO != NKAPEHMHMDB.clearFlags))
		{
			EFDDOICMLBO = CameraClearFlags.Nothing;
			NKAPEHMHMDB.clearFlags = EFDDOICMLBO;
		}
		transform.localScale = new Vector3(SkySphereScale, SkySphereScale, SkySphereScale);
		transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
	}

	private void Update()
	{
		IKPGOGHDLEI();
		NHIBEBNAJEG(ABGIDPCIHHI: false);
		if (sunLight != null)
		{
			if (ALGBPKPJJMJ == null)
			{
				ALGBPKPJJMJ = sunLight.transform;
			}
			ALGBPKPJJMJ.rotation *= Quaternion.Euler(rotationSpd, 0f, 0f);
			float x = (ALGBPKPJJMJ.rotation * Quaternion.Euler(360f, 0f, 0f)).eulerAngles.x;
			x = KODBICPPLJG(x, 0f, 360f, 1f, -1f);
			x = 1f / x;
			x = ((!(x > 0f)) ? (++x) : (--x));
			float time = x * 0.5f + 0.5f;
			GBHHJDCNCLH.SetColor("_HorizonColor", HorizonCurve.Evaluate(time));
			GBHHJDCNCLH.SetColor("_ZenithColor", ZenithCurve.Evaluate(time));
			GBHHJDCNCLH.SetColor("_CloudColor", CloudCurve.Evaluate(time));
			float num = Mathf.Abs(x);
			GBHHJDCNCLH.SetFloat("_HorizonFalloff", Mathf.Lerp(3f, 8f, num));
			GBHHJDCNCLH.SetFloat("_SunHeight", (x > 0f) ? 0f : num);
			GBHHJDCNCLH.SetFloat("_SunBrightnessData", (x > 0f) ? Mathf.Pow(1f, x) : 0f);
			GBHHJDCNCLH.SetFloat("_SunBrightnessData", (x > 0f) ? Mathf.Pow(1f, x) : 0f);
			GBHHJDCNCLH.SetFloat("_SkySphereRadius", GGKGGDJEKEK * SkySphereScale);
			Vector4 vector = -ALGBPKPJJMJ.localToWorldMatrix.GetColumn(2);
			Vector4 value = new Vector4(vector.x, vector.y, vector.z, 0f);
			GBHHJDCNCLH.SetVector("_MainLightPositionCustom", value);
			Vector4 value2 = sunLight.color.linear;
			value2 *= sunLight.intensity;
			value2.w = sunLight.intensity;
			GBHHJDCNCLH.SetVector("_MainLightColorCustom", value2);
		}
	}
}
