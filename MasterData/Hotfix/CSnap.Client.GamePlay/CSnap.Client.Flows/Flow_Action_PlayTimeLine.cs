using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("播放TimeLine", 0)]
[Category("关卡Action/关卡")]
public class Flow_Action_PlayTimeLine : Flow_Action_Base
{
	[Header("TimeLineInstance表ID")]
	public int InstanceId;

	public override string name => $"播放InstanceId为【{InstanceId}】的TimeLine";

	public override void Invoke()
	{
		TimelinePlayableUtil.PlayTimeline(MonoSingleton<UIViewManager>.Instance.GetWorld(), InstanceId);
	}
}
