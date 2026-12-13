using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCharacter : IGamePlayerCharacterBase
{
	int _0024gPd(int _1);

	bool _0024GPd(int _1);

	int _0024hPd(int _1);

	void _0024HPd(int _1, List<BagItem> _1);

	bool _0024mPd(int _1, int _1, List<BagItem> _1, out int _1);

	bool _0024MPd(int _1, List<int> _1, List<BagItem> _1, out int _1);

	void _0024nPd(int _1, int _1, List<BagItem> _1);

	void _0024RPd(int _1, List<BagItem> _1);

	void _0024jPd(int _1, int _1, int _1);

	bool _0024IPd(int _1, int _1, int _1, IEnumerable<BagItem> _1, int _1, int _1);

	void _0024JPd(int _1, int _1, int _1, int _1, int _1, int _1, int _1);

	void _0024kPd(int _1, int _1);

	void _0024KPd(int _1, int _1, int _1);

	void _0024lPd(int _1, int _1);

	IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024LPd(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1);

	bool _0024PPd(int _1, int _1);

	bool _0024qPd(int _1);

	[Obsolete("This method is obsolete. Use EquippedKillEffectSkinCharIdSetGet instead")]
	int _0024QPd(int _1);

	HashSet<int> _0024rPd(int _1);

	void _0024pPd(int _1, bool _1, int _1, int _1, out int _1);
}
