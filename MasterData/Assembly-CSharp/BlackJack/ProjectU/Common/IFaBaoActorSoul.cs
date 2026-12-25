using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IFaBaoActorSoul
{
	bool _0024Nqd(int p1, out ConfigDataFaBaoSoulSlotExtInfo p2, out int p3);

	bool _0024oqd(int p1, out ConfigDataFaBaoSoulSlotExtInfo p2, out int p3);

	bool _0024Oqd(int p1, out ConfigDataFaBaoSoulSlotExtInfo p2, out int p3);

	bool _0024pqd(int p1, out ConfigDataFaBaoSoulSlotExtInfo p2, out int p3);

	bool _0024Pqd(int p1, FaBaoLinbaoHandBookInfo p2, out int p3);

	bool _0024qqd(int p1, FaBaoLinbaoHandBookInfo p2, out int p3, out int p4);

	bool _0024Qqd(int p1, int p2, out int p3);

	bool _0024rqd(int p1);

	IEnumerable<int> _0024Rqd();
}
