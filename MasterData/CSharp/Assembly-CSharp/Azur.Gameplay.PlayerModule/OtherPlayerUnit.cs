using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.PlayerModule;

public class OtherPlayerUnit : PlayerUnit
{
	protected override void OnCreate(VarList varlist = null)
	{
		base.OnCreate(varlist);
		playerData = (OtherPlayerData)varlist.GetObject(0);
		AddComponent<OtherPlayerEntityComponent>();
		AddComponent<PlayerHUDComponent>();
		AddComponent<OtherPlayerFormationComponent>();
		AddComponent<OtherPlayerMountComponent>();
		StartAllComponent();
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	internal override void CheckReadyForPlayLogic()
	{
		foreach (PlayerUnitComponent component in m_Components)
		{
			if (!component.isReadyForPlay)
			{
				return;
			}
		}
		AzurWorld.playerMgr.Dispatch(EPlayerEvent.EOnOtherPlayerReady, VarList.Get() < playerData.playerId);
	}

	public override bool IsReadyForPlayLogic()
	{
		foreach (PlayerUnitComponent component in m_Components)
		{
			if (!component.isReadyForPlay)
			{
				return false;
			}
		}
		return true;
	}
}
