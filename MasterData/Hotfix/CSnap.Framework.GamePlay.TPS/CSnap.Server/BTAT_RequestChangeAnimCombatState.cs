using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("请求改变闲攻动画状态", 0)]
[Category("行为树/动画")]
public class BTAT_RequestChangeAnimCombatState : BT_ActionTask
{
	[Name("闲攻枚举", 0)]
	public EAnimCombatState AnimCombatState;

	[Name("等待时间", 0)]
	public BBParameter<float> WaitTime;

	protected override void OnExecute()
	{
		Context.AnimCommand.RequestAnimCombatState(AnimCombatState);
	}

	protected override void OnUpdate()
	{
		if (elapsedTime >= WaitTime.value)
		{
			EndAction(success: true);
		}
	}
}
