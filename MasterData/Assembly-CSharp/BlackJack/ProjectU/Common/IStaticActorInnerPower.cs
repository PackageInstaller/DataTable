using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorInnerPower
{
	int _0024vLd(InnerPowerBranch _1);

	int _0024VLd(InnerPowerBranch _1);

	ConfigDataInnerPowerUnitInfo _0024wLd(InnerPowerBranch _1);

	bool _0024WLd(InnerPowerBranch _1, out int _1, int _1 = -1);

	bool _0024xLd(InnerPowerBranch _1, out int _1);

	IEnumerable<ItemInfo> _0024XLd(InnerPowerBranch _1, int _1 = -1);

	int _0024yLd(InnerPowerBranch _1);

	int _0024YLd();

	bool _0024zLd();

	int _0024ZLd(int _1);

	List<int> _0024amd(InnerPowerBranch _1, int _1);

	CharacterInnerForceInfo _0024Amd();

	InnerForceRefinedInfo _0024bmd();

	bool _0024Bmd(out int _1);

	void _0024cmd(InnerForceRefinedInfo _1);

	bool _0024Cmd(int _1, out int _1);

	void _0024dmd(int _1, bool _1);

	int _0024Dmd();

	bool _0024emd(int _1, out int _1);

	List<ItemInfo> _0024Emd(int _1);

	void _0024fmd(int _1);

	void _0024Fmd(int _1, out int _1, out int _1);

	bool _0024gmd(int _1, out int _1);

	void _0024Gmd(int _1);

	double _0024hmd();

	ConfigDataInnerForceRefinedTemplateStageInfo _0024Hmd();

	bool _0024imd(int _1, out bool _1);

	bool _0024Imd(int _1, out int _1);

	void _0024jmd(bool _1);

	void _0024Jmd(int _1, int _1, int _1);

	void _0024kmd(bool _1, int _1);
}
