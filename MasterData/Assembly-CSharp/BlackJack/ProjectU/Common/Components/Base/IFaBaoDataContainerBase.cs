using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IFaBaoDataContainerBase
{
	FaBaoInfo _0024wXe(int _1);

	bool _0024WXe(FaBaoInfo _1);

	bool _0024xXe(FaBaoInfo _1);

	bool _0024XXe(int _1);

	IEnumerable<FaBaoInfo> _0024yXe();

	IEnumerable<FaBaoLinbaoHandBookInfo> _0024YXe();

	FaBaoLinbaoHandBookInfo _0024zXe(int _1);

	void _0024ZXe(int _1, int _1);

	void _0024aye(int _1, int _1);

	void _0024Aye(int _1, int _1);

	ConfigDataFaBaoCarry _0024bye();

	void _0024Bye(ConfigDataFaBaoCarry _1);

	int _0024cye(int _1);

	void _0024Cye(int _1, int _1);

	IEnumerable<FaBaoModeLimitOpenInfo> _0024dye();

	void _0024Dye(FaBaoModeLimitOpenInfo _1);

	FaBaoModeLimitOpenInfo _0024eye(FaBaoActivityModeType _1);

	void _0024Eye(FaBaoActivityModeType _1);

	void _0024fye();

	void _0024Fye(int _1, ConfigDataFaBaoSoulSlotInfo _1);
}
