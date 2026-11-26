using System;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
[ConfigPrefix("BulletSkillConfig_")]
public class RailBulletConfig : RailConfigBase
{
	public int skillId;

	public Vector3 skillPosition;

	public Vector3 skillRotation;

	public RailBulletConfig()
	{
		Type = ERailConfigType.RailBulletSkill;
	}
}
