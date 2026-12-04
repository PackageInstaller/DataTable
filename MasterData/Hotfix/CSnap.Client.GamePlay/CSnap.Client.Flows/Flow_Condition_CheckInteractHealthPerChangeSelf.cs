using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查自身健康值每累积变化", 0)]
[Category("服务端/交互物/交互物自身Trigger")]
public class Flow_Condition_CheckInteractHealthPerChangeSelf : Flow_Condition_Base
{
	[Header("每累积变化值")]
	public uint CheckValue = 1u;

	[Header("累积变化方式")]
	public Flow_InteractHealthChangeType ChangeType;

	public override string name
	{
		get
		{
			if (ChangeType == Flow_InteractHealthChangeType.Add)
			{
				return $"检查健康值每累积增加 {CheckValue} 交互物:{CheckEventName}";
			}
			return $"检查健康值每累积减少 {CheckValue} 交互物:{CheckEventName}";
		}
	}
}
