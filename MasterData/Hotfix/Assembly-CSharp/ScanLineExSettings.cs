using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ScanLineExSettings : MonoBehaviour
{
	public Volume targetVolume;

	public ScanLineExMode mode;

	[Min(0f)]
	public float scanRange;

	[Min(0f)]
	public float maxScanRange = 20f;

	[ColorUsage(true, true)]
	public Color scanLineColor = Color.white;

	[Min(0.001f)]
	public float scanFadeExponent = 5f;

	[Min(0f)]
	public float groundLineTiling = 2f;

	[Range(0f, 1f)]
	public float groundLineFineness = 0.9f;

	[Range(0f, 1f)]
	public float groundLineSoftness = 0.05f;

	[ColorUsage(true, true)]
	public Color groundLineColor = Color.white;

	public Vector3 groundLineOffset = Vector3.zero;

	[Range(0f, 1f)]
	public float chromaticIntensity;

	[Min(0f)]
	public float radialScanLineWidth = 5f;

	private VolumeProfile LFLBMMCOMGH;

	private unsafe void OnDisable()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0006: Stack underflow*/ > *(float*)(sbyte)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private bool OOIJKDKFBND()
	{
		if (LFLBMMCOMGH == null)
		{
			if (targetVolume != null && targetVolume.profile != null)
			{
				LFLBMMCOMGH = targetVolume.profile;
				return true;
			}
			Volume[] array = Object.FindObjectsOfType<Volume>();
			foreach (Volume volume in array)
			{
				if (volume.isActiveAndEnabled && volume.isGlobal)
				{
					LFLBMMCOMGH = volume.profile;
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private void LateUpdate()
	{
		if (OOIJKDKFBND())
		{
			if (!LFLBMMCOMGH.TryGet<ScanLineEx>(out var component))
			{
				component = LFLBMMCOMGH.Add<ScanLineEx>();
			}
			component.active = true;
			component.mode.Override(mode);
			component.worldToScanLineExObjectMatrix.Override(transform.worldToLocalMatrix);
			component.scanRange.Override(scanRange);
			component.maxScanRange.Override(maxScanRange);
			component.scanLineColor.Override(scanLineColor);
			component.scanFadeExponent.Override(scanFadeExponent);
			component.groundLineSoftness.Override(groundLineSoftness);
			component.groundLineTiling.Override(groundLineTiling);
			component.groundLineFineness.Override(groundLineFineness);
			component.groundLineColor.Override(groundLineColor);
			component.groundLineOffset.Override(groundLineOffset);
			component.chromaticIntensity.Override(chromaticIntensity);
			component.radialScanLineWidth.Override(radialScanLineWidth);
		}
	}

	private unsafe void OnDestroy()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0006: Stack underflow*/ > *(float*)(sbyte)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BNMIMODLHDJ()
	{
		if (LFLBMMCOMGH != null && LFLBMMCOMGH.TryGet<ScanLineEx>(out var component))
		{
			component.scanRange.Override(0f);
			component.active = false;
		}
	}
}
