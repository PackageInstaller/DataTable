using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Core.Table;

[Serializable]
public class MultiTableData
{
	public List<MultiTableConfData> confDataList;

	public List<string> GetFileList(string tableName)
	{
		if (confDataList == null)
		{
			return null;
		}
		foreach (MultiTableConfData confData in confDataList)
		{
			if (string.Equals(confData.tableName, tableName))
			{
				return confData.fileNameList;
			}
		}
		return null;
	}
}
