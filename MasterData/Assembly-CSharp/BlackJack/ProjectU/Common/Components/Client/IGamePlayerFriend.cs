using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerFriend : IGamePlayerFriendBase
{
	void _0024DXd(UserSocialRelationInfo p1);

	void _0024eXd(FriendSocialRelationFlag p1, bool p2, List<UserSummary> p3);

	List<UserSummary> _0024EXd();

	List<UserSummary> _0024fXd();

	void _0024FXd(List<UserSummary> p1);

	void _0024gXd(List<UserSummary> p1);

	bool _0024hXd(string p1);

	List<UserSummary> _0024bXd();

	List<UserSummary> _0024BXd();

	List<UserSummary> _0024cXd();

	List<UserSummary> _0024CXd();

	List<UserSummary> _0024dXd();

	void _0024HXd(Dictionary<BusinessCardDisPlayCharacterSite, int> p1);

	void _0024iXd(List<string> p1);

	bool _0024pXd(out int p1);

	void _0024IXd(CoupletsScrollType p1, int p2, int p3);

	void _0024jXd();

	void _0024JXd(string p1, int p2, int p3);

	void _0024kXd(List<int> p1);

	void _0024KXd(List<int> p1);

	void _0024lXd();

	void _0024LXd();

	void _0024mXd(List<FriendAidCharSimpleInfo> p1);

	List<FriendAidCharSimpleInfo> _0024MXd();

	void _0024nXd(string p1, CharInstanceInfo p2);

	CharInstanceInfo _0024NXd(string p1, int p2);

	IStaticActor _0024oXd(string p1, int p2);

	long _0024OXd(long p1, bool p2);
}
