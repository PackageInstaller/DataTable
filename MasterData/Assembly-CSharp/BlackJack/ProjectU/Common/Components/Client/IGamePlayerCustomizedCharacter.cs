using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCustomizedCharacter : IGamePlayerCustomizedCharacterBase
{
	bool _0024nwd(int p1, out int p2, out int p3, out int p4);

	int _0024Nwd(long p1);

	int _0024owd(long p1);

	void _0024Owd(bool p1, List<CustomizedCharacterInfo> p2);

	void _0024Pwd();

	void _0024qwd();

	void _0024pwd(List<CustomizedCharacterInfo> p1);

	void _0024Qwd(int p1, int p2, bool p3, bool p4);

	void _0024rwd(int p1, int p2, bool p3, bool p4);

	void _0024Rwd(int p1, long p2);

	void _0024swd(int p1, CharacterEquipType p2);

	void _0024Swd(int p1, long p2, int p3);

	void _0024twd(int p1, long p2);
}
