using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class WPSoundBakeData : ScriptableObject
{
	[Serializable]
	public class MultiSoundsGroupData
	{
		public int groupId;

		public List<SoundData> soundDataList = new List<SoundData>();
	}

	[Serializable]
	public class CellSoundEntry
	{
		public int CellIndex;

		public List<SoundData> soundDataList = new List<SoundData>();

		public List<SoundAreaData> soundAreaDataList = new List<SoundAreaData>();

		public List<MultiSoundsGroupData> multiSoundGroupList = new List<MultiSoundsGroupData>();
	}

	public int dataVersion;

	public List<CellSoundEntry> CellEntries = new List<CellSoundEntry>();
}
