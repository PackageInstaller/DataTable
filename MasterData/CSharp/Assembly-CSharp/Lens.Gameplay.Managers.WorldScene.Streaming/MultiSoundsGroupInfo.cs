using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

[Serializable]
public class MultiSoundsGroupInfo
{
	public int rootBlockId;

	public List<int> multiSoundHashList = new List<int>();

	public string levelName = "";

	public int groupId;
}
