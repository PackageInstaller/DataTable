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

	public TypeMetaInfoAttribute(string _1, string _1)
	{
		_0024db = _1;
		_0024Db = _1;
	}

	public TypeMetaInfoAttribute(string _1, string _1, ERefType _1)
	{
		_0024db = _1;
		_0024Db = _1;
		_0024eb = _1;
	}

	public TypeMetaInfoAttribute()
	{
	}

	public TypeMetaInfoAttribute(ERefType _1)
	{
		_0024eb = _1;
	}
}
