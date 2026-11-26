using System;
using UnityEngine;

namespace Lens.Framework.Core;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class ScriptGuidAttribute : PropertyAttribute
{
	public readonly string ScriptGuid;

	public ScriptGuidAttribute(string scriptGuid)
	{
		ScriptGuid = scriptGuid;
	}
}
