using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompEquipSeparatorBase : IGamePlayerComp, IGamePlayerEquipSeparatorBase
{
	void _0024RMD(EquipSeparatorType _1);

	bool _0024sMD(EquipSeparatorType _1);

	IEnumerable<IStaticActor> _0024SMD(EquipSeparatorType _1);

	bool _0024tMD(EquipSeparatorType _1, int _1);

	ConfigDataEquipSeparatorKongFuSetupInfo _0024TMD(EquipSeparatorType _1, int _1);

	void _0024uMD(EquipSeparatorType _1, int _1);

	void _0024UMD(EquipSeparatorType _1, int _1, int _1, bool _1);

	void _0024vMD(ICustomizedProviderForEquipSeparator _1);

	ICustomizedProviderForEquipSeparator _0024VMD(GameFunctionType _1);

	void _0024wMD(EquipSeparatorType _1);
}
