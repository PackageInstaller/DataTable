using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
[CreateAssetMenu(fileName = "template_profile", menuName = "ScriptableObject/暗区/Animancer/模板Profile")]
public sealed class DarkovAnimancerTemplateProfile : ScriptableObject
{
	public string templateVersion = "1.0.0";

	public string displayName;

	public string sourceCharacterName;

	[TextArea]
	public string description;

	public DarkovAnimancerClipBindingRules bindingRules;

	public string templateContentHash;

	public List<string> templateAssetPaths = new List<string>();

	public List<string> versionNotes = new List<string>();
}
