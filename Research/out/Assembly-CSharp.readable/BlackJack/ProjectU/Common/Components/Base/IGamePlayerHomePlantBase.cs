using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerHomePlantBase
{
	void _0024zce(List<PlantInfo> p1);

	bool _0024Zce(int p1, int p2, int p3, out int p4);

	DateTime _0024aCe(int p1, DateTime p2);

	PlantInfo _0024ACe(int p1, int p2, int p3, DateTime p4, DateTime p5);

	bool _0024bCe(int p1, int p2, out int p3);

	void _0024BCe(int p1, int p2);

	bool _0024cCe(int p1, int p2, out int p3);

	void _0024CCe(int p1, int p2);

	List<ItemInfo> _0024dCe(int p1, int p2);

	bool _0024DCe(int p1, int p2, out int p3);

	void _0024eCe(int p1, int p2);

	List<int> _0024ECe();

	List<int> _0024fCe(int p1);

	bool _0024FCe();

	bool _0024gCe();

	List<int> _0024GCe();

	bool _0024hCe(int p1, int p2, out int p3, out List<int> p4);

	bool _0024HCe(out int p1, out List<int> p2, out List<int> p3);
}
