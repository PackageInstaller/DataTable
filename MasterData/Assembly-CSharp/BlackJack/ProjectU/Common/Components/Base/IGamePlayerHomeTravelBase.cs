using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerHomeTravelBase
{
	bool _0024gBe(int _1, List<int> _1, List<int> _1, out int _1);

	bool _0024GBe(int _1, out int _1);

	bool _0024hBe(int _1, out int _1);

	void _0024HBe(HomeTravelInfo _1, bool _1);

	bool _0024iBe(int _1, out int _1);

	void _0024IBe(int _1);

	bool _0024jBe(int _1, out int _1);

	void _0024JBe(int _1);

	int _0024kBe(List<int> _1, List<int> _1);

	List<ItemInfo> _0024KBe(int _1, int _1, List<int> _1);

	int _0024lBe();

	List<ItemInfo> _0024LBe(bool _1, HomeTravelInfo _1, DateTime _1);

	double _0024mBe(int _1, List<int> _1, List<int> _1);

	int _0024MBe(int _1);

	bool _0024nBe();

	bool _0024NBe(List<int> _1, out int _1, out int _1, out int _1);

	int _0024oBe(List<int> _1);

	IEnumerable<HomeTravelCharacterInfo> _0024OBe();
}
