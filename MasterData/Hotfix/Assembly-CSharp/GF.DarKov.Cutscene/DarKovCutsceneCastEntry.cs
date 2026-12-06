using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov.Cutscene;

[Serializable]
public sealed class DarKovCutsceneCastEntry
{
	public int castId = 1;

	public string label = string.Empty;

	public INAFPMBCJEN layer;

	public BCJLKHJCCAL sceneEntityKind = BCJLKHJCCAL.Enemy;

	public BEFKJIADOIA pickKind = BEFKJIADOIA.ByTemplateId;

	public uint templateId;

	public string pickAnchorName = string.Empty;

	public EHMENGELHLJ actorSource;

	public uint sourceId;

	public uint weaponGunId;

	public string assetPath = string.Empty;

	public string modelCode = string.Empty;

	public string modelCategory = string.Empty;

	public MOGEFOFGBEF modelFamily;

	public string spawnAnchorName = string.Empty;

	public Vector3 spawnPosition;

	public float spawnYaw;

	public string weaponPath = string.Empty;

	public string weaponMountPath = string.Empty;

	public List<string> muzzlePaths = new List<string>();

	public string muzzleEffectPath = string.Empty;

	public string projectilePath = string.Empty;

	public string impactEffectPath = string.Empty;

	public string shotAudioPath = string.Empty;

	public LJEDEACNLEH Caps => MCJJAMEHMOC.CCCHNOOEEGB(layer, sceneEntityKind);

	public string ODICGPPKPKD()
	{
		string text = (string.IsNullOrEmpty(label) ? MCJJAMEHMOC.HBHHEPEMMGM(layer) : label);
		return castId + " - " + text;
	}

	public DarKovCutsceneCastData GIEEHAKHJHP()
	{
		return new DarKovCutsceneCastData
		{
			castId = castId,
			layer = (int)layer,
			label = label,
			sceneEntityKind = (int)sceneEntityKind,
			pickKind = (int)pickKind,
			templateId = templateId,
			pickAnchorName = pickAnchorName,
			assetPath = assetPath,
			modelCode = modelCode,
			modelCategory = modelCategory,
			modelFamily = (int)modelFamily,
			spawnAnchorName = spawnAnchorName,
			spawnPosition = DarKovCutsceneVec3.From(spawnPosition),
			spawnYaw = spawnYaw,
			weaponPath = weaponPath,
			weaponMountPath = weaponMountPath,
			muzzlePaths = new List<string>(muzzlePaths),
			muzzleEffectPath = muzzleEffectPath,
			projectilePath = projectilePath,
			impactEffectPath = impactEffectPath,
			shotAudioPath = shotAudioPath,
			actorSource = (int)actorSource,
			sourceId = sourceId,
			weaponGunId = weaponGunId
		};
	}
}
