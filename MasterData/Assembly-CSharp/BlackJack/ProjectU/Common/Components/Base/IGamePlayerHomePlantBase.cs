using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerHomePlantBase
{
	void _0024FwD(List<PlantInfo> _1);

	bool _0024gwD(int _1, int _1, int _1, out int _1);

	DateTime _0024GwD(int _1, DateTime _1);

	PlantInfo _0024hwD(int _1, int _1, int _1, DateTime _1, DateTime _1);

	bool _0024HwD(int _1, int _1, out int _1);

	void _0024iwD(int _1, int _1);

	bool _0024IwD(int _1, int _1, out int _1);

	void _0024jwD(int _1, int _1);

	List<ItemInfo> _0024JwD(int _1, int _1);

	bool _0024kwD(int _1, int _1, out int _1);

	void _0024KwD(int _1, int _1);

	List<int> _0024lwD();

	List<int> _0024LwD(int _1);

	bool _0024mwD();

	bool _0024MwD();

	List<int> _0024nwD();

	bool _0024NwD(int _1, int _1, out int _1, out List<int> _1);

	bool _0024owD(out int _1, out List<int> _1, out List<int> _1);
}
