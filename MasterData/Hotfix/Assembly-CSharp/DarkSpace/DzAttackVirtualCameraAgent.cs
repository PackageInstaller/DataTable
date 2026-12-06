using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace DarkSpace;

public class DzAttackVirtualCameraAgent : MonoBehaviour
{
	public CinemachineVirtualCamera virtualCamera;

	public CinemachineTargetGroup cinemachineTargetGroup;

	[SerializeField]
	private LKCOAENEHMG follow;

	[SerializeField]
	private OINNOLDGECF lookAt;

	[SerializeField]
	private OINNOLDGECF[] targetGroup = new OINNOLDGECF[0];

	private Transform[] JGOHFGILPLF;

	private Transform[] OKMCDLGDDLM;

	private Dictionary<OINNOLDGECF, Transform> GLMBDFKPCNB = new Dictionary<OINNOLDGECF, Transform>();

	private bool OKGDKJKGKPE()
	{
		return cinemachineTargetGroup != null;
	}

	public void MPCNKJNKGOL(Transform NDAJIJLLPDN, Transform IEELGIJIDAL, float EGGEFINGMOK)
	{
		if (virtualCamera == null)
		{
			return;
		}
		GLMBDFKPCNB.Clear();
		GLMBDFKPCNB.Add(OINNOLDGECF.kNone, null);
		GLMBDFKPCNB.Add(OINNOLDGECF.kAttacker, NDAJIJLLPDN);
		GLMBDFKPCNB.Add(OINNOLDGECF.kTargetPoint, IEELGIJIDAL);
		switch (follow)
		{
		case LKCOAENEHMG.kNone:
			virtualCamera.Follow = null;
			break;
		case LKCOAENEHMG.kAttacker:
			virtualCamera.Follow = NDAJIJLLPDN;
			break;
		case LKCOAENEHMG.kTargetPoint:
			virtualCamera.Follow = IEELGIJIDAL;
			break;
		}
		if (cinemachineTargetGroup == null)
		{
			virtualCamera.LookAt = GLMBDFKPCNB.get_Item(lookAt);
			return;
		}
		int num = 0;
		for (int i = 0; i < targetGroup.Length; i++)
		{
			cinemachineTargetGroup.m_Targets[num++].target = GLMBDFKPCNB.get_Item(targetGroup[i]);
		}
		virtualCamera.LookAt = cinemachineTargetGroup.transform;
		Vector3 eulerAngles = cinemachineTargetGroup.transform.rotation.eulerAngles;
		eulerAngles.y = EGGEFINGMOK;
		cinemachineTargetGroup.transform.rotation = Quaternion.Euler(eulerAngles);
		cinemachineTargetGroup.AGDMHCHGDGN();
	}

	private bool AAIJIKKFPFF()
	{
		return cinemachineTargetGroup == null;
	}
}
