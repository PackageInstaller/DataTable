using System;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

[Serializable]
[JsonConverter(typeof(CommandJsonConverter))]
public abstract class Command
{
	public int FrameIndex;

	public abstract void _0024RoE(GameInstance p1);

	public void _0024rxc(GameInstance p1)
	{
		p1._0024vxc(this);
	}
}
