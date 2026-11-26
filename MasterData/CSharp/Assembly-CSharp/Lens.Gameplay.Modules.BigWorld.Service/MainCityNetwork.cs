using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Gameplay.Modules.BigWorld.Core.Synchronizing;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class MainCityNetwork : BaseNetwork
{
	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChange);
	}

	private void OnMultiPlayerCityChange(EWorldEvent id, VarList data)
	{
		m_entity?.Transmit(ETransmitType.FreeAllElement, null);
		m_entity?.Transmit(ETransmitType.LoadInitialElements, null);
		m_entity?.Transmit(ETransmitType.ResetPassiveSkills, null);
	}

	public override void Dispose()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChange);
		base.Dispose();
	}
}
