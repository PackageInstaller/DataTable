namespace VGame.YIUI.BattleTeamEditor
{
	public interface IBattleTeamEditorDataSource
	{
		int CurRound { get; }

		BattleTeamEditorPageData ToPageData();

		void RefreshContextData();

		bool CanMoveMyTeamMember(int currentRoleIndex, int targetRoleIndex, int currentSlotIndex, int targetSlotIndex);

		bool TryMoveMyTeamMember(int currentRoleIndex, int targetSlotIndex);

		bool CommitMyTeamData();
	}
}
