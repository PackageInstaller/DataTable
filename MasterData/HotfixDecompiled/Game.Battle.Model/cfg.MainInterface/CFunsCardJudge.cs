namespace cfg.MainInterface
{
	[Serializable]
	[Name("当前粉丝牌", 0)]
	public sealed class CFunsCardJudge : CMainPerformJudgeBaseItem
	{
		[fsSerializeAs("IPID")]
		[LubanName("IPID")]
		private cfg.ip_character.IPCharacterEnum __IPID;

		public const int __ID__ = 1091936830;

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

		public CFunsCardJudge(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.MainInterface.CFunsCardJudge)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.MainInterface.CFunsCardJudge)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CFunsCardJudge DeserializeCFunsCardJudge(ByteBuf _buf)
		{
			return new CFunsCardJudge(_buf);
		}

		public override int GetTypeId()
		{
			return 1091936830;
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
			return "{ IPID:" + ((cfg.MainInterface.CFunsCardJudge)(this)).IPID.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
