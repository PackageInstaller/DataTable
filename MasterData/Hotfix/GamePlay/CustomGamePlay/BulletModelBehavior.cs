using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class BulletModelBehavior : IResetable
{
	public BulletAttribute bulletAttribute;

	public List<BulletTweenBehaviorBase> OnBulletTweenBehaviorList = new List<BulletTweenBehaviorBase>();

	public List<BulletCheckHitBehaviorBase> OnBulletCheckHitBehaviorList = new List<BulletCheckHitBehaviorBase>();

	public Dictionary<EBulletBehaviorType, List<BulletBenchMarkBehaviorBase>> BulletBehaviorDic = new Dictionary<EBulletBehaviorType, List<BulletBenchMarkBehaviorBase>>();

	public void Reset()
	{
		bulletAttribute = null;
		for (int i = 0; i < OnBulletTweenBehaviorList.Count; i++)
		{
			BulletTweenBehaviorBase obj = OnBulletTweenBehaviorList[i];
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		for (int j = 0; j < OnBulletCheckHitBehaviorList.Count; j++)
		{
			BulletCheckHitBehaviorBase obj2 = OnBulletCheckHitBehaviorList[j];
			CommonObjectPool.Instance().RecycleToPool(ref obj2);
		}
		foreach (KeyValuePair<EBulletBehaviorType, List<BulletBenchMarkBehaviorBase>> item in BulletBehaviorDic)
		{
			List<BulletBenchMarkBehaviorBase> value = item.Value;
			if (value != null)
			{
				for (int k = 0; k < value.Count; k++)
				{
					BulletBenchMarkBehaviorBase obj3 = value[k];
					CommonObjectPool.Instance().RecycleToPool(ref obj3);
				}
			}
			value.Clear();
		}
		OnBulletTweenBehaviorList.Clear();
		OnBulletCheckHitBehaviorList.Clear();
		BulletBehaviorDic.Clear();
	}
}
