using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class PauseBlock : MonoBehaviour, IBlock
{
	void IBlock.Initialize()
	{
	}

	public void OnStart()
	{
		gameObject.SetActive(Macro.IsBattleSimulator);
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	public void OnReset()
	{
		gameObject.SetActive(value: false);
	}

	void IBlock.Dispose()
	{
	}

	public void OnExitButtonClicked()
	{
		ExternalManager.DispatchEvent(EExternalEventType.Close);
	}
}
