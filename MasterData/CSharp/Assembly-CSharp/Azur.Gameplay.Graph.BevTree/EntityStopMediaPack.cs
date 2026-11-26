using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Effect")]
[Name("entity上停止媒体包", 0)]
[Description("停止播放entity上media_pack表内的特效")]
public class EntityStopMediaPack : EntityOneBaseAction
{
	[Name("播放实体", 0)]
	public BBParameter<EntityWrap> playEntity;

	[Name("指定特效id", 0)]
	public BBParameter<int> mediaPackHandlerId;

	protected override bool OnPlay()
	{
		if (mediaPackHandlerId.value <= 0)
		{
			return true;
		}
		if (playEntity == null || playEntity.value.entity == null || !playEntity.value.entity.IsValid())
		{
			MJLog.LogError("EntityStopMediaPack::Error, entity is null", ELogModule.Playable);
			return true;
		}
		MediaPackUtility.MediaPackRemove(playEntity.value.entity, mediaPackHandlerId.value);
		mediaPackHandlerId.value = -1;
		return true;
	}
}
