using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCustomizedCharacter : IGamePlayerCustomizedCharacterBase
{
	bool _0024hQd(int _1, out int _1, out int _1, out int _1);

	int _0024HQd(long _1);

	int _0024iQd(long _1);

	void _0024IQd(bool _1, List<CustomizedCharacterInfo> _1);

	void _0024JQd();

	void _0024kQd();

	void _0024jQd(List<CustomizedCharacterInfo> _1);

	void _0024KQd(int _1, int _1, bool _1, bool _1);

	void _0024lQd(int _1, int _1, bool _1, bool _1);

	void _0024LQd(int _1, long _1);

	void _0024mQd(int _1, CharacterEquipType _1);

	void _0024MQd(int _1, long _1, int _1);

	void _0024nQd(int _1, long _1);
}
