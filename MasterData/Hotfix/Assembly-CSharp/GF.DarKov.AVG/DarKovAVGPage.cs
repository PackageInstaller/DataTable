using System;
using System.Collections.Generic;

namespace GF.DarKov.AVG;

[Serializable]
public sealed class DarKovAVGPage
{
	public string pageId;

	public DarKovAVGDialogueLine dialogue;

	public List<DarKovAVGCommandData> commands = new List<DarKovAVGCommandData>();

	public List<string> nextPageIds = new List<string>();

	public DarKovAVGOptionData option;

	public string skipToPageId;
}
