using System;

namespace HttpProto;

[Serializable]
public class ProtoData_DailySign__info
{
	public long signAt;

	public int signCount;

	public long signExtraAt;

	public int signExtraDay;

	public int[] signExtraExpDayList;

	public int[] signExtraExpSignedDays;

	public int[] signOverlapDayList;

	public int signOverlapCurMaxDay;

	public int[] signRewardNew;
}
