using System;
using UnityEngine;

namespace Lens.Gameplay.Tools.CustomBoneEffect;

[Serializable]
public class BoneEffectDataDic
{
	public int boneNameHash;

	public string bonePath;

	public Vector3 effectPos;

	public Quaternion effectRotation;

	public Vector3 effectScale;

	public EffectPrefabItem effectPrefabItem;
}
