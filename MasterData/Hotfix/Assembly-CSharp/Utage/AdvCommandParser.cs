using System;
using UnityEngine;

namespace Utage;

public static class AdvCommandParser
{
	public delegate void CreateCustomCommandFromID(string id, StringGridRow row, AdvSettingDataManager dataManager, ref AdvCommand command);

	public static CreateCustomCommandFromID OnCreateCustomCommandFromID;

	[Obsolete("Use OnCreateCustomCommandFromID  instead")]
	public static CreateCustomCommandFromID OnCreateCustomCommnadFromID;

	public const string IdError = "Error";

	public const string IdComment = "Comment";

	public const string IdCharacter = "Character";

	public const string IdCustomCharacter = "CustomCharacter";

	public const string IdCharacterOff = "CharacterOff";

	public const string IdPlayCharAnim = "PlayCharAnim";

	public const string IdText = "Text";

	public const string IdTextJP = "Text_JP";

	public const string IdTextEN = "Text_EN";

	public const string IdBg = "Bg";

	public const string IdBgOff = "BgOff";

	public const string IdBgEvent = "BgEvent";

	public const string IdBgEventOff = "BgEventOff";

	public const string IdSprite = "Sprite";

	public const string IdSpriteOff = "SpriteOff";

	public const string IdTextGroup = "TextGroup";

	public const string IdTextGroupOff = "TextGroupOff";

	public const string IdParticle = "Particle";

	public const string IdParticleSortingOrder = "ParticleSortingOrder";

	public const string IdParticleOff = "ParticleOff";

	public const string IdTweenOff = "TweenOff";

	public const string IdLayerReset = "LayerReset";

	public const string IdLayerOff = "LayerOff";

	public const string IdChangeLayer = "ChangeLayer";

	public const string IdLayerSortingOrder = "LayerSortingOrder";

	public const string IdSetPivot = "SetPivot";

	public const string IdSetTrigger = "SetTrigger";

	public const string IdSetShader = "SetShader";

	public const string IdSetShaderColor = "SetShaderColor";

	public const string IdSetShaderFloat = "SetShaderFloat";

	public const string IdResetPivot = "ResetPivot";

	public const string IdLipSync = "LipSync";

	public const string IdLipSyncOff = "LipSyncOff";

	public const string IdMovie = "Movie";

	public const string IdVideo = "Video";

	public const string IdSe = "Se";

	public const string IdStopSe = "StopSe";

	public const string IdBgm = "Bgm";

	public const string IdStopBgm = "StopBgm";

	public const string IdAmbience = "Ambience";

	public const string IdStopAmbience = "StopAmbience";

	public const string IdVoice = "Voice";

	public const string IdStopVoice = "StopVoice";

	public const string IdStopSound = "StopSound";

	public const string IdChangeSoundVolume = "ChangeSoundVolume";

	public const string IdSelection = "Selection";

	public const string IdSelectionEnd = "SelectionEnd";

	public const string IdSelectionClick = "SelectionClick";

	public const string IdJump = "Jump";

	public const string IdJumpRandom = "JumpRandom";

	public const string IdJumpRandomEnd = "JumpRandomEnd";

	public const string IdJumpSubroutine = "JumpSubroutine";

	public const string IdJumpSubroutineRandom = "JumpSubroutineRandom";

	public const string IdJumpSubroutineRandomEnd = "JumpSubroutineRandomEnd";

	public const string IdEndSubroutine = "EndSubroutine";

	public const string IdBeginMacro = "BeginMacro";

	public const string IdEndMacro = "EndMacro";

	public const string IdEffect = "Effect";

	public const string IdWait = "Wait";

	public const string IdWaitInput = "WaitInput";

	public const string IdWaitCustom = "WaitCustom";

	public const string IdWaitConditional = "WaitConditional";

	public const string IdTween = "Tween";

	public const string IdFadeIn = "FadeIn";

	public const string IdFadeOut = "FadeOut";

	public const string IdShake = "Shake";

	public const string IdZoomCamera = "ZoomCamera";

	public const string IdVibrate = "Vibrate";

	public const string IdPlayAnimation = "PlayAnimation";

	public const string IdRuleFadeIn = "RuleFadeIn";

	public const string IdRuleFadeOut = "RuleFadeOut";

	public const string IdAddEffect = "AddEffect";

	public const string IdWaitFadeObjects = "WaitFadeObjects";

	public const string IdWaitEffectTime = "WaitEffectTime";

	public const string IdWaitSound = "WaitSound";

	public const string IdCaptureImage = "CaptureImage";

	public const string IdImageEffect = "ImageEffect";

	public const string IdImageEffectOff = "ImageEffectOff";

	public const string IdParam = "Param";

	public const string IdIf = "If";

	public const string IdElseIf = "ElseIf";

	public const string IdElse = "Else";

	public const string IdEndIf = "EndIf";

	public const string IdShowMessageWindow = "ShowMessageWindow";

	public const string IdHideMessageWindow = "HideMessageWindow";

	public const string IdShowMenuButton = "ShowMenuButton";

	public const string IdHideMenuButton = "HideMenuButton";

	public const string IdChangeMessageWindow = "ChangeMessageWindow";

	public const string IdChangeUIType = "ChangeUIType";

	public const string IdInitMessageWindow = "InitMessageWindow";

	public const string IdDisableClick = "DisableClick";

	public const string IdGuiReset = "GuiReset";

	public const string IdGuiActive = "GuiActive";

	public const string IdGuiPosition = "GuiPosition";

	public const string IdGuiSize = "GuiSize";

	public const string IdGuiFadeOut = "GuiFadeOut";

	public const string IdSendMessage = "SendMessage";

	public const string IdSendMessageByName = "SendMessageByName";

	public const string IdBroadcastMessageByName = "BroadcastMessageByName";

	public const string IdEndScenario = "EndScenario";

	public const string IdPauseScenario = "PauseScenario";

	public const string IdEndSceneGallery = "EndSceneGallery";

	public const string IdScenarioLabel = "ScenarioLabel";

	public const string IdPageControler = "PageControl";

	public const string IdAutoPlay = "AutoPlay";

	public const string IdPageHold = "PageHold";

	public const string IdThread = "Thread";

	public const string IdWaitThread = "WaitThread";

	public const string IdEndPage = "EndPage";

	public const string IdEndThread = "EndThread";

	public const string IdSpectrum = "Spectrum";

	public const string IdSpectrumOff = "SpectrumOff";

	public const string IdBgCustomColor = "BgCustomColor";

	public const string IdCharacterCustomColor = "CharacterCustomColor";

	public static AdvCommand CreateCommand(StringGridRow row, AdvSettingDataManager dataManager)
	{
		if (row.IsCommentOut || IsComment(row))
		{
			return null;
		}
		AdvCommand advCommand = CreateCommand(ParseCommandID(row), row, dataManager);
		if (advCommand == null && !row.IsAllEmptyCellNamedColumn())
		{
			Debug.LogError(row.ToErrorString(LanguageAdvErrorMsg.LocalizeTextFormat(AdvErrorMsg.CommandParseNull)));
			return new AdvCommandError(row);
		}
		return advCommand;
	}

	public static AdvCommand CreateCommand(string id, StringGridRow row, AdvSettingDataManager dataManager)
	{
		AdvCommand command = null;
		if (OnCreateCustomCommandFromID != null)
		{
			OnCreateCustomCommandFromID(id, row, dataManager, ref command);
		}
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		if (command == null)
		{
			command = CreateCommandDefault(id, row, dataManager);
		}
		if (command != null)
		{
			command.Id = id;
		}
		return command;
	}

	private static AdvCommand CreateCommandDefault(string id, StringGridRow row, AdvSettingDataManager dataManager)
	{
		return id switch
		{
			"Character" => (AdvCommand)new AdvCommandCharacter(row, dataManager), 
			"Text" => new AdvCommandText(row, dataManager), 
			"CharacterOff" => new AdvCommandCharacterOff(row), 
			"PlayCharAnim" => new AdvCommandPlayCharAnim(row), 
			"Bg" => new AdvCommandBg(row, dataManager), 
			"BgOff" => new AdvCommandBgOff(row, dataManager), 
			"BgEvent" => new AdvCommandBgEvent(row, dataManager), 
			"BgEventOff" => new AdvCommandBgEventOff(row), 
			"Sprite" => new AdvCommandSprite(row, dataManager), 
			"SpriteOff" => new AdvCommandSpriteOff(row), 
			"TextGroup" => new AdvCommandTextGroup(row, dataManager), 
			"TextGroupOff" => new AdvCommandTextGroupOff(row), 
			"Particle" => new AdvCommandParticle(row, dataManager), 
			"ParticleSortingOrder" => new AdvCommandParticleOrder(row, dataManager), 
			"ParticleOff" => new AdvCommandParticleOff(row), 
			"TweenOff" => new AdvCommandTweenOff(row), 
			"LayerOff" => new AdvCommandLayerOff(row, dataManager), 
			"LayerReset" => new AdvCommandLayerReset(row, dataManager), 
			"ChangeLayer" => new AdvCommandChangeLayer(row, dataManager), 
			"LayerSortingOrder" => new AdvCommandLayerSortingOrder(row, dataManager), 
			"SetPivot" => new AdvCommandSetPivot(row, dataManager), 
			"SetTrigger" => new AdvCommandSetTrigger(row, dataManager), 
			"SetShader" => new AdvCommandSetShader(row, dataManager), 
			"SetShaderColor" => new AdvCommandSetShaderColor(row, dataManager), 
			"SetShaderFloat" => new AdvCommandSetShaderFloat(row, dataManager), 
			"ResetPivot" => new AdvCommandResetPivot(row, dataManager), 
			"LipSync" => new AdvCommandLipSync(row, dataManager), 
			"LipSyncOff" => new AdvCommandLipSyncOff(row, dataManager), 
			"Movie" => new AdvCommandMovie(row, dataManager), 
			"Video" => new AdvCommandVideo(row, dataManager), 
			"Tween" => new AdvCommandTween(row, dataManager), 
			"FadeIn" => new AdvCommandFadeIn(row), 
			"FadeOut" => new AdvCommandFadeOut(row), 
			"Shake" => new AdvCommandShake(row, dataManager), 
			"Vibrate" => new AdvCommandVibrate(row, dataManager), 
			"ZoomCamera" => new AdvCommandZoomCamera(row, dataManager), 
			"PlayAnimation" => new AdvCommandPlayAnimatin(row, dataManager), 
			"RuleFadeIn" => new AdvCommandRuleFadeIn(row), 
			"RuleFadeOut" => new AdvCommandRuleFadeOut(row), 
			"AddEffect" => new AdvCommandAddEffect(row), 
			"WaitFadeObjects" => new AdvCommandWaitFadeObjects(row, dataManager), 
			"WaitEffectTime" => new AdvCommandWaitEffectTime(row, dataManager), 
			"WaitSound" => new AdvCommandWaitSound(row, dataManager), 
			"CaptureImage" => new AdvCommandCaptureImage(row), 
			"ImageEffect" => new AdvCommandImageEffect(row, dataManager), 
			"ImageEffectOff" => new AdvCommandImageEffectOff(row, dataManager), 
			"Se" => new AdvCommandSe(row, dataManager), 
			"StopSe" => new AdvCommandStopSe(row, dataManager), 
			"Bgm" => new AdvCommandBgm(row, dataManager), 
			"StopBgm" => new AdvCommandStopBgm(row), 
			"Ambience" => new AdvCommandAmbience(row, dataManager), 
			"StopAmbience" => new AdvCommandStopAmbience(row), 
			"Voice" => new AdvCommandVoice(row, dataManager), 
			"StopVoice" => new AdvCommandStopVoice(row), 
			"StopSound" => new AdvCommandStopSound(row), 
			"ChangeSoundVolume" => new AdvCommandChangeSoundVolume(row), 
			"Wait" => new AdvCommandWait(row), 
			"WaitInput" => new AdvCommandWaitInput(row), 
			"WaitCustom" => new AdvCommandWaitCustom(row), 
			"WaitConditional" => new AdvCommandWaitConditional(row, dataManager), 
			"Param" => new AdvCommandParam(row, dataManager), 
			"Selection" => new AdvCommandSelection(row, dataManager), 
			"SelectionEnd" => new AdvCommandSelectionEnd(row, dataManager), 
			"SelectionClick" => new AdvCommandSelectionClick(row, dataManager), 
			"Jump" => new AdvCommandJump(row, dataManager), 
			"JumpRandom" => new AdvCommandJumpRandom(row, dataManager), 
			"JumpRandomEnd" => new AdvCommandJumpRandomEnd(row, dataManager), 
			"JumpSubroutine" => new AdvCommandJumpSubroutine(row, dataManager), 
			"JumpSubroutineRandom" => new AdvCommandJumpSubroutineRandom(row, dataManager), 
			"JumpSubroutineRandomEnd" => new AdvCommandJumpSubroutineRandomEnd(row, dataManager), 
			"EndSubroutine" => new AdvCommandEndSubroutine(row, dataManager), 
			"If" => new AdvCommandIf(row, dataManager), 
			"ElseIf" => new AdvCommandElseIf(row, dataManager), 
			"Else" => new AdvCommandElse(row), 
			"EndIf" => new AdvCommandEndIf(row), 
			"ShowMessageWindow" => new AdvCommandShowMessageWindow(row), 
			"HideMessageWindow" => new AdvCommandHideMessageWindow(row), 
			"ShowMenuButton" => new AdvCommandShowMenuButton(row), 
			"HideMenuButton" => new AdvCommandHideMenuButton(row), 
			"ChangeMessageWindow" => new AdvCommandMessageWindowChangeCurrent(row), 
			"ChangeUIType" => new AdvCommandChangeUIType(row), 
			"InitMessageWindow" => new AdvCommandMessageWindowInit(row), 
			"DisableClick" => new AdvCommandDisableClick(row), 
			"GuiReset" => new AdvCommandGuiReset(row), 
			"GuiActive" => new AdvCommandGuiActive(row), 
			"GuiFadeOut" => new AdvCommandGuiFadeOut(row), 
			"GuiPosition" => new AdvCommandGuiPosition(row), 
			"GuiSize" => new AdvCommandGuiSize(row), 
			"SendMessage" => new AdvCommandSendMessage(row), 
			"SendMessageByName" => new AdvCommandSendMessageByName(row), 
			"BroadcastMessageByName" => new AdvCommandBroadcastMessageByName(row), 
			"EndScenario" => new AdvCommandEndScenario(row), 
			"PauseScenario" => new AdvCommandPauseScenario(row), 
			"EndSceneGallery" => new AdvCommandEndSceneGallery(row), 
			"PageControl" => new AdvCommandPageControler(row, dataManager), 
			"AutoPlay" => new AdvCommandAutoPlay(row), 
			"PageHold" => new AdvCommandPageHold(row), 
			"ScenarioLabel" => new AdvCommandScenarioLabel(row), 
			"Thread" => new AdvCommandThread(row), 
			"WaitThread" => new AdvCommandWaitThread(row), 
			"EndThread" => new AdvCommandEndThread(row), 
			"EndPage" => new AdvCommandEndPage(row), 
			"Spectrum" => new AdvCommandSpectrum(row), 
			"SpectrumOff" => new AdvCommandSpectrumOff(row), 
			"BgCustomColor" => new AdvCommandBgCustomColor(row), 
			"CharacterCustomColor" => new AdvCommandCharacterCustomColor(row), 
			"CustomCharacter" => new AdvCommandCustomCharacter(row, dataManager), 
			_ => null, 
		};
	}

	private static string ParseCommandID(StringGridRow row)
	{
		string text = AdvParser.ParseCellOptional(row, AdvColumnName.Command, "");
		if (string.IsNullOrEmpty(text))
		{
			if (!AdvParser.IsEmptyCell(row, AdvColumnName.Arg1))
			{
				return "Character";
			}
			if (!AdvParser.IsEmptyTextCommand(row))
			{
				return "Text";
			}
			return null;
		}
		if (IsScenarioLabel(text))
		{
			text = "ScenarioLabel";
		}
		return text;
	}

	public static bool IsScenarioLabel(string str)
	{
		//IL_0003: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if ((float)/*Error near IL_0005: Stack underflow*/ > ((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (byte)/*Error near IL_000f: Stack underflow*/ != 0;
		}
		/*Error near IL_001d: Read out of bounds.*/;
	}

	public static bool TryParseScenarioLabel(StringGridRow row, AdvColumnName columnName, out string scenarioLabel)
	{
		string text = AdvParser.ParseCell<string>(row, columnName);
		if (!IsScenarioLabel(text))
		{
			scenarioLabel = text;
			return false;
		}
		if (text.Length >= 3 && text.get_Chars(1) == '*')
		{
			scenarioLabel = row.Grid.SheetName + "*" + text.Substring(2);
		}
		else
		{
			scenarioLabel = text.Substring(1);
		}
		return true;
	}

	public static string ParseScenarioLabel(StringGridRow row, AdvColumnName name)
	{
		if (!TryParseScenarioLabel(row, name, out var scenarioLabel))
		{
			Debug.LogError(row.ToErrorString(LanguageAdvErrorMsg.LocalizeTextFormat(AdvErrorMsg.NotScenarioLabel, scenarioLabel)));
		}
		return scenarioLabel;
	}

	private static bool IsComment(StringGridRow row)
	{
		string text = AdvParser.ParseCellOptional(row, AdvColumnName.Command, "");
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (text == "Comment")
		{
			return true;
		}
		if (text.Length >= 2 && text.get_Chars(0) == '/' && text.get_Chars(1) == '/')
		{
			return true;
		}
		return false;
	}
}
