namespace VGame.YIUI.CharacterDetails
{
	public class YIUI_CharacterDetailsComponent : Entity, IAwake, IDestroy
	{
		public IPCharacterData IpCharacterData { get; set; }

		public IPCharacterEnum IPCharacterEnum { get; set; }

		public bool IsFullReview { get; set; }
	}
}
