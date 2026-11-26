using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class ChangeMaterialParamBehaviorData : SkillBehaviorData
{
	public enum ESkillChangeMatType
	{
		[InspectorName("换色")]
		ChangeColor,
		[InspectorName("渐隐渐现")]
		ChangeAlpha,
		[InspectorName("消融")]
		Disslove
	}

	public bool _isOpen;

	public string _configPath;

	public float _lerpTime;

	public ESkillChangeMatType _changeMatType;

	public override Type runtimeType => typeof(ChangeMaterialParamsBehavior);

	public override bool runOnRemote => true;
}
