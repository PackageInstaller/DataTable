namespace IQIGame.Onigao.GamePlay;

public static class APIUIFriend
{
	public static int Notice_Block_Player = 20097;

	public static int Notice_Add_Block_Player = 20098;

	public static int Notice_Delete_Player = 20102;

	public static int Notice_Edit_NickName = 20103;

	public static int Notice_Search_Player = 20104;

	public static int Notice_Copy_UID = 20160;

	public static int Notice_Search_Self = 20173;

	public static int Notice_Add_Friend = 20106;

	public static int Notice_Remove_Block = 20174;

	public static int Notice_Friend_Count_Full = 20175;

	public static int Notice_Accept_All_Success = 20176;

	public static int Notice_Accept_All_Partial_Fail = 20177;

	public static int Notice_Remark_Error = 20178;

	public static int Notice_Block_Full = 20179;

	public static int Notice_OtherFriend_Full = 20180;

	public static string GetPlayerUIDStr()
	{
		return string.Format(UIAPI.GetText(1000083), GameDataCenter.PlayerData.guid);
	}
}
