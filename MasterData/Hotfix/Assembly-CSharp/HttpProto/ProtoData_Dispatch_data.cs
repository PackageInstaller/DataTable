using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Dispatch_data
{
	public long recoverAt;

	public int ap;

	public int count;

	public ProtoData_Dispatch_team[] startingList;

	public ProtoData_Dispatch_team[] startingCharacterList;

	public ProtoData_Dispatch_entry[] dhList;

	public ProtoData_Dispatch_entry[] dhCharaList;

	public int[] charaList;
}
