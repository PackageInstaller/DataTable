using System;

namespace HttpProto;

[Serializable]
public class ProtoData_BountyEvent
{
	public int pos;

	public int wantedId;

	public int grade;

	public int[] traits;
}
