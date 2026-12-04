using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class BulletModelDataComponent : BaseComponent
{
	public BulletModel Model;

	public BulletModelBehavior bulletModelBehavior;

	public void Initialize()
	{
		bulletModelBehavior = CommonObjectPool.Instance().GetOneObject<BulletModelBehavior>();
	}

	public override void OnReset()
	{
		Model = default;
		if (bulletModelBehavior != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref bulletModelBehavior);
		}
		bulletModelBehavior = null;
	}
}
