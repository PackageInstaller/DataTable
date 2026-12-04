using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检测自身当前健康值", 0)]
[Category("服务端/交互物/交互物自身Trigger")]
public class Flow_Condition_CheckInteractHealthValueSelf : Flow_Condition_Base
{
	[Header("检查健康值")]
	public int CheckValue;

	[Header("健康值比较方式")]
	public Flow_Condition_CommonCompareType CompareType;

	public override string name => $"检测当前健康值 {CompareType} {CheckValue} ";
}
