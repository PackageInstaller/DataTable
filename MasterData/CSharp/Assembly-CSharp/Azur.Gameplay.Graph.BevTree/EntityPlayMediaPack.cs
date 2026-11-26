using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Effect")]
[Name("entity上播放媒体包", 0)]
[Description("在entity相应挂点上，播放media_pack表内的特效；不定时停止时，需要通过【entity上停止媒体包】节点停止")]
public class EntityPlayMediaPack : EntityOneBaseAction
{
	public enum EBindBodyType
	{
		None,
		Head,
		Spine
	}

	[Name("播放实体", 0)]
	public BBParameter<EntityWrap> playEntity;

	[Name("挂点", 0)]
	public EBindBodyType bindBodyType;

	[Name("偏移", 0)]
	public BBParameter<Vector3> bindOffset;

	[Name("旋转", 0)]
	public BBParameter<Vector3> bindRotate;

	[Name("缩放", 0)]
	public BBParameter<Vector3> bindScale = new BBParameter<Vector3>(Vector3.one);

	[Name("特效名字", 0)]
	public BBParameter<string> mediaPackageName;

	[Name("是否定时停止", 0)]
	public bool isFixedDuration = true;

	[Name("持续时间", 0)]
	[ShowIf("m_IsFixedDurationInt", 1, false)]
	public BBParameter<float> duration;

	[Name("输出：特效唯一id", 0)]
	public BBParameter<int> mediaPackHandlerId;

	private int m_IsFixedDurationInt
	{
		get
		{
			if (!isFixedDuration)
			{
				return 0;
			}
			return 1;
		}
	}

	public override void OnGraphStoped()
	{
		base.OnGraphStoped();
		if (!isFixedDuration && mediaPackHandlerId.value > 0 && playEntity != null && playEntity.value.entity != null && playEntity.value.entity.IsValid())
		{
			MediaPackUtility.MediaPackRemove(playEntity.value.entity, mediaPackHandlerId.value);
			mediaPackHandlerId.value = -1;
		}
	}

	protected override bool OnPlay()
	{
		int value = mediaPackHandlerId.value;
		mediaPackHandlerId.value = -1;
		if (mediaPackageName == null || string.IsNullOrEmpty(mediaPackageName.value))
		{
			MJLog.LogError("EntityPlayMediaPackage::OnPlay Error, mediaPackageName is null", ELogModule.Playable);
			return false;
		}
		if (playEntity == null || playEntity.value.entity == null || !playEntity.value.entity.IsValid())
		{
			MJLog.LogError("EntityPlayMediaPackage::OnPlay Error, playEntity is null", ELogModule.Playable);
			return false;
		}
		if (isFixedDuration && Mathf.Approximately(duration.value, 0f))
		{
			MJLog.LogError("EntityPlayMediaPackage::OnExecute, 要求播放指定时间，但时长配置为0, entity:{0}", entity.entity.DebugName, ELogModule.Playable);
			return false;
		}
		EntityHandle entityHandle = playEntity.value.entity;
		if (!isFixedDuration && value > 0)
		{
			MediaPackUtility.MediaPackRemove(entityHandle, value);
		}
		float timeInSeconds = (isFixedDuration ? duration.value : (-1f));
		string bindPoint = ((bindBodyType == EBindBodyType.None) ? "" : bindBodyType.ToString());
		mediaPackHandlerId.value = MediaPackUtility.MediaPackPlay(mediaPackageName.value, entityHandle, timeInSeconds, EEffectBindType.Local, bindPoint, bindOffset.value, EEffectBindTarget.Self, isUseWorldEffectScale: false, bindRotate.value, bindScale.value);
		return true;
	}
}
