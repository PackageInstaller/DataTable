using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerComposeBase
{
	bool CanComposeItem(int _1, int _1, out int _1);

	bool ComposeItem(int _1, int _1, List<BagItem> _1, out int _1);

	bool CanTripodSelect(int _1, bool _1, out int _1);

	int GetWakanCount();

	int GetSelectedTimes();

	bool CanSoulDecompose(List<Rarity> _1, bool _1, out int _1);

	List<BagItem> OnSoulDecompose(List<Rarity> _1, bool _1);

	List<SoulItemInfo> GetCanDecomposeSouls(List<Rarity> _1, bool _1);

	List<BagItem> CalcSoulDecomposeOutput(List<Rarity> _1, bool _1);
}
