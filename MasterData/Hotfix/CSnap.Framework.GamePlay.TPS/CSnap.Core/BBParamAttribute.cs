using System;

namespace CSnap.Core;

public class BBParamAttribute : Attribute
{
	public string DisplayName = string.Empty;

	public BBParamAttribute(string displayName)
	{
		DisplayName = displayName;
	}
}
