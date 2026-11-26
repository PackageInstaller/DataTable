using System.Collections.Generic;
using System.Text;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DebugListRecorderData
{
	public List<DebugListRecorderInfos> Infos = new List<DebugListRecorderInfos>();

	public string GetString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DebugListRecorderInfos info in Infos)
		{
			stringBuilder.AppendLine($"{info.Frame} {info.Info}");
			if (!string.IsNullOrEmpty(info.Stack))
			{
				stringBuilder.AppendLine(info.Stack);
			}
		}
		return stringBuilder.ToString();
	}
}
