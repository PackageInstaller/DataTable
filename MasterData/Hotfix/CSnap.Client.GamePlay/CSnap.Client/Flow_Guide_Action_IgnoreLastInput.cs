using CSnap.Client.Flows;
using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Client;

[Name("引导忽略输入", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_IgnoreLastInput : Flow_Guide_Action_UIBase
{
	[ParadoxNotion.Design.Header("限制从当前时间往后x秒的时间")]
	public float delayTime = 0.1f;

	public override void Invoke()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (LevelUtils.ChecKWorldValid(world))
		{
			(world.GetService<IInputService>(EServiceType.Input) as InputService_Mobile)?.SetIgnoreInputTime(Time.time + delayTime);
		}
	}
}
