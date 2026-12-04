using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class ObstacleItemInfoComponent : BaseComponent
{
	public ObstacleItem obstacleItemConfig;

	public override void OnReset()
	{
		obstacleItemConfig = null;
	}
}
