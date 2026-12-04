using System;

namespace IQIGame.Onigao.GamePlay;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class FileNameSelectorAttribute : Attribute
{
	public string directoryName { get; }

	public FileNameSelectorAttribute(string directoryName)
	{
		this.directoryName = directoryName;
	}
}
