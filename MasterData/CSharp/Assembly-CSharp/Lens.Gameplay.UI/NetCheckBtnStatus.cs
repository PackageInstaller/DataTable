using System;

namespace Lens.Gameplay.UI;

public struct NetCheckBtnStatus
{
	private string name;

	private ENetCheckState state;

	private Action clickCall;

	public string Name => name;

	public ENetCheckState State => state;

	public bool CanClick => state != ENetCheckState.Checking;

	public NetCheckBtnStatus(string name, ENetCheckState state, Action clickCall = null)
	{
		this.name = name;
		this.state = state;
		this.clickCall = clickCall;
	}

	public void Execute()
	{
		clickCall?.Invoke();
	}
}
