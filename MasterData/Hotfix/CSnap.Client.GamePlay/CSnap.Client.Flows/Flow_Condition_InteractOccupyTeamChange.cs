using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检测占领队伍发生变化", 0)]
[Category("关卡Trigger/交互物")]
public class Flow_Condition_InteractOccupyTeamChange : Flow_Condition_Base
{
	[Header("InteractInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("交互状态ID， -1为不指定")]
	public int StateId = -1;

	[Header("存储队伍ID的变量")]
	public BBParameter<int> SaveTeamParam;

	public override string name
	{
		get
		{
			if (-1 == StateId)
			{
				return $"检测检测区域占领队伍变化且要求交互状态: {StateId} \n交互物:{CheckEventName} id{InstanceId}";
			}
			return $"检测检测区域占领队伍变化且不要求交互状态 \n交互物:{CheckEventName} id{InstanceId} ";
		}
	}
}
