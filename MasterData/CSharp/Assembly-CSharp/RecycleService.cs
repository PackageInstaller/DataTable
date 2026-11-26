using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.ProtoID;

public class RecycleService : BaseService, IServiceUpdate, IService
{
	private bool m_WaitingResponse;

	public float updateFrequency => 1f;

	public override void InitService()
	{
	}

	public void OnUpdate(float deltaTime)
	{
		if (!Macro.IsBattleSimulator && NetManager.GameConnectStatus == EGameConnectStatus.InGame && !m_WaitingResponse)
		{
			m_WaitingResponse = true;
			NetManager.SendMessage(CSProtoIDType.CSProtoRecycle, null, OnRecycle, isMask: false);
		}
	}

	public void ClearPauseData()
	{
	}

	private void OnRecycle(int code, object obj)
	{
		m_WaitingResponse = false;
	}
}
