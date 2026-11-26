using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchRightSelectInputAction : PlayerInputAction
{
	protected override void OnInputKey(bool isPress)
	{
		base.OnInputKey(isPress);
		OnPetCatchRightSelect(isPress);
	}

	private void OnPetCatchRightSelect(bool ispress)
	{
		m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
		AzurWorld.PetCatchManagerMgr.RightSelect();
		AzurWorld.PetCatchManagerMgr.PressPetCatch(1);
	}
}
