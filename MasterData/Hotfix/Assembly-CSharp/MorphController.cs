using UnityEngine;

[DefaultExecutionOrder(9998)]
public class MorphController : MonoBehaviour
{
	public enum BFCDFMJAILK
	{
		X,
		Y,
		Z
	}

	private enum FGHMOAOOEGH
	{
		None,
		Left,
		Right,
		Both
	}

	public bool newModel;

	public SkinnedMeshRenderer face;

	public Transform eyeDummy;

	public Transform head;

	[Range(0.05f, 1f)]
	public float maxWeight = 0.5f;

	public bool invert;

	public bool EnableBlink;

	public float blinkInterval = 7f;

	public float blinkDuration = 0.5f;

	private float JHAPPEPODDK;

	private string[] LCLGPEIGIMA = new string[6] { "Eye_Left", "Eye_Right", "Eye_Up", "Eye_Down", "Eye_L_Close", "Eye_R_Close" };

	private string[] OBDKFOMNCGJ = new string[2] { "Eyes_Close_Down_Left", "Eyes_Close_Down_Right" };

	private string[] LPIBOAHKNBJ = new string[2] { "Eye_L_Wink", "Eye_R_Wink" };

	private string[] DNAALAPEMJP = new string[2] { "Eyes_Close_Up_Left", "Eyes_Close_Up_Right" };

	private int[] OCOKCAPPJDF = new int[6];

	private int[] NCKCMKCDHHE = new int[2];

	private int[] ECLHKLDIGHC = new int[2];

	private static readonly float HALDNNABNBA = 50f;

	private float DKADEGCABJF;

	private FGHMOAOOEGH OEOMEBAMOFC;

	private float? OPLIACNIJKO;

	private bool HLICBFKMHPF;

	private float LJCKMPKHOIK => OPLIACNIJKO ?? blinkDuration;

	private void EBJDHBIOKPE()
	{
		JHAPPEPODDK += Time.deltaTime;
		if (JHAPPEPODDK >= blinkInterval + LJCKMPKHOIK)
		{
			JHAPPEPODDK = 0f;
			OPLIACNIJKO = null;
			DKADEGCABJF = 0f;
			DKOBNBCMLAB();
			BFOGDJMAFOB();
		}
		else
		{
			DKADEGCABJF = 1f - Mathf.Clamp(Mathf.Abs(2f * (JHAPPEPODDK - 0.5f * LJCKMPKHOIK) / LJCKMPKHOIK), 0f, 1f);
			DKADEGCABJF = Mathf.Pow(DKADEGCABJF, 4f);
			DKOBNBCMLAB();
		}
	}

	private void BFOGDJMAFOB()
	{
		float blendShapeWeight = face.GetBlendShapeWeight(ECLHKLDIGHC[0]);
		float blendShapeWeight2 = face.GetBlendShapeWeight(ECLHKLDIGHC[1]);
		FGHMOAOOEGH fGHMOAOOEGH = ((blendShapeWeight >= HALDNNABNBA) ? FGHMOAOOEGH.Left : FGHMOAOOEGH.None);
		FGHMOAOOEGH fGHMOAOOEGH2 = ((blendShapeWeight2 >= HALDNNABNBA) ? FGHMOAOOEGH.Right : FGHMOAOOEGH.None);
		OEOMEBAMOFC = fGHMOAOOEGH | fGHMOAOOEGH2;
	}

	private void OnEnable()
	{
		HLICBFKMHPF = false;
	}

	private void Start()
	{
		if (face == null || head == null || eyeDummy == null)
		{
			Debug.LogError(name + ": MorphController没有配置renderer或transform", this);
		}
	}

	private void LateUpdate()
	{
		if (!(face != null) || !(head != null) || !(eyeDummy != null) || face.sharedMesh == null)
		{
			return;
		}
		if (!HLICBFKMHPF)
		{
			NPDMGKJOMDO();
			HLICBFKMHPF = true;
		}
		if (!newModel)
		{
			Vector3 up = eyeDummy.up;
			Vector3 forward = head.forward;
			float num = Vector3.Dot(up, forward) / maxWeight * 100f;
			if (num < 0f || (num >= 0f && invert))
			{
				face.SetBlendShapeWeight(OCOKCAPPJDF[0], Mathf.Abs(num));
				face.SetBlendShapeWeight(OCOKCAPPJDF[1], 0f);
			}
			else
			{
				face.SetBlendShapeWeight(OCOKCAPPJDF[0], 0f);
				face.SetBlendShapeWeight(OCOKCAPPJDF[1], Mathf.Abs(num));
			}
		}
		if (EnableBlink)
		{
			EBJDHBIOKPE();
		}
	}

	private void NPDMGKJOMDO()
	{
		if (IFONOONFFFM.DHJHGPKPPKI())
		{
			return;
		}
		if (face != null && (bool)face.sharedMesh)
		{
			if (newModel)
			{
				NCKCMKCDHHE[0] = face.sharedMesh.GetBlendShapeIndex(OBDKFOMNCGJ[0]);
				NCKCMKCDHHE[1] = face.sharedMesh.GetBlendShapeIndex(OBDKFOMNCGJ[1]);
				for (int i = 0; i < DNAALAPEMJP.Length; i++)
				{
					ECLHKLDIGHC[i] = face.sharedMesh.GetBlendShapeIndex(DNAALAPEMJP[i]);
				}
			}
			else
			{
				for (int j = 0; j < LCLGPEIGIMA.Length; j++)
				{
					OCOKCAPPJDF[j] = face.sharedMesh.GetBlendShapeIndex(LCLGPEIGIMA[j]);
				}
				NCKCMKCDHHE[0] = face.sharedMesh.GetBlendShapeIndex(LCLGPEIGIMA[4]);
				NCKCMKCDHHE[1] = face.sharedMesh.GetBlendShapeIndex(LCLGPEIGIMA[5]);
				for (int k = 0; k < LPIBOAHKNBJ.Length; k++)
				{
					ECLHKLDIGHC[k] = face.sharedMesh.GetBlendShapeIndex(LPIBOAHKNBJ[k]);
				}
			}
		}
		JHAPPEPODDK = Random.Range(0f, blinkInterval * 0.5f) + LJCKMPKHOIK;
	}

	private void DKOBNBCMLAB()
	{
		if (!IFONOONFFFM.DHJHGPKPPKI())
		{
			float blendShapeWeight = face.GetBlendShapeWeight(NCKCMKCDHHE[0]);
			float blendShapeWeight2 = face.GetBlendShapeWeight(NCKCMKCDHHE[1]);
			float blendShapeWeight3 = face.GetBlendShapeWeight(ECLHKLDIGHC[0]);
			float blendShapeWeight4 = face.GetBlendShapeWeight(ECLHKLDIGHC[1]);
			switch (OEOMEBAMOFC)
			{
			default:
				face.SetBlendShapeWeight(NCKCMKCDHHE[0], Mathf.Lerp(blendShapeWeight, 100f, DKADEGCABJF));
				face.SetBlendShapeWeight(NCKCMKCDHHE[1], Mathf.Lerp(blendShapeWeight2, 100f, DKADEGCABJF));
				break;
			case FGHMOAOOEGH.Left:
				face.SetBlendShapeWeight(ECLHKLDIGHC[1], Mathf.Lerp(blendShapeWeight4, 100f, DKADEGCABJF));
				break;
			case FGHMOAOOEGH.Right:
				face.SetBlendShapeWeight(ECLHKLDIGHC[0], Mathf.Lerp(blendShapeWeight3, 100f, DKADEGCABJF));
				break;
			case FGHMOAOOEGH.Both:
				break;
			}
		}
	}

	public void PFFOHOBMEAH(float MKLGCENPBKL)
	{
		OPLIACNIJKO = MKLGCENPBKL;
		JHAPPEPODDK = 0f;
		EnableBlink = true;
	}
}
