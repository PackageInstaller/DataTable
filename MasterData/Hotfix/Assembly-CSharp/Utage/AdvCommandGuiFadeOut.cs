using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class AdvCommandGuiFadeOut : AdvCommandWaitBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public AdvCommandGuiFadeOut _003C_003E4__this;

		public AdvScenarioThread thread;

		public Action _003C_003E9__0;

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
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 83)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0008: ldloca 82 (out-of-bounds)*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		}

		internal void _003COnStart_003Eb__1()
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 83)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0008: ldloca 82 (out-of-bounds)*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		}
	}

	private string name;

	private float time;

	public AdvCommandGuiFadeOut(StringGridRow row)
		: base(row)
	{
		name = ParseCellOptional(AdvColumnName.Arg1, "");
		time = ParseCell<float>(AdvColumnName.Arg2);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals2._003C_003E4__this = this;
		CS_0024_003C_003E8__locals2.thread = thread;
		if (string.IsNullOrEmpty(name))
		{
			foreach (AdvGuiBase value in engine.UiManager.GuiManager.Objects.Values)
			{
				value.FadeOut(time, () =>
				{
					//IL_0004: Invalid comparison between Unknown and I4
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0006: Stack underflow*/ < 83)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0008: ldloca 82 (out-of-bounds)*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 7;
					/*Error: End of method reached without returning.*/;
				});
			}
			return;
		}
		if (!engine.UiManager.GuiManager.TryGet(name, out var gui))
		{
			Debug.LogError(ToErrorString(name + " is not found in GuiManager"));
			return;
		}
		gui.FadeOut(time, () =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 83)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0008: ldloca 82 (out-of-bounds)*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ > /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		});
	}
}
