using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompOperationalActivityBase : IGamePlayerComp, IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer
{
	event Action<ILBOperationalActivityBase> EventOnAddNewOperationActivity;

	event Action<ILBOperationalActivityBase> EventOnRuntimeRemoveOperationActivity;

	event Action<ILBOperationalActivityBase> EventOnOperationalActivityStarted;

	bool _0024cJe(int _1);

	void _0024CJe(int _1);

	bool _0024dJe(int _1, out int _1);

	ILBOperationalActivityBase _0024BJe(int _1);

	void _0024SJe();

	void _0024sJe();

	void _0024RJe(int _1);

	void _0024tJe(int _1);

	void _0024PJe();

	void _0024qJe(int _1);

	bool _0024QJe(int _1, out int _1);

	void _0024OJe(DateTime _1);

	void _0024pJe(int _1);

	void _0024DJe();
}
