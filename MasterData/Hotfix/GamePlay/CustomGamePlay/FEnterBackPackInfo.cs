using System;

namespace CustomGamePlay;

[Serializable]
public struct FEnterBackPackInfo
{
	public uint targetEntityId;

	public int oldNum;

	public int newNum;

	public int itemID;

	public EEnterBackPackWay enterBackPackWay;
}
