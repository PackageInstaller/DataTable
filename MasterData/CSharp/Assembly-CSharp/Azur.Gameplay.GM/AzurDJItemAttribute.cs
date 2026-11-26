using System;
using Azur.Gameplay.GM.AzurDJ;

namespace Azur.Gameplay.GM;

public class AzurDJItemAttribute : Attribute
{
	public string Name;

	public EAzurDJGroupType GroupType;

	public AzurDJItemAttribute(string name, EAzurDJGroupType groupType)
	{
		Name = name;
		GroupType = groupType;
	}
}
