using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.UI;

public class PeakArenaAchieveTagSetReqNetTask : PeakArenaNetTaskBase<PeakArenaAchieveTagSetReqNetTask>
{
	public List<int> TagIds { get; private set; }

	public PeakArenaAchieveTagSetReqNetTask(List<int> _1)
	{
		TagIds = _1.Where((int num) => num > 0).ToList();
		while (TagIds.Count < 3)
		{
			TagIds.Add(0);
		}
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPeakArenaAchieveTagSetReq(TagIds);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaAchieveTagSetAck += PeakArenaAchieveTagSetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaAchieveTagSetAck -= PeakArenaAchieveTagSetAck;
	}

	private void PeakArenaAchieveTagSetAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
