using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface ILBExpeditionBossBase
{
	int _0024WVc();

	int _0024xVc();

	bool _0024XVc();

	int _0024yVc();

	int _0024YVc();

	DateTime _0024zVc();

	DateTime _0024ZVc();

	DateTime _0024awc();

	bool _0024Awc(DateTime _1);

	bool _0024bwc(string _1);

	bool _0024Bwc(string _1);

	List<GuildExpeditionFightInfo> _0024cwc();

	ConfigDataGuildExpeditionBossInfo _0024Cwc();

	void _0024dwc(int _1, GuildExpeditionFightInfo _1 = null);

	void _0024Dwc();
}
