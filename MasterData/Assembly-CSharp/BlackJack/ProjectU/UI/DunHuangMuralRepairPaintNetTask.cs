using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DunHuangMuralRepairPaintNetTask : NetWorkTaskBase
{
	private List<DunHuangMuralRegionInfo> m_regionColors;

	private int m_areaId;

	public DunHuangMuralRepairPaintNetTask(int p1, List<DunHuangMuralRegionInfo> p2)
	{
		m_areaId = p1;
		m_regionColors = p2;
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

	protected void OnDunHuangMuralRepairPaintInfoAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendDunHuangMuralRepairPaintInfoReq(m_areaId, m_regionColors);
	}
}
