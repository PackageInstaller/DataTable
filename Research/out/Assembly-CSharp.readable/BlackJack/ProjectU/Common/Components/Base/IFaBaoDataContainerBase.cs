using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IFaBaoDataContainerBase
{
	FaBaoInfo _0024lze(int p1);

	bool _0024Lze(FaBaoInfo p1);

	bool _0024mze(FaBaoInfo p1);

	bool _0024Mze(int p1);

	IEnumerable<FaBaoInfo> _0024nze();

	IEnumerable<FaBaoLinbaoHandBookInfo> _0024Nze();

	FaBaoLinbaoHandBookInfo _0024oze(int p1);

	void _0024Oze(int p1, int p2);

	void _0024pze(int p1, int p2);

	void _0024Pze(int p1, int p2);

	ConfigDataFaBaoCarry _0024qze();

	void _0024Qze(ConfigDataFaBaoCarry p1);

	int _0024rze(int p1);

	void _0024Rze(int p1, int p2);

	IEnumerable<FaBaoModeLimitOpenInfo> _0024sze();

	void _0024Sze(FaBaoModeLimitOpenInfo p1);

	FaBaoModeLimitOpenInfo _0024tze(FaBaoActivityModeType p1);

	void _0024Tze(FaBaoActivityModeType p1);

	void _0024uze();

	void _0024Uze(int p1, ConfigDataFaBaoSoulSlotInfo p2);
}
