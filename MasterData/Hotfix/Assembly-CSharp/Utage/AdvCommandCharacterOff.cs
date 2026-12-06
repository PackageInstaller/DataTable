using System.Runtime.CompilerServices;

namespace Utage;

internal class AdvCommandCharacterOff : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public AdvScenarioThread thread;

		public AdvEngine engine;

		public AdvCommandCharacterOff _003C_003E4__this;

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
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected I4, but got Unknown
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 98 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			switch (/*Error near IL_0007: Stack underflow*/ & /*Error near IL_0007: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			case 1:
				/*Error: Invalid branch target*/;
			case 2:
				/*Error: Invalid branch target*/;
			case 3:
				/*Error: Invalid branch target*/;
			case 4:
				/*Error: Invalid branch target*/;
			case 5:
				/*Error: Invalid branch target*/;
			}
		}

		internal void _003COnStart_003Eb__1()
		{
			_003C_003E4__this.OnComplete(thread);
		}

		internal void _003COnStart_003Eb__2()
		{
			thread.WaitManager.SkipEffectPageEnd(engine, typeof(AdvCommandCharacter), _003C_003E4__this.name);
		}

		internal void _003COnStart_003Eb__3()
		{
			_003C_003E4__this.OnComplete(thread);
		}

		internal void _003COnStart_003Eb__4()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected I4, but got Unknown
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 98 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			switch (/*Error near IL_0007: Stack underflow*/ & /*Error near IL_0007: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			case 1:
				/*Error: Invalid branch target*/;
			case 2:
				/*Error: Invalid branch target*/;
			case 3:
				/*Error: Invalid branch target*/;
			case 4:
				/*Error: Invalid branch target*/;
			case 5:
				/*Error: Invalid branch target*/;
			}
		}

		internal void _003COnStart_003Eb__5()
		{
			_003C_003E4__this.OnComplete(thread);
		}
	}

	private string name;

	private float time;

	private float delay;

	private EaseType easeType;

	public AdvCommandCharacterOff(StringGridRow row)
		: base(row)
	{
		name = ParseCellOptional(AdvColumnName.Arg1, "");
		time = ParseCellOptional(AdvColumnName.Arg6, 0.2f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
		easeType = ParseCellOptional(AdvColumnName.Arg8, EaseType.Linear);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals15 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals15.thread = thread;
		CS_0024_003C_003E8__locals15.engine = engine;
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		float fadeTime = CS_0024_003C_003E8__locals15.engine.Page.ToSkippedTime(time);
		AdvGraphicGroup characterManager = CS_0024_003C_003E8__locals15.engine.GraphicManager.CharacterManager;
		if (string.IsNullOrEmpty(name))
		{
			characterManager.FadeOutAll(fadeTime, delay, () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Expected I4, but got Unknown
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 98 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				switch (/*Error near IL_0007: Stack underflow*/ & /*Error near IL_0007: Stack underflow*/)
				{
				default:
					/*Error: End of method reached without returning.*/;
				case 0:
					/*Error: Invalid branch target*/;
				case 1:
					/*Error: Invalid branch target*/;
				case 2:
					/*Error: Invalid branch target*/;
				case 3:
					/*Error: Invalid branch target*/;
				case 4:
					/*Error: Invalid branch target*/;
				case 5:
					/*Error: Invalid branch target*/;
				}
			}, () =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals15.thread);
			}, easeType);
			return;
		}
		AdvGraphicObject advGraphicObject = characterManager.FindObject(name);
		if (advGraphicObject != null)
		{
			advGraphicObject.Layer.FadeOut(name, fadeTime, delay, () =>
			{
				CS_0024_003C_003E8__locals15.thread.WaitManager.SkipEffectPageEnd(CS_0024_003C_003E8__locals15.engine, typeof(AdvCommandCharacter), CS_0024_003C_003E8__locals15._003C_003E4__this.name);
			}, () =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals15.thread);
			}, easeType);
			return;
		}
		AdvGraphicLayer advGraphicLayer = characterManager.FindLayer(name);
		if (advGraphicLayer != null)
		{
			advGraphicLayer.FadeOut(name, fadeTime, delay, () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Expected I4, but got Unknown
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 98 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				switch (/*Error near IL_0007: Stack underflow*/ & /*Error near IL_0007: Stack underflow*/)
				{
				default:
					/*Error: End of method reached without returning.*/;
				case 0:
					/*Error: Invalid branch target*/;
				case 1:
					/*Error: Invalid branch target*/;
				case 2:
					/*Error: Invalid branch target*/;
				case 3:
					/*Error: Invalid branch target*/;
				case 4:
					/*Error: Invalid branch target*/;
				case 5:
					/*Error: Invalid branch target*/;
				}
			}, () =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals15.thread);
			}, easeType);
		}
		else
		{
			OnComplete(CS_0024_003C_003E8__locals15.thread);
		}
	}

	protected override void OnSkip(AdvEngine engine)
	{
		AdvGraphicGroup characterManager = engine.GraphicManager.CharacterManager;
		if (string.IsNullOrEmpty(name))
		{
			characterManager.SkipAllFade();
			return;
		}
		AdvGraphicLayer advGraphicLayer = characterManager.FindLayerFromObjectName(name);
		if (advGraphicLayer != null)
		{
			advGraphicLayer.SkipAllFade();
			return;
		}
		advGraphicLayer = characterManager.FindLayer(name);
		if (advGraphicLayer != null)
		{
			advGraphicLayer.SkipAllFade();
		}
	}
}
