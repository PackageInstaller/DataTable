using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerChat : IGamePlayerChatBase
{
	void _0024aqd(ChatChannelType _1, List<ChatInfo> _1);

	void _0024Aqd(ChatChannelType _1, ChatInfo _1);

	void _0024bqd(ChatInfo _1, string _1);

	void _0024Bqd(ChatChannelType _1);

	void _0024cqd();

	IEnumerable<ChatInfo> _0024Cqd(ChatChannelType _1, string _1 = null);

	IEnumerable<UserSummary> _0024dqd();

	void _0024Dqd(UserSummary _1);

	UserSummary _0024eqd();

	void _0024Eqd(string _1);

	int _0024fqd(ChatChannelType _1, string _1 = null);

	void _0024Fqd(ChatChannelType _1, string _1 = null);

	void _0024gqd();

	void _0024Gqd();

	ChatSaveData _0024hqd();

	void _0024Hqd(ChatSaveData _1);

	bool _0024iqd(out int _1);
}
