using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoSummonOtherData : ITransmitArgs, IClass
{
	public EntityHandle kiBoEntity;

	public int petCfgId;

	public EKiboSummonSrcType srcType;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		kiBoEntity = null;
		petCfgId = 0;
		srcType = EKiboSummonSrcType.None;
	}
}
