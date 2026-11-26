using System;
using UnityEngine;

namespace Lens.Framework.Tools;

[Serializable]
public class IgnoreNodeConfig
{
	[Tooltip("节点名匹配模式")]
	public ENodeNameMatchMode matchMode;

	[Tooltip("匹配字符串")]
	public string matchString = "";

	[Tooltip("是否启用此规则")]
	public bool enabled = true;

	[Tooltip("规则描述")]
	public string description = "";

	public IgnoreNodeConfig(string matchString, ENodeNameMatchMode mode = ENodeNameMatchMode.ExactMatch, string description = "")
	{
		this.matchString = matchString;
		matchMode = mode;
		this.description = description;
		enabled = true;
	}
}
