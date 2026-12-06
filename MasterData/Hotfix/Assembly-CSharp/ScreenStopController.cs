using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Playables;

public class ScreenStopController : MonoBehaviour
{
	private PlayableDirector EOAJPFMPHOC;

	private bool KKDAHGMBGOF;

	private bool ONHBNMFGJFJ;

	private bool GDIPGGAFGHG = true;

	public Material m_Material;

	public float m_DelayTime;

	public float m_Alpha = 1f;

	private readonly int GCOFDPDMKBI = Shader.PropertyToID("_Alpha");

	[CompilerGenerated]
	private void ODPMFEPAPNO(object BPHHALPPCME)
	{
		//IL_0003: Invalid comparison between Unknown and F8
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ > (int)(byte)/*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void Update()
	{
		if (!GDIPGGAFGHG)
		{
			if (!ONHBNMFGJFJ && KKDAHGMBGOF)
			{
				transform.GetChild(0).gameObject.SetActive(value: true);
				ONHBNMFGJFJ = true;
			}
			else if (!KKDAHGMBGOF)
			{
				KKDAHGMBGOF = true;
			}
			else if (ONHBNMFGJFJ && KKDAHGMBGOF && m_Material != null)
			{
				m_Material.SetFloat(GCOFDPDMKBI, m_Alpha);
			}
		}
	}

	private void OnDestroy()
	{
		CustomGrabPassFeature.ReleaseTexture();
	}

	public void BEAKKCOFPEM()
	{
		GDIPGGAFGHG = false;
		HBKPINDODJO();
		EOAJPFMPHOC.Play();
		KKDAHGMBGOF = false;
		ONHBNMFGJFJ = false;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)EOAJPFMPHOC.duration, (object BPHHALPPCME) =>
		{
			//IL_0003: Invalid comparison between Unknown and F8
			//IL_0008: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ > (int)(byte)/*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		});
	}

	private void OnEnable()
	{
		Invoke("BEAKKCOFPEM", m_DelayTime);
	}

	private void Awake()
	{
		EOAJPFMPHOC = GetComponent<PlayableDirector>();
	}

	private void HBKPINDODJO()
	{
		CustomGrabPassFeature.GrabOneFrameEnable = true;
	}
}
