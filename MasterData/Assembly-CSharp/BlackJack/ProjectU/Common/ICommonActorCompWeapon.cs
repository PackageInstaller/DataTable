using System;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorCompWeapon : ICommonActorComp, ICommonActorWeapon
{
	void _0024xnC(int _1);

	void _0024XnC();

	void _0024ynC();

	void _0024YnC();

	SoulItemInfo _0024znC(long _1);

	int _0024ZnC();

	bool _0024aNC(SoulItemInfo _1, int _1, out int _1);

	bool _0024ANC(SoulItemInfo _1, int _1, out int _1);

	void _0024bNC(SoulItemInfo _1, int _1);

	void _0024BNC(long _1);

	void _0024cNC(Action _1);
}
