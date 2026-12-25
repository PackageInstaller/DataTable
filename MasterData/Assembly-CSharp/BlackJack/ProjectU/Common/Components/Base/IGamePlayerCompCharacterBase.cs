using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompCharacterBase : IGamePlayerCharacterBase, IGamePlayerComp
{
	void _0024loD(int p1, int p2);

	void _0024LoD(int p1, int p2, int p3, int p4);

	void _0024moD(int p1, int p2, int p3);

	void _0024MoD(int p1);

	void _0024unD(int p1, int p2, GameFunctionType p3);

	bool _0024AND(CharacterInfo p1, GameFunctionType p2);

	List<IStaticActor> _0024bND(int p1);

	int _0024BND(int p1);

	bool _0024CND(int p1, ConfigDataShenlinjindanInfo p2, out int p3);

	int _0024FOD(int p1);

	int _0024gOD(int p1);

	int _0024GOD();

	void _0024QND(int p1, int p2, int p3);

	void _0024RoD(int p1);

	void _0024soD(int p1);
}
