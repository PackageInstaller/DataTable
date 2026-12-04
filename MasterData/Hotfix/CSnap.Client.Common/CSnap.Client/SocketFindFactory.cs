using UnityEngine;

namespace CSnap.Client;

public class SocketFindFactory
{
	protected TransformSocketMap m_TsSocketMap;

	protected uint OwnerEntityID;

	protected string AvatarAssetName;

	public SocketFindFactory(uint ownerEntityID, string avatarAssetName)
	{
		OwnerEntityID = ownerEntityID;
		AvatarAssetName = avatarAssetName;
	}

	public virtual void SetTransformSocketMap(TransformSocketMap map)
	{
		m_TsSocketMap = map;
	}

	public virtual Transform FindSocket(string socketName, bool hasChild = false, bool debugError = true)
	{
		if (m_TsSocketMap != null && m_TsSocketMap.m_SocketMap.TryGetValue(socketName, out var value))
		{
			return value;
		}
		return null;
	}
}
