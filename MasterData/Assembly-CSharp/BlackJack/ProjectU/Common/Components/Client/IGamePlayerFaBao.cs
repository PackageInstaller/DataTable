using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerFaBao : IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase
{
	void _0024awd(int _1);

	void _0024Awd(int _1, int _1);

	void _0024bwd(int _1);

	void _0024Bwd(int _1, int _1);

	void _0024cwd(int _1, int _1);

	void _0024Cwd(int _1, int _1, int _1);

	void _0024dwd(int _1, int _1, int _1);

	void _0024Dwd(int _1, int _1, List<BagItem> _1, out Dictionary<int, int> _1, out int _1);

	void _0024Ewd(int _1, int _1);

	FaBaoFormationSetupActor _0024ewd(int _1);

	bool _0024fwd(BattleType _1, List<int> _1, out List<ConfigDataFaBaoAttachEnergyActivityInfo> _1, out int _1);

	void _0024Fwd(Dictionary<int, int> _1);

	int _0024gwd();

	IFaBaoActor _0024hwd(int _1, int _1);

	IFaBaoActor _0024Hwd(int _1, int _1, Dictionary<int, int> _1);
}
