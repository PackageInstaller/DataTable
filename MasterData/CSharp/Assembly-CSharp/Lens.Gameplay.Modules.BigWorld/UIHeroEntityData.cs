using Azur.Gameplay.PlayerModule;

namespace Lens.Gameplay.Modules.BigWorld;

public class UIHeroEntityData : AliveData
{
	public int unitId;

	public new long playerId;

	public AvatarData avatarData;

	public string modelPath;

	public int heroConfigId;

	public AnimatorControllerType animatorControllerType;

	public EUIEntityEntranceType entityEntranceType;

	public override void OnReset()
	{
		unitId = 0;
		playerId = 0L;
		avatarData = null;
		modelPath = null;
		animatorControllerType = AnimatorControllerType.CharacterPreviewerAnimationNameMap;
		entityEntranceType = EUIEntityEntranceType.None;
		heroConfigId = 0;
		base.OnReset();
	}
}
