namespace Lens.Gameplay.Modules.BigWorld;

public interface ITransmit
{
	void OnTransmit(ETransmitType type, ITransmitArgs args);
}
