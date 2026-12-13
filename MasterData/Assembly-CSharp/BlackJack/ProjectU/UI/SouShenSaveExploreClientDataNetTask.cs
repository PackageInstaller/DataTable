using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SouShenSaveExploreClientDataNetTask : NetWorkTaskBase<SouShenSaveExploreClientDataNetTask>
{
	private readonly int m_areaId;

	private readonly Vector3 m_position;

	private readonly long m_time;

	private readonly int m_placeId;

	public SouShenSaveExploreClientDataNetTask(int _1, Vector3 _1, long _1, int _1)
	{
		m_areaId = _1;
		m_position = _1;
		m_time = _1;
		m_placeId = _1;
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
