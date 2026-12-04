using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检测交互物当前健康值", 0)]
[Category("服务端/关卡trigger/交互物")]
public class Flow_Condition_CheckInteractHealthValue : Flow_Condition_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("检查健康值")]
	public int CheckValue;

	[Header("健康值比较方式")]
	public Flow_Condition_CommonCompareType CompareType;

	public override string name => $"检测交互物当前健康值 {CompareType} {CheckValue} \n交互物:{CheckEventName} id{InstanceId}";
}
