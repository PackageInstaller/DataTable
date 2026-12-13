using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompCharacterBase : IGamePlayerCharacterBase, IGamePlayerComp
{
	void _0024tHD(int _1, int _1);

	void _0024THD(int _1, int _1, int _1, int _1);

	void _0024uHD(int _1, int _1, int _1);

	void _0024UHD(int _1);

	void _0024chD(int _1, int _1, GameFunctionType _1);

	bool _0024IhD(CharacterInfo _1, GameFunctionType _1);

	List<IStaticActor> _0024jhD(int _1);

	int _0024JhD(int _1);

	bool _0024KhD(int _1, ConfigDataShenlinjindanInfo _1, out int _1);

	int _0024NiD(int _1);

	int _0024oiD(int _1);

	int _0024OiD();

	void _0024YhD(int _1, int _1, int _1);

	void _0024ZHD(int _1);

	void _0024aiD(int _1);
}
