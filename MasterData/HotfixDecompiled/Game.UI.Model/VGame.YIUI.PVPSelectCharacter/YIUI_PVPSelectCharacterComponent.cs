namespace VGame.YIUI.PVPSelectCharacter
{
	public class YIUI_PVPSelectCharacterComponent : Entity, IAwake, IDestroy
	{
		public const int TeamSlotCount = 3;

		public PVPIPCharacterData CandidateIPCharacter;

		public PVPBattleCharacterData CandidateBattleCharacter;

		public PVPIPCharacterData PreviewIPCharacter;

		public PVPBattleCharacterData PreviewBattleCharacter;

		public EPVPSelectPreviewSource PreviewSource;

		public int PreviewVtypeId;

		public BindableProperty<int> CandidateVersion = new BindableProperty<int>(0);
	}
}
