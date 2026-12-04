using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检测自身占领队伍变化", 0)]
[Category("交互物自身Trigger")]
public class Flow_Condition_InteractOccupyTeamChangeSelf : Flow_Condition_Base
{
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
				return $"检测自身占领队伍变化且要求交互状态: {StateId}";
			}
			return "检测自身占领队伍变化且不要求交互状态";
		}
	}
}
