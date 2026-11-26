using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class SoundConfigData : ScriptableObject
{
	public int baseTileSize;

	public int dataVersion;

	public List<SoundBlockData> existsBlockList = new List<SoundBlockData>();

	public List<SoundData> soundDataList = new List<SoundData>();

	public List<SoundObstructionData> soundObstructionDataList = new List<SoundObstructionData>();

	public List<SoundAreaData> soundAreaDataList = new List<SoundAreaData>();
}
