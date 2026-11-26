using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BattleSettlementBlock : MonoBehaviour, IBlock, ITransmit
{
	public Transform victory;

	public Transform defeat;

	private bool isGameFinish;

	void IBlock.Initialize()
	{
		victory.gameObject.SetActive(value: false);
		defeat.gameObject.SetActive(value: false);
		gameObject.SetActive(value: false);
	}

	public void OnStart()
	{
		isGameFinish = false;
	}

	void IBlock.OnUpdate()
	{
		if (isGameFinish && Macro.isAutoTestBattle)
		{
			isGameFinish = false;
			ExitGame();
		}
	}

	void IBlock.MonoUpdate()
	{
	}

	public void OnReset()
	{
		victory.gameObject.SetActive(value: false);
		defeat.gameObject.SetActive(value: false);
		gameObject.SetActive(value: false);
	}

	void IBlock.Dispose()
	{
	}

	private void OnWin()
	{
		victory.gameObject.SetActive(value: true);
		defeat.gameObject.SetActive(value: false);
	}

	private void OnLose()
	{
		victory.gameObject.SetActive(value: false);
		defeat.gameObject.SetActive(value: true);
	}

	public void ExitGame()
	{
		ExternalManager.DispatchEvent(EExternalEventType.Exit);
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.OnBattleSettlementStart)
		{
			gameObject.SetActive(value: true);
			isGameFinish = true;
		}
	}
}
