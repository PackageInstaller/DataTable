using System;
using System.Collections.Generic;

namespace Darkov.Common;

[Serializable]
public class DarkovInterestPointWaveConfig
{
	public string waveName;

	public List<uint> relatedIobjUids = new List<uint>();
}
