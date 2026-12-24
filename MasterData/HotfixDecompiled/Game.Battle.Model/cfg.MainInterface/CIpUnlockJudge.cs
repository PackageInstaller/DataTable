namespace cfg.MainInterface
{
	[Serializable]
	[Name("角色已解锁", 0)]
	public sealed class CIpUnlockJudge : CMainPerformJudgeBaseItem
	{
		[fsSerializeAs("IPID")]
		[LubanName("IPID")]
		private cfg.ip_character.IPCharacterEnum __IPID;

		public const int __ID__ = -165904553;

		public cfg.ip_character.IPCharacterEnum IPID
		{
			get
			{
				return __IPID;
			}
			set
			{
				__IPID = value;
			}
		}

		public CIpUnlockJudge(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.MainInterface.CIpUnlockJudge)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.MainInterface.CIpUnlockJudge)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CIpUnlockJudge DeserializeCIpUnlockJudge(ByteBuf _buf)
		{
			return new CIpUnlockJudge(_buf);
		}

		public override int GetTypeId()
		{
			return -165904553;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.MainInterface.CMainPerformJudgeBaseItem)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.MainInterface.CMainPerformJudgeBaseItem)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ IPID:" + ((cfg.MainInterface.CIpUnlockJudge)(this)).IPID.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
