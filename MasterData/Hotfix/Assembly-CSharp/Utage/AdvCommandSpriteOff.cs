using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal class AdvCommandSpriteOff : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public AdvScenarioThread thread;

		public AdvEngine engine;

		public AdvCommandSpriteOff _003C_003E4__this;

		public _003C_003Ec__DisplayClass5_0()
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
			thread.WaitManager.SkipEffectPageEnd(engine, typeof(AdvCommandSprite));
		}

		internal void _003COnStart_003Eb__1()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFB*/;
		}

		internal void _003COnStart_003Eb__2()
		{
			thread.WaitManager.SkipEffectPageEnd(engine, typeof(AdvCommandSprite));
		}

		internal void _003COnStart_003Eb__3()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFB*/;
		}

		internal void _003COnStart_003Eb__4()
		{
			thread.WaitManager.SkipEffectPageEnd(engine, typeof(AdvCommandSprite), _003C_003E4__this.name);
		}

		internal void _003COnStart_003Eb__5()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFB*/;
		}

		internal void _003COnStart_003Eb__6()
		{
			thread.WaitManager.SkipEffectPageEnd(engine, typeof(AdvCommandSprite));
		}

		internal void _003COnStart_003Eb__7()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFB*/;
		}
	}

	private string name;

	private float fadeTime = 0.2f;

	private float delay;

	private EaseType easeType;

	public AdvCommandSpriteOff(StringGridRow row)
		: base(row)
	{
		name = ParseCellOptional(AdvColumnName.Arg1, "AllSpriteLayers");
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, fadeTime);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
		easeType = ParseCellOptional(AdvColumnName.Arg8, EaseType.Linear);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals18 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals18.thread = thread;
		CS_0024_003C_003E8__locals18.engine = engine;
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		float num = CS_0024_003C_003E8__locals18.engine.Page.ToSkippedTime(fadeTime);
		string text = name;
		if (!(text == "AllSpriteLayers"))
		{
			if (text == "AllSpriteObjects")
			{
				CS_0024_003C_003E8__locals18.engine.GraphicManager.FadeOutAllObjects(AdvGraphicObjectType.Sprite, num, delay, () =>
				{
					CS_0024_003C_003E8__locals18.thread.WaitManager.SkipEffectPageEnd(CS_0024_003C_003E8__locals18.engine, typeof(AdvCommandSprite));
				}, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xFB*/;
				}, easeType);
				return;
			}
			AdvGraphicLayer advGraphicLayer = CS_0024_003C_003E8__locals18.engine.GraphicManager.FindLayerByObjectName(name);
			if (advGraphicLayer != null)
			{
				advGraphicLayer.FadeOut(name, num, delay, () =>
				{
					CS_0024_003C_003E8__locals18.thread.WaitManager.SkipEffectPageEnd(CS_0024_003C_003E8__locals18.engine, typeof(AdvCommandSprite), CS_0024_003C_003E8__locals18._003C_003E4__this.name);
				}, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xFB*/;
				}, easeType);
				return;
			}
			advGraphicLayer = CS_0024_003C_003E8__locals18.engine.GraphicManager.FindLayer(name);
			if (advGraphicLayer != null)
			{
				advGraphicLayer.FadeOutAllObjects(AdvGraphicObjectType.Sprite, num, delay, () =>
				{
					CS_0024_003C_003E8__locals18.thread.WaitManager.SkipEffectPageEnd(CS_0024_003C_003E8__locals18.engine, typeof(AdvCommandSprite));
				}, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xFB*/;
				}, easeType);
			}
			else
			{
				OnComplete(CS_0024_003C_003E8__locals18.thread);
			}
			return;
		}
		CS_0024_003C_003E8__locals18.engine.GraphicManager.SpriteManager.FadeOutAll(num, delay, () =>
		{
			CS_0024_003C_003E8__locals18.thread.WaitManager.SkipEffectPageEnd(CS_0024_003C_003E8__locals18.engine, typeof(AdvCommandSprite));
		}, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFB*/;
		}, easeType);
	}

	protected override void OnSkip(AdvEngine engine)
	{
		string text = name;
		if (!(text == "AllSpriteLayers"))
		{
			if (text == "AllSpriteObjects")
			{
				engine.GraphicManager.SkipFadeOutAllObjects(AdvGraphicObjectType.Sprite);
				return;
			}
			AdvGraphicLayer advGraphicLayer = engine.GraphicManager.FindLayerByObjectName(name);
			if (advGraphicLayer != null)
			{
				advGraphicLayer.SkipAllFade();
				return;
			}
			advGraphicLayer = engine.GraphicManager.FindLayer(name);
			if (advGraphicLayer != null)
			{
				advGraphicLayer.SkipAllFade();
			}
			else
			{
				Debug.LogWarning("Not found " + name + " Please input sprite name or layer name");
			}
		}
		else
		{
			engine.GraphicManager.SpriteManager.SkipAllFade();
		}
	}
}
