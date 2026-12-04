using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导删除场景特效", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_VFXDeSpawn : Flow_Guide_Action_UIBase
{
	[Header("特效唯一id，用于追踪特效销毁")]
	public int uId;

	[Header("特效配置id")]
	public int vfxId;

	public override void Invoke()
	{
		GuideVFX.DeSwpan((uint)uId);
	}
}
