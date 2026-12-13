using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompEquipSeparatorBase : IGamePlayerComp, IGamePlayerEquipSeparatorBase
{
	void _0024HsD(EquipSeparatorType _1);

	bool _0024isD(EquipSeparatorType _1);

	IEnumerable<IStaticActor> _0024IsD(EquipSeparatorType _1);

	bool _0024jsD(EquipSeparatorType _1, int _1);

	ConfigDataEquipSeparatorKongFuSetupInfo _0024JsD(EquipSeparatorType _1, int _1);

	void _0024ksD(EquipSeparatorType _1, int _1);

	void _0024KsD(EquipSeparatorType _1, int _1, int _1, bool _1);

	void _0024lsD(ICustomizedProviderForEquipSeparator _1);

	ICustomizedProviderForEquipSeparator _0024LsD(GameFunctionType _1);

	void _0024msD(EquipSeparatorType _1);
}
