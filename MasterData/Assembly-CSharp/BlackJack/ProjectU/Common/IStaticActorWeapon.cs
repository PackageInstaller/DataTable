using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorWeapon
{
	bool _0024AMd(int _1, out int _1);

	bool _0024bMd(int _1, ref int _1, out int _1);

	bool _0024BMd(WeaponOutSideEnhanceInfo _1);

	WeaponOutSideEnhanceInfo _0024cMd();

	bool _0024CMd(out int _1);

	void _0024dMd();

	bool _0024DMd(SoulItemInfo _1, int _1, out int _1);

	bool _0024eMd(SoulItemInfo _1, int _1, out int _1);

	bool _0024EMd(SoulItemInfo _1, int _1, out int _1);

	bool _0024fMd(long _1, out int _1);

	bool _0024FMd(long _1, out int _1);

	KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] _0024gMd();

	long _0024GMd(int _1);

	WeaponSlotStatus _0024hMd(int _1);

	WeaponInfo _0024HMd();

	int _0024iMd(long _1);

	List<ItemInfo> _0024IMd(int _1);
}
