using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utage;

[Serializable]
public class AdvScenarioDataExported : ScriptableObject
{
	[SerializeField]
	private StringGridDictionary dictionary;

	public List<StringGridDictionaryKeyValue> List => dictionary.List;

	public void Clear()
	{
		dictionary.Clear();
	}

	public void ParseFromExcel(string sheetName, StringGrid grid)
	{
		dictionary.Add(sheetName, grid);
	}

	public AdvScenarioDataExported()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
