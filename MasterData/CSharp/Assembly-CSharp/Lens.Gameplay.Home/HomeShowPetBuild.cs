using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Home;

public class HomeShowPetBuild : BaseHomeBuild
{
	public bool IsShowPetVisible => !OnIsHadHideReason();

	public HomeShowPetBuild(uint groupType, uint blockId)
		: base(groupType, blockId)
	{
	}

	public override void OnSetHomeEntityVisible(bool visible, EEntityHideSource hideSource, bool immediately)
	{
		base.OnSetHomeEntityVisible(visible, hideSource, immediately);
		if (!isEditing && BuildEntityId > 0 && buildEntityHandle?.GetEntity<HomeObjectEntity>() != null)
		{
			AzurWorld.HomeMgr.ShowPetModule.OnGetShowPet(guid)?.OnSetHomeEntityVisible(visible, hideSource);
		}
	}
}
