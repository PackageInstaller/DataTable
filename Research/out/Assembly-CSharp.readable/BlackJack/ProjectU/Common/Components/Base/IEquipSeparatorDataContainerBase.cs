using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IEquipSeparatorDataContainerBase
{
	IEnumerable<EquipSeparatorEntityInfo> _0024ZYe();

	EquipSeparatorEntityInfo _0024aze(EquipSeparatorType p1);

	bool _0024Aze(EquipSeparatorEntityInfo p1);

	void _0024bze(EquipSeparatorType p1);

	void _0024Bze(EquipSeparatorEntityInfo p1);
}
