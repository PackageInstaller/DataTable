using Cinemachine;
using UnityEngine;
using UnityEngine.Animations;

public class CameraSkillMoveHelper : MonoBehaviour
{
	[SerializeField]
	private CinemachineTargetGroup targetGroup;

	[SerializeField]
	private AimConstraint aimConstraint;

	[SerializeField]
	private PositionConstraint positionConstraint;

	public CameraSkillMoveHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void MPCNKJNKGOL(Transform NDAJIJLLPDN, Transform IEELGIJIDAL)
	{
		targetGroup.m_Targets[0].target = NDAJIJLLPDN;
		targetGroup.m_Targets[1].target = IEELGIJIDAL;
		positionConstraint.transform.position = NDAJIJLLPDN.position;
		positionConstraint.SetSource(0, new ConstraintSource
		{
			sourceTransform = NDAJIJLLPDN,
			weight = 1f
		});
		aimConstraint.transform.LookAt(IEELGIJIDAL, Vector3.up);
		aimConstraint.SetSource(0, new ConstraintSource
		{
			sourceTransform = IEELGIJIDAL,
			weight = 1f
		});
		targetGroup.AGDMHCHGDGN();
	}
}
