using System;
using System.Runtime.CompilerServices;
using CustomLive2d;
using UnityEngine;

namespace Utage;

public class AdvCommandCustomCharacter : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public AdvCommandCustomCharacter _003C_003E4__this;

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
			/*Error near IL_0002: Unknown opcode: 0xFA*/;
		}

		internal void _003COnStart_003Eb__1()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFA*/;
		}
	}

	protected AdvCharacterInfo characterInfo;

	protected Vector2 targetPosition;

	protected string layerName;

	protected float fadeTime;

	protected float delay;

	private float patternTime;

	protected EaseType easeType;

	public string Name => characterInfo.Label;

	protected override void ParseWait(AdvColumnName columnName)
	{
		base.ParseWait(columnName);
		if (IsEmptyCell(columnName))
		{
			WaitType = AdvCommandWaitType.NoWait;
		}
	}

	public AdvCommandCustomCharacter(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		characterInfo = AdvCharacterInfo.CreateComm(this, dataManager);
		if (characterInfo == null)
		{
			Debug.LogError($"{row.Grid.Name}的{row.DebugIndex + 1}行报错请检查");
		}
		if (characterInfo.Graphic != null)
		{
			AddLoadGraphic(characterInfo.Graphic);
		}
		layerName = ParseCellOptional(AdvColumnName.Arg3, "");
		if (!string.IsNullOrEmpty(layerName) && !dataManager.LayerSetting.Contains(layerName, AdvLayerSettingData.LayerType.Character))
		{
			Debug.LogError(ToErrorString(layerName + " is not contained in layer setting"));
		}
		targetPosition = Vector2.zero;
		if (TryParseCell<float>(AdvColumnName.Arg4, out var val))
		{
			targetPosition.x = val;
		}
		if (TryParseCell<float>(AdvColumnName.Arg5, out var val2))
		{
			targetPosition.y = val2;
		}
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, 0.2f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
		easeType = ParseCellOptional(AdvColumnName.Arg8, EaseType.Linear);
		if (!characterInfo.Pattern.Contains(AdvExtension.PatterSplitChar.ToString()))
		{
			return;
		}
		string[] array = characterInfo.Pattern.Split(AdvExtension.PatterSplitChar);
		for (int num = array.Length - 1; num > -1; num--)
		{
			if (!string.IsNullOrEmpty(array[num]))
			{
				string[] array2 = array[num].Split(',');
				if (array2.Length > 1 && float.TryParse(array2[1], out patternTime))
				{
					break;
				}
			}
		}
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass11_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.thread = thread;
		bool flag = false;
		bool flag2 = false;
		if (characterInfo.IsHide)
		{
			if (CheckDisPlayTime())
			{
				engine.GraphicManager.CharacterManager.FadeOut(characterInfo.Label, engine.Page.ToSkippedTime(fadeTime), delay, null, null, EaseType.Linear);
			}
			else
			{
				engine.GraphicManager.CharacterManager.FadeOut(characterInfo.Label, engine.Page.ToSkippedTime(fadeTime), delay, null, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xFA*/;
				}, EaseType.Linear);
			}
		}
		else if (CheckDrawCharacter(engine))
		{
			flag = true;
			if (Mathf.Approximately(delay, 0f))
			{
				delay = 0.04f;
			}
			flag2 = ((!CheckDisPlayTime()) ? engine.GraphicManager.CharacterManager.DrawCharacter(layerName, characterInfo.Label, new AdvGraphicOperationArg(this, characterInfo.Graphic.Main, characterInfo.Graphic.Parent, fadeTime, delay, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFA*/;
			}, easeType, targetPosition)) : engine.GraphicManager.CharacterManager.DrawCharacter(layerName, characterInfo.Label, new AdvGraphicOperationArg(this, characterInfo.Graphic.Main, characterInfo.Graphic.Parent, fadeTime, delay, null, easeType, targetPosition)));
		}
		if (flag || CheckNewCharacterInfo(engine))
		{
			engine.Page.CharacterInfo = characterInfo;
		}
		AdvGraphicObject advGraphicObject = engine.GraphicManager.CharacterManager.FindObject(characterInfo.Label);
		if (advGraphicObject != null)
		{
			if (!flag2)
			{
				advGraphicObject.SetCommandPostion(this);
			}
			OnComplete(CS_0024_003C_003E8__locals4.thread);
		}
		else
		{
			OnComplete(CS_0024_003C_003E8__locals4.thread);
		}
	}

	private bool CheckDisPlayTime()
	{
		return patternTime > delay + fadeTime;
	}

	private bool CheckDrawCharacter(AdvEngine engine)
	{
		if (characterInfo.Graphic == null || characterInfo.Graphic.Main == null)
		{
			return false;
		}
		if (engine.GraphicManager.IsEventMode)
		{
			return false;
		}
		if (engine.GraphicManager.CharacterManager.IsContians(layerName, characterInfo.Label))
		{
			return false;
		}
		return true;
	}

	private bool CheckNewCharacterInfo(AdvEngine engine)
	{
		if (engine.Page.CharacterLabel != characterInfo.Label)
		{
			return true;
		}
		if (engine.Page.NameText != characterInfo.NameText)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(characterInfo.Pattern))
		{
			return true;
		}
		return false;
	}

	public override string[] GetExtraCommandIdArray(AdvCommand next)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: ldloc 44 (out-of-bounds)*/;
			/*Error near IL_0004: Invalid branch target*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_001d: Stack underflow*/)[/*Error near IL_001d: Stack underflow*/] = (IntPtr)/*Error near IL_001d: Stack underflow*/;
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	protected override void OnSkip(AdvEngine engine)
	{
		AdvGraphicObject advGraphicObject = engine.GraphicManager.CharacterManager.FindObject(characterInfo.Label);
		if (!(advGraphicObject != null))
		{
			return;
		}
		if (advGraphicObject.FadeTimer != null && advGraphicObject.FadeTimer.IsPlaying)
		{
			advGraphicObject.FadeTimer.SkipToEnd();
		}
		if (!(advGraphicObject.TargetObject is AdvGraphicObjectCustom advGraphicObjectCustom))
		{
			return;
		}
		CustomLive2dGraphicObject[] componentsInChildren = advGraphicObjectCustom.GetComponentsInChildren<CustomLive2dGraphicObject>();
		foreach (CustomLive2dGraphicObject customLive2dGraphicObject in componentsInChildren)
		{
			if (customLive2dGraphicObject.FPBLDEELLAG != null && customLive2dGraphicObject.FPBLDEELLAG.IsPlaying)
			{
				customLive2dGraphicObject.OBEBEBKBKEE.enabled = true;
				customLive2dGraphicObject.FPBLDEELLAG.SkipToEnd();
			}
		}
	}
}
