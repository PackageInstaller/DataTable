using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class AdvCharacterInfo
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public bool isHide;

		public string characterLabel;

		public string erroMsg;

		public _003C_003Ec__DisplayClass0_0()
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

		internal bool _003CCreateComm_003Eb__0(string tagName, string arg)
		{
			bool flag = false;
			if (!(tagName == "Off"))
			{
				if (tagName == "Character")
				{
					characterLabel = arg;
				}
				else
				{
					erroMsg = "Unknown Tag <" + tagName + ">";
					flag = true;
				}
			}
			else
			{
				isHide = true;
			}
			return !flag;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public bool isHide;

		public string characterLabel;

		public string erroMsg;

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

		internal bool _003CCreate_003Eb__0(string tagName, string arg)
		{
			bool flag = false;
			if (!(tagName == "Off"))
			{
				if (tagName == "Character")
				{
					characterLabel = arg;
				}
				else
				{
					erroMsg = "Unknown Tag <" + tagName + ">";
					flag = true;
				}
			}
			else
			{
				isHide = true;
			}
			return !flag;
		}
	}

	public string Label { get; private set; }

	public string NameText { get; private set; }

	public string Pattern { get; private set; }

	public bool IsHide { get; private set; }

	public AdvGraphicInfoList Graphic { get; private set; }

	public string LocalizeNameText => LanguageManagerBase.Instance.LocalizeText(TextData.MakeLogText(NameText));

	public static AdvCharacterInfo CreateComm(AdvCommand command, AdvSettingDataManager dataManager)
	{
		_003C_003Ec__DisplayClass0_0 CS_0024_003C_003E8__locals16 = new _003C_003Ec__DisplayClass0_0();
		if (command.IsEmptyCell(AdvColumnName.Arg1))
		{
			return null;
		}
		string text = command.ParseCell<string>(AdvColumnName.Arg1);
		string characterLabel = text;
		CS_0024_003C_003E8__locals16.characterLabel = text;
		CS_0024_003C_003E8__locals16.isHide = false;
		CS_0024_003C_003E8__locals16.erroMsg = "";
		string text2 = ParserUtil.ParseTagTextToString(command.ParseCellOptional(AdvColumnName.Arg2, ""), (string tagName, string arg) =>
		{
			bool flag = false;
			if (!(tagName == "Off"))
			{
				if (tagName == "Character")
				{
					CS_0024_003C_003E8__locals16.characterLabel = arg;
				}
				else
				{
					CS_0024_003C_003E8__locals16.erroMsg = "Unknown Tag <" + tagName + ">";
					flag = true;
				}
			}
			else
			{
				CS_0024_003C_003E8__locals16.isHide = true;
			}
			return !flag;
		});
		if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals16.erroMsg))
		{
			Debug.LogError(CS_0024_003C_003E8__locals16.erroMsg);
			return null;
		}
		if (!dataManager.CharacterSetting.Contains(CS_0024_003C_003E8__locals16.characterLabel))
		{
			return new AdvCharacterInfo(CS_0024_003C_003E8__locals16.characterLabel, text, text2, CS_0024_003C_003E8__locals16.isHide, null);
		}
		AdvCharacterSettingData characterData = dataManager.CharacterSetting.GetCharacterData(CS_0024_003C_003E8__locals16.characterLabel, text2);
		if (characterData == null)
		{
			Debug.LogError(command.ToErrorString(CS_0024_003C_003E8__locals16.characterLabel + ", " + text2 + " is not contained in Character Sheet"));
			return null;
		}
		AdvCharacterSettingData characterData2 = dataManager.CharacterSetting.GetCharacterData(characterLabel, string.Empty);
		characterData.Graphic.SetParent(characterData2.Graphic.Main);
		if (!string.IsNullOrEmpty(characterData.NameText) && text == CS_0024_003C_003E8__locals16.characterLabel)
		{
			text = characterData.NameText;
		}
		return new AdvCharacterInfo(CS_0024_003C_003E8__locals16.characterLabel, text, text2, CS_0024_003C_003E8__locals16.isHide, characterData.Graphic);
	}

	public static AdvCharacterInfo Create(AdvCommand command, AdvSettingDataManager dataManager)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals16 = new _003C_003Ec__DisplayClass1_0();
		if (command.IsEmptyCell(AdvColumnName.Arg1))
		{
			return null;
		}
		string text = (CS_0024_003C_003E8__locals16.characterLabel = command.ParseCell<string>(AdvColumnName.Arg1));
		CS_0024_003C_003E8__locals16.isHide = false;
		CS_0024_003C_003E8__locals16.erroMsg = "";
		string text2 = ParserUtil.ParseTagTextToString(command.ParseCellOptional(AdvColumnName.Arg2, ""), (string tagName, string arg) =>
		{
			bool flag = false;
			if (!(tagName == "Off"))
			{
				if (tagName == "Character")
				{
					CS_0024_003C_003E8__locals16.characterLabel = arg;
				}
				else
				{
					CS_0024_003C_003E8__locals16.erroMsg = "Unknown Tag <" + tagName + ">";
					flag = true;
				}
			}
			else
			{
				CS_0024_003C_003E8__locals16.isHide = true;
			}
			return !flag;
		});
		if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals16.erroMsg))
		{
			Debug.LogError(CS_0024_003C_003E8__locals16.erroMsg);
			return null;
		}
		if (!dataManager.CharacterSetting.Contains(CS_0024_003C_003E8__locals16.characterLabel))
		{
			return new AdvCharacterInfo(CS_0024_003C_003E8__locals16.characterLabel, text, text2, CS_0024_003C_003E8__locals16.isHide, null);
		}
		AdvCharacterSettingData characterData = dataManager.CharacterSetting.GetCharacterData(CS_0024_003C_003E8__locals16.characterLabel, text2);
		if (characterData == null)
		{
			Debug.LogError(command.ToErrorString(CS_0024_003C_003E8__locals16.characterLabel + ", " + text2 + " is not contained in Character Sheet"));
			return null;
		}
		if (!string.IsNullOrEmpty(characterData.NameText) && text == CS_0024_003C_003E8__locals16.characterLabel)
		{
			text = characterData.NameText;
		}
		return new AdvCharacterInfo(CS_0024_003C_003E8__locals16.characterLabel, text, text2, CS_0024_003C_003E8__locals16.isHide, characterData.Graphic);
	}

	public static string ParsePatternOnly(AdvCommand command)
	{
		return ParserUtil.ParseTagTextToString(command.ParseCellOptional(AdvColumnName.Arg2, ""), (string tagName, string arg) =>
		{
			//IL_000e: Invalid comparison between Unknown and I4
			//IL_0017: Invalid comparison between Unknown and I4
			if ((int)/*Error: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0013: Stack underflow*/ < 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0015: Stack underflow*/ <= /*Error near IL_0015: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0019: Stack underflow*/ <= 45)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_001e: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0020: Stack underflow*/ <= /*Error near IL_0020: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0020: Unknown opcode: 0xCE*/;
		});
	}

	private AdvCharacterInfo(string label, string nameText, string pattern, bool isHide, AdvGraphicInfoList graphic)
	{
		Label = label;
		NameText = nameText;
		Pattern = pattern;
		IsHide = isHide;
		Graphic = graphic;
	}
}
