using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildEventDispatcherBase
{
	void _0024pWc(Action _1);

	void _0024PWc(Action _1);

	void _0024qWc(Action<GuildMemberInfo> _1);

	void _0024QWc(Action<GuildMemberInfo, GuildMemberQuitReasonType> _1);

	void _0024rWc(Action _1);

	void _0024RWc(Action _1);

	void _0024sWc(Action<string, MomentOfAssistDelegateMission> _1);

	void _0024SWc(Action<string, MomentOfCooperateDelegateMission> _1);

	void _0024tWc(Action<GuildMemberInfo> _1);

	void _0024TWc(Action<string> _1);
}
