using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildCompBattlePve : IGuildCompBattlePveBase, IGuildCompBase, IGuildBattlePveBase, IGuildBattlePve
{
	void UpdatePveLevelGroupId(int _1, int _1);
}
