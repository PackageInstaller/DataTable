using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public sealed class DNAEvaluationGraphPresetLibrary : ScriptableObject
{
	[SerializeField]
	private List<DNAEvaluationGraph> _customGraphPresets = new List<DNAEvaluationGraph>();

	[SerializeField]
	private List<string> _customGraphTooltips = new List<string>();

	public static List<DNAEvaluationGraph> DefaultGraphPresets => new List<DNAEvaluationGraph>(DNAEvaluationGraph.Defaults.Keys);

	public static List<string> DefaultGraphTooltips => new List<string>(DNAEvaluationGraph.Defaults.Values);

	public List<DNAEvaluationGraph> CustomGraphPresets => _customGraphPresets;

	public List<string> CustomGraphTooltips => _customGraphTooltips;
}
