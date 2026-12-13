using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guild.Base;

public interface ILBGuildExpeditionActivityBase : ILBGuildActivityBase
{
	List<ILBExpeditionBossBase> _0024aAC();

	ILBExpeditionBossBase _0024AAC(int _1);

	ILBExpeditionBossBase _0024bAC();

	int _0024BAC();

	int _0024cAC();

	bool _0024CAC();

	int _0024dAC();

	ConfigDataGuildExpeditionInfo _0024DAC();

	DateTime _0024eAC(DateTime _1);

	DateTime _0024EAC(DateTime _1);

	DateTime _0024fAC(DateTime _1);

	void _0024FAC();

	bool _0024gAC(int _1, string _1);

	bool _0024GAC(int _1, string _1);

	void _0024hAC();
}
