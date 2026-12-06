using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using AVG3D.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

public static class EFHBIICLJPM
{
	[CompilerGenerated]
	private sealed class CPKAFLDADDI
	{
		public CancellationToken ct;

		public string json;

		internal AVG3DScenarioData AJLEHBAGNED()
		{
			ct.ThrowIfCancellationRequested();
			return KDANCAMPKIB(json);
		}

		public CPKAFLDADDI()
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
	}

	public static AVG3DCommandBase CPHAJOBJLKL(JObject BPNAMLNEDMJ)
	{
		string text = BPNAMLNEDMJ.get_Item("type")?.ToString();
		if (!Enum.TryParse<CBIEFGFGEBK>(text, out var result))
		{
			DIOLHIBEPLC.HCACLDKOOCC("指令类型枚举不存在: " + text);
			return null;
		}
		AVG3DCommandBase aVG3DCommandBase = null;
		switch (result)
		{
		case CBIEFGFGEBK.ChangeUIType:
			aVG3DCommandBase = new AVG3DCommand_ChangeUIType();
			break;
		case CBIEFGFGEBK.Text:
			aVG3DCommandBase = new AVG3DCommand_Text();
			break;
		case CBIEFGFGEBK.Camera:
			aVG3DCommandBase = new AVG3DCommand_Camera();
			break;
		case CBIEFGFGEBK.Character:
			aVG3DCommandBase = new AVG3DCommand_Character();
			break;
		case CBIEFGFGEBK.CharacterOff:
			aVG3DCommandBase = new AVG3DCommand_CharacterOff();
			break;
		case CBIEFGFGEBK.Selection:
			aVG3DCommandBase = new AVG3DCommand_Selection();
			break;
		case CBIEFGFGEBK.UserInputSelection:
			aVG3DCommandBase = new AVG3DCommand_UserInputSelection();
			break;
		case CBIEFGFGEBK.Timeline:
			aVG3DCommandBase = new AVG3DCommand_Timeline();
			break;
		case CBIEFGFGEBK.BlackScreen:
			aVG3DCommandBase = new AVG3DCommand_BlackScreen();
			break;
		case CBIEFGFGEBK.BGM:
			aVG3DCommandBase = new AVG3DCommand_BGM();
			break;
		case CBIEFGFGEBK.SoundEffect:
			aVG3DCommandBase = new AVG3DCommand_SoundEffect();
			break;
		case CBIEFGFGEBK.SkipControl:
			aVG3DCommandBase = new AVG3DCommand_SkipControl();
			break;
		case CBIEFGFGEBK.CharacterLookAt:
			aVG3DCommandBase = new AVG3DCommand_CharacterLookAt();
			break;
		case CBIEFGFGEBK.CharacterTransform:
			aVG3DCommandBase = new AVG3DCommand_CharacterTransform();
			break;
		case CBIEFGFGEBK.GlobalCharacterLookAt:
			aVG3DCommandBase = new AVG3DCommand_GlobalCharacterLookAt();
			break;
		case CBIEFGFGEBK.GlobalVariable:
			aVG3DCommandBase = new AVG3DCommand_GlobalVariable();
			break;
		case CBIEFGFGEBK.RandomBranch:
			aVG3DCommandBase = new AVG3DCommand_RandomBranch();
			break;
		case CBIEFGFGEBK.PageHold:
			aVG3DCommandBase = new AVG3DCommand_PageHold();
			break;
		case CBIEFGFGEBK.BlackScreenProgress:
			aVG3DCommandBase = new AVG3DCommand_BlackScreenProgress();
			break;
		case CBIEFGFGEBK.CameraFOV:
			aVG3DCommandBase = new AVG3DCommand_CameraFOV();
			break;
		case CBIEFGFGEBK.CameraLookAt:
			aVG3DCommandBase = new AVG3DCommand_CameraLookAt();
			break;
		case CBIEFGFGEBK.ReplaceSceneObject:
			aVG3DCommandBase = new AVG3DCommand_ReplaceSceneObject();
			break;
		case CBIEFGFGEBK.ToggleUI:
			aVG3DCommandBase = new AVG3DCommand_ToggleUI();
			break;
		case CBIEFGFGEBK.PureRandomBranch:
			aVG3DCommandBase = new AVG3DCommand_PureRandomBranch();
			break;
		case CBIEFGFGEBK.CameraDepthOfField:
			aVG3DCommandBase = new AVG3DCommand_CameraDepthOfField();
			break;
		case CBIEFGFGEBK.ToggleDoor:
			aVG3DCommandBase = new AVG3DCommand_ToggleDoor();
			break;
		case CBIEFGFGEBK.AutoEndPageAfterSeconds:
			aVG3DCommandBase = new AVG3DCommand_AutoEndPageAfterSeconds();
			break;
		case CBIEFGFGEBK.StopAudio:
			aVG3DCommandBase = new AVG3DCommand_StopAudio();
			break;
		case CBIEFGFGEBK.ChangeAudioVolume:
			aVG3DCommandBase = new AVG3DCommand_ChangeAudioVolume();
			break;
		case CBIEFGFGEBK.ExternalOptions:
			aVG3DCommandBase = new AVG3DCommand_ExternalOptions();
			break;
		case CBIEFGFGEBK.ContinuousPlaySelection:
			aVG3DCommandBase = new AVG3DCommand_ContinuousPlaySelection();
			break;
		case CBIEFGFGEBK.FurnituresVisible:
			aVG3DCommandBase = new AVG3DCommand_FurnituresVisible();
			break;
		case CBIEFGFGEBK.NPC:
			aVG3DCommandBase = new AVG3DCommand_NPC();
			break;
		case CBIEFGFGEBK.MoodBubble:
			aVG3DCommandBase = new AVG3DCommand_MoodBubble();
			break;
		case CBIEFGFGEBK.ItemTransform:
			aVG3DCommandBase = new AVG3DCommand_ItemTransform();
			break;
		case CBIEFGFGEBK.ItemVisible:
			aVG3DCommandBase = new AVG3DCommand_ItemVisible();
			break;
		case CBIEFGFGEBK.CharacterVisible:
			aVG3DCommandBase = new AVG3DCommand_CharacterVisible();
			break;
		case CBIEFGFGEBK.BlackWhiteScreen:
			aVG3DCommandBase = new AVG3DCommand_BlackWhiteScreen();
			break;
		case CBIEFGFGEBK.NPCVisible:
			aVG3DCommandBase = new AVG3DCommand_NPCVisible();
			break;
		case CBIEFGFGEBK.CameraNoise:
			aVG3DCommandBase = new AVG3DCommand_CameraNoise();
			break;
		case CBIEFGFGEBK.TimelineItemVisible:
			aVG3DCommandBase = new AVG3DCommand_TimelineItemVisible();
			break;
		case CBIEFGFGEBK.ActivateScene:
			aVG3DCommandBase = new AVG3DCommand_ActivateScene();
			break;
		case CBIEFGFGEBK.MiniGame:
			aVG3DCommandBase = new AVG3DCommand_MiniGame();
			break;
		case CBIEFGFGEBK.FurnituresIgnoreRaycastHide:
			aVG3DCommandBase = new AVG3DCommand_FurnituresIgnoreRaycastHide();
			break;
		case CBIEFGFGEBK.FullScreenPopup:
			aVG3DCommandBase = new AVG3DCommand_FullScreenPopup();
			break;
		case CBIEFGFGEBK.CharacterPathMove:
			aVG3DCommandBase = new AVG3DCommand_CharacterPathMove();
			break;
		case CBIEFGFGEBK.CharacterPathMoveEnd:
			aVG3DCommandBase = new AVG3DCommand_CharacterPathMoveEnd();
			break;
		case CBIEFGFGEBK.ThrowItem:
			aVG3DCommandBase = new AVG3DCommand_ThrowItem();
			break;
		default:
			DIOLHIBEPLC.HCACLDKOOCC($"指令枚举类型未处理，无法实例化: {result}");
			break;
		}
		if (aVG3DCommandBase == null)
		{
			Debug.LogError("[Scenario] 创建指令实例失败: " + text);
			return null;
		}
		JsonConvert.PopulateObject(BPNAMLNEDMJ.ToString(), aVG3DCommandBase);
		return aVG3DCommandBase;
	}

	public static AVG3DScenarioData KDANCAMPKIB(string MCKHOKCGENJ)
	{
		JObject jObject = JObject.Parse(MCKHOKCGENJ);
		AVG3DScenarioData aVG3DScenarioData = new AVG3DScenarioData();
		aVG3DScenarioData.id = jObject.get_Item("id")?.ToString();
		if (jObject.TryGetValue("enableStartBlackScreen", out var value))
		{
			aVG3DScenarioData.enableStartBlackScreen = value.ToObject<bool>();
		}
		if (jObject.TryGetValue("enableEndBlackScreen", out var value2))
		{
			aVG3DScenarioData.enableEndBlackScreen = value2.ToObject<bool>();
		}
		if (jObject.TryGetValue("blackScreenFadeDuration", out var value3))
		{
			aVG3DScenarioData.blackScreenFadeDuration = value3.ToObject<float>();
		}
		if (jObject.TryGetValue("hideCommander", out var value4))
		{
			aVG3DScenarioData.hideCommander = value4.ToObject<bool>();
		}
		if (jObject.TryGetValue("hideOtherCharacters", out var value5))
		{
			aVG3DScenarioData.hideOtherCharacters = value5.ToObject<bool>();
		}
		if (jObject.TryGetValue("disableLobbyBGM", out var value6))
		{
			aVG3DScenarioData.disableLobbyBGM = value6.ToObject<bool>();
		}
		if (jObject.TryGetValue("enableRaycastHideFurniture", out var value7))
		{
			aVG3DScenarioData.enableRaycastHideFurniture = value7.ToObject<bool>();
		}
		if (jObject.TryGetValue("enableCharacterRootMotion", out var value8))
		{
			aVG3DScenarioData.enableCharacterRootMotion = value8.ToObject<bool>();
		}
		if (jObject.TryGetValue("disableLight", out var value9))
		{
			aVG3DScenarioData.disableLight = value9.ToObject<bool>();
		}
		foreach (JToken item in (IEnumerable<JToken>)jObject.get_Item("pages"))
		{
			AVG3DPageData aVG3DPageData = new AVG3DPageData
			{
				id = item.get_Item((object)"id")?.ToString()
			};
			foreach (JObject item2 in (IEnumerable<JToken>)item.get_Item((object)"commands"))
			{
				AVG3DCommandBase aVG3DCommandBase = CPHAJOBJLKL(item2);
				if (aVG3DCommandBase != null)
				{
					aVG3DPageData.commands.Add(aVG3DCommandBase);
				}
			}
			List<string> list = item.get_Item((object)"nextPageIds")?.ToObject<List<string>>();
			if (list != null)
			{
				aVG3DPageData.nextPageIds.AddRange(list);
			}
			aVG3DScenarioData.pages.Add(aVG3DPageData);
		}
		return aVG3DScenarioData;
	}

	public static Task<AVG3DScenarioData> DJCFHGABFNF(string MCKHOKCGENJ, CancellationToken PGGMJBEGCAL = default(CancellationToken))
	{
		CPKAFLDADDI CS_0024_003C_003E8__locals5 = new CPKAFLDADDI();
		CS_0024_003C_003E8__locals5.ct = PGGMJBEGCAL;
		CS_0024_003C_003E8__locals5.json = MCKHOKCGENJ;
		return Task.Run(() =>
		{
			CS_0024_003C_003E8__locals5.ct.ThrowIfCancellationRequested();
			return KDANCAMPKIB(CS_0024_003C_003E8__locals5.json);
		}, CS_0024_003C_003E8__locals5.ct);
	}
}
