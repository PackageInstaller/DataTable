using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class HeroHandler : AliveHandler
{
	public EventListHandler<bool, bool> onHeroSwitchHandler = new EventListHandler<bool, bool>();

	public EventListHandler<EntityHandle> onHeroGradeHandler = new EventListHandler<EntityHandle>();

	private EventListHandler<EntityHandle> onHeroExitHandler = new EventListHandler<EntityHandle>();

	public EventListHandler onHeroRebornWithModleHandle = new EventListHandler();

	public EventListHandler onStartPlayCaressAnimation = new EventListHandler();

	public EventListHandler<bool> onHeroAutoFightModeChange = new EventListHandler<bool>();

	public void BoardHeroExitHandler(EntityHandle heroEntity)
	{
		onHeroExitHandler?.Invoke(heroEntity);
	}

	public void AddOnHeroExitHandler(Action<EntityHandle> exitHandler)
	{
		onHeroExitHandler.Add(exitHandler);
	}

	public void RemoveOnHeroExitHandler(Action<EntityHandle> exitHandle)
	{
		onHeroExitHandler.Remove(exitHandle);
	}

	public void AddOnHeroSwitchHandler(Action<bool, bool> isSwitchEnter)
	{
		onHeroSwitchHandler.Add(isSwitchEnter);
	}

	public void BoardHeroGradeHandler(EntityHandle heroEntity)
	{
		onHeroGradeHandler?.Invoke(heroEntity);
	}

	public void AddOnHeroGradeHandler(Action<EntityHandle> handler)
	{
		onHeroGradeHandler.Add(handler);
	}

	public void RemoveOnHeroGradeHandler(Action<EntityHandle> handler)
	{
		onHeroGradeHandler.Remove(handler);
	}

	public override void OnReset()
	{
		base.OnReset();
		onHeroSwitchHandler.Clear();
		onHeroRebornWithModleHandle.Clear();
		onStartPlayCaressAnimation.Clear();
		onHeroExitHandler.Clear();
		onHeroGradeHandler.Clear();
		onHeroAutoFightModeChange.Clear();
	}
}
