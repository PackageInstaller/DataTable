using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Tools.BattleConfig;

[AttributeUsage(AttributeTargets.Field)]
public class RenameAttribute : PropertyAttribute
{
	public string m_name;

	public RenameAttribute(string name)
	{
		m_name = name;
	}
}
