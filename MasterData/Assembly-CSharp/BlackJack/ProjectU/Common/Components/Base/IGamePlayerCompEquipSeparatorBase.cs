using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompEquipSeparatorBase : IGamePlayerComp, IGamePlayerEquipSeparatorBase
{
	void _0024JtD(EquipSeparatorType p1);

	bool _0024ktD(EquipSeparatorType p1);

	IEnumerable<IStaticActor> _0024KtD(EquipSeparatorType p1);

	bool _0024ltD(EquipSeparatorType p1, int p2);

	ConfigDataEquipSeparatorKongFuSetupInfo _0024LtD(EquipSeparatorType p1, int p2);

	void _0024mtD(EquipSeparatorType p1, int p2);

	void _0024MtD(EquipSeparatorType p1, int p2, int p3, bool p4);

	void _0024ntD(ICustomizedProviderForEquipSeparator p1);

	ICustomizedProviderForEquipSeparator _0024NtD(GameFunctionType p1);

	void _0024otD(EquipSeparatorType p1);
}
