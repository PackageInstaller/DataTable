using UnityEngine;

namespace AzurEngine.Streamix.Bake;

public enum Platform
{
	[InspectorName("通用 Common")]
	Common,
	[InspectorName("主机端 Standalone")]
	Standalone,
	[InspectorName("移动端 Mobile")]
	Mobile
}
