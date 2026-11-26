using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

[Serializable]
public class SoundObstructionData
{
	public int hashId;

	public Vector3 position;

	public LayerMask layerMask;

	public string levelName = "";
}
