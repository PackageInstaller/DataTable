using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildBattlePveDataContainer : IGuildBattlePveDataContainerBase
{
	void ClearUserInfo();

	int GetLevelGroupInfo(int _1);

	void UpdateLevelGroupId(int _1, int _1);
}
