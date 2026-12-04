using CSnap.Client;
using UnityEngine;

public struct LobbyVFXGObjInfo
{
	public int vfxId;

	public GameObject gObj;

	public VFXBase vfxBase;

	public string subTag;

	public Vector3 startWorldPos;

	public Quaternion startWorldRot;

	public Transform parent;

	public void SetShow(bool bValue)
	{
		if (!(gObj == null))
		{
			if (parent == null)
			{
				parent = gObj.transform.parent;
			}
			if (bValue)
			{
				gObj.transform.SetParent(parent);
				gObj.SetActive(value: true);
				Play();
			}
			else
			{
				gObj.transform.SetParent(null);
				gObj.SetActive(value: false);
			}
		}
	}

	public void Play()
	{
		if (vfxBase != null)
		{
			vfxBase.ReplayVFX();
		}
	}
}
