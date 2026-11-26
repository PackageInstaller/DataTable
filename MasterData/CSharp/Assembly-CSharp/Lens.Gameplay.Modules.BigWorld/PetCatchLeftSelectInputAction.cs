using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchLeftSelectInputAction : PlayerInputAction
{
	protected override void OnInputKey(bool isPress)
	{
		base.OnInputKey(isPress);
		OnPetCatchLeftSelect(isPress);
	}

	private void OnPetCatchLeftSelect(bool ispress)
	{
		m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
		AzurWorld.PetCatchManagerMgr.LeftSelect();
		AzurWorld.PetCatchManagerMgr.PressPetCatch();
	}
}
