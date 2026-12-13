using System;

namespace RotaryHeart.Lib.SerializableDictionary;

[AttributeUsage(AttributeTargets.Field)]
public class IDAttribute : Attribute
{
	private string _id;

	public string Id => _id;

	public IDAttribute(string _1)
	{
		_id = _1;
	}
}
