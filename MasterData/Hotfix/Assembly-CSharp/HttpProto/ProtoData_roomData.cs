using System;

namespace HttpProto;

[Serializable]
public class ProtoData_roomData
{
	public long sceneId;

	public int[] users;

	public int[] _users => users ?? new int[0];
}
