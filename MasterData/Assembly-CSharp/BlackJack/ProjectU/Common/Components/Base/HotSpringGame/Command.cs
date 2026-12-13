using System;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

[Serializable]
[JsonConverter(typeof(CommandJsonConverter))]
public abstract class Command
{
	public int FrameIndex;

	public abstract void _0024JFE(GameInstance _1);

	public void _0024asc(GameInstance _1)
	{
		_1._0024esc(this);
	}
}
