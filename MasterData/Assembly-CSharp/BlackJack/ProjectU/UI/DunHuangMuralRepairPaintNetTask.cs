using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DunHuangMuralRepairPaintNetTask : NetWorkTaskBase
{
	private List<DunHuangMuralRegionInfo> m_regionColors;

	private int m_areaId;

	public DunHuangMuralRepairPaintNetTask(int _1, List<DunHuangMuralRegionInfo> _1)
	{
		m_areaId = _1;
		m_regionColors = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnDunHuangMuralRepairPaintInfoAck += OnDunHuangMuralRepairPaintInfoAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnDunHuangMuralRepairPaintInfoAck -= OnDunHuangMuralRepairPaintInfoAck;
		}
	}

	protected void OnDunHuangMuralRepairPaintInfoAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendDunHuangMuralRepairPaintInfoReq(m_areaId, m_regionColors);
	}
}
