using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompMissionBase : IGamePlayerMissionBase, IGamePlayerComp
{
	event Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> EventOnMissionCompleted;

	bool _0024yhe(int _1);

	bool _0024Xhe(int _1);

	bool _0024uhe(int _1);

	bool _0024Uhe(int _1, out int _1, bool _1 = true);

	bool _0024vhe(int _1, out int _1);

	void _0024EHe(int _1);

	IEnumerable<ConfigDataMissionInfo> _0024Vhe();

	bool _0024whe(out int _1);

	void _0024Whe(MissionType _1, bool _1 = true);

	void _0024xhe(int _1, int _1, string _1);

	void _0024dHe(ILBGamePlayerProcessingMissionBase _1);

	void _0024DHe(ILBGamePlayerProcessingMissionBase _1, int _1);

	void _0024eHe(ILBGamePlayerProcessingMissionBase _1);

	bool _0024cHe(int _1, out int _1);

	bool _0024CHe(out int _1);

	void _0024bHe(int _1, int _1);

	void _0024BHe();

	void _0024Yhe(int _1);
}
