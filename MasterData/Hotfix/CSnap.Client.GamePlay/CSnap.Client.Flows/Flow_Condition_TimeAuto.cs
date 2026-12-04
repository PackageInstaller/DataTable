using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("定时触发", 0)]
[Category("服务端/关卡trigger")]
public class Flow_Condition_TimeAuto : Flow_Condition_Base, IUpdatable, IGraphElement
{
	[Header("触发间隔(秒)")]
	public float TimeDelta = 1f;

	private float mLastActionTime = -1f;

	public override string name => $"每隔{TimeDelta}秒触发一次";

	public void Update()
	{
	}
}
