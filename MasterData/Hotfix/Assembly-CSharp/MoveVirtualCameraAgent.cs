using Cinemachine;
using CommonFrameWork;
using UnityEngine;

public class MoveVirtualCameraAgent : MonoBehaviour
{
	public CinemachineVirtualCamera virtualCamera;

	public Vector3 followOffset = new Vector3(0f, 0f, -2f);

	[SerializeField]
	private EOCOANEODEO follow;

	[SerializeField]
	private KLGKEIEMABD lookAt;

	public void MPCNKJNKGOL(Transform IIHEELDFDPK, Transform MELMNLFGGBP, float EGGEFINGMOK, Vector3 PFCMLPKMACJ, Vector3 HFPCHDIINFL, DINELOBDOGK GLPCOOFFMEM)
	{
		if (virtualCamera == null)
		{
			return;
		}
		switch (follow)
		{
		case EOCOANEODEO.kNone:
			virtualCamera.Follow = null;
			break;
		case EOCOANEODEO.kGodPerspective:
		{
			virtualCamera.Follow = null;
			Transform transform = virtualCamera.transform;
			transform.position = IIHEELDFDPK.position + PFCMLPKMACJ;
			transform.rotation = Singleton<INILNBIPACN>.Instance.IDIFDAKBCOE.transform.rotation;
			break;
		}
		case EOCOANEODEO.kHighGodPerspective:
		{
			virtualCamera.Follow = null;
			Transform transform4 = virtualCamera.transform;
			transform4.position = IIHEELDFDPK.position + HFPCHDIINFL;
			transform4.rotation = Singleton<INILNBIPACN>.Instance.IDIFDAKBCOE.transform.rotation;
			break;
		}
		case EOCOANEODEO.kLastCameraPos:
		{
			virtualCamera.Follow = null;
			Transform transform2 = virtualCamera.transform;
			Transform transform3 = Singleton<INILNBIPACN>.Instance.IDIFDAKBCOE.transform;
			transform2.position = transform3.position;
			transform2.rotation = transform3.rotation;
			break;
		}
		case EOCOANEODEO.kRoleCameraPoint:
			virtualCamera.Follow = IIHEELDFDPK;
			break;
		case EOCOANEODEO.kClimbStartPoint:
			if (GLPCOOFFMEM != null)
			{
				Vector3 localPosition = virtualCamera.transform.localPosition;
				base.transform.position = GLPCOOFFMEM.MNCIABAKJPP();
				base.transform.forward = GLPCOOFFMEM.PIKDJFKHMPO();
				virtualCamera.transform.localPosition = localPosition;
			}
			virtualCamera.Follow = null;
			break;
		}
		switch (lookAt)
		{
		case KLGKEIEMABD.kNone:
			virtualCamera.LookAt = null;
			break;
		case KLGKEIEMABD.kRoleCameraPoint:
			virtualCamera.LookAt = IIHEELDFDPK;
			break;
		case KLGKEIEMABD.kRoleChestPoint:
			virtualCamera.LookAt = MELMNLFGGBP;
			break;
		}
	}

	public void KNBGMMPIOMB()
	{
		if (!(virtualCamera == null))
		{
			virtualCamera.Follow = null;
			virtualCamera.LookAt = null;
		}
	}
}
