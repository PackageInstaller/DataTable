using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerFriend : IGamePlayerFriendBase
{
	void _0024BWd(UserSocialRelationInfo _1);

	void _0024cWd(FriendSocialRelationFlag _1, bool _1, List<UserSummary> _1);

	List<UserSummary> _0024CWd();

	List<UserSummary> _0024dWd();

	void _0024DWd(List<UserSummary> _1);

	void _0024eWd(List<UserSummary> _1);

	bool _0024fWd(string _1);

	List<UserSummary> _0024zwd();

	List<UserSummary> _0024Zwd();

	List<UserSummary> _0024aWd();

	List<UserSummary> _0024AWd();

	List<UserSummary> _0024bWd();

	void _0024FWd(Dictionary<BusinessCardDisPlayCharacterSite, int> _1);

	void _0024gWd(List<string> _1);

	bool _0024nWd(out int _1);

	void _0024GWd(CoupletsScrollType _1, int _1, int _1);

	void _0024hWd();

	void _0024HWd(string _1, int _1, int _1);

	void _0024iWd(List<int> _1);

	void _0024IWd(List<int> _1);

	void _0024jWd();

	void _0024JWd();

	void _0024kWd(List<FriendAidCharSimpleInfo> _1);

	List<FriendAidCharSimpleInfo> _0024KWd();

	void _0024lWd(string _1, CharInstanceInfo _1);

	CharInstanceInfo _0024LWd(string _1, int _1);

	IStaticActor _0024mWd(string _1, int _1);

	long _0024MWd(long _1, bool _1);
}
