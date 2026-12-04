using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public sealed class Example_0_1 : ILevelSaveUpgradeScript
{
	public string Description => "示例：修复普通实体负数执行次数";

	public void Upgrade(LevelSavePOD save)
	{
		if (save.unsafe_regionSaves == null)
		{
			return;
		}
		foreach (LevelRegionSavePOD value in save.unsafe_regionSaves.Values)
		{
			if (value?.unsafe_modifiedEntities == null)
			{
				continue;
			}
			foreach (LevelEntityPOD unsafe_modifiedEntity in value.unsafe_modifiedEntities)
			{
				if (unsafe_modifiedEntity?.normal != null && unsafe_modifiedEntity.normal.execCount < 0)
				{
					unsafe_modifiedEntity.normal.execCount = 0;
				}
			}
		}
	}
}
