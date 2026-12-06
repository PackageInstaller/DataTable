using System;
using System.Collections.Generic;

namespace GF.DarKov.AVG;

[Serializable]
public sealed class DarKovAVGScenario
{
	public string id;

	public bool pauseOriginalBgm;

	public string entryPageId;

	public List<DarKovAVGPage> pages = new List<DarKovAVGPage>();
}
