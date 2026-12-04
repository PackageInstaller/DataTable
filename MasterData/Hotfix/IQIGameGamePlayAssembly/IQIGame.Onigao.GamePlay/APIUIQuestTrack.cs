using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public class APIUIQuestTrack
{
	public static string GetLabelMark(QuestType type)
	{
		if (type == QuestType.Main)
		{
			return "Res/05_Images/Sprite/UIQuestTrack/UIQuestTrack_Mission_01_01.png";
		}
		return "Res/05_Images/Sprite/UIQuestTrack/UIQuestTrack_Mission_01_02.png";
	}

	public static string GetTrackMarkIcon(QuestType type)
	{
		if (type == QuestType.Main)
		{
			return "Res/05_Images/Sprite/UILevelMap/QuestTarget.png";
		}
		return "Res/05_Images/Sprite/UILevelMap/Map_Icon_13.png";
	}

	public static string GetDescMark(QuestType type)
	{
		if (type == QuestType.Main)
		{
			return "Res/05_Images/Sprite/UIQuestTrack/UIQuestTrack_Mission_01_02.png";
		}
		return "Res/05_Images/Sprite/UIQuestTrack/UIQuestTrack_Mission_02_02.png";
	}

	public static string GetLabelBg(QuestType type)
	{
		if (type == QuestType.Main)
		{
			return "Res/05_Images/Sprite/UIQuestTrack/UIQuestTrack_Mission_01_03.png";
		}
		return "Res/05_Images/Sprite/UIQuestTrack/UIQuestTrack_Mission_02_03.png";
	}

	public static string GetMarkDistanceText(int metre)
	{
		return string.Format(UIAPI.GetText(1000207), metre);
	}

	public static string GetTargetDesc(string desc, int progress, int targetNum, bool isFailed)
	{
		string text = string.Format(desc, progress, targetNum);
		if (isFailed)
		{
			return "<color=#FE2B2B>" + text + "</color>";
		}
		return text;
	}

	public static string GetResetBtnText()
	{
		return UIAPI.GetText(1000208);
	}
}
