namespace Lens.Gameplay.Modules.BigWorld;

public struct StateMoveRotateMode
{
	public MoveRotateModeBehaviorData.ECombineType combineType;

	public EFsmCharacterVelocityType velocityType;

	public EFsmRotationModeType rotationType;

	public ESettingType settingType;

	private static readonly StateMoveRotateMode m_default = new StateMoveRotateMode(ESettingType.None, MoveRotateModeBehaviorData.ECombineType.None, EFsmCharacterVelocityType.None, EFsmRotationModeType.None);

	public static StateMoveRotateMode Default => m_default;

	public StateMoveRotateMode(ESettingType settingType, MoveRotateModeBehaviorData.ECombineType combineType, EFsmCharacterVelocityType velocityType, EFsmRotationModeType rotationType)
	{
		this.settingType = settingType;
		this.combineType = combineType;
		this.velocityType = velocityType;
		this.rotationType = rotationType;
	}

	public StateMoveRotateMode(ESettingType settingType, MoveRotateModeBehaviorData.ECombineType combineType, EFsmCharacterVelocityType velocityType)
	{
		this.settingType = settingType;
		this.combineType = combineType;
		this.velocityType = velocityType;
		rotationType = EFsmRotationModeType.None;
	}

	public StateMoveRotateMode(ESettingType settingType, MoveRotateModeBehaviorData.ECombineType combineType, EFsmRotationModeType rotationType)
	{
		this.settingType = settingType;
		this.combineType = combineType;
		velocityType = EFsmCharacterVelocityType.None;
		this.rotationType = rotationType;
	}
}
