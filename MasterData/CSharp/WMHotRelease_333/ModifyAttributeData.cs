public class ModifyAttributeData
{
	public AttributeType AttributeType;

	public AttributeType BaseType;

	public bool IsValue = true;

	public float ModifyValue;

	public bool UseOrigin = true;

	public ModifyAttributeData(string attributeStr)
	{
		string[] array = attributeStr.Split('_');
		AttributeType = (AttributeType)int.Parse(array[0]);
		ModifyValue = float.Parse(array[1]);
		IsValue = array[2] == "0";
		if (array.Length == 3)
		{
			BaseType = AttributeType;
		}
		else
		{
			BaseType = (AttributeType)int.Parse(array[3]);
		}
		if (array.Length == 5)
		{
			UseOrigin = int.Parse(array[4]) != 0;
		}
	}

	public ModifyAttributeData()
	{
	}
}
