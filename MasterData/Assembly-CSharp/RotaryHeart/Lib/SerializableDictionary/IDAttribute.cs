using System;

namespace RotaryHeart.Lib.SerializableDictionary;

[AttributeUsage(AttributeTargets.Field)]
public class IDAttribute : Attribute
{
	private string _id;

	public string Id => _id;

	public IDAttribute(string p1)
	{
		_id = p1;
	}
}
