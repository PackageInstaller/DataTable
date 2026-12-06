using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal class AdvCommandTweenOff : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public AdvCommandTweenOff _003C_003E4__this;

		public AdvScenarioThread thread;

		public Action _003C_003E9__0;

		public Action _003C_003E9__1;

		public _003C_003Ec__DisplayClass1_0()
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

		internal void _003COnStart_003Eb__0()
		{
			//IL_0004: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
			if ((long)/*Error near IL_0006: Stack underflow*/ != (long)/*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (float)(int)((ushort[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/];
			/*Error near IL_000a: Invalid branch target*/;
		}

		internal void _003COnStart_003Eb__1()
		{
			//IL_0004: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
			if ((long)/*Error near IL_0006: Stack underflow*/ != (long)/*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (float)(int)((ushort[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/];
			/*Error near IL_000a: Invalid branch target*/;
		}
	}

	private string name;

	private string layerName;

	private float delay;

	public AdvCommandTweenOff(StringGridRow row)
		: base(row)
	{
		name = ParseCellOptional(AdvColumnName.Arg1, "");
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.thread = thread;
		bool flag = false;
		if (string.IsNullOrEmpty(name))
		{
			AdvITweenPlayer[] componentsInChildren = engine.GraphicManager.gameObject.GetComponentsInChildren<AdvITweenPlayer>();
			foreach (AdvITweenPlayer advITweenPlayer in componentsInChildren)
			{
				if (!advITweenPlayer.IsPlaying || !advITweenPlayer.IsEndlessLoop)
				{
					continue;
				}
				flag = true;
				advITweenPlayer.DelayStop(delay, () =>
				{
					//IL_0004: Invalid comparison between Unknown and I8
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
					if ((long)/*Error near IL_0006: Stack underflow*/ != (long)/*Error near IL_0004: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (float)(int)((ushort[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/];
					/*Error near IL_000a: Invalid branch target*/;
				});
			}
		}
		else
		{
			GameObject gameObject = engine.GraphicManager.FindObjectOrLayer(name);
			if (!(gameObject != null))
			{
				OnComplete(CS_0024_003C_003E8__locals4.thread);
				return;
			}
			AdvITweenPlayer[] componentsInChildren = gameObject.GetComponentsInChildren<AdvITweenPlayer>();
			foreach (AdvITweenPlayer advITweenPlayer2 in componentsInChildren)
			{
				if (!advITweenPlayer2.IsPlaying || !advITweenPlayer2.IsEndlessLoop)
				{
					continue;
				}
				flag = true;
				advITweenPlayer2.DelayStop(delay, () =>
				{
					//IL_0004: Invalid comparison between Unknown and I8
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
					if ((long)/*Error near IL_0006: Stack underflow*/ != (long)/*Error near IL_0004: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (float)(int)((ushort[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/];
					/*Error near IL_000a: Invalid branch target*/;
				});
			}
		}
		if (!flag)
		{
			OnComplete(CS_0024_003C_003E8__locals4.thread);
		}
	}

	protected override void OnSkip(AdvEngine engine)
	{
		AdvITweenPlayer[] componentsInChildren;
		if (string.IsNullOrEmpty(name))
		{
			componentsInChildren = engine.GraphicManager.gameObject.GetComponentsInChildren<AdvITweenPlayer>();
			foreach (AdvITweenPlayer advITweenPlayer in componentsInChildren)
			{
				if (advITweenPlayer.DelayStopTime > 0f)
				{
					advITweenPlayer.SkipDelayStop();
				}
			}
			return;
		}
		GameObject gameObject = engine.GraphicManager.FindObjectOrLayer(name);
		if (!(gameObject != null))
		{
			return;
		}
		componentsInChildren = gameObject.GetComponentsInChildren<AdvITweenPlayer>();
		foreach (AdvITweenPlayer advITweenPlayer2 in componentsInChildren)
		{
			if (advITweenPlayer2.DelayStopTime > 0f)
			{
				advITweenPlayer2.SkipDelayStop();
			}
		}
	}
}
