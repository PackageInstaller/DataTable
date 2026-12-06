using System;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Physics;

[Serializable]
public struct CubismPhysicsInput
{
	public delegate void NIJNGOPLKPA(ref Vector2 DLJKBPBMHHE, ref float FNGFBFHOLFA, CubismParameter OHONBAIHFMB, CubismPhysicsNormalization MLLPMAFAOFE, float HKBKMKOIBMD);

	[SerializeField]
	public string SourceId;

	[SerializeField]
	public Vector2 ScaleOfTranslation;

	[SerializeField]
	public float AngleScale;

	[SerializeField]
	public float Weight;

	[SerializeField]
	public KDDGLLOLLKL SourceComponent;

	[SerializeField]
	public bool IsInverted;

	[NonSerialized]
	public CubismParameter Source;

	[NonSerialized]
	public NIJNGOPLKPA GetNormalizedParameterValue;

	private void BOGALDMNAEC(ref Vector2 DLJKBPBMHHE, ref float FNGFBFHOLFA, CubismParameter OHONBAIHFMB, CubismPhysicsNormalization MLLPMAFAOFE, float HKBKMKOIBMD)
	{
		DLJKBPBMHHE.x += LCGDDKBOHAP.BDOIKGFFFLP(OHONBAIHFMB, MLLPMAFAOFE.Position.Minimum, MLLPMAFAOFE.Position.Maximum, MLLPMAFAOFE.Position.Default, IsInverted) * HKBKMKOIBMD;
	}

	public void DEKFODDGEBL()
	{
		switch (SourceComponent)
		{
		case KDDGLLOLLKL.X:
			GetNormalizedParameterValue = BOGALDMNAEC;
			break;
		case KDDGLLOLLKL.Y:
			GetNormalizedParameterValue = MGBOAMAOKEG;
			break;
		case KDDGLLOLLKL.Angle:
			GetNormalizedParameterValue = ILIGINOPPAM;
			break;
		}
	}

	private void MGBOAMAOKEG(ref Vector2 DLJKBPBMHHE, ref float FNGFBFHOLFA, CubismParameter OHONBAIHFMB, CubismPhysicsNormalization MLLPMAFAOFE, float HKBKMKOIBMD)
	{
		DLJKBPBMHHE.y += LCGDDKBOHAP.BDOIKGFFFLP(OHONBAIHFMB, MLLPMAFAOFE.Position.Minimum, MLLPMAFAOFE.Position.Maximum, MLLPMAFAOFE.Position.Default, IsInverted) * HKBKMKOIBMD;
	}

	private void ILIGINOPPAM(ref Vector2 DLJKBPBMHHE, ref float FNGFBFHOLFA, CubismParameter OHONBAIHFMB, CubismPhysicsNormalization MLLPMAFAOFE, float HKBKMKOIBMD)
	{
		FNGFBFHOLFA += LCGDDKBOHAP.BDOIKGFFFLP(OHONBAIHFMB, MLLPMAFAOFE.Angle.Minimum, MLLPMAFAOFE.Angle.Maximum, MLLPMAFAOFE.Angle.Default, IsInverted) * HKBKMKOIBMD;
	}
}
