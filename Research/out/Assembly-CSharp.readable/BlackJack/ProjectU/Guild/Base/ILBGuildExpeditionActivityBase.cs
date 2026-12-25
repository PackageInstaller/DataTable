using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guild.Base;

public interface ILBGuildExpeditionActivityBase : ILBGuildActivityBase
{
	List<ILBExpeditionBossBase> _0024vbC();

	ILBExpeditionBossBase _0024VbC(int p1);

	ILBExpeditionBossBase _0024wbC();

	int _0024WbC();

	int _0024xbC();

	bool _0024XbC();

	int _0024ybC();

	ConfigDataGuildExpeditionInfo _0024YbC();

	DateTime _0024zbC(DateTime p1);

	DateTime _0024ZbC(DateTime p1);

	DateTime _0024aBC(DateTime p1);

	void _0024ABC();

	bool _0024bBC(int p1, string p2);

	bool _0024BBC(int p1, string p2);

	void _0024cBC();
}
