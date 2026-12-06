using System;
using System.Collections.Generic;

namespace GF.DarKov.Guide;

[Serializable]
public sealed class GuideAuthoringSheet
{
	public string sheetName;

	public List<GuideAuthoringRow> rows = new List<GuideAuthoringRow>();
}
