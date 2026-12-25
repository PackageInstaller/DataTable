using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompBasic : ICommonActorComp, ICommonActorBasic
{
	int _0024TNC();

	void _0024uNC();

	void _0024UNC(int p1);

	void _0024vNC();

	void _0024VNC(Action p1);

	void _0024wNC(Action p1);

	void _0024WNC(Action p1);

	void _0024xNC(Action p1);

	ConfigDataCharacterBaseInfo _0024XNC();

	ConfigDataCharacterInfo _0024yNC();

	void _0024YNC(ActorSign? p1);

	void _0024zNC(CareerType? p1);

	void _0024ZNC(List<int> p1);

	void _0024aoC(int? p1);

	void _0024AoC(int p1);

	void _0024boC(int p1);
}
