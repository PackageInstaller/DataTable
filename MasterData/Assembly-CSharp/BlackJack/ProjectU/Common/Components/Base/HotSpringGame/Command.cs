using System;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

[Serializable]
[JsonConverter(typeof(CommandJsonConverter))]
public abstract class Command
{
	public int FrameIndex;

	public abstract void _0024anE(GameInstance _1);

	public void _0024wwc(GameInstance _1)
	{
		_1._0024aWc(this);
	}
}
