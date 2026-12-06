using System;
using System.Collections.Generic;
using UnityEngine;

namespace DarkSpace;

[Serializable]
[CreateAssetMenu(menuName = "DarkZone/ScriptableObject/DzCameraMoveControlAsset")]
public class DzCameraMoveControlAsset : ScriptableObject
{
	public uint cameraMoveControlId;

	public string cameraMoveControlStr;

	[SerializeField]
	public List<DzCameraActionEvent> dzCameraActionEvent = new List<DzCameraActionEvent>();

	[SerializeField]
	private bool isNeedTargetTrigger;

	public GameObject view;

	private void CBBBKDJBCJM()
	{
		if ((bool)view)
		{
			CNDGKNIKACK cNDGKNIKACK = new CNDGKNIKACK(cameraMoveControlId, view.transform.position, Vector3.zero);
			if (cNDGKNIKACK.IHBMNLAGPCO)
			{
				cNDGKNIKACK.ECEMDEHOEKN(null);
			}
			cNDGKNIKACK.DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
		}
		else
		{
			new CNDGKNIKACK(cameraMoveControlId).DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
		}
	}
}
