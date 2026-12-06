using System;
using AVG3D.Common;

public static class LOEMLAFDMEP
{
	private static CLEIBNPMJNL PKKHDLIKKNK = new AMELPFDFJJK();

	public static void FEAHCFLGHOJ(string FBIHLBMACFJ, Action<AVG3DScenarioData> HNLPNIFPNNG)
	{
		PKKHDLIKKNK.MKIEONJGBHJ(FBIHLBMACFJ, HNLPNIFPNNG);
	}

	public static AVG3DScenarioData GKILCGJJCEM(string FBIHLBMACFJ)
	{
		return PKKHDLIKKNK.KAHDGHAEOPC<AVG3DScenarioData>(FBIHLBMACFJ);
	}

	public static void MMNAPBFKPHK(AVG3DScenarioData DMLAAAJAFLL, string FBIHLBMACFJ)
	{
		PKKHDLIKKNK.NDOOMPLEEBK(DMLAAAJAFLL, FBIHLBMACFJ);
	}

	public static void LAIEAOIIHMK(AVG3DScenarioData CDOLFAMNDNK)
	{
		LLAJNHACBKA(CDOLFAMNDNK, CDOLFAMNDNK.OOCMGHNNHDA());
	}

	public static void BONDFJDFKMG(CLEIBNPMJNL MLBMGINPGMH)
	{
		PKKHDLIKKNK = MLBMGINPGMH;
	}

	private static void LLAJNHACBKA(AVG3DScenarioData CDOLFAMNDNK, AVG3DPageData JPOCADNPBHI)
	{
		DIOLHIBEPLC.CMHFCBLMKEL("Page ID: " + JPOCADNPBHI.id);
		foreach (AVG3DCommandBase command in JPOCADNPBHI.commands)
		{
			if (command is AVG3DCommand_Text aVG3DCommand_Text)
			{
				DIOLHIBEPLC.CMHFCBLMKEL($"Text Command: {aVG3DCommand_Text.avgContentId}, Speaker: {aVG3DCommand_Text.speakerName}, Text: {aVG3DCommand_Text.text}");
			}
			if (!(command is AVG3DCommand_Selection aVG3DCommand_Selection))
			{
				continue;
			}
			DIOLHIBEPLC.CMHFCBLMKEL("Selection Command:");
			foreach (AVG3DCommand_Selection.AVG3DSelectionData selection in aVG3DCommand_Selection.selections)
			{
				DIOLHIBEPLC.CMHFCBLMKEL($"Selection ID: {selection.optionIndex}, Text: {selection.avgContentId}");
			}
		}
		foreach (string nextPageId in JPOCADNPBHI.nextPageIds)
		{
			AVG3DPageData aVG3DPageData = CDOLFAMNDNK.DGBPBNDJKID(nextPageId);
			if (aVG3DPageData != null)
			{
				LLAJNHACBKA(CDOLFAMNDNK, aVG3DPageData);
			}
			else
			{
				DIOLHIBEPLC.HCACLDKOOCC("Next page with ID " + nextPageId + " not found.");
			}
		}
	}
}
