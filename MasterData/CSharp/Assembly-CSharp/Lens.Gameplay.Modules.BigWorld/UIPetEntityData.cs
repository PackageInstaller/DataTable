namespace Lens.Gameplay.Modules.BigWorld;

public class UIPetEntityData : AliveData
{
	public int unitId;

	public int petConfigId;

	public string modelPath;

	public int specialParam;

	public bool flashParam;

	public bool deferPreviewDisplay;

	public int skinId;

	public int starColorId;

	public AnimatorControllerType animatorControllerType;

	public EUIEntityEntranceType entityEntranceType;

	public override void OnReset()
	{
		unitId = 0;
		petConfigId = 0;
		modelPath = null;
		specialParam = 0;
		flashParam = false;
		deferPreviewDisplay = false;
		skinId = 0;
		starColorId = 0;
		animatorControllerType = AnimatorControllerType.CharacterPreviewerAnimationNameMap;
		entityEntranceType = EUIEntityEntranceType.None;
		base.OnReset();
	}
}
