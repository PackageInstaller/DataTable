using System;

namespace behaviac;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
public class TypeMetaInfoAttribute : Attribute
{
	private string displayName_;

	private string desc_;

	private ERefType refType_;

	public string DisplayName => displayName_;

	public string Description => desc_;

	public ERefType RefType => refType_;

	public TypeMetaInfoAttribute(string displayName, string description)
	{
		displayName_ = displayName;
		desc_ = description;
	}

	public TypeMetaInfoAttribute(string displayName, string description, ERefType refType)
	{
		displayName_ = displayName;
		desc_ = description;
		refType_ = refType;
	}

	public TypeMetaInfoAttribute()
	{
	}

	public TypeMetaInfoAttribute(ERefType refType)
	{
		refType_ = refType;
	}
}
