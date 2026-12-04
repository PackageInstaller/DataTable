using System.ComponentModel;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查AI信号", 0)]
[System.ComponentModel.Category("关卡Trigger")]
public class Flow_Condition_CheckAiSignal : Flow_Condition_Base
{
	[Header("比较信号量, 空字符串不比较")]
	public string SignalValue = string.Empty;

	[Header("比较信号发送者的EventName， 空字符串不比较")]
	public string TargetEventName = string.Empty;

	[Header("比较信号发送者的MonsterId， -1不比较")]
	public int TargetInstanceid = -1;

	public override string name => $"监听AI信号:【{SignalValue}】, 来源:【{TargetEventName}】 id: {TargetInstanceid}";
}
