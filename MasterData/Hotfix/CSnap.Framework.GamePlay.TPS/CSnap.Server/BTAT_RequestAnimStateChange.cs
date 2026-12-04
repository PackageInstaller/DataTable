using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("[TODO]请求改变动画状态", 0)]
[Category("AI/动画")]
public class BTAT_RequestAnimStateChange : BT_ActionTask
{
	[Name("动画状态(临时)", 0)]
	public ETempAnimState AnimState;

	protected override void OnExecute()
	{
		EndAction(success: true);
	}
}
