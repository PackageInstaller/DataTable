using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface ILBExpeditionBossBase
{
	int _0024NbC();

	int _0024obC();

	bool _0024ObC();

	int _0024pbC();

	int _0024PbC();

	DateTime _0024qbC();

	DateTime _0024QbC();

	DateTime _0024rbC();

	bool _0024RbC(DateTime p1);

	bool _0024sbC(string p1);

	bool _0024SbC(string p1);

	List<GuildExpeditionFightInfo> _0024tbC();

	ConfigDataGuildExpeditionBossInfo _0024TbC();

	void _0024ubC(int p1, GuildExpeditionFightInfo p2 = null);

	void _0024UbC();
}
