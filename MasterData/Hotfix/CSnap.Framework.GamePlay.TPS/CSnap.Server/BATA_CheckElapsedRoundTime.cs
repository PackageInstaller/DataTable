using CSnap.Core;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot CheckElapsedRoundTime", 0)]
[Category("行为树/Bot")]
public class BATA_CheckElapsedRoundTime : BT_ConditionTask
{
	public BBParameter<float> earlyGameTime;

	private uint earlyGameFrame;

	protected override string OnInit()
	{
		string result = base.OnInit();
		earlyGameFrame = Context.AttachedEntityWorld.CalcFrameAfterSecs(earlyGameTime.value);
		return result;
	}

	protected override bool OnCheck()
	{
		return Context.AttachedEntityWorld.CommandFrame <= earlyGameFrame;
	}
}
