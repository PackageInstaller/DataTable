using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerChat : IGamePlayerChatBase
{
	void _0024gVd(ChatChannelType p1, List<ChatInfo> p2);

	void _0024GVd(ChatChannelType p1, ChatInfo p2);

	void _0024hVd(ChatInfo p1, string p2);

	void _0024HVd(ChatChannelType p1);

	void _0024iVd();

	IEnumerable<ChatInfo> _0024IVd(ChatChannelType p1, string p2 = null);

	IEnumerable<UserSummary> _0024jVd();

	void _0024JVd(UserSummary p1);

	UserSummary _0024kVd();

	void _0024KVd(string p1);

	int _0024lVd(ChatChannelType p1, string p2 = null);

	void _0024LVd(ChatChannelType p1, string p2 = null);

	void _0024mVd();

	void _0024MVd();

	ChatSaveData _0024nVd();

	void _0024NVd(ChatSaveData p1);

	bool _0024oVd(out int p1);
}
