using System.Runtime.CompilerServices;

namespace Utage;

internal class AdvCommandParticleOff : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public AdvScenarioThread thread;

		public AdvEngine engine;

		public AdvCommandParticleOff _003C_003E4__this;

		public _003C_003Ec__DisplayClass9_0()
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
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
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
			thread.WaitManager.SkipEffectPageEnd(engine, typeof(AdvCommandParticleOff), _003C_003E4__this.name);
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
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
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

	private AdvParticleStopType stopType;

	protected string layerName;

	private float fadeTime;

	private float delay;

	public string Name => name;

	public AdvCommandParticleOff(StringGridRow row)
		: base(row)
	{
		name = ParseCellOptional(AdvColumnName.Arg1, "");
		stopType = ParseCellOptional(AdvColumnName.Arg2, AdvParticleStopType.Default);
		layerName = ParseCellOptional(AdvColumnName.Arg3, "");
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, 0f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
	}

	public override void DoCommand(AdvEngine engine)
	{
		base.DoCommand(engine);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals17 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals17.thread = thread;
		CS_0024_003C_003E8__locals17.engine = engine;
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		if (string.IsNullOrEmpty(name))
		{
			CS_0024_003C_003E8__locals17.engine.GraphicManager.FadeOutAllParticle(stopType, fadeTime, delay, () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Expected I4, but got Unknown
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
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
				CS_0024_003C_003E8__locals17._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals17.thread);
			});
			return;
		}
		if (string.IsNullOrEmpty(layerName) && CS_0024_003C_003E8__locals17.engine.GraphicManager.FindParticle(name) != null)
		{
			CS_0024_003C_003E8__locals17.engine.GraphicManager.FadeOutParticle(name, stopType, fadeTime, delay, () =>
			{
				CS_0024_003C_003E8__locals17.thread.WaitManager.SkipEffectPageEnd(CS_0024_003C_003E8__locals17.engine, typeof(AdvCommandParticleOff), CS_0024_003C_003E8__locals17._003C_003E4__this.name);
			}, () =>
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals17.thread);
			});
			return;
		}
		AdvGraphicLayer advGraphicLayer = CS_0024_003C_003E8__locals17.engine.GraphicManager.FindLayer(layerName);
		if (advGraphicLayer != null)
		{
			advGraphicLayer.FadeOutAllParticle(stopType, fadeTime, delay, () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Expected I4, but got Unknown
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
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
				CS_0024_003C_003E8__locals17._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals17.thread);
			});
		}
		else
		{
			OnComplete(CS_0024_003C_003E8__locals17.thread);
		}
	}

	protected override void OnSkip(AdvEngine engine)
	{
		if (string.IsNullOrEmpty(name))
		{
			engine.GraphicManager.SkipFadeOutAllParticle();
			return;
		}
		if (engine.GraphicManager.FindParticle(name) != null)
		{
			engine.GraphicManager.SkipFadeOutParticle(name);
			return;
		}
		AdvGraphicLayer advGraphicLayer = engine.GraphicManager.FindLayer(name);
		if (advGraphicLayer != null)
		{
			advGraphicLayer.SkipFadeOutAllParticle();
		}
	}
}
