using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导处理Audio", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_SpawnAudio : Flow_Guide_Action_UIBase
{
	[Header("音效uid")]
	public string audioUid;

	[Header("音效名称")]
	public string audioName;

	[Header("音效坐标")]
	public float3 position;

	public override string name => $"播放音效:{audioUid}\n 音效名称:{audioName}\n 音效坐标:{position}";

	public override void Invoke()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		world.GetService<IAudioService>(EServiceType.AudioService).PostEventByUid(world, audioUid, audioName, position);
	}
}
