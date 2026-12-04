using System;

namespace IQIGame.Onigao.GamePlay;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class ListViewFieldAttribute : Attribute
{
	public bool isEditable { get; }

	public string displayName { get; }

	public ListViewFieldAttribute(bool isEditable, string displayName = " ")
	{
		this.isEditable = isEditable;
		this.displayName = displayName;
	}
}
