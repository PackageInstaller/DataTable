using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导展示战斗提示BattleTips", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_ShowBattleTip : Flow_Guide_Action_UIBase
{
	[Header("TipConfig表格Id")]
	public int tipId;

	[Header("AudioConfig表格Id")]
	public int audioId;

	public override string name => $"展示战斗提示tipId:{tipId}";

	public override void Invoke()
	{
		if (tipId != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(tipId);
		}
		if (audioId != 0)
		{
			Signals.Get<InGameAudioSignal>().Dispatch(audioId);
		}
	}
}
