using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IHomeDataContainerBase
{
	void _0024pBE(HomeBuilding p1);

	IEnumerable<HomeBuilding> _0024PBE();

	HomeBuilding _0024qBE(int p1);

	void _0024QBE(int p1, DateTime p2);

	void _0024rBE(int p1);

	void _0024RBE(int p1);

	void _0024sBE(int p1, int p2, bool p3);

	void _0024SBE(int p1);

	void _0024tBE(HomeSceneCustsomizePosType p1, HomeSceneCustsomizeObjectInfo p2);

	void _0024TBE(HomeSceneCustsomizePosType p1);

	HomeSceneCustsomizeObjectInfo _0024uBE(HomeSceneCustsomizePosType p1);

	IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024UBE();

	void _0024vBE(HomeSceneCustsomizePosType p1, bool p2);

	void _0024VBE(int p1, int p2);

	MusicGameSongInfo _0024wBE(int p1);

	List<int> _0024WBE();

	bool _0024xBE(int p1);

	void _0024XBE(int p1);

	int _0024yBE();

	List<int> _0024YBE();

	bool _0024zBE(int p1);

	bool _0024ZBE();

	void _0024acE(bool p1);

	HomeAutoData _0024AcE();

	void _0024bcE(HomeAutoData p1);

	void _0024BcE(DateTime p1);

	void _0024ccE(int p1);

	List<int> _0024CcE();
}
