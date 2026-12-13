using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCharacter : IGamePlayerCharacterBase
{
	int _0024kud(int _1);

	bool _0024Kud(int _1);

	int _0024lud(int _1);

	void _0024Lud(int _1, List<BagItem> _1);

	bool _0024qud(int _1, int _1, List<BagItem> _1, out int _1);

	bool _0024Qud(int _1, List<int> _1, List<BagItem> _1, out int _1);

	void _0024rud(int _1, int _1, List<BagItem> _1);

	void _0024Vud(int _1, List<BagItem> _1);

	void _0024nud(int _1, int _1, int _1);

	bool _0024Mud(int _1, int _1, int _1, IEnumerable<BagItem> _1, int _1, int _1);

	void _0024Nud(int _1, int _1, int _1, int _1, int _1, int _1, int _1);

	void _0024oud(int _1, int _1);

	void _0024Oud(int _1, int _1, int _1);

	void _0024pud(int _1, int _1);

	IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024Pud(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1);

	bool _0024Tud(int _1, int _1);

	bool _0024uud(int _1);

	[Obsolete("This method is obsolete. Use EquippedKillEffectSkinCharIdSetGet instead")]
	int _0024Uud(int _1);

	HashSet<int> _0024vud(int _1);

	void _0024tud(int _1, bool _1, int _1, int _1, out int _1);
}
