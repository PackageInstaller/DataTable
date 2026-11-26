using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;

namespace Azur.Gameplay.PlayerModule;

public class MyPlayerUnit : PlayerUnit
{
	public MainPlayerInteractProbe Probe { get; private set; }

	protected override void OnCreate(VarList varlist = null)
	{
		base.OnCreate(varlist);
		playerData = (MyPlayerData)varlist.GetObject(0);
		AddComponent<PlayerEntityComponent>();
		AddComponent<PlayerHUDComponent>();
		AddComponent<FormationComponent>();
		AddComponent<MountComponent>();
		AddComponent<HeroSwitchComponent>();
		AddComponent<KiBoTransformComponent>();
		AddComponent<ReviveComponent>();
		AzurWorld.positionMgr.BindMyPlayerUnit(this);
		StartAllComponent();
		Probe = new MainPlayerInteractProbe();
		Probe.Register();
	}

	protected override void OnDispose(VarList varlist = null)
	{
		AzurWorld.positionMgr.UnbindMyPlayerUnit();
		base.OnDispose(varlist);
		Probe.UnRegister();
		Probe = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		foreach (PlayerUnitComponent component in m_Components)
		{
			component.Update(deltaTime);
		}
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	protected override void OnWorldDispose()
	{
		foreach (PlayerUnitComponent component in m_Components)
		{
			component.WorldDispose();
		}
		playerData.ResetUnitData();
	}

	public bool Unregister3CEntityEvent(Action<EUIEventType, BaseEventArgs> func)
	{
		if (playerData.playerEntity == null || !playerData.playerEntity.IsValid())
		{
			return false;
		}
		playerData.playerEntity.GetEntity<PlayerEntity>()?.handler?.uiEventHandler?.Remove(func);
		return true;
	}

	public bool Register3CEntityEvent(Action<EUIEventType, BaseEventArgs> func)
	{
		if (playerData.playerEntity == null || !playerData.playerEntity.IsValid())
		{
			return false;
		}
		playerData.playerEntity.GetEntity<PlayerEntity>().handler.uiEventHandler.Add(func);
		return true;
	}

	public bool DispatchEventL2C(EL2CType type, BaseEventArgs args)
	{
		if (playerData.playerEntity == null || !playerData.playerEntity.IsValid())
		{
			return false;
		}
		playerData.playerEntity.GetEntity<PlayerEntity>().DispatchEventL2C(type, args);
		return true;
	}
}
