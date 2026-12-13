using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorInnerPower
{
	int _0024Shd(InnerPowerBranch _1);

	int _0024thd(InnerPowerBranch _1);

	ConfigDataInnerPowerUnitInfo _0024Thd(InnerPowerBranch _1);

	bool _0024uhd(InnerPowerBranch _1, out int _1, int _1 = -1);

	bool _0024Uhd(InnerPowerBranch _1, out int _1);

	IEnumerable<ItemInfo> _0024vhd(InnerPowerBranch _1, int _1 = -1);

	int _0024Vhd(InnerPowerBranch _1);

	int _0024whd();

	bool _0024Whd();

	int _0024xhd(int _1);

	List<int> _0024Xhd(InnerPowerBranch _1, int _1);

	CharacterInnerForceInfo _0024yhd();

	InnerForceRefinedInfo _0024Yhd();

	bool _0024zhd(out int _1);

	void _0024Zhd(InnerForceRefinedInfo _1);

	bool _0024aHd(int _1, out int _1);

	void _0024AHd(int _1, bool _1);

	int _0024bHd();

	bool _0024BHd(int _1, out int _1);

	List<ItemInfo> _0024cHd(int _1);

	void _0024CHd(int _1);

	void _0024dHd(int _1, out int _1, out int _1);

	bool _0024DHd(int _1, out int _1);

	void _0024eHd(int _1);

	double _0024EHd();

	ConfigDataInnerForceRefinedTemplateStageInfo _0024fHd();

	bool _0024FHd(int _1, out bool _1);

	bool _0024gHd(int _1, out int _1);

	void _0024GHd(bool _1);

	void _0024hHd(int _1, int _1, int _1);

	void _0024HHd(bool _1, int _1);
}
