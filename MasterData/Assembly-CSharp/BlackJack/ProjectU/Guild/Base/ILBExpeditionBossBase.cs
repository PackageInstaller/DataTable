using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface ILBExpeditionBossBase
{
	int _0024SaC();

	int _0024taC();

	bool _0024TaC();

	int _0024uaC();

	int _0024UaC();

	DateTime _0024vaC();

	DateTime _0024VaC();

	DateTime _0024waC();

	bool _0024WaC(DateTime _1);

	bool _0024xaC(string _1);

	bool _0024XaC(string _1);

	List<GuildExpeditionFightInfo> _0024yaC();

	ConfigDataGuildExpeditionBossInfo _0024YaC();

	void _0024zaC(int _1, GuildExpeditionFightInfo _1 = null);

	void _0024ZaC();
}
