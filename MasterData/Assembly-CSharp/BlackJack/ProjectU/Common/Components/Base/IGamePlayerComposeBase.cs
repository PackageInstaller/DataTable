using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerComposeBase
{
	bool CanComposeItem(int p1, int p2, out int p3);

	bool ComposeItem(int p1, int p2, List<BagItem> p3, out int p4);

	bool CanTripodSelect(int p1, bool p2, out int p3);

	int GetWakanCount();

	int GetSelectedTimes();

	bool CanSoulDecompose(List<Rarity> p1, bool p2, out int p3);

	List<BagItem> OnSoulDecompose(List<Rarity> p1, bool p2);

	List<SoulItemInfo> GetCanDecomposeSouls(List<Rarity> p1, bool p2);

	List<BagItem> CalcSoulDecomposeOutput(List<Rarity> p1, bool p2);
}
