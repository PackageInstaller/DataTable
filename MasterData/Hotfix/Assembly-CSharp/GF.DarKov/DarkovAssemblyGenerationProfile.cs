using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
[CreateAssetMenu(fileName = "assembly_generation_profile", menuName = "ScriptableObject/暗区/角色装配/生成记录")]
public sealed class DarkovAssemblyGenerationProfile : ScriptableObject
{
	public string targetCharacterName;

	public string templateProfilePath;

	public string templateDirectory;

	public string templateVersion;

	public string templateContentHash;

	public string npcMappingGuid;

	public string npcSourceFingerprint;

	public string generatedAtUtc;

	public List<string> outputAssetPaths = new List<string>();
}
