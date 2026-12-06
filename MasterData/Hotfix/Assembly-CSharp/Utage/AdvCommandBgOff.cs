using System.Runtime.CompilerServices;

namespace Utage;

internal class AdvCommandBgOff : AdvCommandBgOffBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public AdvScenarioThread thread;

		public AdvEngine engine;

		public AdvCommandBgOff _003C_003E4__this;

		public _003C_003Ec__DisplayClass2_0()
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
			//IL_0002: Unsupported input type for neg.
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected I4, but got Unknown
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ != (nint)checked((nuint)unchecked(0 - /*Error near IL_0003: Stack underflow*/)))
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
			thread.WaitManager.SkipEffectPageEnd(engine, typeof(AdvCommandBgBase), _003C_003E4__this.label);
		}

		internal void _003COnStart_003Eb__3()
		{
			_003C_003E4__this.OnComplete(thread);
		}

		internal void _003COnStart_003Eb__4()
		{
			//IL_0002: Unsupported input type for neg.
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected I4, but got Unknown
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ != (nint)checked((nuint)unchecked(0 - /*Error near IL_0003: Stack underflow*/)))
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

	protected string label;

	public AdvCommandBgOff(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		label = ParseCellOptional(AdvColumnName.Arg1, "");
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals15 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals15.thread = thread;
		CS_0024_003C_003E8__locals15.engine = engine;
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		float num = CS_0024_003C_003E8__locals15.engine.Page.ToSkippedTime(fadeTime);
		AdvGraphicGroup bgManager = CS_0024_003C_003E8__locals15.engine.GraphicManager.BgManager;
		if (string.IsNullOrEmpty(label))
		{
			bgManager.FadeOutAll(num, delay, () =>
			{
				//IL_0002: Unsupported input type for neg.
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Expected I4, but got Unknown
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ != (nint)checked((nuint)unchecked(0 - /*Error near IL_0003: Stack underflow*/)))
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
		AdvGraphicLayer advGraphicLayer = bgManager.FindLayerFromObjectName(label);
		if (advGraphicLayer != null)
		{
			advGraphicLayer.FadeOut(label, num, delay, () =>
			{
				CS_0024_003C_003E8__locals15.thread.WaitManager.SkipEffectPageEnd(CS_0024_003C_003E8__locals15.engine, typeof(AdvCommandBgBase), CS_0024_003C_003E8__locals15._003C_003E4__this.label);
			}, () =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals15.thread);
			}, easeType);
			return;
		}
		advGraphicLayer = bgManager.FindLayer(label);
		if (advGraphicLayer != null)
		{
			advGraphicLayer.FadeOutAll(num, delay, () =>
			{
				//IL_0002: Unsupported input type for neg.
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Expected I4, but got Unknown
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ != (nint)checked((nuint)unchecked(0 - /*Error near IL_0003: Stack underflow*/)))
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
		AdvGraphicGroup bgManager = engine.GraphicManager.BgManager;
		if (string.IsNullOrEmpty(label))
		{
			bgManager.SkipAllFade();
			return;
		}
		AdvGraphicLayer advGraphicLayer = bgManager.FindLayerFromObjectName(label);
		if (advGraphicLayer != null)
		{
			advGraphicLayer.SkipAllFade();
			return;
		}
		advGraphicLayer = bgManager.FindLayer(label);
		if (advGraphicLayer != null)
		{
			advGraphicLayer.SkipAllFade();
		}
	}
}
