using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

[Serializable]
public class CurveMultiSoundInfo
{
	public int curveHash;

	public List<int> multiSoundHashList = new List<int>();

	public string levelName = "";
}
