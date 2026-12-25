using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildEventDispatcherBase
{
	void _0024gcC(Action p1);

	void _0024GcC(Action p1);

	void _0024hcC(Action<GuildMemberInfo> p1);

	void _0024HcC(Action<GuildMemberInfo, GuildMemberQuitReasonType> p1);

	void _0024icC(Action p1);

	void _0024IcC(Action p1);

	void _0024jcC(Action<string, MomentOfAssistDelegateMission> p1);

	void _0024JcC(Action<string, MomentOfCooperateDelegateMission> p1);

	void _0024kcC(Action<GuildMemberInfo> p1);

	void _0024KcC(Action<string> p1);
}
