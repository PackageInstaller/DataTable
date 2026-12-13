using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompOperationalActivityBase : IGamePlayerComp, IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer
{
	event Action<ILBOperationalActivityBase> EventOnAddNewOperationActivity;

	event Action<ILBOperationalActivityBase> EventOnRuntimeRemoveOperationActivity;

	event Action<ILBOperationalActivityBase> EventOnOperationalActivityStarted;

	bool _0024qde(int _1);

	void _0024Qde(int _1);

	bool _0024rde(int _1, out int _1);

	ILBOperationalActivityBase _0024Pde(int _1);

	void _0024GDe();

	void _0024gDe();

	void _0024FDe(int _1);

	void _0024hDe(int _1);

	void _0024DDe();

	void _0024eDe(int _1);

	bool _0024EDe(int _1, out int _1);

	void _0024CDe(DateTime _1);

	void _0024dDe(int _1);

	void _0024Rde();
}
