using Cinemachine;
using UnityEngine;

namespace Lens.Framework.Managers;

public struct BlendDefinitionCustom
{
	public CinemachineBlendDefinition.Style m_Style;

	public float m_Time;

	public AnimationCurve m_CustomCurve;

	public bool IsValid;

	public float BlendTime
	{
		get
		{
			if (m_Style != CinemachineBlendDefinition.Style.Cut)
			{
				return m_Time;
			}
			return 0f;
		}
	}
}
