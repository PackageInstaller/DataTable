using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal class AdvCommandAddCommEffect : AdvCommandRuleFadeBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public AdvCommandAddCommEffect _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass3_0()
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

		internal void _003COnStartFade_003Eb__0()
		{
			_003C_003E4__this.OnComplete(thread);
		}
	}

	private AdvEngine engine;

	private AdvGraphicObject advGraphicObject;

	public AdvCommandAddCommEffect(StringGridRow row)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ << -110 != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	protected override void OnStartFade(GameObject target, AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass3_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.thread = thread;
		this.engine = engine;
		if (Fade is AdvGraphicObject advGraphicObject)
		{
			this.advGraphicObject = advGraphicObject;
			advGraphicObject.AddPrefabEffect(engine, AdvCharacterInfo.ParsePatternOnly(this), TransitionArgs, () =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals4.thread);
			});
		}
	}

	protected override void OnSkipFade()
	{
		advGraphicObject?.SkipEffect();
	}
}
