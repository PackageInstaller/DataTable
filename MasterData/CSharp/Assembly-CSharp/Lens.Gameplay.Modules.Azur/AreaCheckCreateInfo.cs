using Azur.Gameplay.Core.Misc;

namespace Lens.Gameplay.Modules.Azur;

public struct AreaCheckCreateInfo
{
	public AreaCheckType checkType;

	public AreaCheckArg arg;

	public CustomShapeArg customShapeArg;

	public override string ToString()
	{
		if (checkType == AreaCheckType.WorldAreaUnitCfgType)
		{
			return StringTool.Format("checkType: {0} cfgId: {1}", checkType, arg.cfgId);
		}
		return StringTool.Format("checkType: {0}", checkType);
	}
}
