using System.Collections.Generic;
using UnityEngine;

public class FixLookAtInitialPosition : MonoBehaviour
{
	public List<Transform> eyeTransforms = new List<Transform>();

	[Header("初始位置（脚本自动生成）")]
	public Vector3[] initialEyeLocalPos;

	public Vector3[] initialEyeLocalEuler;

	[Header("军营Idle姿势的位置朝向")]
	public Vector3 idleChestPos;

	public Vector3 idleChestForward;

	public Vector3 idleHeadPos;

	public Vector3 idleHeadForward;

	public Vector3[] idleLocalPosValue;

	public Quaternion[] idleLocalRotationValue;

	public void NFFADCEKPBL()
	{
		if (eyeTransforms == null || eyeTransforms == null)
		{
			return;
		}
		int count = eyeTransforms.Count;
		initialEyeLocalPos = new Vector3[count];
		initialEyeLocalEuler = new Vector3[count];
		for (int i = 0; i < count; i++)
		{
			Transform transform = eyeTransforms.get_Item(i);
			if (transform != null)
			{
				initialEyeLocalPos[i] = transform.localPosition;
				initialEyeLocalEuler[i] = transform.localEulerAngles;
			}
		}
	}

	public void DNNFENMODFO(GameObject FPGEFLMBLHH, string LOFOELMBDBM)
	{
	}

	private void Awake()
	{
	}

	public void FJOEMIAPOPG(GameObject FPGEFLMBLHH, string LOFOELMBDBM)
	{
	}

	public void OGOIAMHBJAI()
	{
		if (eyeTransforms == null)
		{
			return;
		}
		for (int i = 0; i < eyeTransforms.Count; i++)
		{
			Transform transform = eyeTransforms.get_Item(i);
			if (transform != null)
			{
				transform.transform.localPosition = initialEyeLocalPos[i];
				transform.transform.localEulerAngles = Vector3.zero;
			}
		}
	}

	public void EFHJKEHIPMM(float HKBKMKOIBMD)
	{
		if (eyeTransforms == null || idleLocalRotationValue == null || eyeTransforms.Count != idleLocalRotationValue.Length)
		{
			return;
		}
		for (int i = 0; i < eyeTransforms.Count; i++)
		{
			Transform transform = eyeTransforms.get_Item(i);
			if (transform != null)
			{
				transform.transform.localPosition = Vector3.Lerp(idleLocalPosValue[i], initialEyeLocalPos[i], HKBKMKOIBMD);
				transform.transform.localRotation = Quaternion.Slerp(idleLocalRotationValue[i], Quaternion.identity, HKBKMKOIBMD);
			}
		}
	}

	public void OBKDFNEDNFN()
	{
		eyeTransforms.Clear();
		Transform transform = base.transform.Find("root/Root_M/Spine1_M/Spine2_M/Chest_M/Neck_M/Head_M/Face_Base_Eye_L");
		if (transform != null)
		{
			eyeTransforms.Add(transform);
		}
		transform = base.transform.Find("root/Root_M/Spine1_M/Spine2_M/Chest_M/Neck_M/Head_M/Face_Base_Eye_L/Face_Eye_L");
		if (transform != null)
		{
			eyeTransforms.Add(transform);
		}
		transform = base.transform.Find("root/Root_M/Spine1_M/Spine2_M/Chest_M/Neck_M/Head_M/Face_Base_Eye_R");
		if (transform != null)
		{
			eyeTransforms.Add(transform);
		}
		transform = base.transform.Find("root/Root_M/Spine1_M/Spine2_M/Chest_M/Neck_M/Head_M/Face_Base_Eye_R/Face_Eye_R");
		if (transform != null)
		{
			eyeTransforms.Add(transform);
		}
		NFFADCEKPBL();
	}
}
