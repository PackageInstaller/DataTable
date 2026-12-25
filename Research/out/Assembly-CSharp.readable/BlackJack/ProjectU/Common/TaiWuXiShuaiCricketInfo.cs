using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class TaiWuXiShuaiCricketInfo
{
	public long CricketUid;

	public TaiWuXiShuaiCricketType CricketType;

	public int ColorId;

	public int PartId;

	public int SpecialId;

	public int Grade;

	public bool Identified;

	public DateTime GotTime;

	public int FromCatchNodeId;

	public int FromCatchPointId;
}
