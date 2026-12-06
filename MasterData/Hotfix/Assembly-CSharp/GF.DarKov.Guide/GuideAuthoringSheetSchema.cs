using System;
using System.Collections.Generic;

namespace GF.DarKov.Guide;

[Serializable]
public sealed class GuideAuthoringSheetSchema
{
	public string sheetName;

	public List<GuideAuthoringColumn> columns = new List<GuideAuthoringColumn>();

	public GuideAuthoringColumn JICBBPKPFFC(string JJHIEGJDPCP)
	{
		for (int i = 0; i < columns.Count; i++)
		{
			if (columns.get_Item(i) != null && columns.get_Item(i).key == JJHIEGJDPCP)
			{
				return columns.get_Item(i);
			}
		}
		return null;
	}
}
