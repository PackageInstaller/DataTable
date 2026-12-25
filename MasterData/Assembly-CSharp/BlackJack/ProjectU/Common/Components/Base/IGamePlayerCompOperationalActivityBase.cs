using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompOperationalActivityBase : IGamePlayerComp, IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer
{
	event Action<ILBOperationalActivityBase> EventOnAddNewOperationActivity;

	event Action<ILBOperationalActivityBase> EventOnRuntimeRemoveOperationActivity;

	event Action<ILBOperationalActivityBase> EventOnOperationalActivityStarted;

	bool _0024rKe(int p1);

	void _0024RKe(int p1);

	bool _0024sKe(int p1, out int p2);

	ILBOperationalActivityBase _0024QKe(int p1);

	void _0024Hle();

	void _0024hle();

	void _0024Gle(int p1);

	void _0024ile(int p1);

	void _0024Ele();

	void _0024fle(int p1);

	bool _0024Fle(int p1, out int p2);

	void _0024Dle(DateTime p1);

	void _0024ele(int p1);

	void _0024SKe();
}
