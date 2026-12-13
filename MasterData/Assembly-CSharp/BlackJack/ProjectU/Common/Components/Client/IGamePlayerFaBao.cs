using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerFaBao : IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase
{
	void _0024wrd(int _1);

	void _0024Wrd(int _1, int _1);

	void _0024xrd(int _1);

	void _0024Xrd(int _1, int _1);

	void _0024yrd(int _1, int _1);

	void _0024Yrd(int _1, int _1, int _1);

	void _0024zrd(int _1, int _1, int _1);

	void _0024Zrd(int _1, int _1, List<BagItem> _1, out Dictionary<int, int> _1, out int _1);

	void _0024ARd(int _1, int _1);

	FaBaoFormationSetupActor _0024aRd(int _1);

	bool _0024bRd(BattleType _1, List<int> _1, out List<ConfigDataFaBaoAttachEnergyActivityInfo> _1, out int _1);

	void _0024BRd(Dictionary<int, int> _1);

	int _0024cRd();

	IFaBaoActor _0024dRd(int _1, int _1);

	IFaBaoActor _0024DRd(int _1, int _1, Dictionary<int, int> _1);
}
