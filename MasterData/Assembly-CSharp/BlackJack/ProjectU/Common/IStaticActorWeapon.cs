using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorWeapon
{
	bool _0024CNd(int p1, out int p2);

	bool _0024dNd(int p1, ref int p2, out int p3);

	bool _0024DNd(WeaponOutSideEnhanceInfo p1);

	WeaponOutSideEnhanceInfo _0024eNd();

	bool _0024ENd(out int p1);

	void _0024fNd();

	bool _0024FNd(SoulItemInfo p1, int p2, out int p3);

	bool _0024gNd(SoulItemInfo p1, int p2, out int p3);

	bool _0024GNd(SoulItemInfo p1, int p2, out int p3);

	bool _0024hNd(long p1, out int p2);

	bool _0024HNd(long p1, out int p2);

	KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] _0024iNd();

	long _0024INd(int p1);

	WeaponSlotStatus _0024jNd(int p1);

	WeaponInfo _0024JNd();

	int _0024kNd(long p1);

	List<ItemInfo> _0024KNd(int p1);
}
