namespace VGame.Model.MyIdol
{
	[ComponentOf(typeof(MyIdolComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Scoped)]
	public class MyIdolRunningComponent : Entity, IAwake
	{
		public long LetterExp;

		public const string MyIdolVideoMuteResult = "MyIdolVideoMuteResult";

		public List<SupportLetterData> Letters;

		public long TotalLetterCount;

		public long LastReceiveTimestamp;

		public List<cfg.ip_character.IPCharacterEnum> CanFollowIdols;

		public int StreamerGetCDSec;
	}
}
