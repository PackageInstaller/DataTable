using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class BuffComponent : BaseComponent
{
	public AppendBuffData AppendBuffData;

	public void Initialize()
	{
		AppendBuffData = CommonObjectPool.Instance().GetOneObject<AppendBuffData>();
	}

	public override void OnReset()
	{
		if (AppendBuffData != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref AppendBuffData);
		}
	}
}
