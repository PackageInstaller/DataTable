using System;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class RailBindData
{
	public string tag;

	[SerializeReference]
	public RailConfigBase config;
}
