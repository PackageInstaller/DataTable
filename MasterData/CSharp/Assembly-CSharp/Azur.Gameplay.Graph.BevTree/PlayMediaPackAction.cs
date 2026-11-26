using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("播放媒体包", 0)]
[Description("播放MediaPack")]
public class PlayMediaPackAction : CommonOneBaseAction
{
	[Name("包名", 0)]
	public BBParameter<string> m_MediaPackageName;

	[Name("本地坐标位置", 0)]
	public BBParameter<Vector3> m_MediaPackagePos;

	[Name("持续时间", 0)]
	public BBParameter<float> m_Duration;

	protected override bool OnPlay()
	{
		if (entity == null || entity.GetEntity<AliveEntity>().data.transform == null || null == entity.GetEntity<AliveEntity>().data.transform.GetRawTransform())
		{
			return true;
		}
		Vector3 pos = entity.GetEntity<AliveEntity>().data.transform.rotation * m_MediaPackagePos.value;
		string value = m_MediaPackageName.value;
		if (string.IsNullOrEmpty(value))
		{
			value = m_MediaPackageName.value;
		}
		MediaPackUtility.MediaPackPlay(value, entity.GetEntity<AliveEntity>().BindHandle, m_Duration.value, EEffectBindType.World, "", pos);
		return true;
	}
}
