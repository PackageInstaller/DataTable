using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal class AdvCommandSetTrigger : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public AdvGraphicObject target;

		public AdvCommandSetTrigger _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass6_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003COnStart_003Eb__0(Timer x)
		{
			Animator componentInChildren = target.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.SetTrigger(_003C_003E4__this.triggerName);
			}
			_003C_003E4__this.OnComplete(thread);
		}
	}

	private readonly string targetName;

	private readonly string triggerName;

	protected float delay;

	private Animator animator;

	public AdvCommandSetTrigger(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		targetName = ParseCell<string>(AdvColumnName.Arg1);
		triggerName = ParseCell<string>(AdvColumnName.Arg2);
		delay = ParseCell<float>(AdvColumnName.Arg3);
	}

	protected override void OnSkip(AdvEngine engine)
	{
		if (Timer != null)
		{
			Timer.SkipToEnd();
		}
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.thread = thread;
		CS_0024_003C_003E8__locals9.target = engine.GraphicManager.FindObject(targetName);
		if (CS_0024_003C_003E8__locals9.target == null)
		{
			Debug.LogError(targetName + " is not found");
			return;
		}
		Timer = CS_0024_003C_003E8__locals9.target.gameObject.AddComponent<Timer>();
		Timer.AutoDestroy = true;
		Timer.StartTimer(0f, Timer.Unscaled, null, null, (Timer x) =>
		{
			Animator componentInChildren = CS_0024_003C_003E8__locals9.target.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.SetTrigger(CS_0024_003C_003E8__locals9._003C_003E4__this.triggerName);
			}
			CS_0024_003C_003E8__locals9._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals9.thread);
		}, delay);
	}
}
