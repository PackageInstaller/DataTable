using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导创建范围Trigger", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_SpawnInteractTrigger : Flow_Guide_Action_UIBase
{
	[Header("交互物生成坐标")]
	public float3 spawnPos;

	[Header("交互物生成旋转")]
	public float3 spawnRot;

	[Header("交互物生成尺寸")]
	public float3 spawnScale;

	[Header("交互物中心偏移")]
	public float3 center;

	[Header("交互物大小")]
	public float3 size;

	public override string name => "引导创建触发Trigger \nname:" + TargetEventName;

	public override void Invoke()
	{
		MonoSingleton<TriggerClientManager>.Instance.AddTrigger(mWorld, TargetEventName, CustomGamePlay.Math.MathAdapter.ToVector3(spawnPos), CustomGamePlay.Math.MathAdapter.ToVector3(size), CustomGamePlay.Math.MathAdapter.ToQuaternion(spawnRot), -1);
	}
}
