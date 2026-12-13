using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorWeapon
{
	bool _0024yHd(int _1, out int _1);

	bool _0024YHd(int _1, ref int _1, out int _1);

	bool _0024zHd(WeaponOutSideEnhanceInfo _1);

	WeaponOutSideEnhanceInfo _0024ZHd();

	bool _0024aid(out int _1);

	void _0024Aid();

	bool _0024bid(SoulItemInfo _1, int _1, out int _1);

	bool _0024Bid(SoulItemInfo _1, int _1, out int _1);

	bool _0024cid(SoulItemInfo _1, int _1, out int _1);

	bool _0024Cid(long _1, out int _1);

	bool _0024did(long _1, out int _1);

	KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] _0024Did();

	long _0024eid(int _1);

	WeaponSlotStatus _0024Eid(int _1);

	WeaponInfo _0024fid();

	int _0024Fid(long _1);

	List<ItemInfo> _0024gid(int _1);
}
