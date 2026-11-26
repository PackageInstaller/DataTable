using System;

namespace Lens.Framework.Managers;

public class QRetileRuntimeParam
{
	public string LevelName;

	public int RetileRange;

	public override string ToString()
	{
		return $"{LevelName}_{RetileRange}";
	}

	public bool IsEqualTo(QRetileRuntimeParam other)
	{
		if (LevelName.Equals(other.LevelName, StringComparison.OrdinalIgnoreCase))
		{
			return RetileRange == other.RetileRange;
		}
		return false;
	}
}
