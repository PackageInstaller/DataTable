using System;
using UnityEngine;

namespace Cinemachine;

[Serializable]
[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
public struct CinemachineBlendDefinition(CinemachineBlendDefinition.Style style, float time)
{
	[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
	public enum Style
	{
		Cut,
		EaseInOut,
		EaseIn,
		EaseOut,
		HardIn,
		HardOut,
		Linear,
		Custom
	}

	[Tooltip("Shape of the blend curve")]
	public Style m_Style = style;

	[Tooltip("Duration of the blend, in seconds")]
	public float m_Time = time;

	public AnimationCurve m_CustomCurve = null;

	private static AnimationCurve[] sStandardCurves;

	public AnimationCurve BlendCurve
	{
		get
		{
			if (m_Style == Style.Custom)
			{
				if (m_CustomCurve == null)
				{
					m_CustomCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
				}
				return m_CustomCurve;
			}
			if (sStandardCurves == null)
			{
				CreateStandardCurves();
			}
			return sStandardCurves[(int)m_Style];
		}
	}

	private void CreateStandardCurves()
	{
		sStandardCurves = new AnimationCurve[7];
		sStandardCurves[0] = null;
		sStandardCurves[1] = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		sStandardCurves[2] = AnimationCurve.Linear(0f, 0f, 1f, 1f);
		Keyframe[] keys = sStandardCurves[2].keys;
		keys[0].outTangent = 1.4f;
		keys[1].inTangent = 0f;
		sStandardCurves[2].keys = keys;
		sStandardCurves[3] = AnimationCurve.Linear(0f, 0f, 1f, 1f);
		keys = sStandardCurves[3].keys;
		keys[0].outTangent = 0f;
		keys[1].inTangent = 1.4f;
		sStandardCurves[3].keys = keys;
		sStandardCurves[4] = AnimationCurve.Linear(0f, 0f, 1f, 1f);
		keys = sStandardCurves[4].keys;
		keys[0].outTangent = 0f;
		keys[1].inTangent = 3f;
		sStandardCurves[4].keys = keys;
		sStandardCurves[5] = AnimationCurve.Linear(0f, 0f, 1f, 1f);
		keys = sStandardCurves[5].keys;
		keys[0].outTangent = 3f;
		keys[1].inTangent = 0f;
		sStandardCurves[5].keys = keys;
		sStandardCurves[6] = AnimationCurve.Linear(0f, 0f, 1f, 1f);
	}
}
