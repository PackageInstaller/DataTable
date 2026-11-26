using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public struct SoundRuntime
{
	public int hashId;

	public VString eventId;

	public Vector3 position;

	public Vector3 forward;

	public Vector3 up;

	public byte multiPositionType;

	public byte obstructionType;

	public byte needObstruction;

	public byte padding;

	public float fadeTime;

	public float maxDistance;

	public float refreshInterval;

	public int areaHashId;

	public int layerMask;

	public int levelIndex;
}
