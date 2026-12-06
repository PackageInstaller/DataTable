using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal class AdvCommandSetShaderColor : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public AdvCommandSetShaderColor _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass11_0()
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
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		}

		internal void _003COnStart_003Eb__1()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		}

		internal void _003COnStart_003Eb__2()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		}

		internal void _003COnStart_003Eb__3()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		}

		internal void _003COnStart_003Eb__4()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		}

		internal void _003COnStart_003Eb__5()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		}
	}

	private readonly string targetName;

	private readonly string shaderName;

	private readonly Color shaderFromColor;

	private readonly Color shaderToColor;

	protected float fadeTime;

	protected float delay;

	protected int useDefaultValue;

	private readonly AdvGraphicInfoList graphicInfo;

	private AdvGraphicObject target;

	public AdvCommandSetShaderColor(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		targetName = ParseCell<string>(AdvColumnName.Arg1);
		shaderName = ParseCellOptional(AdvColumnName.Arg2, "");
		shaderFromColor = ParseCellOptional(AdvColumnName.Arg3, Color.white);
		shaderToColor = ParseCellOptional(AdvColumnName.Arg4, Color.white);
		useDefaultValue = ParseCellOptional(AdvColumnName.Arg5, 0);
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, 0f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
	}

	protected override void OnSkip(AdvEngine engine)
	{
		AdvGraphicManager graphicManager = engine.GraphicManager;
		switch (targetName)
		{
		case "All":
			graphicManager.BgManager.SkipSetShader();
			graphicManager.CharacterManager.SkipSetShader();
			graphicManager.SpriteManager.SkipSetShader();
			break;
		case "AllBgLayers":
			graphicManager.SkipSetShaderObjects(AdvGraphicObjectType.Bg);
			break;
		case "AllBgObjects":
			graphicManager.SkipSetShaderObjects(AdvGraphicObjectType.Bg);
			break;
		case "AllCharacterLayers":
			graphicManager.SkipSetShaderObjects(AdvGraphicObjectType.Character);
			break;
		case "AllCharacterObjects":
			graphicManager.SkipSetShaderObjects(AdvGraphicObjectType.Character);
			break;
		default:
			if (target == null)
			{
				Debug.LogError(targetName + " is not found");
			}
			else
			{
				target.SkipSetShader();
			}
			break;
		}
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass11_0();
		CS_0024_003C_003E8__locals2._003C_003E4__this = this;
		CS_0024_003C_003E8__locals2.thread = thread;
		AdvGraphicManager graphicManager = engine.GraphicManager;
		switch (targetName)
		{
		case "All":
			graphicManager.SetShaderColorAllObjects(AdvGraphicObjectType.All, shaderName, shaderFromColor, shaderToColor, fadeTime, delay, null, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEE*/;
			});
			return;
		case "AllBgLayers":
			graphicManager.SetShaderColorAllObjects(AdvGraphicObjectType.Bg, shaderName, shaderFromColor, shaderToColor, fadeTime, delay, null, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEE*/;
			});
			return;
		case "AllBgObjects":
			graphicManager.SetShaderColorAllObjects(AdvGraphicObjectType.Bg, shaderName, shaderFromColor, shaderToColor, fadeTime, delay, null, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEE*/;
			});
			return;
		case "AllCharacterLayers":
			graphicManager.SetShaderColorAllObjects(AdvGraphicObjectType.Character, shaderName, shaderFromColor, shaderToColor, fadeTime, delay, null, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEE*/;
			});
			return;
		case "AllCharacterObjects":
			graphicManager.SetShaderColorAllObjects(AdvGraphicObjectType.Character, shaderName, shaderFromColor, shaderToColor, fadeTime, delay, null, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEE*/;
			});
			return;
		}
		target = engine.GraphicManager.FindObject(targetName);
		if (target == null)
		{
			Debug.LogError(targetName + " is not found");
			return;
		}
		target.SetShaderColor(shaderName, shaderFromColor, shaderToColor, fadeTime, delay, null, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		});
	}
}
