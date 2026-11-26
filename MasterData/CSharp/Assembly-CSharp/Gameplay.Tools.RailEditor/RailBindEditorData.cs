using System;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class RailBindEditorData
{
	public string tag;

	[SerializeReference]
	public RailConfigBase config;
}
