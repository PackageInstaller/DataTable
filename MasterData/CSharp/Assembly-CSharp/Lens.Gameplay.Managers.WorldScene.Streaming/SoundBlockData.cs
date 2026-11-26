using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

[Serializable]
public class SoundBlockData
{
	public int blockId;

	public List<int> soundHashList = new List<int>();

	public List<MultiSoundsGroupInfo> multiSoundGroupList = new List<MultiSoundsGroupInfo>();

	public List<int> regionAreaGuidList = new List<int>();

	public List<int> obstructionGuidList = new List<int>();

	public List<CurveMultiSoundInfo> curveMultiSoundInfoList = new List<CurveMultiSoundInfo>();
}
