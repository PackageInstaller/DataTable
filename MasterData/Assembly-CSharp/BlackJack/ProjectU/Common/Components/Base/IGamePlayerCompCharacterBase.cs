using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompCharacterBase : IGamePlayerCharacterBase, IGamePlayerComp
{
	void _0024jnD(int _1, int _1);

	void _0024JnD(int _1, int _1, int _1, int _1);

	void _0024knD(int _1, int _1, int _1);

	void _0024KnD(int _1);

	void _0024smD(int _1, int _1, GameFunctionType _1);

	bool _0024YmD(CharacterInfo _1, GameFunctionType _1);

	List<IStaticActor> _0024zmD(int _1);

	int _0024ZmD(int _1);

	bool _0024AMD(int _1, ConfigDataShenlinjindanInfo _1, out int _1);

	int _0024DND(int _1);

	int _0024eND(int _1);

	int _0024END();

	void _0024OMD(int _1, int _1, int _1);

	void _0024PnD(int _1);

	void _0024qnD(int _1);
}
