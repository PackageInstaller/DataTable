using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCharacter : IGamePlayerCharacterBase
{
	int _0024mvd(int p1);

	bool _0024Mvd(int p1);

	int _0024nvd(int p1);

	void _0024Nvd(int p1, List<BagItem> p2);

	bool _0024svd(int p1, int p2, List<BagItem> p3, out int p4);

	bool _0024Svd(int p1, List<int> p2, List<BagItem> p3, out int p4);

	void _0024tvd(int p1, int p2, List<BagItem> p3);

	void _0024Xvd(int p1, List<BagItem> p2);

	void _0024pvd(int p1, int p2, int p3);

	bool _0024Ovd(int p1, int p2, int p3, IEnumerable<BagItem> p4, int p5, int p6);

	void _0024Pvd(int p1, int p2, int p3, int p4, int p5, int p6, int p7);

	void _0024qvd(int p1, int p2);

	void _0024Qvd(int p1, int p2, int p3);

	void _0024rvd(int p1, int p2);

	IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024Rvd(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4);

	bool _0024Vvd(int p1, int p2);

	bool _0024wvd(int p1);

	[Obsolete("This method is obsolete. Use EquippedKillEffectSkinCharIdSetGet instead")]
	int _0024Wvd(int p1);

	HashSet<int> _0024xvd(int p1);

	void _0024vvd(int p1, bool p2, int p3, int p4, out int p5);
}
