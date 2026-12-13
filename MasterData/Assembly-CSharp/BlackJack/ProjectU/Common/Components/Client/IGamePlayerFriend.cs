using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerFriend : IGamePlayerFriendBase
{
	void _0024XRd(UserSocialRelationInfo _1);

	void _0024yRd(FriendSocialRelationFlag _1, bool _1, List<UserSummary> _1);

	List<UserSummary> _0024YRd();

	List<UserSummary> _0024zRd();

	void _0024ZRd(List<UserSummary> _1);

	void _0024asd(List<UserSummary> _1);

	bool _0024bsd(string _1);

	List<UserSummary> _0024vRd();

	List<UserSummary> _0024VRd();

	List<UserSummary> _0024wRd();

	List<UserSummary> _0024WRd();

	List<UserSummary> _0024xRd();

	void _0024Bsd(Dictionary<BusinessCardDisPlayCharacterSite, int> _1);

	void _0024csd(List<string> _1);

	bool _0024jsd(out int _1);

	void _0024Csd(CoupletsScrollType _1, int _1, int _1);

	void _0024dsd();

	void _0024Dsd(string _1, int _1, int _1);

	void _0024esd(List<int> _1);

	void _0024Esd(List<int> _1);

	void _0024fsd();

	void _0024Fsd();

	void _0024gsd(List<FriendAidCharSimpleInfo> _1);

	List<FriendAidCharSimpleInfo> _0024Gsd();

	void _0024hsd(string _1, CharInstanceInfo _1);

	CharInstanceInfo _0024Hsd(string _1, int _1);

	IStaticActor _0024isd(string _1, int _1);

	long _0024Isd(long _1, bool _1);
}
