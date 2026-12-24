namespace VGame.YIUI.PeakTeamEditor
{
	public class YIUI_PeakTeamEditorComponent : Entity, IAwake, IDestroy
	{
		public const int BriefGradeAll = -1;

		public PeakType PeakType;

		public bool Busy;

		public int TeamID;

		public int SlotID;

		public bool PageOpened;

		public bool OpenDataReady;

		public bool MatchSuccessUi;

		public bool LadderMatchingUi;

		public bool RoomCreating;

		public bool SelectDefaultTeamOnPrepare;

		public int LastCountdownSec = -1;
	}
}
