using System;
using AK.Wwise;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

[Serializable]
public class SoundData
{
	public int hashId;

	public Vector3 position;

	public Vector3 forward;

	public Vector3 up;

	public string eventName;

	public AkMultiPositionType multiPositionType;

	public int areaHashId;

	public string levelName = "";

	public bool needObstruction;

	public float fadeTime = 0.5f;

	public LayerMask layerMask = 8388608;

	public float maxDistance = -1f;

	public float refreshInterval = 1f;

	public WwiseObstructionType obstructionType;
}
