using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FoodBoxEnergyMoveNetTask : NetWorkTaskBase<FoodBoxEnergyMoveNetTask>
{
	public int Count { get; private set; }

	public FoodBoxEnergyMoveNetTask(int p1)
	{
		Count = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnEnergyBoxMove += OnEnergyBoxMoveAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		GameStaticVar.playerContext.EventOnEnergyBoxMove -= OnEnergyBoxMoveAck;
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEnergyBoxMoveReq(Count);
	}

	private void OnEnergyBoxMoveAck(int p1, int p2)
	{
		Result = p1;
		if (p2 != Count)
		{
			Debug.LogError("count != Count" + p2 + " " + Count);
			Count = p2;
		}
		OnTransactionComplete();
	}
}
