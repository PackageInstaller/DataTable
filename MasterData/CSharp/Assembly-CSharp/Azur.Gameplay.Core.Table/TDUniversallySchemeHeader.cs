using System.Collections.Generic;

namespace Azur.Gameplay.Core.Table;

public class TDUniversallySchemeHeader
{
	public Dictionary<string, int> fieldTypeIndex = new Dictionary<string, int>();

	public FieldType[] fieldTypes;

	public string tableName;

	public int GetFieldTypeIndex(string fieldName)
	{
		if (fieldTypeIndex.ContainsKey(fieldName))
		{
			return fieldTypeIndex.get_Item(fieldName);
		}
		return 0;
	}
}
