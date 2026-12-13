using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IEquipSeparatorDataContainerBase
{
	IEnumerable<EquipSeparatorEntityInfo> _0024KXe();

	EquipSeparatorEntityInfo _0024lXe(EquipSeparatorType _1);

	bool _0024LXe(EquipSeparatorEntityInfo _1);

	void _0024mXe(EquipSeparatorType _1);

	void _0024MXe(EquipSeparatorEntityInfo _1);
}
