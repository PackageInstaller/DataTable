using CSnap.UIFramework;
using ProtoObject;
using UnityEngine;

namespace Model;

public class FriendUIData : IParameterData
{
	public FriendBaseInfo info;

	public Transform targetCast;

	public bool isInvited;

	public bool isJoined;

	public FriendUIData(FriendBaseInfo friendBaseInfo, Transform transform, bool isInvited = false, bool isJoined = false)
	{
		info = friendBaseInfo;
		targetCast = transform;
		this.isInvited = isInvited;
		this.isJoined = isJoined;
	}
}
