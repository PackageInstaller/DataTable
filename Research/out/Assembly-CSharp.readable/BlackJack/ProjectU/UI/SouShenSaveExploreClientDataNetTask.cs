using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SouShenSaveExploreClientDataNetTask : NetWorkTaskBase<SouShenSaveExploreClientDataNetTask>
{
	private readonly int m_areaId;

	private readonly Vector3 m_position;

	private readonly long m_time;

	private readonly int m_placeId;

	public SouShenSaveExploreClientDataNetTask(int p1, Vector3 p2, long p3, int p4)
	{
		m_areaId = p1;
		m_position = p2;
		m_time = p3;
		m_placeId = p4;
	}

	protected override bool StartNetWorking()
	{
		if (m_playerContext.SendSouShenSaveExploreClientDataReq(m_areaId, m_position.x, m_position.y, m_position.z, m_time, m_placeId))
		{
			Result = 0;
			OnTransactionComplete();
			return true;
		}
		return false;
	}
}
