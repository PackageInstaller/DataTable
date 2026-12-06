using System;
using System.Runtime.CompilerServices;

namespace Utage;

internal class AdvCommandEndScenario : AdvCommand
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public AdvEngine engine;

		public Action _003C_003E9__0;

		public _003C_003Ec__DisplayClass4_0()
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

		internal void _003CDoCommand_003Eb__0()
		{
			engine.ScenarioPlayer.IsReservedEndScenario = true;
		}
	}

	private float fadeTime;

	private float delay;

	private float time;

	public AdvCommandEndScenario(StringGridRow row)
		: base(row)
	{
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, 2f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
	}

	public override void DoCommand(AdvEngine engine)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals9.engine = engine;
		CS_0024_003C_003E8__locals9.engine.UiManager.ShowMessageWindow();
		CS_0024_003C_003E8__locals9.engine.GraphicManager.FadeOutAllObjects(AdvGraphicObjectType.Sprite, fadeTime, 0f, null, null, EaseType.Linear);
		CS_0024_003C_003E8__locals9.engine.GraphicManager.FadeOutAllObjects(AdvGraphicObjectType.Bg, fadeTime, 0f, null, null, EaseType.Linear);
		CS_0024_003C_003E8__locals9.engine.GraphicManager.FadeOutAllObjects(AdvGraphicObjectType.Character, fadeTime, 0f, null, null, EaseType.Linear);
		AdvUguiMessageWindow[] componentsInChildren = CS_0024_003C_003E8__locals9.engine.UiManager.GetComponentsInChildren<AdvUguiMessageWindow>(includeInactive: true);
		time = 0f;
		AdvUguiMessageWindow[] array = componentsInChildren;
		foreach (AdvUguiMessageWindow advUguiMessageWindow in array)
		{
			if (advUguiMessageWindow.gameObject.activeInHierarchy && advUguiMessageWindow.UiFadeOutHelper != null && advUguiMessageWindow.UiFadeOutHelper.gameObject.activeInHierarchy)
			{
				advUguiMessageWindow.FadeOut(() =>
				{
					CS_0024_003C_003E8__locals9.engine.ScenarioPlayer.IsReservedEndScenario = true;
				});
				time = fadeTime + delay;
			}
		}
		if (time > 0f)
		{
			CS_0024_003C_003E8__locals9.engine.SoundManager.StopAll(fadeTime, delay);
		}
		else
		{
			CS_0024_003C_003E8__locals9.engine.SoundManager.StopAll(0f, 0f);
		}
	}

	public override bool Wait(AdvEngine engine)
	{
		if (time > 0f)
		{
			time -= engine.Time.DeltaTime;
			return true;
		}
		engine.ScenarioPlayer.IsReservedEndScenario = true;
		return false;
	}
}
