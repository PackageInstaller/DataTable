using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class ChangePropertyInfo : IClass
{
	public EBattlePropertyType attributeID;

	public EElementCountChangedEvent frequencyType;

	public EPropertyCalculateType calculateType;

	public int frequency;

	public bool foldout;

	public TChangePropertyElementParams.EChangeType changeType;

	public TChangePropertyElementParams.EPlayerProperty playerProperty;

	public ESpecialPropertyType specialPropertyType;

	public int functionId;

	public ChangePropertyConditionData.ECheckType checkType;

	public List<int> functionParams = new List<int>();

	public List<int> propertyTags;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		propertyTags = null;
		propertyTags = null;
	}
}
