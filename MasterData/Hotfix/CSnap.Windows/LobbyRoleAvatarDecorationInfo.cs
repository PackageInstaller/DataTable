using System.Collections.Generic;
using CSnap.Client;
using UnityEngine;

public struct LobbyRoleAvatarDecorationInfo
{
	public int id;

	public GameObject gObj;

	public string subTag;

	public int partId;

	public bool isSelfVFX;

	public List<LobbyVFXGObjInfo> listVFXInfo;

	public Transform parent;

	public Vector3 pos;

	public Vector3 rot;

	public Vector3 scale;

	private VFXBase _selfVFXBase;

	private TransformSocketMap _socketMap;

	public TransformSocketMap SocketMap
	{
		get
		{
			if (gObj != null && _socketMap == null)
			{
				_socketMap = gObj.GetComponent<TransformSocketMap>();
			}
			return _socketMap;
		}
	}

	public void PlayVFX()
	{
		if (isSelfVFX)
		{
			if (_selfVFXBase == null && gObj != null)
			{
				_selfVFXBase = gObj.GetComponent<VFXBase>();
			}
			if (_selfVFXBase != null)
			{
				_selfVFXBase.ReplayVFX();
			}
		}
		if (listVFXInfo == null)
		{
			return;
		}
		foreach (LobbyVFXGObjInfo item in listVFXInfo)
		{
			item.Play();
		}
	}
}
