using System;
using System.Collections.Generic;
using UnityEngine;

namespace DayNightWeather;

[Serializable]
public class LightingSettings
{
	public Color ambientColor = new Color(0.45f, 0.45f, 0.45f, 1f);

	public List<AuxiliaryLightOverride> spotLightOverrides = new List<AuxiliaryLightOverride>();

	public List<AuxiliaryLightOverride> pointLightOverrides = new List<AuxiliaryLightOverride>();

	public List<DirectionalLightOverride> directionalLightOverrides = new List<DirectionalLightOverride>();

	public List<ReflectionProbeSettings> reflectionProbeOverrides = new List<ReflectionProbeSettings>();

	private static void EDKJFDCFDBE(List<ReflectionProbeSettings> JPFCMHEDDEJ, int CCFNJIAIHMB)
	{
		if (JPFCMHEDDEJ != null)
		{
			while (JPFCMHEDDEJ.Count < CCFNJIAIHMB)
			{
				JPFCMHEDDEJ.Add(new ReflectionProbeSettings());
			}
			while (JPFCMHEDDEJ.Count > CCFNJIAIHMB)
			{
				JPFCMHEDDEJ.RemoveAt(JPFCMHEDDEJ.Count - 1);
			}
		}
	}

	private static void CDCCKOELNCB(List<AuxiliaryLightOverride> JPFCMHEDDEJ, int CCFNJIAIHMB)
	{
		if (JPFCMHEDDEJ != null)
		{
			while (JPFCMHEDDEJ.Count < CCFNJIAIHMB)
			{
				JPFCMHEDDEJ.Add(new AuxiliaryLightOverride());
			}
			while (JPFCMHEDDEJ.Count > CCFNJIAIHMB)
			{
				JPFCMHEDDEJ.RemoveAt(JPFCMHEDDEJ.Count - 1);
			}
		}
	}

	public void KPIGNJEPNJN(int PFJKICMJHLE, int IEBKLELCPED, int JCJAKHHLHJP = 0, int INBCMGALCBC = 0)
	{
		if (spotLightOverrides == null)
		{
			spotLightOverrides = new List<AuxiliaryLightOverride>();
		}
		if (pointLightOverrides == null)
		{
			pointLightOverrides = new List<AuxiliaryLightOverride>();
		}
		if (directionalLightOverrides == null)
		{
			directionalLightOverrides = new List<DirectionalLightOverride>();
		}
		if (reflectionProbeOverrides == null)
		{
			reflectionProbeOverrides = new List<ReflectionProbeSettings>();
		}
		CDCCKOELNCB(spotLightOverrides, PFJKICMJHLE);
		CDCCKOELNCB(pointLightOverrides, IEBKLELCPED);
		PPNAHGKAILI(directionalLightOverrides, JCJAKHHLHJP);
		EDKJFDCFDBE(reflectionProbeOverrides, INBCMGALCBC);
	}

	private static void PPNAHGKAILI(List<DirectionalLightOverride> JPFCMHEDDEJ, int CCFNJIAIHMB)
	{
		if (JPFCMHEDDEJ != null)
		{
			while (JPFCMHEDDEJ.Count < CCFNJIAIHMB)
			{
				JPFCMHEDDEJ.Add(new DirectionalLightOverride());
			}
			while (JPFCMHEDDEJ.Count > CCFNJIAIHMB)
			{
				JPFCMHEDDEJ.RemoveAt(JPFCMHEDDEJ.Count - 1);
			}
		}
	}
}
