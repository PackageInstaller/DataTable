using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildBattlePveDataContainer : IGuildBattlePveDataContainerBase
{
	void ClearUserInfo();

	int GetLevelGroupInfo(int p1);

	void UpdateLevelGroupId(int p1, int p2);
}
