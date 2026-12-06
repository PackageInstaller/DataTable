using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class TimelineRenderCtrl : MonoBehaviour
{
	public UnityEngine.Rendering.Universal.ShadowResolution ShadowResolutionPC = UnityEngine.Rendering.Universal.ShadowResolution._4096;

	public UnityEngine.Rendering.Universal.ShadowResolution ShadowResolutionMB = UnityEngine.Rendering.Universal.ShadowResolution._2048;

	public float ShadowDistance = 2f;

	[Range(0f, 10f)]
	public float NormalBias = 1f;

	private UniversalRenderPipelineAsset APCKACAFNBB;

	private int DMGHOBMIBAH;

	private float BMENJKOONMP;

	private float HPDDHCLMMOF;

	private void OnDisable()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((sbyte)unchecked((nint)checked((nuint)/*Error near IL_0003: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void IDHCMIJIEIM()
	{
		APCKACAFNBB.mainLightShadowmapResolution = (int)ShadowResolutionPC;
		APCKACAFNBB.shadowNormalBias = HPDDHCLMMOF;
		APCKACAFNBB.shadowDistance = BMENJKOONMP;
	}

	private void OnEnable()
	{
		APCKACAFNBB = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
		if (!(APCKACAFNBB == null))
		{
			HPDDHCLMMOF = APCKACAFNBB.shadowNormalBias;
			BMENJKOONMP = APCKACAFNBB.shadowDistance;
			DMGHOBMIBAH = APCKACAFNBB.mainLightShadowmapResolution;
			IDHCMIJIEIM();
		}
	}

	private void OnDestroy()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((sbyte)unchecked((nint)checked((nuint)/*Error near IL_0003: Stack underflow*/))))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void PNCHBDLICHN()
	{
		if ((bool)APCKACAFNBB)
		{
			APCKACAFNBB.mainLightShadowmapResolution = DMGHOBMIBAH;
			APCKACAFNBB.shadowDistance = BMENJKOONMP;
			APCKACAFNBB.shadowNormalBias = HPDDHCLMMOF;
		}
	}
}
