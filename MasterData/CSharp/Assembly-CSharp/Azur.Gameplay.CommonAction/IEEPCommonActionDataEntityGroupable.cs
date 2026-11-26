using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public interface IEEPCommonActionDataEntityGroupable
{
	bool useNonDefaultEntityGroup { get; }

	WorldConst.EEEPEntityGroup specifiedEntityGroup { get; }
}
