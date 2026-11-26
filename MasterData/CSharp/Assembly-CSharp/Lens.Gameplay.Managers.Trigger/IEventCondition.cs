namespace Lens.Gameplay.Managers.Trigger;

public interface IEventCondition
{
	bool Check(object eventDara, string cfgData);
}
