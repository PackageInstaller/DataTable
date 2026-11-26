using System.Collections.Generic;
using UnityEngine;

namespace AzurEngine.Streamix.Archetype;

public sealed class ShaderOverrideSet
{
	public int SetId;

	public ShaderOverridePair[] Pairs;

	internal Dictionary<string, Shader> ResolvedTargetBySourceName;
}
