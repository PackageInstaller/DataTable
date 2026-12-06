using CommonFrameWork;
using UI._3DModel.FacilityBarrack;
using UnityEngine;

public static class ONKGIFBGIGG
{
	public static GameObject DLMNIFLOHFI(GameObject NBMNFGMMBOH, string LJOKKHADJFE, Vector3 MKEMAJFGGCH)
	{
		if (NBMNFGMMBOH == null)
		{
			return null;
		}
		if (JGEJNDODHIP.FNGCCMMKDEK(LJOKKHADJFE))
		{
			return null;
		}
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.LLKJNCMEBJG(LJOKKHADJFE);
		if (gameObject == null)
		{
			return null;
		}
		ModelBonesGroup component = NBMNFGMMBOH.gameObject.GetComponent<ModelBonesGroup>();
		if (component != null)
		{
			Transform head = component.Head;
			gameObject.transform.parent = head;
			gameObject.transform.localPosition = MKEMAJFGGCH;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
		}
		return gameObject;
	}
}
