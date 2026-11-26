using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("属性变更")]
public class TChangePropertyElementParams : TElementParams
{
	public enum EChangeType
	{
		BattleProperty,
		PlayerProperty,
		SpacialProperty
	}

	public enum EPlayerProperty
	{
		MaxSwitchEnergy,
		SwitchEnergyRecoverTime
	}

	[Label("改变属性类型")]
	public EChangeType changeType;

	[Label("要修改的属性")]
	public EBattlePropertyType attributeID = EBattlePropertyType.ATK;

	[Label("赋值方式")]
	public EPropertyCalculateType calculateType;

	[Label("生效计数方式")]
	public EElementCountChangedEvent frequencyType;

	[Label("生效次数")]
	public int frequency;

	[Label("要修改的属性")]
	public EPlayerProperty playerProperty;

	[Label("要修改的特殊属性")]
	public ESpecialPropertyType specialPropertyType;

	[Label("生效时间")]
	public int time;

	public bool activeInBigWorld;

	public ChangePropertyConditionData.ECheckType checkType;

	public List<int> defaultPropertyTags;

	public List<ChangePropertyConditionData> defaultConditions;

	public List<ChangePeopertyConditionArrayData> changePeopertyConditionArrayDatas;

	public override EElementType EElementType => EElementType.ChangePropertyElement;

	public override Type RuntimeType => typeof(ChangePropertyElement);
}
