using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompBasic : ICommonActorComp, ICommonActorBasic
{
	int _0024vMC();

	void _0024VMC();

	void _0024wMC(int _1);

	void _0024WMC();

	void _0024xMC(Action _1);

	void _0024XMC(Action _1);

	void _0024yMC(Action _1);

	void _0024YMC(Action _1);

	ConfigDataCharacterBaseInfo _0024zMC();

	ConfigDataCharacterInfo _0024ZMC();

	void _0024anC(ActorSign? _1);

	void _0024AnC(CareerType? _1);

	void _0024bnC(List<int> _1);

	void _0024BnC(int? _1);

	void _0024cnC(int _1);

	void _0024CnC(int _1);
}
