using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCustomizedCharacter : IGamePlayerCustomizedCharacterBase
{
	bool _0024lvd(int _1, out int _1, out int _1, out int _1);

	int _0024Lvd(long _1);

	int _0024mvd(long _1);

	void _0024Mvd(bool _1, List<CustomizedCharacterInfo> _1);

	void _0024Nvd();

	void _0024ovd();

	void _0024nvd(List<CustomizedCharacterInfo> _1);

	void _0024Ovd(int _1, int _1, bool _1, bool _1);

	void _0024pvd(int _1, int _1, bool _1, bool _1);

	void _0024Pvd(int _1, long _1);

	void _0024qvd(int _1, CharacterEquipType _1);

	void _0024Qvd(int _1, long _1, int _1);

	void _0024rvd(int _1, long _1);
}
