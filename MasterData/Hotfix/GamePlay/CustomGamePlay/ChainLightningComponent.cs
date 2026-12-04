using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class ChainLightningComponent : BaseComponent
{
	public List<ChainLightning> ChainLightnings = new List<ChainLightning>();

	public override void OnReset()
	{
		for (int i = 0; i < ChainLightnings.Count; i++)
		{
			ChainLightning obj = ChainLightnings[i];
			if (obj != null)
			{
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
		}
		ChainLightnings.Clear();
	}
}
