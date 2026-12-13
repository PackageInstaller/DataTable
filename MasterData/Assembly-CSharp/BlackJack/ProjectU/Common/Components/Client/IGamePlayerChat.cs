using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerChat : IGamePlayerChatBase
{
	void _0024eUd(ChatChannelType _1, List<ChatInfo> _1);

	void _0024EUd(ChatChannelType _1, ChatInfo _1);

	void _0024fUd(ChatInfo _1, string _1);

	void _0024FUd(ChatChannelType _1);

	void _0024gUd();

	IEnumerable<ChatInfo> _0024GUd(ChatChannelType _1, string _1 = null);

	IEnumerable<UserSummary> _0024hUd();

	void _0024HUd(UserSummary _1);

	UserSummary _0024iUd();

	void _0024IUd(string _1);

	int _0024jUd(ChatChannelType _1, string _1 = null);

	void _0024JUd(ChatChannelType _1, string _1 = null);

	void _0024kUd();

	void _0024KUd();

	ChatSaveData _0024lUd();

	void _0024LUd(ChatSaveData _1);

	bool _0024mUd(out int _1);
}
