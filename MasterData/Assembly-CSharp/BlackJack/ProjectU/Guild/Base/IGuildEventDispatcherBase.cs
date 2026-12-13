using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildEventDispatcherBase
{
	void _0024lbC(Action _1);

	void _0024LbC(Action _1);

	void _0024mbC(Action<GuildMemberInfo> _1);

	void _0024MbC(Action<GuildMemberInfo, GuildMemberQuitReasonType> _1);

	void _0024nbC(Action _1);

	void _0024NbC(Action _1);

	void _0024obC(Action<string, MomentOfAssistDelegateMission> _1);

	void _0024ObC(Action<string, MomentOfCooperateDelegateMission> _1);

	void _0024pbC(Action<GuildMemberInfo> _1);

	void _0024PbC(Action<string> _1);
}
