using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompGMCmd : GuildCompGMCmdBase, IGuildCompGMCmd, IGuildCompGMCmdBase, IGuildCompBase, IGuildGMCmdBase, IGuildGMCmd
{
	public GuildCompGMCmd(IGuildCompOwner p1)
		: base(p1)
	{
	}
}
