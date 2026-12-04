using System.Collections.Generic;

namespace CustomGamePlay;

public class PayloadPermanentStaticsDetail
{
	public float OpenTime;

	public int TotalOwnedCount;

	public float TotalOwnedTime;

	public float FirstCheckPointTime;

	public int OwnedCenterPointCount;

	public float MoveDisWhenEnterOverTime = -1f;

	public List<PayloadCompeteData> PayloadCompeteData = new List<PayloadCompeteData>();

	public List<PayloadOwnedChangeData> PayloadOwnedChangeData = new List<PayloadOwnedChangeData>();

	public PayloadPermanentStaticsDetail(float _openTime)
	{
		OpenTime = _openTime;
	}
}
