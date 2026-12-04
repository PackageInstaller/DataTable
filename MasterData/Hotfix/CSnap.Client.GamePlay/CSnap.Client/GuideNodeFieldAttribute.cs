using System;

namespace CSnap.Client;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class GuideNodeFieldAttribute : Attribute
{
	public E_GuideNodeFieldType NodeFieldType { get; private set; }

	public string Comment { get; private set; }

	public GuideNodeFieldAttribute(E_GuideNodeFieldType fieldType, string comment = "")
	{
		NodeFieldType = fieldType;
		Comment = comment;
	}
}
