using System.Collections.Generic;
using Azur.Core.MMap;
using Gameplay.Utility;
using UnityEngine.Pool;

namespace Lens.Gameplay.Modules.BigWorld;

internal class BulletRemoverExecutor : IEffectExecutor
{
	public void Execute(ConfigTriggerElementEffect effect, EntityHandle target, int effectIndex, ElementTriggerDataBase triggerData, ElementTriggerDataBase baseTriggerData, TriggerElementContext context, BaseElement owner)
	{
		using (new ProfilerScopeName("EE.BulletRemover.Execute"))
		{
			List<EntityHandle> aLLBullets = EntityManager.GetALLBullets();
			List<EntityHandle> list = CollectionPool<List<EntityHandle>, EntityHandle>.Get();
			try
			{
				if (effect.bParam1)
				{
					foreach (EntityHandle item in aLLBullets)
					{
						if (item.GetData<BulletData>().bulletConfig.bulletId == effect.param1)
						{
							list.Add(item);
						}
					}
				}
				else
				{
					foreach (EntityHandle item2 in aLLBullets)
					{
						BulletData data = item2.GetData<BulletData>();
						if (data.bulletConfig.bulletId == effect.param1 && data.owner == target)
						{
							list.Add(item2);
						}
					}
				}
				for (int num = list.Count - 1; num >= 0; num--)
				{
					BulletEntity entity = list.get_Item(num).GetEntity<BulletEntity>();
					if (entity != null && !entity.data.IsDead())
					{
						entity.data.StopRunning();
						entity.data.SetDelayDestroyTime(effect.param2);
						ServiceProxy.Instance.Get<BulletService>().SendBulletChange(entity.data.ownerUid, entity.data.UUID, 3, entity.data.curPos, entity.data.curDir, entity.data.verifyInfo, 0, 0uL);
					}
				}
			}
			finally
			{
				CollectionPool<List<EntityHandle>, EntityHandle>.Release(list);
			}
		}
	}
}
