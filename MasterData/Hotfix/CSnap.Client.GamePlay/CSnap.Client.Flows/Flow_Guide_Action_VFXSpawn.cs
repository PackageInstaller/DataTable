using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Client.Flows;

[Name("引导创建场景特效", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_VFXSpawn : Flow_Guide_Action_UIBase
{
	[ParadoxNotion.Design.Header("特效唯一id，用于追踪特效销毁")]
	public int uId;

	[ParadoxNotion.Design.Header("特效配置id")]
	public int vfxId;

	[ParadoxNotion.Design.Header("特效坐标")]
	public Vector3 pos;

	public override void Invoke()
	{
		GuideVFX.Spawn((uint)uId, vfxId, pos);
	}
}
