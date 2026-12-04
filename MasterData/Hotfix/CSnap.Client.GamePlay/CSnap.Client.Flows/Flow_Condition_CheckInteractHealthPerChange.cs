using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查健康值每累积变化", 0)]
[Category("服务端/关卡trigger/交互物")]
public class Flow_Condition_CheckInteractHealthPerChange : Flow_Condition_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("每累积变化值")]
	public int CheckValue = 1;

	[Header("累积变化方式")]
	public Flow_InteractHealthChangeType ChangeType;

	public override string name
	{
		get
		{
			if (ChangeType == Flow_InteractHealthChangeType.Add)
			{
				return $"检查健康值每累积增加 {CheckValue} \n交互物:{CheckEventName} id{InstanceId}";
			}
			return $"检查健康值每累积减少 {CheckValue} \n交互物:{CheckEventName} id{InstanceId}";
		}
	}
}
