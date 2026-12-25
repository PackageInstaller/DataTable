using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerHomeTravelBase
{
	bool _0024iCe(int p1, List<int> p2, List<int> p3, out int p4);

	bool _0024ICe(int p1, out int p2);

	bool _0024jCe(int p1, out int p2);

	void _0024JCe(HomeTravelInfo p1, bool p2);

	bool _0024kCe(int p1, out int p2);

	void _0024KCe(int p1);

	bool _0024lCe(int p1, out int p2);

	void _0024LCe(int p1);

	int _0024mCe(List<int> p1, List<int> p2);

	List<ItemInfo> _0024MCe(int p1, int p2, List<int> p3);

	int _0024nCe();

	List<ItemInfo> _0024NCe(bool p1, HomeTravelInfo p2, DateTime p3);

	double _0024oCe(int p1, List<int> p2, List<int> p3);

	int _0024OCe(int p1);

	bool _0024pCe();

	bool _0024PCe(List<int> p1, out int p2, out int p3, out int p4);

	int _0024qCe(List<int> p1);

	IEnumerable<HomeTravelCharacterInfo> _0024QCe();
}
