using System;
using AzurEngine.Streaming.Utils;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class PrefabInfo
{
	public ushort prefabNameIndex;

	public Vector3 position;

	public Vector3 eulerAngles;

	public Vector3 lossyScale;

	public Vector3 size;

	public Vector3 localSize;

	public Vector3 centerBias;

	public Vector3 cullingCenterBias;

	public int layer;

	public SceneBakingFlag.BakingFlag sceneBakingFlag;

	public int controlId;
}
