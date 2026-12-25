using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IEquipSeparatorEntityEnv
{
	ICustomizedProviderForEquipSeparator _0024MSD(GameFunctionType p1);

	int _0024nSD();

	IStaticActor _0024NSD(int p1);

	IEnumerable<IStaticActor> _0024oSD();

	IFaBaoActor _0024OSD(int p1);

	T _0024pSD<T>(long p1) where T : BagItem;

	IEnumerable<T> _0024PSD<T>(ItemType p1, int p2) where T : BagItem;

	SoulPlanInfo _0024qSD(int p1);

	JewelryPlanInfo _0024QSD(int p1, int p2);

	void _0024rSD(GameEventIdDefine p1, EquipSeparatorType p2, int p3, int p4);
}
