using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导创建交互物Trigger", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_SpawnInteract : Flow_Guide_Action_UIBase
{
	[Header("交互物生成坐标")]
	public float3 spawnPos;

	[Header("交互物生成旋转")]
	public float3 spawnRot;

	[Header("交互物生成尺寸")]
	public float3 spawnScale;

	[Header("交互物所属类型")]
	public int instanceId;

	[Header("交互物触发形状")]
	public int triggerBoxShape;

	[Header("交互物中心偏移")]
	public float3 center;

	[Header("交互物半径")]
	public float3 size;

	[Header("是否影响寻路")]
	public bool dynamicNac;

	public override void Invoke()
	{
		InteractUtils.SpawnInteract(MonoSingleton<UIViewManager>.Instance.GetWorld(), spawnPos, spawnRot, spawnScale, TargetEventName, instanceId, triggerBoxShape, center, math.sqrt(size.x * size.x + size.y * size.y + size.z * size.z), size, dynamicNac);
	}
}
