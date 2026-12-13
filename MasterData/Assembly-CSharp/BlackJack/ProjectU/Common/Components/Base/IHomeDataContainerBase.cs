using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IHomeDataContainerBase
{
	void _0024aAE(HomeBuilding _1);

	IEnumerable<HomeBuilding> _0024AAE();

	HomeBuilding _0024bAE(int _1);

	void _0024BAE(int _1, DateTime _1);

	void _0024cAE(int _1);

	void _0024CAE(int _1);

	void _0024dAE(int _1, int _1, bool _1);

	void _0024DAE(int _1);

	void _0024eAE(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectInfo _1);

	void _0024EAE(HomeSceneCustsomizePosType _1);

	HomeSceneCustsomizeObjectInfo _0024fAE(HomeSceneCustsomizePosType _1);

	IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024FAE();

	void _0024gAE(HomeSceneCustsomizePosType _1, bool _1);

	void _0024GAE(int _1, int _1);

	MusicGameSongInfo _0024hAE(int _1);

	List<int> _0024HAE();

	bool _0024iAE(int _1);

	void _0024IAE(int _1);

	int _0024jAE();

	List<int> _0024JAE();

	bool _0024kAE(int _1);

	bool _0024KAE();

	void _0024lAE(bool _1);

	HomeAutoData _0024LAE();

	void _0024mAE(HomeAutoData _1);

	void _0024MAE(DateTime _1);

	void _0024nAE(int _1);

	List<int> _0024NAE();
}
