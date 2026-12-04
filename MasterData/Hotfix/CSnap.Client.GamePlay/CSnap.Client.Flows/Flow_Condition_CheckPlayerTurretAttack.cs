using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查玩家受到防御塔来源伤害", 0)]
[Category("关卡Trigger/玩家")]
public class Flow_Condition_CheckPlayerTurretAttack : Flow_Condition_Base
{
	[Header("设置间隔")]
	public int Interval;

	[Header("添加或取消监听")]
	public bool AddOrRemove;

	[Header("监听PlayerId参数")]
	public BBParameter<int> ParamPlayerId;

	public override string name
	{
		get
		{
			string text = "";
			if (!AddOrRemove)
			{
				text = "取消检查";
			}
			return text + "检查玩家受到防御塔来源伤害";
		}
	}
}
