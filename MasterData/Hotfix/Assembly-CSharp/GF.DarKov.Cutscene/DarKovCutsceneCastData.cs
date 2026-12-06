using System;
using System.Collections.Generic;

namespace GF.DarKov.Cutscene;

[Serializable]
public sealed class DarKovCutsceneCastData
{
	public const int SceneEntityKindUnset = -1;

	public int castId;

	public int layer;

	public string label;

	public int sceneEntityKind = -1;

	public int pickKind;

	public uint templateId;

	public string pickAnchorName;

	public string assetPath;

	public string modelCode;

	public string modelCategory;

	public int modelFamily;

	public string spawnAnchorName;

	public DarKovCutsceneVec3 spawnPosition;

	public float spawnYaw;

	public string weaponPath;

	public string weaponMountPath;

	public List<string> muzzlePaths = new List<string>();

	public string muzzleEffectPath;

	public string projectilePath;

	public string impactEffectPath;

	public string shotAudioPath;

	public int actorSource;

	public uint sourceId;

	public uint weaponGunId;

	public bool HasSceneEntityKind => sceneEntityKind >= 0;

	public BCJLKHJCCAL ResolveSceneEntityKind()
	{
		if (!HasSceneEntityKind)
		{
			return BCJLKHJCCAL.Enemy;
		}
		return (BCJLKHJCCAL)sceneEntityKind;
	}
}
