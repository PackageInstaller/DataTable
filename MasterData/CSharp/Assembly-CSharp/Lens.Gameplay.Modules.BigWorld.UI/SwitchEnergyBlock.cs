using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class SwitchEnergyBlock : MonoBehaviour, IBlock
{
	public EnergyPointComponent[] energyPoint;

	void IBlock.Initialize()
	{
	}

	public void OnStart()
	{
		_ = BattleConfigManager.Data.maximumSwitchEnergy;
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	public void OnReset()
	{
	}

	void IBlock.Dispose()
	{
	}
}
