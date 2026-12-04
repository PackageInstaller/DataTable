#define LOG_WARNING
using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("请求改变瞄准动画状态", 0)]
[Category("行为树/动画")]
public class BTAT_RequestChangeAnimAimState : BT_ActionTask
{
	[Name("瞄准状态枚举", 0)]
	public EAnimAimState AnimAimState;

	[Name("等待时间", 0)]
	public BBParameter<float> WaitTime;

	protected override void OnExecute()
	{
		if (Context.AnimCommand != null)
		{
			Context.AnimCommand.RequestAnimAimState(AnimAimState);
		}
		else
		{
			Log.Warning("[BTAT_RequestChangeAnimAimState] AnimCommand is null");
		}
	}

	protected override void OnUpdate()
	{
		if (elapsedTime >= WaitTime.value)
		{
			EndAction(success: true);
		}
	}
}
