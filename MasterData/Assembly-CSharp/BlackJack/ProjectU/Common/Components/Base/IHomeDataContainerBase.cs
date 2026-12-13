using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IHomeDataContainerBase
{
	void _0024gue(HomeBuilding _1);

	IEnumerable<HomeBuilding> _0024Gue();

	HomeBuilding _0024hue(int _1);

	void _0024Hue(int _1, DateTime _1);

	void _0024iue(int _1);

	void _0024Iue(int _1);

	void _0024jue(int _1, int _1, bool _1);

	void _0024Jue(int _1);

	void _0024kue(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectInfo _1);

	void _0024Kue(HomeSceneCustsomizePosType _1);

	HomeSceneCustsomizeObjectInfo _0024lue(HomeSceneCustsomizePosType _1);

	IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024Lue();

	void _0024mue(HomeSceneCustsomizePosType _1, bool _1);

	void _0024Mue(int _1, int _1);

	MusicGameSongInfo _0024nue(int _1);

	List<int> _0024Nue();

	bool _0024oue(int _1);

	void _0024Oue(int _1);

	int _0024pue();

	List<int> _0024Pue();

	bool _0024que(int _1);

	bool _0024Que();

	void _0024rue(bool _1);

	HomeAutoData _0024Rue();

	void _0024sue(HomeAutoData _1);

	void _0024Sue(DateTime _1);

	void _0024tue(int _1);

	List<int> _0024Tue();
}
