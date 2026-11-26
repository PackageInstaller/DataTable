using System;
using MagicaCloth2;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaCloth2ColliderAsset : ScriptableObject
{
	[Header("基础配置")]
	public string nodeName;

	public int nodeHash;

	[Header("变换配置")]
	public Vector3 pos;

	public Quaternion qua;

	public int parentNameHash;

	[Header("通用参数")]
	public Vector3 center;

	public ColliderSymmetryMode symmetryMode;

	public int symmetryTargetHash;
}
