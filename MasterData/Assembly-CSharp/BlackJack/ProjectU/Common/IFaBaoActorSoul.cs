using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IFaBaoActorSoul
{
	bool _0024Lpd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1);

	bool _0024mpd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1);

	bool _0024Mpd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1);

	bool _0024npd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1);

	bool _0024Npd(int _1, FaBaoLinbaoHandBookInfo _1, out int _1);

	bool _0024opd(int _1, FaBaoLinbaoHandBookInfo _1, out int _1, out int _1);

	bool _0024Opd(int _1, int _1, out int _1);

	bool _0024ppd(int _1);

	IEnumerable<int> _0024Ppd();
}
