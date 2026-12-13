using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FoodBoxEnergyMoveNetTask : NetWorkTaskBase<FoodBoxEnergyMoveNetTask>
{
	public int Count { get; private set; }

	public FoodBoxEnergyMoveNetTask(int _1)
	{
		Count = _1;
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

	private void OnEnergyBoxMoveAck(int _1, int _1)
	{
		Result = _1;
		if (_1 != Count)
		{
			Debug.LogError("count != Count" + _1 + " " + Count);
			Count = _1;
		}
		OnTransactionComplete();
	}
}
