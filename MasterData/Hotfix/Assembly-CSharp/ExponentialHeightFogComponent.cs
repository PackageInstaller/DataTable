using UnityEngine;

[ExecuteInEditMode]
public class ExponentialHeightFogComponent : MonoBehaviour
{
	private struct JPDLLCNKCAF
	{
		public float EIDIBPDDAPG;

		public float KMFFGCOEGLN;

		public float KPLMHPCPBCP;
	}

	[Range(0f, 0.1f)]
	public float FogDensity = 0.02f;

	[Range(0.001f, 2.5f)]
	public float FogHeightFalloff = 0.2f;

	[Header("Second Fog data")]
	[Range(0f, 0.1f)]
	public float SecondFogDensity;

	[Range(0.001f, 2.5f)]
	public float SecondFogHeightFalloff = 0.2f;

	[Range(0f, 400f)]
	public float FogHeightOffset = 100f;

	[Space(10f)]
	public Color FogInScatteringColor = new Color(0.447f, 0.638f, 1f);

	[Range(0f, 1f)]
	public float FogMaxOpacity = 1f;

	[Range(0f, 300f)]
	public float FogStartDistance;

	[Range(0f, 100f)]
	public float FogCutoffDistance;

	private const int DPKHHAFPCFP = 2;

	private const float LFPDBOFCJKA = 65536f;

	private JPDLLCNKCAF[] IBCBEJDPFCB = new JPDLLCNKCAF[2];

	private float[] FOKFOAPGEDH = new float[2];

	private float FAICDFPAIFL;

	private static int LDEDDFHCNDH = Shader.PropertyToID("_ExponentialHeightFogParameters");

	private Vector4[] GCDBOIFCBFA = new Vector4[4];

	private void OnEnable()
	{
		FAICDFPAIFL = Camera.main.transform.position.y;
	}

	private void OnDisable()
	{
		FAICDFPAIFL = 0f;
	}

	private void Update()
	{
		IBCBEJDPFCB[0].EIDIBPDDAPG = transform.position.y;
		IBCBEJDPFCB[1].EIDIBPDDAPG = IBCBEJDPFCB[0].EIDIBPDDAPG + FogHeightOffset;
		IBCBEJDPFCB[0].KMFFGCOEGLN = FogDensity / 100f;
		IBCBEJDPFCB[0].KPLMHPCPBCP = FogHeightFalloff / 100f;
		IBCBEJDPFCB[1].KMFFGCOEGLN = SecondFogDensity / 100f;
		IBCBEJDPFCB[1].KPLMHPCPBCP = SecondFogHeightFalloff / 100f;
		float num = float.MaxValue;
		for (int i = 0; i < 2; i++)
		{
			if (IBCBEJDPFCB[i].KMFFGCOEGLN > 0f)
			{
				num = Mathf.Min(num, IBCBEJDPFCB[i].EIDIBPDDAPG);
			}
		}
		float num2 = Mathf.Min(FAICDFPAIFL, num);
		for (int j = 0; j < 2; j++)
		{
			float p = Mathf.Clamp((0f - IBCBEJDPFCB[j].KPLMHPCPBCP) * (num2 - IBCBEJDPFCB[j].EIDIBPDDAPG), -125f, 126f);
			FOKFOAPGEDH[j] = IBCBEJDPFCB[j].KMFFGCOEGLN * Mathf.Pow(2f, p);
		}
		GCDBOIFCBFA[0].x = FOKFOAPGEDH[0];
		GCDBOIFCBFA[0].y = IBCBEJDPFCB[0].KPLMHPCPBCP;
		GCDBOIFCBFA[0].z = num;
		GCDBOIFCBFA[0].w = FogStartDistance;
		GCDBOIFCBFA[1].x = FOKFOAPGEDH[1];
		GCDBOIFCBFA[1].y = IBCBEJDPFCB[1].KPLMHPCPBCP;
		GCDBOIFCBFA[1].z = IBCBEJDPFCB[1].KMFFGCOEGLN;
		GCDBOIFCBFA[1].w = IBCBEJDPFCB[1].EIDIBPDDAPG;
		GCDBOIFCBFA[2].x = IBCBEJDPFCB[0].KMFFGCOEGLN;
		GCDBOIFCBFA[2].y = IBCBEJDPFCB[0].EIDIBPDDAPG;
		GCDBOIFCBFA[2].z = 1f;
		GCDBOIFCBFA[2].w = FogCutoffDistance;
		GCDBOIFCBFA[3].x = FogInScatteringColor.r;
		GCDBOIFCBFA[3].y = FogInScatteringColor.g;
		GCDBOIFCBFA[3].z = FogInScatteringColor.b;
		GCDBOIFCBFA[3].w = 1f - FogMaxOpacity;
		Shader.SetGlobalVectorArray(LDEDDFHCNDH, GCDBOIFCBFA);
	}
}
