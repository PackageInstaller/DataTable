using System;

namespace Lens.Gameplay.Tools;

public class WrongDataFormatException : CsvException
{
	public WrongDataFormatException(string typeName, string fieldName, string fieldValue, int lineNbr, string fileName, Exception innerExc)
		: base(string.Format("Value \"{0}\" in line {1} has the wrong format for field or property \"{2}\" in type \"{3}\"." + CsvException.FileNameMessage(fileName), fieldValue, lineNbr, fieldName, typeName), innerExc)
	{
		Data.set_Item((object)"TypeName", (object)typeName);
		Data.set_Item((object)"LineNbr", (object)lineNbr);
		Data.set_Item((object)"FileName", (object)fileName);
		Data.set_Item((object)"FieldValue", (object)fieldValue);
		Data.set_Item((object)"FieldName", (object)fieldName);
	}
}
