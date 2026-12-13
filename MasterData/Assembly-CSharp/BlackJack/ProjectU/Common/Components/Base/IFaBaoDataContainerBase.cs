using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IFaBaoDataContainerBase
{
	FaBaoInfo _0024cRe(int _1);

	bool _0024CRe(FaBaoInfo _1);

	bool _0024dRe(FaBaoInfo _1);

	bool _0024DRe(int _1);

	IEnumerable<FaBaoInfo> _0024eRe();

	IEnumerable<FaBaoLinbaoHandBookInfo> _0024ERe();

	FaBaoLinbaoHandBookInfo _0024fRe(int _1);

	void _0024FRe(int _1, int _1);

	void _0024gRe(int _1, int _1);

	void _0024GRe(int _1, int _1);

	ConfigDataFaBaoCarry _0024hRe();

	void _0024HRe(ConfigDataFaBaoCarry _1);

	int _0024iRe(int _1);

	void _0024IRe(int _1, int _1);

	IEnumerable<FaBaoModeLimitOpenInfo> _0024jRe();

	void _0024JRe(FaBaoModeLimitOpenInfo _1);

	FaBaoModeLimitOpenInfo _0024kRe(FaBaoActivityModeType _1);

	void _0024KRe(FaBaoActivityModeType _1);

	void _0024lRe();

	void _0024LRe(int _1, ConfigDataFaBaoSoulSlotInfo _1);
}
