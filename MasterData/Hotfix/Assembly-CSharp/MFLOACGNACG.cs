using System.Diagnostics;
using System.Text;
using AVG3D.Common;
using LogEngine;

public static class MFLOACGNACG
{
	private static void LENGADNGDMP(StringBuilder NLPHAFMBOPM, AVG3DCommand_Selection KLHHCJNAGPM)
	{
		NLPHAFMBOPM.AppendLine("   ↳ 选项指令 SelectionCommand");
		if (KLHHCJNAGPM.selectionType == AVG3DCommand_Selection.DGEEGGHFGMI.KeyChoice)
		{
			NLPHAFMBOPM.AppendLine($"      - 类型: {KLHHCJNAGPM.selectionType}，问题描述ID: {KLHHCJNAGPM.keyChoiceQuestionTextId}");
		}
		else
		{
			NLPHAFMBOPM.AppendLine($"      - 类型: {KLHHCJNAGPM.selectionType}");
		}
		for (int i = 0; i < KLHHCJNAGPM.selections.Count; i++)
		{
			AVG3DCommand_Selection.AVG3DSelectionData aVG3DSelectionData = KLHHCJNAGPM.selections.get_Item(i);
			JNFMDMPPKID obj = ((aVG3DSelectionData.avgContentId != 0) ? LKPKEOCIFAI.IIONOHIBMII.GetDataById(aVG3DSelectionData.avgContentId) : null);
			string arg = ((aVG3DSelectionData.avgContentId != 0) ? aVG3DSelectionData.avgContentId.ToString() : "<无>");
			string text = obj?.FCMKJABEDAA.EFBNCCHMFCE ?? "<空>";
			string text2 = (string.IsNullOrEmpty(aVG3DSelectionData.avgContentText) ? "<空>" : aVG3DSelectionData.avgContentText);
			NLPHAFMBOPM.AppendLine($"      - 选项{i + 1}：文本ID={arg}");
			NLPHAFMBOPM.AppendLine("        avg3d_content打表 = \"" + text + "\"");
			NLPHAFMBOPM.AppendLine("        json内容 = \"" + text2 + "\"");
		}
	}

	private static void CFKPCMIEBGN(StringBuilder NLPHAFMBOPM, AVG3DCommand_Text AIDIGCHBKPG)
	{
		JNFMDMPPKID jNFMDMPPKID = null;
		JNFMDMPPKID jNFMDMPPKID2 = null;
		if (AIDIGCHBKPG.avgContentId != 0)
		{
			jNFMDMPPKID = LKPKEOCIFAI.IIONOHIBMII.GetDataById(AIDIGCHBKPG.avgContentId);
		}
		if (AIDIGCHBKPG.speakerNameId != 0)
		{
			jNFMDMPPKID2 = LKPKEOCIFAI.IIONOHIBMII.GetDataById(AIDIGCHBKPG.speakerNameId);
		}
		string text = jNFMDMPPKID?.FCMKJABEDAA.EFBNCCHMFCE ?? "<空>";
		string text2 = jNFMDMPPKID2?.FCMKJABEDAA.EFBNCCHMFCE ?? "<空>";
		string text3 = (string.IsNullOrEmpty(AIDIGCHBKPG.text) ? "<空>" : AIDIGCHBKPG.text);
		string text4 = (string.IsNullOrEmpty(AIDIGCHBKPG.speakerName) ? "<空>" : AIDIGCHBKPG.speakerName);
		string text5 = ((AIDIGCHBKPG.avgContentId != 0) ? AIDIGCHBKPG.avgContentId.ToString() : "<无>");
		string text6 = ((AIDIGCHBKPG.speakerNameId != 0) ? AIDIGCHBKPG.speakerNameId.ToString() : "<无>");
		NLPHAFMBOPM.AppendLine("   ↳ 对白指令 TextCommand");
		NLPHAFMBOPM.AppendLine("      - avg3d_content打表：角色 = \"" + text2 + "\"（ID=" + text6 + "），文本 = \"" + text + "\"（ID=" + text5 + "）");
		NLPHAFMBOPM.AppendLine("      - json字符串：角色 = \"" + text4 + "\"，文本 = \"" + text3 + "\"");
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void IAEOBCFGJNB(AVG3DScenarioData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			LoggerHelper.Info("ScenarioData is null.");
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("==== Scenario [" + DMLAAAJAFLL.id + "] ====");
		stringBuilder.AppendLine($"StartBlack: {DMLAAAJAFLL.enableStartBlackScreen}, EndBlack: {DMLAAAJAFLL.enableEndBlackScreen}, Fade: {DMLAAAJAFLL.blackScreenFadeDuration}, HideCommander: {DMLAAAJAFLL.hideCommander}, HideOtherCharacters: {DMLAAAJAFLL.hideOtherCharacters}， DisableLobbyBGM: {DMLAAAJAFLL.disableLobbyBGM}, CharacterRootMotion: {DMLAAAJAFLL.enableCharacterRootMotion}, DisableLight: {DMLAAAJAFLL.disableLight}");
		stringBuilder.AppendLine($"PageCount: {DMLAAAJAFLL.pages.Count}");
		stringBuilder.AppendLine("------------------------------");
		foreach (AVG3DPageData page in DMLAAAJAFLL.pages)
		{
			stringBuilder.AppendLine("● PageID: " + page.id);
			foreach (AVG3DCommandBase command in page.commands)
			{
				AVG3DCommandBase aVG3DCommandBase = command;
				if (aVG3DCommandBase != null)
				{
					if (aVG3DCommandBase is AVG3DCommand_ChangeUIType aVG3DCommand_ChangeUIType)
					{
						AVG3DCommand_ChangeUIType aVG3DCommand_ChangeUIType2 = aVG3DCommand_ChangeUIType;
						stringBuilder.AppendLine($"   ↳ ChangeUIType: {aVG3DCommand_ChangeUIType2.uiType} ({(int)aVG3DCommand_ChangeUIType2.uiType})");
						continue;
					}
					if (aVG3DCommandBase is AVG3DCommand_Text aVG3DCommand_Text)
					{
						AVG3DCommand_Text aIDIGCHBKPG = aVG3DCommand_Text;
						CFKPCMIEBGN(stringBuilder, aIDIGCHBKPG);
						continue;
					}
					if (aVG3DCommandBase is AVG3DCommand_Timeline aVG3DCommand_Timeline)
					{
						AVG3DCommand_Timeline aVG3DCommand_Timeline2 = aVG3DCommand_Timeline;
						stringBuilder.AppendLine($"   ↳ Timeline: {aVG3DCommand_Timeline2.name}, Track: {aVG3DCommand_Timeline2.trackName}, Loop: {aVG3DCommand_Timeline2.loop}");
						continue;
					}
					if (aVG3DCommandBase is AVG3DCommand_Selection aVG3DCommand_Selection)
					{
						AVG3DCommand_Selection kLHHCJNAGPM = aVG3DCommand_Selection;
						LENGADNGDMP(stringBuilder, kLHHCJNAGPM);
						continue;
					}
				}
				stringBuilder.AppendLine("   ↳ " + command.GetType().Name);
			}
			foreach (string nextPageId in page.nextPageIds)
			{
				stringBuilder.AppendLine("   ↳ nextPageId: " + nextPageId);
			}
		}
		stringBuilder.AppendLine("==============================");
		LoggerHelper.Info(stringBuilder.ToString());
	}
}
