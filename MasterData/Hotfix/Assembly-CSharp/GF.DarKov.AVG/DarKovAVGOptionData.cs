using System;
using System.Collections.Generic;

namespace GF.DarKov.AVG;

[Serializable]
public sealed class DarKovAVGOptionData
{
	public string mode;

	public string prompt;

	public List<DarKovAVGOptionItem> items = new List<DarKovAVGOptionItem>();
}
