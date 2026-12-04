using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIChat
{
	public static readonly int WORLD_CHAT_CD = 10;

	public static readonly int MAX_PRIVATE_CHAT_COUNT = 7;

	public static readonly int MAX_EMOJI_COUNT = 10;

	public static readonly int DEFAULT_CHAT_FRAME = 101;

	public const string FRIEND_REMARK_COLOR = "#D9852B";

	public static readonly int MAX_PRIVATE_CHAT_SAVE_COUNT = TableCenter.global.ChatParam.get_Item(1);

	public static int Notice_Report_Input_Null = 20099;

	public static int Notice_Report_Reason_Null = 20100;

	public static int Notice_Chat_CD = 20101;

	public static string CHAT_BUBBLE_PREVIEW_TEXT => UIAPI.GetText(1000059);

	public static string GetChatRoomState(float memberPercent)
	{
		if (memberPercent <= 0.5f)
		{
			return UIAPI.GetText(1000050);
		}
		return UIAPI.GetText(1000051);
	}

	public static List<string> GetReportReason()
	{
		return new List<string>
		{
			UIAPI.GetText(1000052),
			UIAPI.GetText(1000053),
			UIAPI.GetText(1000054)
		};
	}

	public static string GetEmojiShowText()
	{
		return UIAPI.GetText(1000055);
	}

	public static string GetUnreadString(int unreadCount)
	{
		if (unreadCount <= 0)
		{
			return "";
		}
		return string.Format(UIAPI.GetText(1000056), unreadCount);
	}

	public static string GetRoomInfo(int roomNumber, int onlineCount)
	{
		return string.Format(UIAPI.GetText(1000057), roomNumber, GetChatRoomState((float)onlineCount * 1f / (float)TableCenter.global.ChatParam.get_Item(0)));
	}

	public static string GetRecentEmojiString()
	{
		return UIAPI.GetText(1000058);
	}
}
