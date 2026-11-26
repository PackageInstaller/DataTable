namespace Lens.Gameplay.Tools;

public class TooManyDataFieldsException : CsvException
{
	public TooManyDataFieldsException(string typeName, int lineNbr, string fileName)
		: base(string.Format("Line {0} has more fields then are available in type \"{1}\"." + CsvException.FileNameMessage(fileName), lineNbr, typeName))
	{
		Data.set_Item((object)"TypeName", (object)typeName);
		Data.set_Item((object)"LineNbr", (object)lineNbr);
		Data.set_Item((object)"FileName", (object)fileName);
	}
}
