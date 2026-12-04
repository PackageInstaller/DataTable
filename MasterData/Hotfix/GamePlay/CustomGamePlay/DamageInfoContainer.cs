using CSnap.Core;

namespace CustomGamePlay;

public class DamageInfoContainer
{
	public float DamageInfoGameTime;

	public ApplyDamageInfo DamageInfo;

	public void Reset()
	{
		DamageInfoGameTime = 0f;
		if (CommonObjectPool.Instance() != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref DamageInfo);
		}
	}
}
