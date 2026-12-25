using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainNetTask : NetWorkTaskBase<FengShenTrainNetTask>
{
	private List<int> m_commandList;

	private int m_bufId;

	public FengShenTrainNetTask(List<int> p1, int p2)
	{
		m_commandList = p1;
		m_bufId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnFengShenTrainingAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnFengShenTrainingAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendFengShenTrainingReq(m_commandList, m_bufId);
	}

	protected void OnEquipSkillAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
