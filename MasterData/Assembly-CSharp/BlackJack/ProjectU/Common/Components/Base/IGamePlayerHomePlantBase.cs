using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerHomePlantBase
{
	void _0024xbe(List<PlantInfo> _1);

	bool _0024Xbe(int _1, int _1, int _1, out int _1);

	DateTime _0024ybe(int _1, DateTime _1);

	PlantInfo _0024Ybe(int _1, int _1, int _1, DateTime _1, DateTime _1);

	bool _0024zbe(int _1, int _1, out int _1);

	void _0024Zbe(int _1, int _1);

	bool _0024aBe(int _1, int _1, out int _1);

	void _0024ABe(int _1, int _1);

	List<ItemInfo> _0024bBe(int _1, int _1);

	bool _0024BBe(int _1, int _1, out int _1);

	void _0024cBe(int _1, int _1);

	List<int> _0024CBe();

	List<int> _0024dBe(int _1);

	bool _0024DBe();

	bool _0024eBe();

	List<int> _0024EBe();

	bool _0024fBe(int _1, int _1, out int _1, out List<int> _1);

	bool _0024FBe(out int _1, out List<int> _1, out List<int> _1);
}
