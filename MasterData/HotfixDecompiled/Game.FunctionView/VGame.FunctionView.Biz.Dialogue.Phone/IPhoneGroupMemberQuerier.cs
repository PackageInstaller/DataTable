namespace VGame.FunctionView.Biz.Dialogue.Phone
{
	public interface IPhoneGroupMemberQuerier
	{
		bool IsStaticMemberInGroup(int groupId, int contactDirectoryId);

		bool IsDynamicPositionInGroup(int groupId, int position1Based);

		bool IsContactInGroup(int groupId, int contactDirectoryId);
	}
}
