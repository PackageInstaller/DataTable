using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public struct EffectStoreData(EffectManager.EGroupPriority priority = EffectManager.EGroupPriority.INVALID)
{
	public long index = 0L;

	public string path = string.Empty;

	public int count = 0;

	public EStreamLoadPriority streamLoadPriority = EStreamLoadPriority.PriorityLow;

	public EStreamLoadSubPriority streamLoadSubPriority = EStreamLoadSubPriority.Priority0;

	public EffectManager.EGroupPriority priority = priority;

	public Macro.EffectIgnoreFlag ignoreFlag = Macro.EffectIgnoreFlag.None;

	public LoadPriority loadPriority = LoadPriority.Low;
}
