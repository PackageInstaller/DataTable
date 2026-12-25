using System;

namespace behaviac;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
public class TypeMetaInfoAttribute : Attribute
{
	private string _0024db;

	private string _0024Db;

	private ERefType _0024eb;

	public string DisplayName => _0024db;

	public string Description => _0024Db;

	public ERefType RefType => _0024eb;

	public TypeMetaInfoAttribute(string p1, string p2)
	{
		_0024db = p1;
		_0024Db = p2;
	}

	public TypeMetaInfoAttribute(string p1, string p2, ERefType p3)
	{
		_0024db = p1;
		_0024Db = p2;
		_0024eb = p3;
	}

	public TypeMetaInfoAttribute()
	{
	}

	public TypeMetaInfoAttribute(ERefType p1)
	{
		_0024eb = p1;
	}
}
